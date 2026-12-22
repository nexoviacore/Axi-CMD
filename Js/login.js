/// <reference path="../ThirdParty/fingerprintjs/FingerprintJS.js" />
var arrProjects = new Array();
var arrLangs = new Array();
var appUrl = "";
var errField = "";
var browserElapsTime = 0;
var proj = "";
var language = "english";
var _langSettingEnabled = "false";
var _isOtpAuth = false;
var isStaySignin = "";
var _singleSignInRequestProject = "";
var _singleSignInUserAuthKey = "";
var _singleSignInUserAuthPending = "";
var _singleSignInUserAuthCallbacks = [];
var _singleSignInUserAuthFailedKey = "";
var _singleSignInUserAuthFailureMessage = "";
var _signinProjectSettingsReady = false;
var _keepSigninDetailsRequestPending = false;
var _keepSigninDetailsLoaded = false;
var _singleForgotPasswordRequestInProgress = false;
function GetSchemaDetails() {
    var regId = document.getElementById("AxRegId").value;
    try {
        ASB.WebService.GetSchemas(regId, SucceededCallback);
    }
    catch (exp) {

    }
}

function SucceededCallback(result, eventArgs) {
    //parse the result and get the schemas
    //The schema name and alias name will be in the format schemaname^aliasname~schemaname^aliasname
    //TODO: if no schemas defined display message :- No projects published.
    var strData = result.split("~");
    var ddlSchema = $j("#AxSchema");
    if (strData.length == 1 && strData[0] == "") return;
    ddlSchema.empty();
    for (var i = 0; i < strData.length; i++) {
        if (strData[i] != "") {
            var strSchemas = strData[i].split("^");
            var optText = "";
            optText = "<option value='" + strSchemas[0] + "'>" + strSchemas[1] + "</option>";
            ddlSchema.append(optText);
        }
    }

    if (strData.length == 1) ddlSchema[0].selectedIndex = 0;
    $j("#hdnApp").val(ddlSchema.find("option:selected").text());
}

function CheckIsulmtUser() {
    var appUrlUser = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    var unlmtUsername = typeof localStorage["unlmtUsername-" + appUrlUser] != "undefined" ? localStorage["unlmtUsername-" + appUrlUser] : "";
    //if ($j('#axSelectProj').val() + "-" + $j("#axUserName").val() == unlmtUsername)
    if ($j('#axSelectProj').val() == unlmtUsername && !isMobile)
        return true;
    else
        return false;
}
function CheckWindowsBtn() {
    var isServercall = chkLoginForm();
    var content = "true";
    if (isServercall != false && isServercall != undefined) {
        $("#WindowCloneBtn").click();
    }
}

function CheckWindowsBtnUser() {
    $("#hdnWSSoBtn").val('true');
    if (chkNextForm())
        $("#WindowCloneBtnOld").click();
}

// JScript File
function chkLoginForm() {
    GetCurrentTime('Login');
    proj = $j('#axSelectProj').val();
    if ($j('#axLanguage').val() != null || $j('#axLanguage').val() != undefined)
        language = $j('#axLanguage').val().toLowerCase();
    $("#hdnProjName").val(proj);
    $("#hdnProjLang").val(language);
    if ($j('#axSelectProj').is(':visible') && !ValidateProject()) { return false; }
    if ($j('#axLanguage').is(':visible') && !ValidateLanguage()) { return false; }

    var valProj = $j('#axSelectProj').is(':visible') && !$j('#axSelectProj').val() || $j('#axSelectProj').val().toLowerCase() == "select project";
    var valLang = $j('#axLanguage').is(':visible') && !$j('#axLanguage').val();
    if (valProj) {
        showAlertDialog("error", 1008, "client");
        $j("#axSelectProj").focus();
        errField = 'axSelectProj';
        return false;
    }
    else if (!usercheck($j("#axUserName").val())) {
        return false;
    }
    else if (valLang) {
        showAlertDialog("error", 1009, "client");
        $j("#axLanguage").focus();
        errField = 'axLanguage';
        return false;
    }
    else if (valProj == false) {
        try {
            return axAfterInstanceName();
        } catch (ex) {
            if (CheckIsulmtUser()) {
                if (!CheckIsDuplicateUser())
                    return false;
            } else {
                GetProcessTime();
                $("#browserElapsTime").val(browserElapsTime);
                return true;
            }
        }
    }
    else {
        if (CheckIsulmtUser()) {
            if (!CheckIsDuplicateUser())
                return false;
        } else {
            GetProcessTime();
            $("#browserElapsTime").val(browserElapsTime);

            return true;
        }
    }
}

function SetFocus() {
    if ($j('#axSelectProj').is(':visible') && $j('#axSelectProj').val() == "") {
        $j('#axSelectProj').parents(".field-wrapper").addClass("hasValue");
        $j('#axSelectProj').focus();
    }
    else {
        if ($j("#axUserName").length > 0)
            $j("#axUserName").focus();
        else
            $j("#axPassword").focus();
    }
}

function usercheck(a) {
    var userTxt = $j("#axUserName");
    if (a == "") {
        showAlertDialog("error", 1010, "client");
        userTxt.val("");
        userTxt.focus();
        errField = 'axUserName';
        return false;
    }
    else if (!alphanumeric(a)) {
        showAlertDialog("error", 1013, "client");
        userTxt.val("");
        userTxt.focus();
        errField = 'axUserName';
        return false;
    }
    else {
        return true;
    }
}

function alphanumeric(alphane) {
    var numaric = alphane;
    for (var j = 0; j < numaric.length; j++) {
        var alphaa = numaric.charAt(j);
        var hh = alphaa.charCodeAt(0);
        if ((hh > 47 && hh < 58) || (hh > 64 && hh < 91) || (hh > 96 && hh < 123) || alphaa == '_' || alphaa == '-' || alphaa == '.' || alphaa == '@') { }
        else {
            return false;
        }
    }
    return true;
}

function IsValidEmail(Email) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(Email);
}


function ForgotPwd() {
    if ($j('#axSelectProj').is(':visible') && !ValidateProject()) { return false; };
    var un = $j("#txtName").val();
    var hdnproj = $j('#axSelectProj').val();
    var valproj = $j('#axSelectProj').is(':visible') && !$j('#axSelectProj').val() || $j('#axSelectProj').val().toLowerCase() == "select project";
    if (valproj) {
        showAlertDialog("error", 1008, "client");
        $j("#axSelectProj").focus();
        errField = 'axSelectProj';
        return false;
    }

    if (!un) {
        showAlertDialog("error", 1010, "client");
        $j("#txtName").focus();
        errField = 'txtName';
        return false;
    }

    var emailID = $j("#txtMlOrg");
    if ((emailID.val() == null) || (emailID.val() == "")) {
        showAlertDialog("error", 1015, "client");
        emailID.focus();
        errField = 'txtMl';
        return false;
    }
    else if (!IsValidEmail(emailID.val())) {
        showAlertDialog("error", 1014, "client");
        emailID.focus();
        errField = 'txtMl';
        return false;
    }

    if (!chkCaptchaMandetory()) {
        return false;
    }

    $j("#hdnUsrName").val($j("#txtName").val());
    $j("#hdnMl").val($j("#txtMlOrg").val());
    $j("#hdnProj").val(hdnproj);
    $j("#btnReset").trigger("click");
    $('#txtMl').parents().find('.field-wrapper').addClass('hasValue');
    return false;
}

//Function to check for Email.
function CheckEmail(email) {

    var regex = new RegExp("^[a-zA-Z0-9._-]+@[a-zA-Z0-9._-]+.[a-zA-Z]{2,4}$");
    return regex.test(email);
}

function AddLanguages() {
    var newarr = [capitalizeFirstLetter(language)];
    if (_langSettingEnabled == 'true') {
        $j("#axLangFld").hide();
        $j('#axLangFlddb').show();
        bindLang();

        var localStorageLang = "";
        try {
            if (typeof (Storage) !== "undefined") {
                localStorageLang = localStorage["langInfo-" + appUrl];
                if (typeof localStorageLang == "undefined") {
                    localStorageLang = "";
                }
            }
        } catch (e) {
            //console.log("LocalStorage not Suported");
        }
        var axLang = $j("#hdnLangs").val();
        arrLangs = axLang.toLowerCase().split(",");
        if (localStorageLang != "" && arrLangs.indexOf(localStorageLang.toLowerCase()) > -1 && $j('#axLanguagedb').length > 0) {
            let _lngind = arrLangs.indexOf(localStorageLang.toLowerCase());
            $j('#axLanguagedb').append('<option value="' + capitalizeFirstLetter(arrLangs[_lngind]) + '" selected="selected">' + capitalizeFirstLetter(arrLangs[_lngind]) + '</option>');
        } else {
            try {
                $j('#axLanguagedb').append('<option value="' + capitalizeFirstLetter(arrLangs[0]) + '" selected="selected">' + capitalizeFirstLetter(arrLangs[0]) + '</option>');
            } catch (ex) {
                $j('#axLanguagedb').append('<option value="' + capitalizeFirstLetter(arrLangs[0]) + '" selected="selected">' + capitalizeFirstLetter(arrLangs[0]) + '</option>');
            }
        }
        return;
    }
    if ($j('#axLanguage').length) {
        $j("#axLangFlddb").hide();
        var axLang = $j("#hdnLangs").val();
        arrLangs = axLang.toLowerCase().split(",");
        $j('#axLanguage').val("");

        if (arrLangs.length < 1) {
            $("#axLanguage").select2({
                data: newarr
            })
            $j("#axLangFld").hide();
            $j("#axLangFld").addClass("hide");
        }
        else if (arrLangs.length == 1) {
            if (arrLangs[0] != "") {
                $("#axLanguage").select2({
                    data: arrLangs
                });
                $('#axLanguage').trigger('change');
                $j("#axLangFld").hide();
                $j("#axLangFld").addClass("hide");
            }
            else {
                $("#axlanguage").select2({
                    data: newarr
                });
                $('#axLanguage').trigger('change');
                $j("#axLangFld").hide();
                $j("#axLangFld").addClass("hide");
            }
            try {
                if (typeof (Storage) !== "undefined") {
                    localStorage.removeItem("langInfo-" + appUrl);
                }
            } catch (e) { }
        }
        else {
            $j("#axLangFld").show();
            $j("#axLangFld").removeClass("hide");
            $("#axLanguage option[value='english']").remove();
            var newArr = arrLangs.map(capitalizeFirstLetter)
            $("#axLanguage").select2({
                data: newArr
            });
            var localStorageLang = "";
            try {
                if (typeof (Storage) !== "undefined") {
                    localStorageLang = localStorage["langInfo-" + appUrl];
                    if (typeof localStorageLang == "undefined") {
                        localStorageLang = "";
                    }
                }
            } catch (e) {
                //console.log("LocalStorage not Suported");
            }
            if (localStorageLang != "" && arrLangs.indexOf(localStorageLang.toLowerCase()) > -1 && $j('#axLanguage').length > 0) {
                let _lngind = arrLangs.indexOf(localStorageLang.toLowerCase());
                $j('#axLanguage').val(capitalizeFirstLetter(arrLangs[_lngind])).trigger('change');
            } else {
                try {
                    $j('#axLanguage').val(capitalizeFirstLetter(arrLangs[0])).trigger('change');
                } catch (ex) {
                    $j('#axLanguage').val(capitalizeFirstLetter(arrLangs[0])).trigger('change');
                }
            }
        }
    }
}

