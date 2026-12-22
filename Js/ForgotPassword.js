var Username = "";
//var axapplication = $("#axSelectProj").val();

$j(document).ready(function () {
    GetForgotErrorMsg();
    url = new URL(window.location.href);
    const urlParams = new URLSearchParams(window.location.search);
    if (url.searchParams.has('uname')) {
        $("#txtName").val(urlParams.get('uname'))
        Username = $("#txtName").val();
        if ($j("#hdnProj").val() == "" && urlParams.get('proj') != "")
            $j('#hdnProj').val(urlParams.get('proj'));
        $("#txtName").attr('readonly', 'false');
        if (Username != "")
            CallWebservice();
    }

    //Code to set the focus in Forgot Password Page
    if ($j('#axSelectProj').is(':visible') && $j('#axSelectProj').val() == "")
        $j('#axSelectProj').focus();

    else {
        $j("#txtName").focus();
        $("#txtMl").attr('readonly', 'false');
    }
});

//$(document).on("focusout", "#txtName", function () {
//    Username = $("#txtName").val();
//    if (Username != "")
//    CallWebservice();
//});;

function AddProjs() {
    var axProj = $j("#hdnProj").val();
    var axProjs = new Array();
    axProjs = axProj.split(",");

    if (axProjs.length < 2) {
        $j("#selectProj").hide();
    }
    else if (axProjs.length == 2) {
        $j('#axSelectProj').append('<option selected="selected" value="' + axProjs[1] + '">' + axProjs[1] + '</option>');
        $j("#selectProj").hide();
    }
    else {
        for (k in axProjs) {
            $j('#axSelectProj').append('<option value="' + axProjs[k] + '">' + axProjs[k] + '</option>');
        }

        var selectedProj = $j('#axSelectProj :selected').val();

        var regex = new RegExp("^[a-zA-Z0-9]+$");
        if (regex.test(selectedProj)) {
            if (selectedProj)
                $j('#hdnProj').val(selectedProj);
        }

    }
}

function SetProj() {
    try {
        $j("#hdnProj").val($j('#axSelectProj :selected').val());
    }
    catch (ex) { }
}


function OpenSigninPage() {
    var projSelected = $j('#axSelectProj').val() != "" ? $j('#axSelectProj').val() : ($j("#hdnProj").val() != "" ? $j("#hdnProj").val() : $j('#axSelectProj').val());
    window.document.location.href = "Signin.aspx?" + projSelected + "&isforgot=true";
    //window.document.location.href = "Signin.aspx?proj=" + projSelected + "";
}

function OpenSigninPagetimeset() {
    setTimeout(function () {
        var projSelected = $j('#axSelectProj').val();
        window.document.location.href = "Signin.aspx?" + projSelected + "&isforgot=true";
        //window.document.location.href = "Signin.aspx?proj=" + projSelected + "";
    }, 3000);
}

function encryptForgotPasswordRequest(plainText) {
    var aesKey = CryptoJS.lib.WordArray.random(16);
    var iv = CryptoJS.lib.WordArray.random(16);
    var encrypted = CryptoJS.AES.encrypt(plainText, aesKey, {
        iv: iv,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });
    var encryptor = new JSEncrypt();
    var publicKey = window.forgotPasswordEncryptionPublicKey;
    if (!publicKey) {
        throw new Error("Missing encryption public key.");
    }

    encryptor.setPublicKey(publicKey.replace(/\\n/g, "\n"));
    var encryptedAesKey = encryptor.encrypt(CryptoJS.enc.Base64.stringify(aesKey));
    if (!encryptedAesKey) {
        throw new Error("Could not encrypt the request.");
    }

    return {
        payload: JSON.stringify({
            key: encryptedAesKey,
            data: CryptoJS.enc.Base64.stringify(iv.clone().concat(encrypted.ciphertext))
        }),
        key: aesKey
    };
}

