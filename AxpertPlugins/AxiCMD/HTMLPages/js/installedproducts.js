/**
 * Installed products page (InstalledProducts.html). Opened by the palette gear menu in axicmdmain.js with ?lang=.
 * Reads every install attempt from the axi_installed_products_log ADS through the shell's GetDataFromAxList
 * (Js/AxInterface.js -> AxPEG.aspx -> ARM AxList), groups the attempts per type and product, and lists them read-only.
 */
(function () {
    "use strict";

    const ADS_NAME = "axi_installed_products_log";
    const RTL_LANGS = ["ar", "he", "fa", "ur"];
    const MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    const HISTORY_FIRST = 10;   // attempts shown when a history opens; "Show all" adds the rest
    const TYPE_LABELS ={ productversion: "product version", changerequest: "change request", plugin: "plugin" };

    const ICON_OK = '<svg viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false"><path d="M3 8.5l3.2 3L13 4.5"/></svg>';
    const ICON_FAIL = '<svg viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" aria-hidden="true" focusable="false"><path d="M4 4l8 8M12 4l-8 8"/></svg>';

    const state = { tab: "productversion", show: "all", term: "", groups: [], open: {} };
    let els = {};

    /** Value of a column whatever case the database returned it in (Oracle gives upper case). */
    function col(row, name) {
        if (!row) return "";
        if (row[name] !== undefined && row[name] !== null) return String(row[name]);
        const upper = row[name.toUpperCase()];
        return upper === undefined || upper === null ? "" : String(upper);
    }

    function isInstalled(status) { return String(status || "").trim().toLowerCase() === "installed"; }

    /** VersionN gives N, Latest is the last one, any other name sorts first. Same order as the install command. */
    function versionRank(version) {
        const s = String(version || "").trim().toLowerCase();
        if (s === "latest") return Infinity;
        const m = s.match(/\d+/);
        return m ? Number(m[0]) : 0;
    }

    /** "2026-12-04 17:45:26" -> "4 Dec 2026, 17:45". The value is the database's own text, so no time zone shift. */
    function formatWhen(text) {
        const m = String(text || "").match(/^(\d{4})-(\d{2})-(\d{2})[ T](\d{2}):(\d{2})/);
        if (!m) return String(text || "");
        return `${Number(m[3])} ${MONTHS[Number(m[2]) - 1]} ${m[1]}, ${m[4]}:${m[5]}`;
    }

    /**
     * Groups attempt rows per type and product (case-insensitive name), newest attempt first.
     * @param {Array<object>} rows - Rows of the ADS.
     * @returns {Array<object>} Groups: { key, type, name, attempts, last, installedVersion }.
     */
    function groupRows(rows) {
        const byKey = {};
        rows.forEach(r => {
            const type = col(r, "product_type").trim().toLowerCase();
            const name = col(r, "product_name").trim();
            if (!TYPE_LABELS[type] || !name) return;
            const key = type + "|" + name.toLowerCase();
            const attempt = {
                version: col(r, "product_version").trim(),
                status: col(r, "installation_status").trim(),
                when: col(r, "installed_on"),
                by: col(r, "installed_by").trim(),
                branch: col(r, "branch_name").trim(),
                repo: col(r, "repository_name").trim(),
                remarks: col(r, "installation_remarks").trim()
            };
            (byKey[key] = byKey[key] || { key, type, name, attempts: [] }).attempts.push(attempt);
        });
        return Object.keys(byKey).map(k => {
            const g = byKey[k];
            // "YYYY-MM-DD HH24:MI:SS" sorts as text
            g.attempts.sort((a, b) => (a.when < b.when ? 1 : a.when > b.when ? -1 : 0));
            g.last = g.attempts[0];
            const installed = g.attempts.filter(a => isInstalled(a.status));
            g.installedVersion = installed.length
                ? installed.reduce((best, a) => (versionRank(a.version) > versionRank(best.version) ? a : best)).version
                : "";
            return g;
        }).sort((a, b) => (a.last.when < b.last.when ? 1 : a.last.when > b.last.when ? -1 : 0));
    }

    function visibleGroups() {
        const term = state.term.toLowerCase();
        return state.groups.filter(g => g.type === state.tab
            && (!term || g.name.toLowerCase().includes(term))
            && (state.show === "all" || (state.show === "installed") === isInstalled(g.last.status)));
    }

    function el(tag, cls, text) {
        const e = document.createElement(tag);
        if (cls) e.className = cls;
        if (text !== undefined) e.textContent = text;
        return e;
    }

    function resultCell(status) {
        const ok = isInstalled(status);
        const span = el("span", "ip-result " + (ok ? "ip-ok" : "ip-fail"));
        span.innerHTML = ok ? ICON_OK : ICON_FAIL;
        span.appendChild(document.createTextNode(status || "Unknown"));
        return span;
    }

    function buildHistoryRow(g, id, onClose) {
        const tr = el("tr", "ip-history");
        tr.id = id;
        const td = el("td");
        td.colSpan = 5;
        const table = el("table", "ip-log");
        table.setAttribute("aria-label", `Install attempts of ${g.name}`);
        const head = el("tr");
        [["When", ""], ["Version", ""], ["Result", ""], ["By", "ip-col-who"], ["Branch", "ip-col-branch"], ["Remarks", ""]].forEach(([t, c]) => {
            const th = el("th", c, t);
            th.scope = "col";
            head.appendChild(th);
        });
        const thead = el("thead");
        thead.appendChild(head);
        table.appendChild(thead);
        const body = el("tbody");
        const addRows = (from, to) => g.attempts.slice(from, to).forEach(a => {
            const row = el("tr", isInstalled(a.status) ? "" : "ip-fail-row");
            row.appendChild(el("td", "ip-when", formatWhen(a.when)));
            row.appendChild(el("td", "ip-ver", a.version || "-"));
            const res = el("td");
            res.appendChild(resultCell(a.status));
            row.appendChild(res);
            row.appendChild(el("td", "ip-col-who", a.by || "-"));
            row.appendChild(el("td", "ip-col-branch", a.repo ? `${a.repo} / ${a.branch || "-"}` : (a.branch || "-")));
            row.appendChild(el("td", "ip-remarks", a.remarks || "-"));
            body.appendChild(row);
        });
        addRows(0, HISTORY_FIRST);
        table.appendChild(body);
        td.appendChild(table);

        // Long histories open with the newest attempts only; the foot shows how many and closes the list where it ends
        const foot = el("div", "ip-log-foot");
        const range = el("span", "ip-range");
        const setRange = (shown) => { range.textContent = `${shown} of ${g.attempts.length}`; };
        setRange(Math.min(HISTORY_FIRST, g.attempts.length));
        foot.appendChild(range);
        const actions = el("span", "ip-log-actions");
        if (g.attempts.length > HISTORY_FIRST) {
            const more = el("button", "ac-btn ac-btn-sm", `Show all ${g.attempts.length}`);
            more.type = "button";
            more.addEventListener("click", () => {
                addRows(HISTORY_FIRST);
                setRange(g.attempts.length);
                const next = body.rows[HISTORY_FIRST];
                more.remove();
                if (next) { next.tabIndex = -1; next.focus({ preventScroll: true }); }
            });
            actions.appendChild(more);
        }
        const close = el("button", "ac-btn ac-btn-sm", "Close");
        close.type = "button";
        close.addEventListener("click", onClose);
        actions.appendChild(close);
        foot.appendChild(actions);
        td.appendChild(foot);
        tr.appendChild(td);
        return tr;
    }

    function setStatus(content, isError) {
        els.status.replaceChildren();
        els.status.hidden = !content;
        els.status.classList.toggle("ac-error", !!isError);
        if (!content) return;
        if (typeof content === "string") els.status.textContent = content;
        else content.forEach(n => els.status.appendChild(typeof n === "string" ? document.createTextNode(n) : n));
    }

    // swap: true on a type tab change, so the new rows fade in once as a whole (axiconfig.css ac-swap-*)
    function render(swap) {
        document.querySelectorAll("[data-count]").forEach(n => {
            n.textContent = state.groups.filter(g => g.type === n.dataset.count).length;
        });
        const list = visibleGroups();
        els.body.replaceChildren();
        els.body.classList.remove("ac-swap-next");
        if (swap) { void els.body.offsetWidth; els.body.classList.add("ac-swap-next"); }
        list.forEach((g, i) => {
            const tr = el("tr");
            const nameTd = el("td");
            nameTd.appendChild(el("span", "ip-name", g.name));
            nameTd.appendChild(el("span", "ip-ver-inline", g.installedVersion ? `Installed: ${g.installedVersion}` : "Not installed"));
            tr.appendChild(nameTd);

            const verTd = el("td", "ip-col-ver");
            verTd.appendChild(g.installedVersion ? el("span", "ip-ver", g.installedVersion) : el("span", "ip-none", "Not installed"));
            tr.appendChild(verTd);

            const lastTd = el("td");
            lastTd.appendChild(resultCell(g.last.status));
            // the date is one unbreakable run, so a narrow cell breaks between the version and the date only
            const meta = el("span", "ip-meta", `${g.last.version || "-"} · `);
            meta.appendChild(el("span", "ip-nowrap", formatWhen(g.last.when)));
            lastTd.appendChild(meta);
            tr.appendChild(lastTd);

            tr.appendChild(el("td", "ip-by", g.last.by || "-"));

            const actTd = el("td");
            const historyId = "ipHist" + i;
            const btn = el("button", "ac-btn ac-btn-sm ip-toggle");
            btn.type = "button";
            btn.setAttribute("aria-controls", historyId);
            btn.setAttribute("aria-label", `${g.attempts.length} install ${g.attempts.length === 1 ? "attempt" : "attempts"} of ${g.name}`);
            btn.appendChild(document.createTextNode(String(g.attempts.length)));
            btn.appendChild(el("span", "ip-word", g.attempts.length === 1 ? "attempt" : "attempts"));
            const open = !!state.open[g.key];
            btn.setAttribute("aria-expanded", open ? "true" : "false");
            const closeHistory = () => { if (state.open[g.key]) btn.click(); btn.focus(); };
            btn.addEventListener("click", () => {
                state.open[g.key] = !state.open[g.key];
                const next = tr.nextElementSibling;
                if (state.open[g.key]) tr.after(buildHistoryRow(g, historyId, closeHistory));
                else if (next && next.id === historyId) next.remove();
                tr.classList.toggle("ip-open", !!state.open[g.key]);
                btn.setAttribute("aria-expanded", state.open[g.key] ? "true" : "false");
            });
            actTd.appendChild(btn);
            tr.appendChild(actTd);
            tr.classList.toggle("ip-open", open);
            els.body.appendChild(tr);
            if (open) els.body.appendChild(buildHistoryRow(g, historyId, closeHistory));
        });

        if (list.length) { setStatus(""); return; }
        const typeLabel = TYPE_LABELS[state.tab];
        if (state.term) setStatus(`No ${typeLabel} matches "${state.term}".`);
        else if (state.show !== "all") setStatus(state.show === "failed" ? `No ${typeLabel} has a failed last attempt.` : `No ${typeLabel} is installed yet.`);
        else {
            const code = el("code", "", `install ${state.tab}`);
            setStatus([`Nothing has been installed as a ${typeLabel} yet. Type `, code, " in AxiCMD to install one."]);
        }
    }

    /** The shell's GetDataFromAxList, from the frame that opened this page or the top window. */
    function findCaller() {
        const scopes = [];
        try { if (window.parent && window.parent !== window) scopes.push(window.parent); } catch (e) { }
        try { if (window.top && window.top !== window) scopes.push(window.top); } catch (e) { }
        scopes.push(window);
        return scopes.find(w => { try { return typeof w.GetDataFromAxList === "function"; } catch (e) { return false; } }) || null;
    }

    function parseResponse(resp) {
        let parsed = resp;
        for (let i = 0; i < 3 && typeof parsed === "string"; i++) parsed = JSON.parse(parsed);
        if (parsed && parsed.d !== undefined) parsed = typeof parsed.d === "string" ? JSON.parse(parsed.d) : parsed.d;
        const first = parsed && parsed.result && Array.isArray(parsed.result.data) ? parsed.result.data[0] : null;
        if (first && first.error) throw new Error(String(first.error));
        return (first && Array.isArray(first.data)) ? first.data : [];
    }

    function load() {
        const caller = findCaller();
        els.refresh.disabled = true;
        els.body.setAttribute("aria-busy", "true");
        if (!state.groups.length) setStatus("Loading installed products...");
        const fail = (message) => {
            els.refresh.disabled = false;
            els.body.removeAttribute("aria-busy");
            const retry = el("button", "ac-btn ac-btn-sm", "Try again");
            retry.type = "button";
            retry.addEventListener("click", load);
            state.groups = [];
            els.body.replaceChildren();
            setStatus([message + " ", retry], true);
        };
        if (!caller) { fail("Open this page from AxiCMD: the gear menu, Installed products."); return; }
        try {
            caller.GetDataFromAxList({
                adsNames: [ADS_NAME],
                refreshCache: true,
                sqlParams: {},
                props: { ADS: true, pageno: 1, pagesize: 0 }
            }, (resp) => {
                let rows;
                try { rows = parseResponse(resp); } catch (e) { fail(`The installed products could not be read (${e.message}).`); return; }
                state.groups = groupRows(rows);
                els.refresh.disabled = false;
                els.body.removeAttribute("aria-busy");
                render();
                movePill(false);   // the counts just changed the tab widths
            }, () => fail("The installed products could not be loaded. Check the connection and try again."));
        } catch (e) {
            fail(`The installed products could not be loaded (${e.message}).`);
        }
    }

    function selectTab(btn, focus) {
        els.tabs.forEach(t => {
            const on = t === btn;
            t.setAttribute("aria-selected", on ? "true" : "false");
            t.tabIndex = on ? 0 : -1;
        });
        els.panel.setAttribute("aria-labelledby", btn.id);
        const changed = state.tab !== btn.dataset.tab;
        state.tab = btn.dataset.tab;
        movePill(true);
        if (focus) btn.focus();
        render(changed);
    }

    /**
     * The Signal bar under the selected tab is one element that slides to the newly selected word (axiconfig.css
     * .ac-tab-pill). Top as well as left follow the tab, because on a phone the tabs wrap onto two lines.
     * @param {boolean} animate - Slide (a tab change) or jump (first paint, resize).
     */
    function movePill(animate) {
        const sel = els.tabs.find(t => t.getAttribute("aria-selected") === "true");
        if (!sel || !els.pill) return;
        if (!animate) els.pill.classList.add("ac-no-anim");
        els.pill.style.width = sel.offsetWidth + "px";
        els.pill.style.transform = `translate(${sel.offsetLeft}px, ${sel.offsetTop + sel.offsetHeight - 3}px)`;
        if (!animate) { void els.pill.offsetWidth; els.pill.classList.remove("ac-no-anim"); }
    }

    function init() {
        const q = new URLSearchParams(location.search);
        const lang = q.get("lang") || "";
        const code = lang.toLowerCase().split(/[-_]/)[0];
        document.documentElement.setAttribute("dir", RTL_LANGS.indexOf(code) !== -1 ? "rtl" : "ltr");

        els = {
            body: document.getElementById("ipBody"),
            status: document.getElementById("ipStatus"),
            panel: document.getElementById("ipPanel"),
            refresh: document.getElementById("ipRefresh"),
            search: document.getElementById("ipSearch"),
            tabs: Array.prototype.slice.call(document.querySelectorAll(".ac-tab"))
        };

        els.tabs.forEach((t, i) => {
            t.addEventListener("click", () => selectTab(t, false));
            t.addEventListener("keydown", (ev) => {
                const step = document.documentElement.getAttribute("dir") === "rtl" ? -1 : 1;
                let next = null;
                if (ev.key === "ArrowRight") next = els.tabs[(i + step + els.tabs.length) % els.tabs.length];
                else if (ev.key === "ArrowLeft") next = els.tabs[(i - step + els.tabs.length) % els.tabs.length];
                else if (ev.key === "Home") next = els.tabs[0];
                else if (ev.key === "End") next = els.tabs[els.tabs.length - 1];
                if (next) { ev.preventDefault(); selectTab(next, true); }
            });
        });

        document.querySelectorAll("#ipFilter .ac-btn").forEach(b => b.addEventListener("click", () => {
            document.querySelectorAll("#ipFilter .ac-btn").forEach(x => x.setAttribute("aria-pressed", x === b ? "true" : "false"));
            state.show = b.dataset.show;
            render();
        }));
        els.search.addEventListener("input", () => { state.term = els.search.value.trim(); render(); });
        els.refresh.addEventListener("click", load);

        const tabList = els.tabs[0].parentNode;
        els.pill = el("span", "ac-tab-pill ip-pill");
        els.pill.setAttribute("aria-hidden", "true");
        tabList.insertBefore(els.pill, tabList.firstChild);
        tabList.classList.add("ac-has-pill");
        movePill(false);
        window.addEventListener("resize", () => movePill(false));
        // Bahnschrift may finish loading after the first paint and change the word widths
        if (document.fonts && document.fonts.ready) document.fonts.ready.then(() => movePill(false));
        load();
    }

    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", init);
    else init();
})();