$j(document).ready(function () {
    if (typeof axiLogin != "undefined" && axiLogin != "") {
        $("#main_body").hide();
        $("#axUserName").removeAttr("required");
        $("#axPassword").removeAttr("required");
        $j("#btnAxiLogin").click();
        return;
    }

    $("a[title ~= 'BotDetect']").removeAttr("style");
    $("a[title ~= 'BotDetect']").removeAttr("href");
    $("a[title ~= 'BotDetect']").css('visibility', 'hidden');

    $('#txtMl').focusout(function () {
        $('#txtMl').parents().find('.field-wrapper').addClass('hasValue');
    });
    if (typeof keepMeAutoLogin != "undefined" && keepMeAutoLogin == "true") {
        $(".page-loader-wrapper").show();
    }
    try {
        GetLoginErrorMsg();
    } catch (ex) { }

    try {
        axBeforePageload();
    }
    catch (ex) {

    }
    if (typeof axOktaSessionInit != "undefined" && typeof axOktaSessionValidate != "undefined" && typeof axOktaLogin != "undefined" && typeof oktadomain != "undefined" && oktadomain != "") {
        try {
            axOktaSessionInit();
        } catch (ex) { }
    }

    try {
        axLoginLoadStart();
    } catch (ex) { }

    appUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));

    if (typeof (Storage) !== "undefined") {
        try {
            if (history.length <= 2 && localStorage["hybridGUID-" + appUrl]) {
                localStorage.removeItem("hybridGUID-" + appUrl);
            }

            if (history.length <= 2 && localStorage["hybridDeviceId-" + appUrl]) {
                localStorage.removeItem("hybridDeviceId-" + appUrl);
            }

        } catch (ex) { }

        try {
            if (hybridGUID) {
                localStorage["hybridGUID-" + appUrl] = hybridGUID;
                $j("#hdnHybridGUID").val(hybridGUID);
            } else if (localStorage["hybridGUID-" + appUrl]) {
                hybridGUID = localStorage["hybridGUID-" + appUrl];
                $j("#hdnHybridGUID").val(hybridGUID);
            }

            if (hybridDeviceId) {
                hybridDeviceId = sanitizeInput(hybridDeviceId);
                localStorage["hybridDeviceId-" + appUrl] = hybridDeviceId;
                $j("#hdnHybridDeviceId").val(hybridDeviceId);
            } else if (localStorage["hybridDeviceId-" + appUrl]) {
                hybridDeviceId = localStorage["hybridDeviceId-" + appUrl]
                hybridDeviceId = sanitizeInput(hybridDeviceId);
                $j("#hdnHybridDeviceId").val(hybridDeviceId);
            }
        } catch (ex) { }

        try {
            localStorage.removeItem("duplicateUser-" + appUrl);
            localStorage.removeItem("instanceName-" + appUrl);
        } catch (ex) { }
    }

    setGlobalTheme();

    {
        if (typeof $('#SigninTemplate').html() != "undefined" && $('#SigninTemplate').html().trim() != "") {
            if (!$('template.templateAgContent').prev().is(".templateRendered")) {
                renderTemplete('template.templateAgContent');
            }
            setTimeout(() => {
                $(".axCustomLoginControl").each((ind, elm) => {
                    let elmId = $(elm).data("id");
                    if (elmId) {
                        let controlElem = $(`#${elmId}`);
                        if (controlElem) {
                            if ($(elm).is("input:text,input:password,select")) {
                                $(elm).val(controlElem.val());

                                $(elm).off("keyup.custom,change.custom").on("keyup.custom,change.custom", function (e) {
                                    e.preventDefault();
                                    e.stopPropagation();

                                    controlElem.val($(elm).val()).trigger(e.type);
                                });
                            } else if ($(elm).is("input:checkbox")) {
                                $(elm).prop("checked", controlElem.prop("checked"));

                                $(elm).off("change.custom").on("change.custom", function (e) {
                                    e.preventDefault();
                                    e.stopPropagation();

                                    controlElem.prop("checked", $(elm).prop("checked")).trigger(e.type);
                                });
                            } else if ($(elm).is("a,button")) {
                                $(elm).off("click.custom").on("click.custom", function (e) {
                                    e.preventDefault();
                                    e.stopPropagation();

                                    controlElem.trigger(e.type);
                                });
                            }
                        }
                    }
                });
            }, 0);
        }
    }

    $(".field-wrapper .field-placeholder").on("click", function () {
        $(this).closest(".field-wrapper").find("input").focus();
    });
    $(".field-wrapper input").on("click", function () {
        $(this).closest(".field-wrapper").addClass('hasValue');
    });
    //if (isMobileDevice()) {
    //    $(".card.login-inner").append("<button type=\"button\" id=\"axpertMob\" value=\"axpertMobile\" class=\"hybridAppSettingBtn\" onclick=\"ok.performClick(this.value);\"><i class=\"fa fa-cog\"></i></button>");
    //    let custommoblogoexist = false;
    //    if (diFileInfo != "") {
    //        $j("#main_body").removeAttr("style");
    //        var imageUrl = "./../images/Custom/" + diFileInfo;
    //        $j("#main_body").css({ "background-image": "url(" + imageUrl + ")", "background-size": "cover", "height": "100vh" });
    //        custommoblogoexist = true;
    //    }
    //    if (custommoblogoexist == false) {
    //        $j("#main_body").removeAttr("style");
    //        var imageUrl = "./../AxpImages/login-img.png";
    //        $j("#main_body").css({ "background-image": "url(" + imageUrl + ")", "background-size": "cover", "height": "100vh" });
    //    }

    //}
    //if (typeof ok == 'undefined') {
    //    $j("#axpertMob").hide();
    //}
    //else {
    //    $j("#axpertMob").show();
    //}

    if (typeof $j("#hdnAxProjs").val() != "undefined")
        arrProjects = $j("#hdnAxProjs").val().replace("Select Project,", "").replace("Select Project", "").split(",");
    $("#axSelectProj").select2({
        data: arrProjects
    }).on('select2:select', function (event) {
        setProjectNeeds($(this).val());
    });
    $('#axSelectProj').trigger('change');
    $("#axLanguage option[value='english']").remove();
    var newArr = arrLangs.map(capitalizeFirstLetter)
    $("#axLanguage").select2({
        data: newArr
    });

    $('#axSelectProj').on('change', function (e) {
        if (sessionStorage.getItem("CaptchaLoaded") === "true")
            sessionStorage.removeItem("CaptchaLoaded");
        else
            GetProjLang();
        UpdateSingleSignIn();
    });

    $('#axSelectProj').css("background-color", "#e8f0fe");

    if ($j("#axpertVer").length > 0) {
        getVersionDetails();
    }
    AddLanguages();

    if (arrProjects.length < 1) {
        $j("#selectProj").hide();
    }
    else if (arrProjects.length == 1) {
        $j('#axSelectProj').val(arrProjects[0]).parents("field-wrapper").addClass("hasValue");
        $j("#selectProj").hide();
        setProjectNeeds(arrProjects[0]);
    }
    else {
        // createProjectListAutoComplete();
    }

    if ($j("#hdnProj").length && $j("#hdnProj").val() != "") {
        $j("#axSelectProj").val($j("#hdnProj").val()).parents("field-wrapper").addClass("hasValue");
    }
    var localStorageProj = "";
    try {
        if (typeof (Storage) !== "undefined") {
            localStorageProj = localStorage["projInfo-" + appUrl];
            if (typeof localStorageProj == "undefined") {
                localStorageProj = "";
            }
        }
    } catch (e) {
        //console.log("LocalStorage not Suported");
    }
    if (localStorageProj != "" && arrProjects.indexOf(localStorageProj) > -1 && arrProjects.length > 1 && $j('#axSelectProj').length > 0) {
        $j("#axSelectProj").val(localStorageProj).parents("field-wrapper").addClass("hasValue");
        // $("#axSelectProj").select2().select2('val', localStorageProj);
        $("#axSelectProj").val(localStorageProj);
        $('#axSelectProj').trigger('change');
        setProjectNeeds(localStorageProj, false);
        try {
            setTimeout(function () {
                setTimeout(function () {
                    const userNameField = document.getElementById("axUserName");
                    userNameField.focus();
                }, 0);
            }, 100);
        } catch (ex) { }
    } else {
        setProjectImages(localStorageProj)
        if (typeof multipleAccessCode === "undefined" || multipleAccessCode === "true")
            GetProjLang();
    }

    SetFocus();
    setSingleSignInMode($("#hdnSingleSignIn").val());
    UpdateSingleSignIn();
    RestoreKeepSigninSettingsAfterCaptchaReload();
    //GetProjLang();
    //GetProjCopyRightTxt();

    $("#axSelectProj, #axUserName, #axPassword, #axLanguage, #txtName, #txtMl").on('keyup keypress blur change', function () {
        if ($(this).attr('id') == errField && $(this).val()) {
            HideErrorMsg();
            errField = "";
        }
    });
    $(document).on("keydown", "#axUserName, #axPassword, #CaptchaCodeTextBox", function (event) {
        if (event.which == 13 && $("#hdnSingleSignIn").val() == "true") {
            event.preventDefault();
            UpdateSingleSignInUserAuth(function (success) {
                if (!success)
                    return;
                var nextActions = $("#btnNext").closest(".form-actions");
                if (nextActions.is(":visible"))
                    document.getElementById("btnNext").click();
                else
                    document.getElementById("btnSingleSignIn").click();
            });
        }
    });
    $("#axUserName").on("input", function () {
        isStaySignin = "false";
        _singleSignInUserAuthKey = "";
        _singleSignInUserAuthFailedKey = "";
        _singleSignInUserAuthFailureMessage = "";
        $("#hdnKeepSigninLoginToken").val("");
        $("#hdnPuser").val("");
        if ($("#hdnSingleSignIn").val() == "true") {
            $("#axPassword").val("");
            $("#hdnKeepMeSignin").val("false");
            setSingleSignInUserMode(true);
            _singleSignInModeSeq++;
            clearTimeout(_singleSignInModeTimer);
            _singleSignInModeTimer = setTimeout(RefreshSingleSignInUserModeQuietly, 400);
        }
    }).on("blur", function () {
        clearTimeout(_singleSignInModeTimer);
        UpdateSingleSignInUserAuth();
    });
    if ((typeof isOfficeSSO != "undefined" && isOfficeSSO == "") && typeof axOktaSessionInit != "undefined" && typeof axOktaSessionValidate != "undefined" && typeof axOktaLogin != "undefined" && typeof oktadomain != "undefined" && oktadomain != "") {
        try {
            axOktaSessionValidate();
        } catch (ex) { }
    }
    KTApp.init();
    $("#axSelectProj, #axUserName, #axPassword, #axLanguage, #txtName, #txtMl").on('keyup', function () {
        var value = $.trim($(this).val());
        if (value) {
            $(this).closest(".field-wrapper").addClass("hasValue");
        } else {
            $(this).closest(".field-wrapper").removeClass("hasValue");
        }
        if ($j('#axSelectProj').is(':visible') && $j('#axSelectProj').val() != "")
            $j('#axSelectProj').closest(".field-wrapper").addClass("hasValue");
        if ($j('#axLanguage').is(':visible') && $j('#axLanguage').val() != "")
            $j('#axLanguage').closest(".field-wrapper").addClass("hasValue");
    });

    $(".field-wrapper input").each(function () {
        var value = $.trim($(this).val());
        if (value) {
            $(this).closest(".field-wrapper").addClass("hasValue");
        } else {
            $(this).closest(".field-wrapper").removeClass("hasValue");
        }
    });

    $j("#hdnMobDevice").val(isMobileDevice() == true ? "True" : "False");

    $j("#hdnTimeZone").val(`tz~${Intl.DateTimeFormat().resolvedOptions()?.timeZone || ""}~${(new Date()).getTimezoneOffset()}`);

    try {
        getClientInfo();
    } catch (ex) {
        GetBrowserUId();
    }
    /* GetBrowserUId();*/

    if (_langSettingEnabled == "true")
        bindLang();

    if (typeof keepMeAutoLogin != "undefined" && keepMeAutoLogin == "true") {
        HybridAutoSignin();
    }

    try {
        if (performance.navigation.type == 2) {
            if ($("#axOTPpwd").length > 0) {
                window.location.href = window.location.href;
            }
        }
    } catch (ex) {
        window.location.href = window.location.href;
    }

    try {
        $("#hdnbtforLogin").val(bst);
    } catch (ex) { }

    try {
        axLoginLoadFinish();
    } catch (ex) { }

    try {
        if (typeof onlyssoKey != "undefined" && onlyssoKey != "") {
            if (typeof top.window.location.href != "undefined" && top.window.location.href.toLowerCase().indexOf('workflownotification.aspx') > -1) {
                let applnUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
                let wfamsg = localStorage["wfamsg-" + applnUrl];
                if (typeof wfamsg != "undefined" && wfamsg != "") {
                    let msgtype = wfamsg.split('~');
                    if (msgtype[0] != '') {
                        return false;
                    }
                }
            }

            if (onlyssoKey == "windows") {
                $("#divsso").addClass("d-none");
                $("#selectProj").addClass("d-none");
                $("#axLangFld").addClass("d-none");
                $("#hdnWSSoBtn").val('true');
            } else {
                $("#axUserName").parent().addClass("d-none");
                $("#btnNext").parents('.flex-column-fluid').addClass("d-none");
                $("#divsso").addClass("d-none");
                $("#selectProj").addClass("d-none");
                $("#axLangFld").addClass("d-none");
                if (onlyssoKey == "saml")
                    $j("#SamlBtn").click();
                else if (onlyssoKey == "office365")
                    $j("#Office365Btn").click();
                else if (onlyssoKey == "okta")
                    $j("#OktaBtn").click();
                else if (onlyssoKey == "google")
                    $j("#GoogleBtn").click();
                else if (onlyssoKey == "facebook")
                    $j("#FacebookBtn").click();
                else if (onlyssoKey == "openid")
                    $j("#OpenIdBtn").click();
            }
        }
    } catch (ex) { }
    if (typeof multipleAccessCode === "undefined" || multipleAccessCode === "false") {
        ShowAccessCode(localStorageProj);
    }

    try {
        if (typeof (Storage) !== "undefined") {
            localStorageLogged = localStorage["logged_in-" + appUrl];
            if (typeof localStorageLogged != "undefined" && localStorageLogged == "yes") {
                LoggedInAnotherTab();
            } else if (typeof localStorageLogged == "undefined" && $("#hdnPrevTab").length > 0 && $("#hdnPrevTab").val() != "") {
                LoginTabChanged();
            }
        }
    } catch (e) {
    }
});

$(window).on("load", function () {
    $("#projectLogo").show();
});


var myVersionJSON;
var versionInfoFile = "../versionInfo.json";
function getVersionDetails() {
    $.ajax({
        url: versionInfoFile,
        type: "GET",
        cache: false,
        statusCode: {
            404: function () {
                $.getJSON(versionInfoFile, function (json) {
                    //If File Dont Exist
                });
            }
        },
        success: function (json) {
            var data = { value: json };
            myVersionJSON = data.value;
            setVersionInfo();
        }
    });
}

function setVersionInfo() {

    var currentVerion = "10.0.0.0";
    var subVersion = "";
    currentVerion = myVersionJSON.version;
    if (myVersionJSON.subVersion) {
        subVersion = "_" + myVersionJSON.subVersion.toString();
    }
    var finalVersion = "";
    finalVersion = "Version " + currentVerion + subVersion;
    $j("#axpertVer").text(finalVersion);
}