function decryptForgotPasswordResponse(encryptedData, aesKey) {
    var combined = CryptoJS.enc.Base64.parse(encryptedData);
    if (combined.sigBytes <= 16) {
        throw new Error("Invalid encrypted response.");
    }

    var iv = CryptoJS.lib.WordArray.create(combined.words.slice(0, 4), 16);
    var ciphertext = CryptoJS.lib.WordArray.create(combined.words.slice(4), combined.sigBytes - 16);
    var decrypted = CryptoJS.AES.decrypt({ ciphertext: ciphertext }, aesKey, {
        iv: iv,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });
    return CryptoJS.enc.Utf8.stringify(decrypted);
}

function CallWebservice() {
    var projectname = "";
    var encryptedRequest;
    callParentNew("ShowDimmer(true)", "function");
    projectname = $j("#hdnProj").val();
    try {
        var requestData = {
            jsonData: {
                getchoices: {
                    axpapp: projectname,
                    direct: "true"
                }
            },
            projectname: projectname,
            username: Username
        };
        encryptedRequest = encryptForgotPasswordRequest(JSON.stringify(requestData));
        ASB.WebService.CallRestGetChoice(encryptedRequest.payload, SuccessCallbackActionGC, OnException);
    }
    catch (exp) {
        callParentNew("ShowDimmer('false')", "function");
    }

    function SuccessCallbackActionGC(result, eventArgs) {

        callParentNew("ShowDimmer('false')", "function");
        try {
            var emailid = "";
            var active = "";
            var nickname = "";
            var json = $.parseJSON(decryptForgotPasswordResponse(result, encryptedRequest.key));

            if (json["result"][0].result.row != "") {
                emailid = json["result"][0].result.row[0].email;
                if (emailid != "") {
                    $j("#txtMlOrg").val(emailid);
                    emailid = maskEmail(emailid);
                }
            }
            if (json["result"][0].result.row != "") {
                active = json["result"][0].result.row[0].active;
                if (active != "") {
                    $("#hdnActive").val(active);
                }
            }
            if (json["result"][0].result.row != "") {
                nickname = json["result"][0].result.row[0].nickname;
                if (nickname != "") {
                    $("#hdnNickname").val(nickname);
                }
            }
            if (json["result"][0].result.row == "") {
                showAlertDialog("error", 4020, "client");
                return;
            }

            $("#txtMl").focus();
            if (emailid != "") {
                $("#txtMl").val(emailid);
                $("#txtMl").attr('readonly', 'true');
            }
            else {
                $("#txtMl").val(emailid);
                $("#txtMl").prop('readonly', false);
            }

        }
        catch (ex) {
            callParentNew("ShowDimmer('false')", "function");
        }
    }
    function OnException(result) {
        callParentNew("ShowDimmer('false')", "function");
    }
}
function maskEmail(email) {
    var atIndex = email.indexOf('@');
    if (atIndex > 0) {
        var localPart = email.substring(0, atIndex);
        var domainPart = email.substring(atIndex + 1);
        var maskedLocal = localPart.length > 2
            ? localPart.substring(0, 2) + '*'.repeat(localPart.length - 2)
            : localPart;
        var firstDot = domainPart.indexOf('.');
        if (firstDot > 2) {
            var domainFirst2 = domainPart.substring(0, 2);
            var maskedPart = '*'.repeat(firstDot - 2);
            var remaining = domainPart.substring(firstDot);
            var maskedDomain = domainFirst2 + maskedPart + remaining;
        } else {
            var maskedDomain = domainPart;
        }
        return maskedLocal + '@' + maskedDomain;
    }
    return email;
}
function SetForgorErrorMsg(msg) {
    let applnUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    localStorage["lnmsgforgot-" + applnUrl] = msg;
    top.window.location.href = top.window.location.href;
}

function GetForgotErrorMsg() {
    let applnUrl = top.window.location.href.toLowerCase().substring("0", top.window.location.href.indexOf("/aspx/"));
    let lnmsgforgot = localStorage["lnmsgforgot-" + applnUrl];
    if (localStorage["lnmsgforgot-" + applnUrl])
        localStorage.removeItem("lnmsgforgot-" + applnUrl);
    if (typeof lnmsgforgot != "undefined" && lnmsgforgot != "")
        setTimeout(function () { showAlertDialog('error', lnmsgforgot); }, 0);
}

