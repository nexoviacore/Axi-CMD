# Keyfield issues #351–#357: status and clarifications

Repo: nexoviacore/Axi-CMD · Environment reported: pgbase114 · Updated: 2026-12-21

## Current rule (what qualifies as a keyfield)

Source: `fn_axi_getstructs_obj` in `axi_functions.sql` and the `axi_primaryfieldlist` ADS.

A field in the first frame (`dc1`) can be a keyfield only if it is:
- an **autogenerate** field, or
- a **visible character (text) field** with **Allow Duplicate = False**.

How View/Edit picks the mode:
1. A configured keyfield (Configure Keyfield) is used **only while its field still qualifies** (the #352 fix).
2. If none is configured, an autogenerate field is used automatically.
3. Otherwise, a visible text field with Allow Duplicate = False **and** Allow Empty = False is used.
4. If none of these exist, View/Edit uses **field mode**: pick a field, then a value.

The check reads the field settings only. It does not look at the data (record count or existing duplicates).

## Summary

| Issue | Tstruct | GitHub state | Label | Verdict |
|---|---|---|---|---|
| #351 | cmdtest | Closed | bug | Not a bug |
| **#352** | Release55 Test | Closed | bug | **Bug, fixed (not yet on pgbase114)** |
| #353 | cmd test3 | Open | question | Not a bug (by design) |
| #354 | Saveas Web Desk Button Issue | Closed | question | Not a bug (by design) |
| #355 | Key field test | Open | question | Not a bug (enhancement possible) |
| #356 | Key field test, smokefeb26_23 | Closed | question | Not a bug (enhancement possible) |
| #357 | Key field with Autogen | Open | question | Intended behaviour |

---

## #351: View/Edit shows no Keyfield / "Search with other fields" options for `cmdtest`

**Status:** Not a bug. Closed.

**Answer:** `cmdtest` has no keyfield configured and no field that qualifies (rule above). With no keyfield, View/Edit does not use key mode, so the Keyfield option, "Search with other fields" and the record list are not shown. It uses field mode instead.

**Clarification:**
- **To get key mode:** add an autogenerate field, or set a visible text field to Allow Duplicate = False and configure it with `configure KeyField "cmdtest"`.
- **Why there's no record list:** with no keyfield, there is no unique value to list records by. Two records could show the same text, and picking one could open the wrong record.

## #352: View/Edit still lists records by a field whose Allow Duplicate was changed to True

**Status:** Real bug, **fixed**. Merged to `dev` in PR #358 (`81f40ee`). Deployed to devpgbase114 only, **not to pgbase114**, so QA still sees it there.

**Answer:** A keyfield saved through Configure Keyfield was always trusted, even after its field stopped qualifying. View/Edit now uses a saved keyfield only while the field still has Allow Duplicate = False, is a visible text field, or is autogenerate. This is the same rule Configure Keyfield uses.

**Clarification:**
- **After deployment to pgbase114**, `Release55 Test` View/Edit shows "Keyfield is not Defined/Available…", the same message Configure Keyfield shows.
- **Deployment steps:** run the updated `fn_axi_getstructs_obj` from `axi_functions.sql`, then recycle the app pool or clear the ADS cache (6 hr).
- **Saved row:** the keyfield row stays in `axp_tstructprops`. If the field is set back to Allow Duplicate = False, it becomes active again without being reconfigured.

## #353: View/Edit lets the user open a record when no keyfield is configured (`cmd test3`)

**Status:** Not a bug, by design. Open, labelled question.

**Answer:** With no keyfield configured and no autogenerate field, View/Edit uses **field mode**: pick any field, then a value, then open the record. This is intended. It lets users reach records on forms that have no keyfield.

**Clarification:**
- **Possible auto-pick:** if `cmd test3`'s field had Allow Duplicate = False **and** Allow Empty = False, it would be picked automatically as the keyfield. If it allows empty values, it is not auto-picked, so field mode is used.
- **Risk in field mode:** field values aren't guaranteed to be unique, so if the chosen value matches more than one record, the user has to pick from the matches.
- **Product decision needed:** if field mode should be blocked or replaced with a "configure a keyfield first" prompt, that is a change request, not a bug fix.

## #354: Cannot set a keyfield on a tstruct with zero records (`Saveas Web Desk Button Issue`)

**Status:** Not a bug, by design. Closed, labelled question.

**Answer:** The record count is not part of the check. The message appears because the field with Allow Duplicate = False is **not a text field**. Only text (character) fields and autogenerate fields can be keyfields. The same message would appear with records present.

**Clarification: what would happen if a numeric field were allowed as the keyfield?**
- **Record list:** it would still load. Values are converted to text for display, so `101`, `102` and so on would appear.
- **Formatting:** numbers can show with decimals or without, depending on the field's decimals setting, for example `101` vs `101.00`. Typed searches match the text form, so `101` may not find `101.00`.
- **Uniqueness:** this is reliable only if Allow Duplicate = False is really enforced. Old data entered before the setting was turned on can still repeat (see #355).
- **Conclusion:** numeric IDs are the only non-text type worth adding as an enhancement.

**Clarification: what would happen with date or time fields?**
- **Display:** the stored value shows in database format, for example `2026-01-05 00:00:00`, not the user's display format (`05/01/2026`). That's confusing to pick from and to search.
- **Uniqueness:** a date is rarely unique in practice, since many records can share a day. Not recommended as a keyfield.

**Clarification: zero records.** A qualifying text or autogenerate field can be configured as the keyfield while the tstruct has no records. View/Edit then shows key mode with an empty list.

## #355: Configure Keyfield offers a field that already holds duplicate values (`Key field test`)

**Status:** Not a bug. Open, labelled question.

**Answer:** Configure Keyfield decides by the field's **Allow Duplicate = False** setting, not by the stored data. In `Key field test` (`keyf`), field `shtext` has Allow Duplicate = False but holds "name1" twice. Those records were saved before the setting was turned on, or loaded by import. The same pattern exists in devpgbase114 (e.g. "SQL Test form", `username`), on 8 forms.

**Clarification: what happens if such a field is set as the keyfield?**
- **Record list:** View/Edit lists the same value more than once, for example "name1" twice.
- **Opening a record:** picking one may open the wrong record, because the keyfield value no longer identifies a single record.
- **Fixing the data:** clean the duplicates (edit or delete them). From then on Axpert's Allow Duplicate check keeps new records unique.
- **Enhancement option:** check the data for duplicates before offering a field, then hide or flag it. That costs one `COUNT … GROUP BY … HAVING COUNT > 1` query per field when Configure Keyfield opens, which can be slow on large tables.

## #356: Numeric, date and time fields with Allow Duplicate = False are not offered (`Key field test`, `smokefeb26_23`)

**Status:** Not a bug, by design. Closed, labelled question.

**Answer:** Same rule as #354: only text and autogenerate fields can be keyfields. In `Key field test`, `whnum` (number), `datef` (date) and `timest` (time) all have Allow Duplicate = False, but only the text field `shtext` is offered.

**Clarification:**
- **Numeric fields:** they could be allowed as an enhancement. The effects are the ones described under #354, mainly decimal formatting in the list and search.
- **Date and time fields:** not recommended. They are rarely unique, and they display in database format rather than the user's date format.
- **Scope of the change:** allowing numeric fields would change both the Configure Keyfield list (`axi_primaryfieldlist` ADS) and the View/Edit rule (`fn_axi_getstructs_obj`), in Postgres and in Oracle.

## #357: Autogen tstruct with zero records shows Keyfield / "Search with other fields" (`Key field with Autogen`)

**Status:** Intended behaviour. Open, labelled question (QA asked for clarification).

**Answer:** An autogenerate field counts as an automatic keyfield even when none is configured. View/Edit therefore uses key mode: the **Keyfield** label and **Search with other fields**. The record count is not part of the check, so with zero records it looks the same, and the record list is simply empty.

**Clarification:**
- **Once records exist:** they are listed by the autogenerate number, which is always unique.
- **"Search with other fields":** it works with zero records. It just finds nothing.
- **Possible UI enhancement:** hide these options, or show "No records", when the tstruct has no records. It's cosmetic and doesn't affect data.

---

## Pending actions

- [ ] Deploy the #352 fix to **pgbase114** (and orclbase114 if used): updated `fn_axi_getstructs_obj`, then clear the ADS cache or recycle the app pool.
- [ ] Reply to QA on open issues #353, #355 and #357 with the answers above, and close them if they agree.
- [ ] Product decision: whether to add the enhancements (numeric keyfields, duplicate-data check, hiding options for empty tstructs).

_Not re-tested for this note: verdicts come from the earlier investigation sessions and the current SQL. The numeric, date and time effects under #354 and #356 come from reading the code and were not run._