function OpenForgotPwd() {
    var valProj = $j('#axSelectProj').is(':visible') && !$j('#axSelectProj').val() || $j('#axSelectProj').val().toLowerCase() == "select project";
    if (valProj) {
        showAlertDialog("error", 1008, "client");
        $j("#axSelectProj").focus();
        errField = 'axSelectProj';
        return false;
    }
    else if (valProj == false && $j('#axSelectProj').val() == "") {
        try {
            return axAfterInstanceName();
        } catch (ex) {
            return false;
        }
    }
    var hdnproj = $j('#axSelectProj').val();
    if (hdnproj != "")
        window.document.location.href = "ForgotPassword.aspx?proj=" + hdnproj + "";
}

function HideErrorMsg() {
    hideAlertDialog('');
}

function GetProjLang() {
    if (typeof isUserLang != "undefined" && isUserLang == "") {
        let _islanProj = ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val());
        if (typeof _islanProj != "undefined") {
            $.ajax({
                type: "POST",
                url: "signin.aspx/GetCurrLang",
                // data: '{name: "' + $j('#axSelectProj').val() + '" }', 
                data: '{name: "' + ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val()) + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccess,
                failure: function (response) {
                    showAlertDialog("error", response.d);
                }
            });
        }
    }
}

function GetProjLangsr() {
    if ($j('#axSelectProj').val() != "") {
        if ($j('#axUserName').val() != "") {
            $.ajax({
                type: "POST",
                url: "signin.aspx/GetCurrLang",
                data: '{projname: "' + ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val()) + '",username:"' + $j('#axUserName').val() + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccess,
                failure: function (response) {
                    showAlertDialog("error", response.d);
                }
            });
        } else {
            showAlertDialog("error", "Please enter your username.");
        }
    } else {
        showAlertDialog("error", "Please select a project name.");
    }
}

function setSingleSignInMode(enabled) {
    var singleSignInEnabled = String(enabled).toLowerCase() == "true";
    var ssoOnly = typeof onlyssoKey != "undefined" && onlyssoKey != "";
    var windowsSso = ssoOnly && onlyssoKey == "windows";
    if (ssoOnly)
        singleSignInEnabled = false;

    _singleSignInUserAuthKey = "";
    _singleSignInUserAuthPending = "";
    _singleSignInUserAuthCallbacks = [];
    _singleSignInUserAuthFailedKey = "";
    _singleSignInUserAuthFailureMessage = "";
    $("#hdnKeepSigninLoginToken").val("");
    $("#hdnSingleSignIn").val(singleSignInEnabled ? "true" : "false");
    $("#divSingleSignInPassword").toggle(singleSignInEnabled);
    var showNextButton = (!singleSignInEnabled && !ssoOnly) || windowsSso;
    $("#divSingleSignInButton")
        .toggleClass("d-flex", singleSignInEnabled)
        .toggleClass("d-none", !singleSignInEnabled);
    $("#btnNext").closest(".form-actions")
        .toggleClass("d-flex", showNextButton)
        .toggleClass("d-none", !showNextButton);
    $("#axPassword").prop("required", false);
    $("#divSingleSignInStaySignedIn").hide();
    $("#singleSignInStaySignedIn").prop("checked", false);
    $("#hdnKeepMeSignin").val("false");
    if (!singleSignInEnabled)
        $("#axPassword").val("");
}

function setSingleSignInUserMode(hasPasswordAuth, canKeepSignedIn) {
    if ($("#hdnSingleSignIn").val() != "true")
        return;

    $("#divSingleSignInPassword").toggle(!!hasPasswordAuth);
    $("#divSingleSignInStaySignedIn").toggle(!!(hasPasswordAuth && canKeepSignedIn));
    $("#divSingleSignInButton")
        .toggleClass("d-flex", hasPasswordAuth)
        .toggleClass("d-none", !hasPasswordAuth);
    $("#btnNext").closest(".form-actions")
        .toggleClass("d-flex", !hasPasswordAuth)
        .toggleClass("d-none", hasPasswordAuth);
    if (!hasPasswordAuth) {
        $("#axPassword").val("");
        $("#hdnPuser").val("");
    }
}

function GetServerErrorMessage(response) {
    if (!response)
        return "";
    var responseData = response.responseJSON;
    return responseData && (responseData.Message || responseData.ExceptionMessage) ||
        response.responseText || response.statusText || "";
}

var _singleSignInModeTimer = null;
var _singleSignInModeSeq = 0;

// Quietly refreshes password/Keep Me Signed In visibility for the typed user; errors are left to the normal validation.
function RefreshSingleSignInUserModeQuietly() {
    if ($("#hdnSingleSignIn").val() != "true")
        return;

    var project = $("#axSelectProj").val() || $("#hdnProjName").val();
    var username = $.trim($("#axUserName").val());
    if (!project || !username || !alphanumeric(username))
        return;

    var requestKey = project + "\u0000" + username;
    if (_singleSignInUserAuthKey == requestKey)
        return;

    var seq = ++_singleSignInModeSeq;
    var encryptedUsername;
    try {
        encryptedUsername = encryptLoginDetails(username);
    } catch (ex) {
        return;
    }
    $.ajax({
        type: "POST",
        url: "signin.aspx/GetSingleSignInUserMode",
        data: JSON.stringify({
            project: project,
            encryptedUsername: encryptedUsername,
            csrfToken: $("#_antiforgery").val()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var currentProject = $("#axSelectProj").val() || $("#hdnProjName").val();
            if (seq != _singleSignInModeSeq || currentProject != project ||
                $.trim($("#axUserName").val()) != username)
                return;
            var result = response && response.d;
            if (result == "password|keep" || result == "password|no-keep" || result == "next") {
                _singleSignInUserAuthKey = requestKey;
                setSingleSignInUserMode(result.indexOf("password|") == 0, result == "password|keep");
            }
        }
    });
}

function UpdateSingleSignInUserAuth(callback) {
    if ($("#hdnSingleSignIn").val() != "true") {
        if (callback)
            callback(true);
        return;
    }

    var project = $("#axSelectProj").val() || $("#hdnProjName").val();
    var username = $.trim($("#axUserName").val());
    if (!project || !username || !alphanumeric(username)) {
        if (callback)
            callback(false);
        return;
    }

    var requestKey = project + "\u0000" + username;
    if (_singleSignInUserAuthFailedKey == requestKey) {
        showAlertDialog("error", _singleSignInUserAuthFailureMessage);
        if (_singleSignInUserAuthFailureMessage == "Invalid User Name.")
            FocusInvalidUserName();
        if (callback)
            callback(false);
        return;
    }
    if (_singleSignInUserAuthKey == requestKey) {
        if (callback)
            callback(true);
        return;
    }
    if (_singleSignInUserAuthPending == requestKey) {
        if (callback)
            _singleSignInUserAuthCallbacks.push(callback);
        return;
    }

    _singleSignInUserAuthPending = requestKey;
    _singleSignInUserAuthCallbacks = callback ? [callback] : [];
    var encryptedUsername;
    try {
        encryptedUsername = encryptLoginDetails(username);
    } catch (ex) {
        _singleSignInUserAuthPending = "";
        _singleSignInUserAuthCallbacks = [];
        return;
    }

    $.ajax({
        type: "POST",
        url: "signin.aspx/GetSingleSignInUserMode",
        data: JSON.stringify({
            project: project,
            encryptedUsername: encryptedUsername,
            csrfToken: $("#_antiforgery").val()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (_singleSignInUserAuthPending != requestKey)
                return;

            var currentProject = $("#axSelectProj").val() || $("#hdnProjName").val();
            var currentUsername = $.trim($("#axUserName").val());
            var requestIsCurrent = currentProject == project && currentUsername == username;
            var callbacks = _singleSignInUserAuthCallbacks;
            _singleSignInUserAuthPending = "";
            _singleSignInUserAuthCallbacks = [];

            if (!requestIsCurrent) {
                $.each(callbacks, function (_, queuedCallback) {
                    queuedCallback(false);
                });
                return;
            }

            var result = response && response.d;
            if (result == "invalid") {
                _singleSignInUserAuthFailedKey = requestKey;
                _singleSignInUserAuthFailureMessage = "Invalid User Name.";
                showAlertDialog("error", _singleSignInUserAuthFailureMessage);
                FocusInvalidUserName();
                $.each(callbacks, function (_, queuedCallback) {
                    queuedCallback(false);
                });
                return;
            }
            if (result == "password|keep" || result == "password|no-keep" ||
                result == "next" || result == "unknown") {
                _singleSignInUserAuthKey = requestKey;
                setSingleSignInUserMode(result.indexOf("password|") == 0, result == "password|keep");
                $.each(callbacks, function (_, queuedCallback) {
                    queuedCallback(true);
                });
            } else {
                var errorMessage = String(result || "").replace(/^error:/i, "");
                _singleSignInUserAuthFailedKey = requestKey;
                _singleSignInUserAuthFailureMessage = errorMessage;
                showAlertDialog("error", errorMessage);
                $.each(callbacks, function (_, queuedCallback) {
                    queuedCallback(false);
                });
            }
        },
        error: function (response) {
            if (_singleSignInUserAuthPending != requestKey)
                return;
            var callbacks = _singleSignInUserAuthCallbacks;
            _singleSignInUserAuthPending = "";
            _singleSignInUserAuthCallbacks = [];
            showAlertDialog("error", GetServerErrorMessage(response));
            $.each(callbacks, function (_, queuedCallback) {
                queuedCallback(false);
            });
        }
    });
}

function UpdateSingleSignIn() {
    var project = $("#axSelectProj").val() || $("#hdnProjName").val();
    if (!project) {
        _singleSignInRequestProject = "";
        setSingleSignInMode("false");
        return;
    }
    if (_singleSignInRequestProject == project)
        return;

    _singleSignInRequestProject = project;
    $.ajax({
        type: "POST",
        url: "signin.aspx/GetSingleSignIn",
        data: JSON.stringify({ name: project }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var currentProject = $("#axSelectProj").val() || $("#hdnProjName").val();
            if (currentProject == project) {
                setSingleSignInMode(response.d);
            }
        },
        error: function (response) {
            if (_singleSignInRequestProject == project)
                _singleSignInRequestProject = "";
            var currentProject = $("#axSelectProj").val() || $("#hdnProjName").val();
            if (currentProject == project)
                showAlertDialog("error", response.responseText || "Unable to load sign-in settings.");
        }
    });
}

function OnSuccess(response) {
    var isCaptcha = "false";
    var result = "";
    _langSettingEnabled = "false";
    if (response.d != "") {
        if (response.d.startsWith("Error:")) {
            showAlertDialog("error", response.d.split(":")[1]);
            return;
        }
        isCaptcha = response.d.split('♥')[1];
        response.d = response.d.split('♥')[0];
        result = response.d.split('♣')[0];
        $j("#hdnLangs").val(result);
        let _chklangflag = response.d.split('♣')[1];
        if (_chklangflag == 'true')
            _langSettingEnabled = "true";
        $("#hdnKeepMeSigninFlag").val(response.d.split('♣')[2]);
    }
    if (result != "" && result.toUpperCase() != "ENGLISH") {
        $j("#axLangFld").show();
        $j("#axLangFld").removeClass("hide");
    }
    else {
        $j("#axLangFld").hide();
        $j("#axLangFld").addClass("hide");
    }
    if (isCaptcha == "true") {
        if (sessionStorage.getItem("CaptchaLoaded") === "true") {
            sessionStorage.removeItem("CaptchaLoaded");
        } else {
            sessionStorage.setItem("CaptchaLoaded", "true");
            sessionStorage.setItem("KeepSigninSettingsProject",
                $("#axSelectProj").val() || $("#hdnProjName").val() || "");
            sessionStorage.setItem("KeepSigninSettingsFlag", $("#hdnKeepMeSigninFlag").val() || "");
            location.reload();
            return;
        }
    } else {
        $("#pnlCaptcha").hide();
    }
    _signinProjectSettingsReady = true;
    AddLanguages();
    MaybeLoadKeepSigninDetails();
}

function GetProjCopyRightTxt() {
    if (isPowerBy == "") {
        let _langProj = (typeof $j('#axSelectProj') == "undefined" ? $j('#hdnProjName').val() : $j('#axSelectProj').val());
        if (typeof _langProj != "undefined") {
            $.ajax({
                type: "POST",
                url: "signin.aspx/GetCurrCopyRightTxt",
                data: '{name: "' + (typeof $j('#axSelectProj') == "undefined" ? $j('#hdnProjName').val() : $j('#axSelectProj').val()) + '", lang: "' + ($j("#hdnLangs").val() == "" ? language : $j("#hdnLangs").val()) + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccessCopyRight,
                failure: function (response) {
                    showAlertDialog("error", response.d);
                }
            });
        }
    }
}
function OnSuccessCopyRight(result) {
    if (result.d != "") {
        copyRightTxt = result.d;
        $j("#dvCopyRight").html(copyRightTxt);
    }

}

function ValidateProject() {
    var strProj = $j('#axSelectProj').val();
    try {
        if (strProj == null) {
            $j('#axSelectProj').val("");
            showAlertDialog("error", 1016, "client");
            $j("#axSelectProj").focus();
            errField = 'axSelectProj';
            return false;
        }
        if (strProj.length) {
            var isValidProj = false;
            for (k in arrProjects) {
                if (arrProjects[k].toLowerCase() == strProj.toLowerCase()) {
                    isValidProj = true;
                    break;
                }
            }
            if (strProj.toLowerCase() == "select project" || !isValidProj) {
                $j('#axSelectProj').val("");
                showAlertDialog("error", 1016, "client");
                $j("#axSelectProj").focus();
                errField = 'axSelectProj';
                return false;
            }
        }
        return true;
    }
    catch (ex) { };
}

function ValidateLanguage() {
    var strLang = $j('#axLanguage').val();
    if (strLang != null && strLang.length) {
        var isValidLang = false;
        for (k in arrLangs) {
            if (arrLangs[k].toLowerCase() == strLang.toLowerCase()) {
                isValidLang = true;
                break;
            }
        }
        if (!isValidLang) {
            $j('#axLanguage').val("");
            showAlertDialog("error", 1017, "client");
            $j("#axLanguage").focus();
            errField = 'axLanguage';
            return false;
        }
    }
    return true;
}

function ValidateLanguagedb() {
    var strLang = $j('#axLanguagedb').val();
    if (strLang != null && strLang.length) {
        var isValidLang = false;
        for (k in arrLangs) {
            if (arrLangs[k].toLowerCase() == strLang.toLowerCase()) {
                isValidLang = true;
                break;
            }
        }
        if (!isValidLang) {
            $j('#axLanguagedb').val("");
            showAlertDialog("error", 1017, "client");
            $j("#axLanguagedb").focus();
            errField = 'axLanguagedb';
            return false;
        }
    }
    return true;
}

function createProjectListAutoComplete() {
    $("#axSelectProj").autocomplete({
        minLength: 0,
        selectFirst: true,
        autoFocus: true,
        source: function (request, response) {

            var arrProjSearch = new Array;
            for (k in arrProjects) {
                if (arrProjects[k].toLowerCase().indexOf(request.term.toLowerCase()) >= 0) {
                    arrProjSearch.push(arrProjects[k]);
                }
            }

            if (arrProjSearch.length != 0) {
                response($.map(arrProjSearch, function (item) {
                    return {
                        label: item, value: item, link: ""
                    }
                }))
            }
            else {
                var result = [{ label: lcm[0], value: response.term, link: "" }];
                response(result);
            }
        },

        open: function (event, ui) {
            var dialog = $(this).closest('.ui-dialog');
            if (dialog.length > 0) {
                $('.ui-autocomplete.ui-front').zIndex(dialog.zIndex() + 1);
            }
        },

        select: function (event, ui) {

            if (ui.item.label == lcm[0]) {
                $(this).val('');
                return false;
            }
            else {
                $(this).val(ui.item.label);
            }
            setProjectNeeds(ui.item.label);
            HideErrorMsg();
        },
        forceChange() {
            setProjectNeeds($(this).val());
        }
    });
}

function createLanguageAutoComplete() {
    $("#axLanguage").autocomplete({
        minLength: 0,
        selectFirst: true,
        autoFocus: true,
        source: function (request, response) {
            var arrLangSearch = new Array;
            for (k in arrLangs) {
                if (arrLangs[k].toLowerCase().indexOf(request.term.toLowerCase().trim()) >= 0) {
                    arrLangSearch.push(capitalizeFirstLetter(arrLangs[k]));
                }
            }

            if (arrLangSearch.length != 0) {
                response($.map(arrLangSearch, function (item) {
                    return {
                        label: item, value: item, link: ""
                    }
                }))
            }
            else {
                var result = [{ label: lcm[0], value: response.term, link: "" }];
                response(result);
            }
        },

        open: function (event, ui) {
            var dialog = $(this).closest('.ui-dialog');
            if (dialog.length > 0) {
                $('.ui-autocomplete.ui-front').zIndex(dialog.zIndex() + 1);
            }
        },

        select: function (event, ui) {
            if (ui.item.label == lcm[0]) {
                $(this).val('');
                return false;
            }
            else {
                $(this).val(ui.item.label);
                try {
                    if (typeof (Storage) !== "undefined") {
                        localStorage["langInfo-" + appUrl] = ui.item.label;
                    }
                } catch (e) {
                    //console.log("LocalStorage not Suported");
                }
            }

            $("#axLanguage").blur();
            //GetProjCopyRightTxt();
        }
    });
}

function capitalizeFirstLetter(status) {
    return status.charAt(0).toUpperCase() + status.slice(1);
}

function office365SsoFinalise(userid, username, proj) {
    if (typeof proj != "undefined") {
        $("#hdnAxProjs").val(proj);
    }
    let staySignedIn = "";
    try {
        staySignedIn = localStorage.getItem("staySignedIn");
        localStorage.removeItem("staySignedIn");
    }
    catch (ex) { }
    if (window.location.href.indexOf("?") > -1)
        window.location.href = window.location.href + "&ssotype=office365&ismobile=" + (isMobileDevice() == true ? "True" : "False") + "&code=" + (userid + "*$*" + username) + "&ssin=" + staySignedIn;
    else
        window.location.href = window.location.href + "?ssotype=office365&ismobile=" + (isMobileDevice() == true ? "True" : "False") + "&code=" + (userid + "*$*" + username) + "&ssin=" + staySignedIn;
    return false;
}

function oktaSsoFinalise(userid, username, proj) {
    if (typeof proj != "undefined") {
        $("#hdnAxProjs").val(proj);
    }
    let staySignedIn = "";
    try {
        staySignedIn = localStorage.getItem("staySignedIn");
        localStorage.removeItem("staySignedIn");
    }
    catch (ex) { }
    if (window.location.href.indexOf("?") > -1)
        window.location.href = window.location.href + "&ssotype=okta&ismobile=" + (isMobileDevice() == true ? "True" : "False") + "&code=" + (userid + "*$*" + username) + "&ssin=" + staySignedIn;
    else
        window.location.href = window.location.href + "?ssotype=okta&ismobile=" + (isMobileDevice() == true ? "True" : "False") + "&code=" + (userid + "*$*" + username) + "&ssin=" + staySignedIn;
    return false;
}

function Office365Init() {
    if (typeof signedin != "undefined")
        //localStorage.setItem("staySignedIn", signedin.checked);
        localStorage.setItem("staySignedIn", $j("#hdnKeepMeSignin").val());
    else
        localStorage.setItem("staySignedIn", "false");
    axOffice365SessionInit();
    ssoLogin();
}

function CheckIsUserLogged() {
    GetBrowserUIdNew();
    var isUserLogged = $.confirm({
        theme: 'modern',
        closeIcon: false,
        title: 'Security Alert',
        escapeKey: 'buttonB',
        onContentReady: function () {
            disableBackDrop('bind');
        },
        content: eval(callParent('lcm[311]')),
        buttons: {
            buttonA: {
                text: eval(callParent('lcm[279]')),
                btnClass: 'btn btn-primary',
                action: function () {
                    $(".jconfirm-buttons button").each(function () {
                        $(this).attr('disabled', true);
                        $(this).addClass('confdisable');
                    });
                    $j("#mobDevice").val(isMobileDevice() == true ? "True" : "False");
                    $j("#duplicateUser").val("true");
                    $j("#hbtforDupLogin").val(bst);
                    $j("#btnSubmitUser").click();
                }
            },
            buttonB: {
                text: eval(callParent('lcm[280]')),
                btnClass: 'btn btn-bg-light btn-color-danger btn-active-light-danger',
                action: function () {
                    window.location.href = "./signin.aspx";
                    disableBackDrop('destroy');
                }
            }
        },
        onOpenBefore: function () {
            $(".jconfirm-buttons button").each(function () {
                $(this).addClass('Custom_Case');
            });
        },
    });
}

function CheckIsDuplicateUser() {
    var isUserulmt = $.confirm({
        theme: 'modern',
        closeIcon: false,
        title: 'Security Alert',
        escapeKey: 'buttonB',
        onContentReady: function () {
            disableBackDrop('bind');
        },
        content: eval(callParent('lcm[311]')),
        buttons: {
            buttonA: {
                text: eval(callParent('lcm[279]')),
                btnClass: 'btn btn-primary',
                action: function () {
                    var appUrlUser = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
                    localStorage.removeItem("unlmtUsername-" + appUrlUser);
                    GetProcessTime();
                    $("#browserElapsTime").val(browserElapsTime);
                    $j("#btnSubmit").click();
                }
            },
            buttonB: {
                text: eval(callParent('lcm[280]')),
                btnClass: 'btn btn-bg-light btn-color-danger btn-active-light-danger',
                action: function () {
                    window.location.href = "./signin.aspx";
                    disableBackDrop('destroy');
                }
            }
        },
        onOpenBefore: function () {
            $(".jconfirm-buttons button").each(function () {
                $(this).addClass('Custom_Case');
            });
        },
    });
}

function SetInstance(insName, SessId, boolVal, requestProcess_logtime, serverprocesstime) {
    //GetCurrentTime('Login');
    WireElapsTime(serverprocesstime, requestProcess_logtime);
    let appSessUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    if (boolVal == "true") {
        localStorage.setItem("duplicateUser-" + appSessUrl, insName + "-" + SessId);
        localStorage.setItem("instanceName-" + appSessUrl, insName);
    } else {
        localStorage.setItem("duplicateUser-" + appSessUrl, insName + "-" + SessId);
    }
    GetProcessTime();
    //GetTotalElapsTime();
    $('#form2').prepend('<input type="hidden" id="hdnbrowserElapsTime" name="hdnbrowserElapsTime" value="' + browserElapsTime + '" />');
}

function chkSSOLogin() {
    $("#axUserName").removeAttr("required");
    $("#axPassword").removeAttr("required");
    const proj = $j('#axSelectProj').val();
    $("#hdnProjName").val(proj);
    const language = $j('#axLanguage').val().toLowerCase();
    $("#hdnProjLang").val(language);
    return true;
}

function SetLoginErrorMsg(msg) {
    let applnUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    localStorage["lnmsg-" + applnUrl] = msg;
    if (top.window.location.href.indexOf('?InternalSSO=') > -1 || top.window.location.href.indexOf('ssotype=') > -1 || top.window.location.href.indexOf('?axi=') > -1)
        top.window.location.href = applnUrl + "/aspx/signin.aspx";
    else
        top.window.location.href = top.window.location.href;
}

function GetLoginErrorMsg() {
    let applnUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    let lnmsg = localStorage["lnmsg-" + applnUrl];
    if (localStorage["lnmsg-" + applnUrl])
        localStorage.removeItem("lnmsg-" + applnUrl);
    if (typeof lnmsg != "undefined" && lnmsg != "")
        setTimeout(function () {
            showAlertDialog('error', lnmsg);
            if (lnmsg == "Invalid User Name.")
                FocusInvalidUserName();
        }, 0);
    //showAlertDialog('error', lnmsg);
}

function FocusInvalidUserName() {
    var usernameInput = $("#axUserName");
    if (usernameInput.length) {
        var active = document.activeElement;
        var otherControlActive = active && active !== usernameInput[0] &&
            (/^(INPUT|SELECT|TEXTAREA)$/.test(active.tagName) || $(active).closest(".select2-container, .select2-dropdown").length > 0);
        // Don't steal focus while the user is using another control, e.g. the access code search box.
        if (!otherControlActive && !$(".select2-container--open").length)
            usernameInput.focus();
        errField = "axUserName";
    }
}

function HybridAutoSignin() {
    $("#hdnbtforLogin").val(bst);
    $j("#axPassword").val(keepMeAutoPwd);
    $j("#btnSubmit").click();
}

function setGlobalTheme() {
    try {
        let appSUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
        if (typeof axThemeStyleFolder != "undefined" && axThemeStyleFolder != "") {
            let themeLink = $("#axGlobalThemeStyle");
            let tStamp = (new Date().getTime());
            const _AxThemeStyleFolder = axThemeStyleFolder.replace(/[^a-zA-Z0-9_\-\/]/g, "");
            themeLink.replaceWith(`<link id="axGlobalThemeStyle" data-themfldr="${_AxThemeStyleFolder}" href="../${_AxThemeStyleFolder}/axGlobalThemeStyle.css?v=${tStamp}" rel="stylesheet" />`);
            localStorage["axGlobalThemeStyle-" + appSUrl] = tStamp;
            localStorage["axThemeFldr-" + appSUrl] = _AxThemeStyleFolder;
        } else {
            localStorage["axGlobalThemeStyle-" + appSUrl] = false
            localStorage.removeItem("axThemeFldr-" + appSUrl);
        }

    } catch (ex) { }
}

function sanitizeInput(input) {
    return input.replace(/[^a-zA-Z0-9_\-\/]/g, ""); // Remove unsafe characters
}

//function setProjectNeeds(proj, addLocalStorage = true) {
//    proj = sanitizeInput(proj);
//    if (addLocalStorage) {
//        try {
//            if (typeof (Storage) !== "undefined") {
//                localStorage["projInfo-" + appUrl] = proj;
//            }
//        } catch (e) {
//            //console.log("LocalStorage not supported");
//        }
//    }

//    let gsLink = $("#customGlobalStyles");

//    if (gsLink && gsLink.data("proj") !== proj) {
//        var url = `../${proj}/customGlobalStyles.css`;

//        $.ajax({
//            url,
//            type: 'HEAD',
//            success() {
//                let tStamp = (new Date().getTime());
//                let linkElement = document.createElement("link");
//                linkElement.id = "customGlobalStyles";
//                linkElement.setAttribute("data-proj", proj);
//                linkElement.href = `../${proj}/customGlobalStyles.css?v=${tStamp}`;
//                linkElement.rel = "stylesheet";
//                gsLink.replaceWith(linkElement);
//                localStorage["customGlobalStylesExist-" + appUrl] = tStamp;
//            },
//            error() {
//                gsLink.attr("href", "");
//                localStorage["customGlobalStylesExist-" + appUrl] = false;
//            }
//        });

//        setProjectImages(proj);
//    }

//    let customLink = ["customIviewNewUi", "customTstructNewUi", "customCard", "customAxpertUI", "customCompressedTstructUI"];

//    try {
//        $(customLink).each((ind, elem) => {
//            var url = `../${proj}/${elem}.${elem.toLowerCase().includes("ui") ? "css" : "js"}`;

//            $.ajax({
//                url,
//                type: 'HEAD',
//                success() {
//                    let tStamp = (new Date().getTime());
//                    localStorage[`${elem}Exist-${appUrl}`] = tStamp;
//                },
//                error() {
//                    localStorage[`${elem}Exist-${appUrl}`] = false;
//                }
//            });
//        });
//    } catch (ex) {
//        //console.error("Error processing custom links:", ex);
//    }
//}
function setProjectNeeds(proj, addLocalStorage = true) {
    proj = sanitizeInput(proj);

    if (addLocalStorage) {
        try {
            if (typeof Storage !== "undefined") {
                localStorage["projInfo-" + appUrl] = proj;
            }
        } catch (e) { }
    }

    const basePath = `../${proj}`;
    const tStamp = Date.now();
    const customLink = [
        "customIviewNewUi",
        "customTstructNewUi",
        "customCard",
        "customAxpertUI",
        "customCompressedTstructUI"
    ];

    const assetNames = [
        "customGlobalStyles.css",
        ...customLink.map(elem => `${elem}.${elem.toLowerCase().includes("ui") ? "css" : "js"}`)
    ];

    ASB.WebService.GetProjectCustomAssets(proj, function (result) {
        let availableAssets;
        try {
            availableAssets = JSON.parse(result);
        } catch (e) {
            return;
        }

        assetNames.forEach(assetName => {
            const key = `${assetName.replace(/\.(css|js)$/i, "")}Exist-${appUrl}`;
            const elem = assetName.replace(/\.(css|js)$/i, "");
            const existingAsset = document.getElementById(elem);
            if (!availableAssets[assetName]) {
                localStorage[key] = false;
                if (existingAsset) {
                    existingAsset.remove();
                }
                return;
            }

            if (assetName === "customGlobalStyles.css") {
                if (existingAsset && existingAsset.dataset.proj === proj) {
                    return;
                }

                const link = document.createElement("link");
                link.id = "customGlobalStyles";
                link.setAttribute("data-proj", proj);
                link.rel = "stylesheet";
                link.href = `${basePath}/${assetName}?v=${tStamp}`;
                link.onload = () => localStorage[key] = tStamp;
                link.onerror = () => localStorage[key] = false;
                existingAsset ? existingAsset.replaceWith(link) : document.head.appendChild(link);
                return;
            }

            const isCSS = assetName.endsWith(".css");
            if (existingAsset && existingAsset.dataset.proj === proj) {
                return;
            }

            const asset = document.createElement(isCSS ? "link" : "script");
            asset.id = elem;
            asset.dataset.proj = proj;
            if (isCSS) {
                asset.rel = "stylesheet";
                asset.href = `${basePath}/${assetName}?v=${tStamp}`;
            } else {
                asset.src = `${basePath}/${assetName}?v=${tStamp}`;
            }
            asset.onload = () => localStorage[key] = tStamp;
            asset.onerror = () => localStorage[key] = false;
            existingAsset ? existingAsset.replaceWith(asset) : document.head.appendChild(asset);
        });

        setProjectImages(proj);
    });
    setTimeout(function () {
        setTimeout(function () {
            console.clear();
        }, 0);
    }, 100);
}

function setProjectImages(proj) {
    let logoImage = `../images/loginlogo.png`;
    let webBgImage = `../AxpImages/login-img.png`;
    let mobBgImage = `../AxpImages/login-img.png`;

    let logoImageDiv = $('.form-title img');
    let webBgImageDiv = $("body");
    let mobBgImageDiv = $("body");

    if (proj) {
        getProjectAppLogo(proj, async = true,
            (success) => {
                if (success?.d) {
                    let { logo, webbg, mobbg } = JSON.parse(success.d);

                    if (webbg && !mobbg) {
                        mobbg = webbg
                    }

                    logoImageDiv.prop("src", logo ? `${logo}?v=${proj}` : logoImage);
                    if (!isMobile) {
                        webBgImageDiv.css("background", `url(${webbg ? (`${webbg}?v=${proj}`) : webBgImage}) ${webbg ? `no-repeat center center fixed` : `no-repeat fixed bottom`}`).css("background-size", "cover");
                    } else {
                        mobBgImageDiv.css("background", `url(${mobbg ? (`${mobbg}?v=${proj}`) : mobBgImage}?v=${proj}) ${mobbg ? `no-repeat center center fixed` : `no-repeat fixed bottom`}`).css("background-size", "cover");
                    }
                } else {
                    logoImageDiv.prop("src", logoImage);
                    if (!isMobile) {
                        webBgImageDiv.css("background", `url(${webBgImage}) no-repeat fixed bottom`).css("background-size", "cover");
                    } else {
                        mobBgImageDiv.css("background", `url(${mobBgImage}?v=${proj}) no-repeat fixed bottom `).css("background-size", "cover");
                    }
                }
            },
            (error) => {
                logoImageDiv.prop("src", logoImage);
                if (!isMobile) {
                    webBgImageDiv.css("background", `url(${webBgImage}) no-repeat fixed bottom`).css("background-size", "cover");
                } else {
                    mobBgImageDiv.css("background", `url(${mobBgImage}?v=${proj}) no-repeat fixed bottom`).css("background-size", "cover");
                }
            }
        );
    } else {
        logoImageDiv.prop("src", logoImage);
        if (!isMobile) {
            webBgImageDiv.css("background", `url(${webBgImage}) no-repeat fixed bottom`).css("background-size", "cover");
        } else {
            mobBgImageDiv.css("background", `url(${mobBgImage}) no-repeat fixed bottom`).css("background-size", "cover");
        }
    }
}

function OpenNewConnection() {
    var hdnproj = $j('#axSelectProj').val();
    if (hdnproj != "")
        window.document.location.href = "AxpertAdmin.aspx?proj=" + hdnproj + "";
    else
        window.document.location.href = "AxpertAdmin.aspx";
}

function KeepMeSigninConfirm(usrList) {
    var dvHtml = `<div class="container-fluid"><div class="row userNameGroup">`;
    $.each(usrList.split(","), function (ind, val) {
        dvHtml += `<div class="userNameList" onclick="loginKeepSigninUser('` + val + `');" style="display:flex;align-items:center;cursor:pointer;flex-direction:row;justify-content:center;"><span class="material-icons userNameIcon" style="padding-right: 5px;">account_circle</span><span class="userNameText">` + val + `</span></div>`;
    });
    dvHtml += `<div class="userNameList" onclick="loginKeepSigninUser('Loginwithanotheruser');" style="display:flex;align-items:center;cursor:pointer;flex-direction:row;justify-content:center;"><span class="material-icons userNameIcon" style="padding-right: 5px;">person_add_alt</span><span class="userNameText">Login with another user</span></div>`;
    dvHtml += `</div></div>`;
    var KeepMeSignin = $.confirm({
        theme: 'modern',
        closeIcon: false,
        title: 'Select UserName to continue login',
        escapeKey: 'buttonB',
        onContentReady: function () {
            disableBackDrop('bind');
        },
        boxWidth: "450px",
        useBootstrap: false,
        content: dvHtml,
        buttons: {
            buttonA: {
                text: "",
                btnClass: 'd-none'
            },
            buttonB: {
                text: "",
                btnClass: 'd-none'
            }
        },
        onOpenBefore: function () {
            $(".jconfirm-buttons button").each(function () {
                $(this).addClass('Custom_Case');
            });
        },
    });

}

function setKeepSigninLanguage(lang) {
    var target = String(lang || "").toLowerCase();
    $j('#axLanguage, #axLanguagedb').each(function () {
        var match = null;
        $(this).find('option').each(function () {
            if (this.value.toLowerCase() == target) {
                match = this.value;
                return false;
            }
        });
        // Saved language not in this project's list: fall back to the first available option
        if (match === null && !$(this).val())
            match = $(this).find('option').first().val();
        if (match !== null && match !== undefined)
            $(this).val(match);
    });
}

function loginKeepSigninUser(selectedUser) {
    $(".page-loader-wrapper").show();
    if (selectedUser == "Loginwithanotheruser") {
        let curHref = window.document.location.href;
        if (curHref.indexOf('?') > -1)
            curHref += "&keepmesignin=false";
        else
            curHref += "?keepmesignin=false";
        window.document.location.href = curHref;
    } else {
        $.ajax({
            url: 'Signin.aspx/loginKeepSigninUser',
            type: 'POST',
            cache: false,
            async: true,
            data: JSON.stringify({
                usrName: selectedUser, hdnBwsrid: $("#hdnBwsrid").val(), csrfToken: $("#_antiforgery").val(),
                projVal: ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val())
            }),
            dataType: 'json',
            contentType: "application/json",
            success: function (data) {
                if (data.d != "") {
                    var jVal = JSON.parse(data.d);
                    if (jVal != "") {
                        $j('#axSelectProj').val(jVal.axSelectProj);
                        $j('#hdnProjName').val(jVal.axSelectProj);
                        $j('#axLanguage').val(jVal.axLanguage);
                        $("#hdnProjLang").val(jVal.axLanguage);
                        if (jVal.singleSignInLoginToken || jVal.singleSignInOtpOnly == "true") {
                            setSingleSignInMode("true");
                            setKeepSigninLanguage(jVal.axLanguage);
                            $j("#axUserName").val(selectedUser);
                            $("#hdnUserName").val("");
                            $("#hdnPuser").val("");
                            $("#hdnKeepSigninLoginToken").val(jVal.singleSignInLoginToken || "");
                            $("#hdnKeepMeSignin").val(jVal.singleSignInLoginToken ? "true" : "false");
                            $j("#hdnLastOpenpage").val(jVal.hdnLastOpenpage);
                            _singleSignInUserAuthKey = "";
                            UpdateSingleSignInUserAuth(function (success) {
                                if (!success)
                                    return;
                                var nextActions = $("#btnNext").closest(".form-actions");
                                if (nextActions.is(":visible"))
                                    document.getElementById("btnNext").click();
                                else
                                    document.getElementById("btnSingleSignIn").click();
                            });
                            return;
                        }

                        const _thisEncVal = encryptLoginDetails(jVal.axUserName);
                        $j("#axUserName").val(_thisEncVal);
                        $("#hdnUserName").val(_thisEncVal);
                        $("#hdnPuser").val(jVal.KeepMeAutoPwd);
                        const _thisEncpVal = encryptLoginDetails(jVal.KeepMeAutoPwd);
                        $("#hdnPuser").val(_thisEncpVal);
                        $j("#hdnLastOpenpage").val(jVal.hdnLastOpenpage);
                        /*$("#signedin").prop("checked", jVal.signedin);*/
                        $j("#hdnKeepMeSignin").val(jVal.signedin.toString());
                        $("#hdnbtforLogin").val(bst);
                        if (jVal.ssotype == "") {
                            isStaySignin = "true";
                            $j("#btnSubmit").click();
                        }
                        else if (jVal.ssotype == "windows") {
                            isStaySignin = "true";
                            $j("#WindowCloneBtn").click();
                        }
                        else if (jVal.ssotype == "saml")
                            $j("#SamlBtn").click();
                        else if (jVal.ssotype == "ga")
                            $j("#GoogleBtn").click();
                        else if (jVal.ssotype == "fb")
                            $j("#FacebookBtn").click();
                        else if (jVal.ssotype == "of365")
                            $j("#Office365Btn").click();
                        else if (jVal.ssotype == "ot")
                            $j("#OktaBtn").click();
                    }
                    else
                        showAlertDialog("error", callParentNew('lcm')[518]);
                }
                else {
                    showAlertDialog("error", callParentNew('lcm')[518]);
                }
            }, error: function (error) {
                showAlertDialog("error", callParentNew('lcm')[518]);
            }
        });
    }
}



function KeepSigninWebDetails() {
    if (_signinProjectSettingsReady && !_keepSigninDetailsRequestPending &&
        !_keepSigninDetailsLoaded && $("#hdnKeepMeSigninFlag").val() == "true" &&
        $("#hdnBwsrid").val()) {
        _keepSigninDetailsRequestPending = true;
        $.ajax({
            url: 'Signin.aspx/KeepSigninWebDetailsNew',
            type: 'POST',
            cache: false,
            async: true,
            data: JSON.stringify({
                jsonData: JSON.stringify({
                    hdnBwsrid: $("#hdnBwsrid").val(),
                    csrfToken: $("#_antiforgery").val(),
                    projVal: ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val())
                })
            }),
            dataType: 'json',
            contentType: "application/json",
            success: function (data) {
                _keepSigninDetailsRequestPending = false;
                _keepSigninDetailsLoaded = true;
                if (data.d != "") {
                    var jVal = JSON.parse(data.d);
                    if (jVal != "" && typeof jVal.userlist == "undefined") {
                        $j('#axSelectProj').val(jVal.axSelectProj);
                        $j('#hdnProjName').val(jVal.axSelectProj);
                        $j('#axLanguage').val(jVal.axLanguage);
                        $("#hdnProjLang").val(jVal.axLanguage);
                        const _thisEncVal = encryptLoginDetails(jVal.axUserName);
                        $j("#axUserName").val(_thisEncVal);
                        $("#hdnUserName").val(_thisEncVal);
                        const _thisEncpVal = encryptLoginDetails(jVal.KeepMeAutoPwd);
                        $("#hdnPuser").val(_thisEncpVal);
                        $j("#hdnLastOpenpage").val(jVal.hdnLastOpenpage);
                        //$("#signedin").prop("checked", jVal.signedin);
                        $j("#hdnKeepMeSignin").val(jVal.signedin.toString());
                        $("#hdnbtforLogin").val(bst);
                        if (jVal.ssotype == "") {
                            isStaySignin = "true";
                            $j("#btnSubmit").click();
                        }
                        else if (jVal.ssotype == "windows") {
                            isStaySignin = "true";
                            $j("#WindowCloneBtn").click();
                        }
                        else if (jVal.ssotype == "saml")
                            $j("#SamlBtn").click();
                        else if (jVal.ssotype == "ga")
                            $j("#GoogleBtn").click();
                        else if (jVal.ssotype == "fb")
                            $j("#FacebookBtn").click();
                        else if (jVal.ssotype == "of365")
                            $j("#Office365Btn").click();
                        else if (jVal.ssotype == "ot")
                            $j("#OktaBtn").click();
                    }
                    else if (jVal != "" && typeof jVal.userlist != "undefined") {
                        KeepMeSigninConfirm(jVal.userlist);
                    }
                }
            }, error: function (xhr) {
                _keepSigninDetailsRequestPending = false;
            if (xhr.status === 400) {
                console.log("Invalid request.");
                return;
            }
            if (xhr.status === 403) {
                console.log("CSRF validation failed.");
                location.reload();
                return;
            }
            if (xhr.status === 500) {
                console.log("Internal Server Error.");
                return;
            }
            }
        });
    }
}

function MaybeLoadKeepSigninDetails() {
    if (_signinProjectSettingsReady &&
        typeof KeepMeAutoLoginWeb != "undefined" && KeepMeAutoLoginWeb == "true")
        KeepSigninWebDetails();
}

function RestoreKeepSigninSettingsAfterCaptchaReload() {
    var project = $("#axSelectProj").val() || $("#hdnProjName").val() || "";
    var savedProject = sessionStorage.getItem("KeepSigninSettingsProject");
    if (savedProject && savedProject == project) {
        $("#hdnKeepMeSigninFlag").val(sessionStorage.getItem("KeepSigninSettingsFlag") || "");
        sessionStorage.removeItem("KeepSigninSettingsProject");
        sessionStorage.removeItem("KeepSigninSettingsFlag");
        _signinProjectSettingsReady = true;
        MaybeLoadKeepSigninDetails();
    }
}

function GetBrowserUId() {
    // Initialize the agent at application startup.
    const fpPromise = import('../ThirdParty/fingerprintjs/FingerprintJS.min.js')
        .then(FingerprintJS => FingerprintJS.load())

    // Get the visitor identifier when you need it.
    fpPromise
        .then(fp => fp.get())
        .then(result => {
            // This is the visitor identifier:
            const visitorId = result.visitorId
            var brName = "";
            if (jQBrowser.chrome) {
                brName = "chrome";
            } else if (jQBrowser.safari) {
                brName = "safari";
            } else if (jQBrowser.opera) {
                brName = "opera";
            } else if (jQBrowser.mozilla) {
                brName = "mozilla";
            }
            else if (jQBrowser.msie) {
                brName = "msie";
            }
            else if (jQBrowser.msedge) {
                brName = "msedge";
            }
            $("#hdnBwsrid").val(visitorId + "-" + brName);
            MaybeLoadKeepSigninDetails();
        });
}

function GetBrowserUIdNew() {
    // Initialize the agent at application startup.
    const fpPromise = import('../ThirdParty/fingerprintjs/FingerprintJS.min.js')
        .then(FingerprintJS => FingerprintJS.load())

    // Get the visitor identifier when you need it.
    fpPromise
        .then(fp => fp.get())
        .then(result => {
            // This is the visitor identifier:
            const visitorId = result.visitorId
            var brName = "";
            if (jQBrowser.chrome) {
                brName = "chrome";
            } else if (jQBrowser.safari) {
                brName = "safari";
            } else if (jQBrowser.opera) {
                brName = "opera";
            } else if (jQBrowser.mozilla) {
                brName = "mozilla";
            }
            else if (jQBrowser.msie) {
                brName = "msie";
            }
            else if (jQBrowser.msedge) {
                brName = "msedge";
            }
            $("#hdnBwsridNew").val(visitorId + "-" + brName);
        });
}

/*New code */
function chkLoginFormHiden() {
    let _btnSubmitNew = document.getElementById('btnSubmitNew');
    if (typeof _btnSubmitNew != "undefined") {
        if (_btnSubmitNew.style.pointerEvents === "none") {
            return false;
        }
        _btnSubmitNew.style.pointerEvents = "none";
    }
    if ($("#hdnWSSoBtn").val() != "" && $("#hdnWSSoBtn").val() == "true") {
        $("#hdnWSSoBtn").val('');
        $("#WindowCloneBtn").click();
    }
    else
        $("#btnSubmit").click();
}
function chkLoginFormNew(e) {
    if (typeof $(e).attr('id') != "undefined" && $(e).attr('id') == "btnSubmit" && $("#hdnWSSoBtn").val() != "" && $("#hdnWSSoBtn").val() == "true") {
        let _btnSubmitNew = document.getElementById('btnSubmitNew');
        if (typeof _btnSubmitNew != "undefined")
            _btnSubmitNew.style.pointerEvents = "auto";
        chkLoginFormHiden();
        return false;
    }

    if (isStaySignin == "true" && $j("#axPassword").length == 0) {
        GetProcessTime();
        $("#browserElapsTime").val(browserElapsTime);
        return true;
    }

    if (_isOtpAuth) {
        chkoptauth();
        return false;
    }
    GetCurrentTime('Login');
    //if ($j('#axLanguage').val() != null || $j('#axLanguage').val() != undefined)
    //    language = $j('#axLanguage').val().toLowerCase();
    //$("#hdnProjLang").val(language);
    try {
        if (typeof (Storage) !== "undefined" && language != "") {
            localStorage["langInfo-" + appUrl] = language;
        }
    } catch (e) {
        //console.log("LocalStorage not Suported");
    }
    //if ($j('#axLanguage').is(':visible') && !ValidateLanguage()) { return false; }
    //var valLang = $j('#axLanguage').is(':visible') && !$j('#axLanguage').val();
    //if (valLang) {
    //    showAlertDialog("error", 1009, "client");
    //    $j("#axLanguage").focus();
    //    errField = 'axLanguage';
    //    return false;
    //} else
    if (!usercheckNew()) {
        let _btnSubmitNew = document.getElementById('btnSubmitNew');
        if (typeof _btnSubmitNew != "undefined")
            _btnSubmitNew.style.pointerEvents = "auto";
        return false;
    }
    else {
        if (CheckIsulmtUser()) {
            if (!CheckIsDuplicateUser()) {
                let _btnSubmitNew = document.getElementById('btnSubmitNew');
                if (typeof _btnSubmitNew != "undefined")
                    _btnSubmitNew.style.pointerEvents = "auto";
                return false;
            }
        } else {
            try {
                let _clLocale = Intl.DateTimeFormat().resolvedOptions().locale;
                let _clTimezone = Intl.DateTimeFormat().resolvedOptions().timeZone
                let _cldt = (new Date()).toLocaleString().replace(",", "");
                let _clDetails = _clLocale + "*" + _clTimezone + "^" + $("#hdnProjLang").val() + "*" + _cldt;
                $("#hdnClientDt").val(_clDetails);
            } catch (ex) { }

            if (!(isStaySignin == "true" && $("#hdnPuser").val())) {
                const _thisEncpVal = encryptLoginDetails($j("#axPassword").val());
                $("#hdnPuser").val(_thisEncpVal);
            }
            GetProcessTime();
            $("#browserElapsTime").val(browserElapsTime);
            return true;
        }
    }
}

function usercheckNew() {
    var savedLoginPassword = isStaySignin == "true" && !!$("#hdnPuser").val();
    if ($j("#axPassword").val() == "" && !savedLoginPassword) {
        showAlertDialog("error", 1011, "client");
        $j("#axPassword").focus();
        errField = 'axPassword';
        return false;
    }
    else {
        if (!savedLoginPassword && typeof $j("#axPassword").val() != "undefined")
            $("#hdnPuser").val($j("#axPassword").val());
        return true;
    }
}

function chkNextForm() {
    let _btn = document.getElementById('btnNext');
    if (typeof _btn != "undefined") {
        if (_btn.style.pointerEvents === "none") {
            return false;
        }
        _btn.style.pointerEvents = "none";
    }
    GetCurrentTime('Login');
    let proj = $j('#axSelectProj').val();
    $("#hdnProjName").val(proj);
    if ($j('#axSelectProj').is(':visible') && !ValidateProject()) {
        if (typeof _btn != "undefined")
            _btn.style.pointerEvents = "auto";
        return false;
    }

    var valLang = "";
    if (_langSettingEnabled != "true") {
        if ($j('#axLanguage').val() != null || $j('#axLanguage').val() != undefined)
            language = $j('#axLanguage').val().toLowerCase();
        $("#hdnProjLang").val(language);

        if ($j('#axLanguage').is(':visible') && !ValidateLanguage()) {
            if (typeof _btn != "undefined")
                _btn.style.pointerEvents = "auto";
            return false;
        }
        valLang = $j('#axLanguage').is(':visible') && !$j('#axLanguage').val();
    } else {
        if ($j('#axLanguagedb').val() != null || $j('#axLanguagedb').val() != undefined)
            language = $j('#axLanguagedb').val().toLowerCase();
        $("#hdnProjLang").val(language);

        if ($j('#axLanguagedb').is(':visible') && !ValidateLanguagedb()) {
            if (typeof _btn != "undefined")
                _btn.style.pointerEvents = "auto";
            return false;
        }
        valLang = $j('#axLanguagedb').is(':visible') && !$j('#axLanguagedb').val();
    }

    var valProj = $j('#axSelectProj').is(':visible') && !$j('#axSelectProj').val() || $j('#axSelectProj').val().toLowerCase() == "select project";
    if (valProj) {
        showAlertDialog("error", 1008, "client");
        $j("#axSelectProj").focus();
        errField = 'axSelectProj';
        if (typeof _btn != "undefined")
            _btn.style.pointerEvents = "auto";
        return false;
    }
    else if (!usercheck($j("#axUserName").val())) {
        if (typeof _btn != "undefined")
            _btn.style.pointerEvents = "auto";
        return false;
    } else if (valLang) {
        showAlertDialog("error", 1009, "client");
        if (_langSettingEnabled == "true")
            $("#axLanguagedb").focus();
        else
            $j("#axLanguage").focus();
        errField = 'axLanguage';
        if (typeof _btn != "undefined")
            _btn.style.pointerEvents = "auto";
        return false;
    }
    else if (valProj == false) {
        try {
            return axAfterInstanceName();
        } catch (ex) {
            if (CheckIsulmtUser()) {
                if (!CheckIsDuplicateUser()) {
                    if (typeof _btn != "undefined")
                        _btn.style.pointerEvents = "auto";
                    return false;
                }
            } else {
                if (!chkCaptchaMandetory()) {
                    if (typeof _btn != "undefined")
                        _btn.style.pointerEvents = "auto";
                    return false;
                } else {
                    const _thisEncVal = encryptLoginDetails($j("#axUserName").val());
                    $("#hdnUserName").val(_thisEncVal);
                    GetProcessTime();
                    $("#browserElapsTime").val(browserElapsTime);
                    return true;
                }
            }
        }
    }
    else {
        if (CheckIsulmtUser()) {
            if (!CheckIsDuplicateUser()) {
                if (typeof _btn != "undefined")
                    _btn.style.pointerEvents = "auto";
                return false;
            }
        } else {
            if (!chkCaptchaMandetory()) {
                if (typeof _btn != "undefined")
                    _btn.style.pointerEvents = "auto";
                return false;
            } else {
                const _thisEncVal = encryptLoginDetails($j("#axUserName").val());
                $("#hdnUserName").val(_thisEncVal);
                GetProcessTime();
                $("#browserElapsTime").val(browserElapsTime);
                return true;
            }
        }
    }
}
function chkCaptchaMandetory() {
    if ($("#hdnSingleSignIn").val() == "true" && $("#hdnKeepSigninLoginToken").val())
        return true;

    if ($("#CaptchaCodeTextBox").length > 0 && $("#CaptchaCodeTextBox").closest("#pnlCaptcha").is(":visible") && $("#CaptchaCodeTextBox").val() == "") {
        showAlertDialog("error", 5007, "client");
        $("#CaptchaCodeTextBox").focus();
        errField = 'CaptchaCodeTextBox';
        return false;
    } else if ($("#CaptchaCodeTextBox").length > 0 && $("#CaptchaCodeTextBox").closest("#pnlCaptcha").is(":visible") && $("#CaptchaCodeTextBox").val() != "") {
        let _value = $("#CaptchaCodeTextBox").val();
        if (!/^[A-Za-z0-9]{1,8}$/.test(_value)) {
            showAlertDialog("error", "Please enter a valid captcha");
            $("#CaptchaCodeTextBox").val('');
            $("#CaptchaCodeTextBox").focus();
            errField = 'CaptchaCodeTextBox';
            return false;
        } else
            return true;
    }
    else
        return true;
}

var _singleSignInSubmitting = false;

function chkSingleSignInForm() {
    if (_singleSignInSubmitting)
        return false;
    var validationResult = chkNextForm();
    var nextButton = document.getElementById("btnNext");
    if (nextButton)
        nextButton.style.pointerEvents = "auto";
    if (validationResult === false)
        return false;

    var project = $("#axSelectProj").val() || $("#hdnProjName").val();
    var username = $.trim($("#axUserName").val());
    var requestKey = project + "\u0000" + username;
    if (_singleSignInUserAuthKey != requestKey) {
        UpdateSingleSignInUserAuth(function (success) {
            if (!success)
                return;
            var nextActions = $("#btnNext").closest(".form-actions");
            if (nextActions.is(":visible"))
                document.getElementById("btnNext").click();
            else
                document.getElementById("btnSingleSignIn").click();
        });
        return false;
    }

    if ($("#btnNext").closest(".form-actions").is(":visible")) {
        document.getElementById("btnNext").click();
        return false;
    }

    if ($("#divSingleSignInPassword").is(":visible") && !$("#hdnKeepSigninLoginToken").val() &&
        $("#axPassword").val() == "") {
        showAlertDialog("error", 1011, "client");
        $("#axPassword").focus();
        errField = "axPassword";
        return false;
    }

    try {
        let clientLocale = Intl.DateTimeFormat().resolvedOptions().locale;
        let clientTimezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
        let clientDateTime = (new Date()).toLocaleString().replace(",", "");
        let clientDetails = clientLocale + "*" + clientTimezone + "^" + $("#hdnProjLang").val() + "*" + clientDateTime;
        $("#hdnClientDt").val(clientDetails);
    } catch (ex) { }

    $("#hdnPuser").val(encryptLoginDetails($("#axPassword").val()));
    _singleSignInSubmitting = true;
    return true;
}

function OpenSingleSignInForgotPwd() {
    var username = $.trim($("#axUserName").val());
    if (!username) {
        showAlertDialog("error", 1010, "client");
        $("#axUserName").focus();
        errField = "axUserName";
        return false;
    }
    if (!alphanumeric(username)) {
        showAlertDialog("error", 1013, "client");
        $("#axUserName").focus();
        errField = "axUserName";
        return false;
    }

    var project = $j("#axSelectProj").val();
    if (!project || project.toLowerCase() == "select project")
        project = $j("#newProjectInput").val();
    if (!project)
        project = $j("#hdnProjName").val();
    if (project)
        $j("#hdnProjName").val(project);

    if (!project)
        return OpenForgotPwdNew();

    if (_singleForgotPasswordRequestInProgress)
        return false;
    _singleForgotPasswordRequestInProgress = true;
    var encryptedUsername;
    try {
        encryptedUsername = encryptLoginDetails(username);
    } catch (ex) {
        _singleForgotPasswordRequestInProgress = false;
        return false;
    }
    $.ajax({
        type: "POST",
        url: "signin.aspx/ValidateSingleSignInForgotUsername",
        data: JSON.stringify({
            project: project,
            encryptedUsername: encryptedUsername,
            csrfToken: $("#_antiforgery").val()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (!response.d || response.d.indexOf("attempt:") != 0) {
                var errorMessage = response.d || "Invalid User Name.";
                showAlertDialog("error", errorMessage);
                if (errorMessage == "Invalid User Name.")
                    FocusInvalidUserName();
                return;
            }
            var attempt = response.d.substring("attempt:".length);
            var forgotPasswordUrl = "ForgotPassword.aspx?proj=" + encodeURIComponent(project) +
                "&attempt=" + encodeURIComponent(attempt);
            window.document.location.href = forgotPasswordUrl;
        },
        error: function (response) {
            showAlertDialog("error", GetServerErrorMessage(response));
        },
        complete: function () {
            _singleForgotPasswordRequestInProgress = false;
        }
    });
    return false;
}

function OpenForgotPwdNew() {
    var valProj = $j('#hdnProjName').val();
    if (valProj == "") {
        showAlertDialog("error", 1008, "client");
        $j("#axSelectProj").focus();
        errField = 'axSelectProj';
        return false;
    }
    else if (valProj == false && $j('#hdnProjName').val() == "") {
        try {
            return axAfterInstanceName();
        } catch (ex) {
            return false;
        }
    }
    var hdnproj = $j('#hdnProjName').val();
    if (hdnproj != "") {
        var loginAttempt = $("#hdnLoginAttempt").val();
        window.document.location.href = "ForgotPassword.aspx?proj=" + encodeURIComponent(hdnproj) +
            (loginAttempt ? "&attempt=" + encodeURIComponent(loginAttempt) : "");
    }
}

function backToMainDiv() {
    window.document.location.href = window.document.location.href;
}

function OpenIdProject() {
    $("#axUserName").removeAttr("required");
    $("#axPassword").removeAttr("required");
    let _proj = $j('#axSelectProj').val();
    $("#hdnProjName").val(_proj);
    if ($j('#axLanguage').val() != null || $j('#axLanguage').val() != undefined)
        language = $j('#axLanguage').val().toLowerCase();
    $("#hdnProjLang").val(language);
    $j("#OpenIdBtnclick").click();
}

function otpExpires(_exptime, _otpsuccmsg) {
    _isOtpAuth = true;
    function displayExpiryTime(minutes) {
        const expiryTime = new Date(Date.now() + minutes * 60000); // Calculate the expiry time
        const expiryInputElement = document.getElementById("lblotpexpiry");
        function updateRemainingTime() {
            const currentTime = new Date();
            const remainingTimeInSeconds = Math.floor((expiryTime - currentTime) / 1000); // Calculate remaining time in seconds

            if (remainingTimeInSeconds > 0) {
                const remainingMinutes = Math.floor(remainingTimeInSeconds / 60); // Calculate remaining minutes
                let min = remainingMinutes < 10 ? '0' + remainingMinutes : remainingMinutes;
                let remsec = remainingTimeInSeconds - (remainingMinutes * 60);
                let sec = remsec < 10 ? '0' + remsec : remsec;
                if (_otpsuccmsg != '')
                    expiryInputElement.textContent = `OTP will expire in ${min}:${sec} min ( ${_otpsuccmsg})`; // Update the input field with remaining minutes
                else
                    expiryInputElement.textContent = `OTP will expire in ${min}:${sec} min (Sent to your registered email)`; // Update the input field with remaining minutes
            } else {
                clearInterval(intervalID); // Clear the interval when the OTP expires
                if (_otpsuccmsg != '')
                    expiryInputElement.textContent = `OTP has expired ( ${_otpsuccmsg})`; // Display "Expired" after the expiry time
                else
                    expiryInputElement.textContent = 'OTP has expired (Sent to your registered email)'; // Display "Expired" after the expiry time
                $("#btnResendotp").removeClass('d-none');
                let _btnResendotp = document.getElementById('btnResendotp');
                if (typeof _btnResendotp != "undefined")
                    _btnResendotp.style.pointerEvents = "auto";
            }
        }
        updateRemainingTime();
        const intervalID = setInterval(updateRemainingTime, 1000);
    }
    const otpExpiryMinutes = _exptime; // Change this to your desired OTP expiry duration in minutes
    displayExpiryTime(otpExpiryMinutes);
}

function chkoptauth() {
    if ($j("#axOTPpwd").val() == "") {
        showAlertDialog("error", callParentNew('lcm')[530]);
        $j("#axOTPpwd").focus();
        return false;
    } else {
        $("#hdnOtpauth").val($j("#axOTPpwd").val());
        $.ajax({
            type: "POST",
            url: "signin.aspx/chkPendingOtp",
            data: JSON.stringify({
                stsotpauth: $("#hdnOtpauth").val(),
                loginAttempt: $("#hdnLoginAttempt").val(),
                project: $("#hdnProjName").val(),
                csrfToken: $("#_antiforgery").val()
            }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d == "success") {
                    if ($("#hdnPuser").val() != "") {
                        const _thisEncpVal = encryptLoginDetails($("#hdnPuser").val());
                        $("#hdnPuser").val(_thisEncpVal);
                    }
                    $("#btnOTPLogin").click();
                }
                else if (response.d == "InvalidOTP")
                    showAlertDialog("error", "Invalid OTP");
                else if (response.d == "OTPexpired")
                    showAlertDialog("error", "OTP expired");
                else if (response.d == "PleaseenterOTP")
                    showAlertDialog("error", "Please enter OTP");
                else if (response.d == "LoginExpired")
                    showAlertDialog("error", "Login attempt expired. Please start again.");
                else
                    showAlertDialog("error", "Unable to verify OTP. Please try again.");
            },
            error: function () {
                showAlertDialog("error", "Unable to verify OTP. Please try again.");
            }
        });
    }
}

function bindLang() {

    $("#axLanguagedb").select2({
        ajax: {
            url: 'signin.aspx/Getlang',
            type: "POST",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            data: function (params) {
                return JSON.stringify({
                    proj: ($j('#axSelectProj').val() == "" ? $("#hdnProjName").val() : $j('#axSelectProj').val()),
                    username: $j('#axUserName').val(), csrfToken: $("#_antiforgery").val()
                })
            },
            processResults: function (data, params) {
                var _result = data.d;
                if (_result != "" && !_result.startsWith("error:")) {
                    _result = _result.split(',');
                    var result = ($.map(_result, function (item) {
                        if (typeof params.term == "undefined" || params.term == "" || (params.term != "" && item.toLowerCase().indexOf(params.term.toLowerCase()) >= 0)) {
                            return {
                                id: capitalizeFirstLetter(item),
                                text: capitalizeFirstLetter(item)
                            }
                        }
                    }))
                    return {
                        results: result
                    };
                } else {
                    showAlertDialog("error", _result);
                }
            }
        }
    }).on('select2:select', function (event) {
        let _Value = $(this).val();
        $('#axLanguage').val(_Value);
    }).on("select2:unselect", function (e) {
        $('#axLanguage').val('');
    });
}

function otpExpiresError(errormsg) {
    if (errormsg == 'OTP expired.') {
        const expiryInputElement = document.getElementById("lblotpexpiry");
        expiryInputElement.textContent = 'OTP has expired (Sent to your registered email)';
    }
    showAlertDialog("error", errormsg);
    _isOtpAuth = true;
}

function btnResendOTP() {
    try {
        let _btnResendotp = document.getElementById('btnResendotp');
        if (typeof _btnResendotp != "undefined") {
            if (_btnResendotp.style.pointerEvents === "none") {
                return false;
            }
            _btnResendotp.style.pointerEvents = "none";
        }
        $("#axOTPpwd").attr("required", false);

        if ($("#hdnPuser").val() != "") {
            const _thisEncpVal = encryptLoginDetails($("#hdnPuser").val());
            $("#hdnPuser").val(_thisEncpVal);
        }
        $("#btnResendOtp").click();
    } catch (ex) { }
}

function SetNextExecTime(_serverprocesstime, _requestProcess_logtime) {
    let appSUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    bst = localStorage["BST-" + appSUrl];
    console.log("SetNextExecTime _serverprocesstime:" + _serverprocesstime + " _requestProcess_logtime:" + _requestProcess_logtime + " bst:" + bst);
    WireElapsTime(_serverprocesstime, _requestProcess_logtime);
}

//Access Code Code
function ShowAccessCode(localstrProj = '') {
    const panelUser = document.getElementById("panelUser");
    const selectElement = document.getElementById("axSelectProj");
    if (!panelUser || !selectElement) {
        return;
    }

    selectElement.parentElement.classList.remove('mb-8');
    let isValidProject = false;
    let selectedProjectValue = "";
    $("#lblslctproj").text("Access Code");
    const newInput = document.createElement("input");
    newInput.id = "newProjectInput";
    newInput.type = "text";
    newInput.placeholder = "Enter Access Code";
    newInput.classList.add("mt-2", "m-wrap", "placeholder-no-fix", "form-control", "form-control-solid");

    const select2Element = document.querySelector(".select2-selection");
    if (select2Element) {
        select2Element.classList.add("d-none");
    }
    const labelElement = document.getElementById("lblslctproj");
    if (labelElement) {
        labelElement.parentElement.classList.remove("d-flex");
        labelElement.parentElement.classList.add("d-block");
        labelElement.insertAdjacentElement("afterend", newInput);
    }
    newInput.focus();
    try {
        if (typeof localstrProj != "undefined" && localstrProj != "") {
            isValidProject = true;
            $j('#newProjectInput').val(localstrProj);
        }
    } catch (ex) { }
    const userNameField = document.getElementById("axUserName");
    newInput.addEventListener("input", function () {
        const userInput = this.value.trim().toLowerCase();
        isValidProject = false;

        for (let option of selectElement.options) {
            if (option.value.toLowerCase() === userInput) {
                isValidProject = true;
                selectedProjectValue = option.value;
                selectElement.value = option.value;
                $("#axSelectProj").val(option.value).trigger("change");

                setProjectNeeds(selectedProjectValue);
                break;
            }
        }
    });
    $("#btnNext").on("click", function (event) {
        handleNextAction(event, isValidProject);
        closeToasts()
    });
    newInput.addEventListener("keypress", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            handleNextAction(event, isValidProject);
            closeToasts()
        }
    });
    newInput.addEventListener("keydown", function (event) {
        if (event.key === "Tab") {
            event.preventDefault();
            userNameField.focus();
        }
    });
}

function closeToasts() {
    setTimeout(() => {
        $(".toast-close-button").parent().fadeOut("slow");
        $("#toast-container").fadeOut("slow");
    }, 2000);
}
function handleNextAction(event, isValidProject) {
    const newInput = document.getElementById("newProjectInput");
    const userNameField = document.getElementById("axUserName");
    const projectValue = newInput.value.trim();
    const userNameValue = userNameField.value.trim();
    const selectProjElement = document.getElementById("selectProj");

    const isSelectProjVisible = selectProjElement && selectProjElement.style.display !== "none";
    if (isSelectProjVisible) {
        if (!projectValue) {
            showAlertDialog("error", "Please enter a valid Access Code before proceeding.");
            newInput.focus();
            if (typeof $(event.currentTarget) != "undefined")
                $(event.currentTarget).css("pointer-events", "auto");
            return;
        }

        if (!isValidProject) {
            event.preventDefault();
            showAlertDialog("error", "Please enter a valid Access Code before proceeding.");
            newInput.focus();
            if (typeof $(event.currentTarget) != "undefined")
                $(event.currentTarget).css("pointer-events", "auto");
            return;
        }
    }
    if (!userNameValue) {
        event.preventDefault();
        userNameField.focus();
        if (typeof $(event.currentTarget) != "undefined")
            $(event.currentTarget).css("pointer-events", "auto");
        return;
    }

}

function encryptLoginDetails(thisVal) {
    const aesKey = CryptoJS.lib.WordArray.random(16);
    const iv = CryptoJS.lib.WordArray.random(16);
    var encrypted = CryptoJS.AES.encrypt(thisVal, aesKey, {
        iv: iv,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });
    const combined = iv.concat(encrypted.ciphertext);
    const base64Cipher = CryptoJS.enc.Base64.stringify(combined);
    const encryptor = new JSEncrypt();
    let _pbKey = $("#hdnEncKey").val();
    _pbKey = _pbKey.replace(/\\n/g, '\n');
    encryptor.setPublicKey(_pbKey);
    const encryptedAesKey = encryptor.encrypt(CryptoJS.enc.Base64.stringify(aesKey));
    if (encryptedAesKey) {
        const payload = JSON.stringify({
            key: encryptedAesKey,
            data: base64Cipher
        });
        return payload;
    } else {
        showAlertDialog("error", "Unable to encrypt login details. Please try again.");
        throw new Error("Unable to encrypt login details.");
    }
}
function getBrowserInfo() {
    const ua = navigator.userAgent;
    let browser = "Unknown", version = "", major = "", minor = "";

    if (ua.indexOf("Edg") > -1) { // Edge (Chromium)
        browser = "Edge";
        version = ua.match(/Edg\/([\d.]+)/)[1];
    } else if (ua.indexOf("OPR") > -1) {
        browser = "Opera";
        version = ua.match(/OPR\/([\d.]+)/)[1];
    } else if (ua.indexOf("Chrome") > -1 && ua.indexOf("Edg") === -1 && ua.indexOf("OPR") === -1) {
        browser = "Chrome";
        version = ua.match(/Chrome\/([\d.]+)/)[1];
    } else if (ua.indexOf("Firefox") > -1) {
        browser = "Firefox";
        version = ua.match(/Firefox\/([\d.]+)/)[1];
    } else if (ua.indexOf("Safari") > -1 && ua.indexOf("Chrome") === -1) {
        browser = "Safari";
        version = ua.match(/Version\/([\d.]+)/)[1];
    } else if (ua.indexOf("MSIE") > -1 || ua.indexOf("Trident") > -1) {
        browser = "Internet Explorer";
        const match = ua.match(/(MSIE\s|rv:)([\d.]+)/);
        version = match ? match[2] : "";
    }

    if (version) {
        const parts = version.split(".");
        major = parts[0];
        minor = parts[1] || "";
    }

    return { Type: browser, Browser: browser, Version: version, MajorVersion: major, MinorVersion: minor };
}
//function getClientInfo() {
//    const tz = Intl.DateTimeFormat().resolvedOptions().timeZone;
//    const offset = -new Date().getTimezoneOffset();
//    const browser = getBrowserInfo();
//    const platform = navigator.platform || "WinNT";
//    const languages = navigator.languages ? navigator.languages.join(",") : navigator.language;
//    const browserDetails = `tz~${tz}~${offset}?${browser.Type}${browser.MajorVersion}?${browser.Browser}?${browser.Version}?${browser.MajorVersion}?${browser.MinorVersion}?${platform}?${languages}`;
//    const storageKey = `axKeepMeBrowserId-${appUrl}`;
//    const legacyIpCacheKey = `axKeepMePublicIp-${appUrl}`;
//    let clientBrowserId;
//    let cachedIp = "";
//    let cachedIpExpiry = 0;
//    try {
//        const storedValue = localStorage.getItem(storageKey);
//        if (storedValue) {
//            try {
//                const storedData = JSON.parse(storedValue);
//                if (storedData && typeof storedData == "object" && storedData.browserId) {
//                    clientBrowserId = storedData.browserId;
//                    cachedIp = storedData.ip || "";
//                    cachedIpExpiry = Number(storedData.ipExpiresAt) || 0;
//                } else {
//                    clientBrowserId = storedValue;
//                }
//            } catch (e) {
//                clientBrowserId = storedValue;
//            }
//        }

//        const legacyIp = JSON.parse(localStorage.getItem(legacyIpCacheKey) || "null");
//        if ((!cachedIpExpiry || cachedIpExpiry <= Date.now()) && legacyIp && legacyIp.expiresAt > Date.now()) {
//            cachedIp = legacyIp.ip || "";
//            cachedIpExpiry = legacyIp.expiresAt;
//        }

//        if (!clientBrowserId) {
//            clientBrowserId = window.crypto && typeof window.crypto.randomUUID == "function"
//                ? window.crypto.randomUUID()
//                : `${Date.now().toString(36)}-${Math.random().toString(36).slice(2)}-${Math.random().toString(36).slice(2)}`;
//        }
//    } catch (e) {
//        clientBrowserId = `${Date.now().toString(36)}-${Math.random().toString(36).slice(2)}-${Math.random().toString(36).slice(2)}`;
//    }

//    const saveClientCache = (ip, ipExpiresAt) => {
//        try {
//            localStorage.setItem(storageKey, JSON.stringify({ browserId: clientBrowserId, ip, ipExpiresAt }));
//            localStorage.removeItem(legacyIpCacheKey);
//        } catch (e) { }
//    };

//    saveClientCache(cachedIp, cachedIpExpiry);
//    const ipCacheExpiry = Date.now() + 24 * 60 * 60 * 1000;
//    const submitBrowserInfo = clientIp => {
//        const encryptedDetails = encryptLoginDetails(clientIp + "♣" + browserDetails);
//        $.ajax({
//            url: 'Signin.aspx/browserInfo',
//            type: 'POST',
//            cache: false,
//            async: false,
//            data: JSON.stringify({ brInfo: encryptedDetails }),
//            dataType: 'json',
//            contentType: "application/json",
//            success: function () {
//                GetBrowserUId();
//            },
//            error: function () {
//                GetBrowserUId();
//            }
//        });
//    };

//    if (cachedIpExpiry > Date.now()) {
//        submitBrowserInfo(cachedIp || clientBrowserId);
//        return;
//    }

//    fetch('https://api.ipify.org?format=json')
//        .then(response => {
//            if (!response.ok) {
//                throw new Error(`IP lookup failed: ${response.status}`);
//            }
//            return response.json();
//        })
//        .then(data => {
//            if (!data.ip) {
//                throw new Error("IP lookup returned no address");
//            }
//            saveClientCache(data.ip, ipCacheExpiry);
//            submitBrowserInfo(data.ip);
//        })
//        .catch(() => {
//            saveClientCache("", ipCacheExpiry);
//            submitBrowserInfo(clientBrowserId);
//        });
//}

function getClientInfo() {
    const tz = Intl.DateTimeFormat().resolvedOptions().timeZone;
    const offset = -new Date().getTimezoneOffset();
    const browser = getBrowserInfo();
    const platform = navigator.platform || "WinNT";
    const languages = navigator.languages
        ? navigator.languages.join(",")
        : navigator.language;

    const browserDetails =
        `tz~${tz}~${offset}?${browser.Type}${browser.MajorVersion}?${browser.Browser}?${browser.Version}?${browser.MajorVersion}?${browser.MinorVersion}?${platform}?${languages}`;

    const storageKey = `axKeepMeBrowserId-${appUrl}`;
    const legacyIpCacheKey = `axKeepMePublicIp-${appUrl}`;

    let clientBrowserId;
    let cachedIp = "";

    try {
        const storedValue = localStorage.getItem(storageKey);

        if (storedValue) {
            try {
                const storedData = JSON.parse(storedValue);

                if (
                    storedData &&
                    typeof storedData === "object" &&
                    storedData.browserId
                ) {
                    clientBrowserId = storedData.browserId;
                    cachedIp = storedData.ip || "";
                } else {
                    clientBrowserId = storedValue;
                }
            } catch (e) {
                clientBrowserId = storedValue;
            }
        }

        // Read the legacy IP cache without checking expiry.
        const legacyIp = JSON.parse(
            localStorage.getItem(legacyIpCacheKey) || "null"
        );

        if (!cachedIp && legacyIp && legacyIp.ip) {
            cachedIp = legacyIp.ip;
        }

        if (!clientBrowserId) {
            clientBrowserId =
                window.crypto &&
                    typeof window.crypto.randomUUID === "function"
                    ? window.crypto.randomUUID()
                    : `${Date.now().toString(36)}-${Math.random().toString(36).slice(2)}-${Math.random().toString(36).slice(2)}`;
        }
    } catch (e) {
        clientBrowserId =
            `${Date.now().toString(36)}-${Math.random().toString(36).slice(2)}-${Math.random().toString(36).slice(2)}`;
    }

    const saveClientCache = (ip) => {
        try {
            localStorage.setItem(
                storageKey,
                JSON.stringify({
                    browserId: clientBrowserId,
                    ip: ip || ""
                })
            );

            localStorage.removeItem(legacyIpCacheKey);
        } catch (e) { }
    };

    saveClientCache(cachedIp);

    const submitBrowserInfo = (clientIp) => {
        const encryptedDetails = encryptLoginDetails(
            clientIp + "♣" + browserDetails
        );

        $.ajax({
            url: "Signin.aspx/browserInfo",
            type: "POST",
            cache: false,
            async: false,
            data: JSON.stringify({
                brInfo: encryptedDetails
            }),
            dataType: "json",
            contentType: "application/json",
            success: function () {
                GetBrowserUId();
            },
            error: function () {
                GetBrowserUId();
            }
        });
    };

    // Reuse the cached IP if available.
    if (cachedIp) {
        submitBrowserInfo(cachedIp);
        return;
    }

    // Fetch the public IP only when it is not cached.
    fetch("https://api.ipify.org?format=json")
        .then(response => {
            if (!response.ok) {
                throw new Error(`IP lookup failed: ${response.status}`);
            }

            return response.json();
        })
        .then(data => {
            if (!data.ip) {
                throw new Error("IP lookup returned no address");
            }

            saveClientCache(data.ip);
            submitBrowserInfo(data.ip);
        })
        .catch(() => {
            saveClientCache("");
            submitBrowserInfo(clientBrowserId);
        });
}
$j(document).on("change", "#signedin, #singleSignInStaySignedIn", function (e) {
    if ($(this).is(':checked')) {
        $("#hdnKeepMeSignin").val("true");
    } else
        $("#hdnKeepMeSignin").val("false");
});

function LoggedInAnotherTab() {
    var isUserulmt = $.confirm({
        theme: 'modern',
        closeIcon: false,
        title: 'Security Alert',
        escapeKey: 'buttonB',
        onContentReady: function () {
            disableBackDrop('bind');
        },
        content: eval(callParent('lcm[311]')),
        buttons: {
            buttonA: {
                text: eval(callParent('lcm[279]')),
                btnClass: 'btn btn-primary',
                action: function () {
                    var appUrlUser = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
                    localStorage.setItem("current_tabsignin-" + appUrlUser, appUrlUser + "/aspx/signin.aspx");
                    localStorage.removeItem("logged_in-" + appUrlUser);
                    $.ajax({
                        type: "POST",
                        data: '{uInfo: "' + $j('#hdnPrevTab').val() + '" }',
                        url: "signin.aspx/LoggedPreviTab",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            localStorage.setItem("refresh_other_tabs", new Date().getTime());
                            window.location.href = window.location.href;
                        },
                        failure: function (response) {
                        }
                    });
                }
            },
            buttonB: {
                text: eval(callParent('lcm[280]')),
                btnClass: 'btn btn-bg-light btn-color-danger btn-active-light-danger',
                action: function () {
                    disableBackDrop('destroy');
                    //window.location.href = "about:blank";
                    $("#divPanelSignin").children().hide();
                    $("#divPanelSignin").append(
                        '<div id="multiTabWarning" style="text-align:center; padding:20px;height:250px;">' +
                        '<label style="font-size:18px;font-weight:600;margin-top: 30px;">' +
                        'Other opened tabs will get signed out automatically.<br>' +
                        'Do you want to continue?' +
                        '</label>' +
                        '<br><br>' +
                        '<button id="btnSigninReload" class="btn btn-primary" style="margin-top:50px;">Sign In</button>' +
                        '</div>'
                    );
                }
            }
        },
        onOpenBefore: function () {
            $(".jconfirm-buttons button").each(function () {
                $(this).addClass('Custom_Case');
            });
        },
    });
}
function LoginTabChanged() {
    try {
        $.ajax({
            type: "POST",
            data: '{uInfo: "' + $j('#hdnPrevTab').val() + '" }',
            url: "signin.aspx/LoggedPreviTab",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                window.location.href = window.location.href;
            },
            failure: function (response) {
            }
        });
    } catch (ex) { }
}

$(document).off("click", "#btnSigninReload").on("click", "#btnSigninReload", function () {
    window.location.href = window.location.href;
});
