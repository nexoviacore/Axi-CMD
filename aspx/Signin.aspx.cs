using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Net;
using System.IO;
using System.Xml;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using System.Security.Principal;
using System.Collections.Generic;
using System.Linq;
using System.Web.Caching;
using Newtonsoft.Json.Linq;
using System.Threading;
using System.Web.Security;
using Saml;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using BotDetect;
using BotDetect.Web;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.OpenSsl;
using System.Web.SessionState;

public partial class Signin : System.Web.UI.Page
{
    Util.Util util = new Util.Util();
    LogFile.Log logobj = new LogFile.Log();
    public string appTitle = string.Empty;
    public string direction = "ltr";
    public string langType = "en";
    public string strFileinfo = string.Empty;
    public string hybridGUID = string.Empty;
    public string hybridDeviceId = string.Empty;
    public string hybridDefaultPage = string.Empty;
    public string KeepMeAutoLogin = "false";
    public string KeepMeAutoLoginWeb = "false";
    public string KeepMeAutoPwd = string.Empty;
    public static string isMobDevice = string.Empty;
    public static string btforDupLogin = string.Empty;
    public static string timeZone = string.Empty;
    public static string staySignIn = "false";
    public string staySignInOtp = "false";
    public string isOfficeSSO = string.Empty;
    string slproject = string.Empty;
    string proj = string.Empty;
    string axProjs = string.Empty;
    string language = string.Empty;
    public string isUserLang = string.Empty;
    public string isPowerBy = string.Empty;
    public StringBuilder strParams = new StringBuilder();

    public static string ssoredirecturl = string.Empty;

    public string oktaclientKey = string.Empty;
    public string oktasecretKey = string.Empty;
    public string oktadomain = string.Empty;

    public string office365clientKey = string.Empty;
    public string office365secretKey = string.Empty;

    public static string googleclientKey = string.Empty;
    public static string googlesecretKey = string.Empty;

    public static string fbclientKey = string.Empty;
    public static string fbsecretKey = string.Empty;

    public string openIdclientKey = string.Empty;
    public string openIdsecretKey = string.Empty;

    public string ExecTraceOn = "false";

    ExecTrace ObjExecTr = ExecTrace.Instance;
    //public static string StartTime = string.Empty;
    string requestProcess_logtime = string.Empty;
    public string isPostback = "false";
    public string axThemeStyleFolder = string.Empty;
    public string AxiProjectLogin = "false";
    public string AxiIsPrimary = "false";
    string axOTPAuthCahrs = string.Empty;
    string axOTPAuthExpiry = string.Empty;
    string axOTPAuthFlag = string.Empty;
    string axOTPAuthDbFlag = "false";
    string axPwbAuthDbFlag = "false";
    public string onlyssoKey = "";
    public string multipleAccessCode = "false";
    public string temploginPrivateKey = string.Empty;
    public string axiLogin = string.Empty;
    //public string AxiInfoLogin = string.Empty;
    public string AxiLoginInfoKey = string.Empty;
    public Dictionary<string, string> _jsoncontents = new Dictionary<string, string>();
    private string singleSignInPassword = string.Empty;
    private bool isSingleSignInLogin;
    private const string LoginAttemptPrefix = "SigninAttempt-";
    private const string OtpLoginAttemptPrefix = "SigninOtpAttempt-";
    private const string KeepSigninLoginAttemptPrefix = "KeepSigninLoginAttempt-";

    private static string[] GetKeepSigninLoginAttempt(string token, string username, string project)
    {
        Guid parsedToken;
        if (!Guid.TryParseExact(token, "N", out parsedToken))
            return null;

        string sessionKey = KeepSigninLoginAttemptPrefix + token;
        string[] attempt = HttpContext.Current.Session[sessionKey] as string[];

        long expires;
        if (attempt == null || attempt.Length != 7 ||
            !long.TryParse(attempt[5], out expires) || expires <= DateTime.UtcNow.Ticks ||
            !string.Equals(attempt[0], username, StringComparison.Ordinal) ||
            !string.Equals(attempt[1], project, StringComparison.OrdinalIgnoreCase))
            return null;

        return attempt;
    }

    private static string[] ConsumeKeepSigninLoginAttempt(string token, string username, string project)
    {
        string[] attempt = GetKeepSigninLoginAttempt(token, username, project);
        if (attempt != null)
            HttpContext.Current.Session.Remove(KeepSigninLoginAttemptPrefix + token);
        return attempt;
    }

    private void SetLoginAttempt(string userName, string project)
    {
        Guid previousToken;
        if (Guid.TryParseExact(hdnLoginAttempt.Value, "N", out previousToken))
            Session.Remove(LoginAttemptPrefix + hdnLoginAttempt.Value);
        var expiredKeys = Session.Keys.Cast<string>()
            .Where(key => key.StartsWith(LoginAttemptPrefix, StringComparison.Ordinal))
            .Where(key =>
            {
                string[] value = Session[key] as string[];
                long expires;
                return value == null || value.Length != 4 ||
                    !long.TryParse(value[3], out expires) || expires <= DateTime.UtcNow.Ticks;
            }).ToList();
        foreach (string key in expiredKeys)
            Session.Remove(key);

        string token = Guid.NewGuid().ToString("N");
        Session[LoginAttemptPrefix + token] = new string[] {
            userName, project, "password", DateTime.UtcNow.AddHours(2).Ticks.ToString()
        };
        hdnLoginAttempt.Value = token;
    }

    private void SetOtpLoginAttempt(string userName, string project, string sessionId)
    {
        string previousToken = hdnLoginAttempt.Value;
        string token = Guid.NewGuid().ToString("N");
        string key = OtpLoginAttemptPrefix + token;
        string[] attempt = new string[] {
            userName, project, "otp", DateTime.UtcNow.AddHours(2).Ticks.ToString(), sessionId
        };
        string value = JsonConvert.SerializeObject(attempt);
        if (!new FDW(project).WriteKeyNoSchema(key, value, 120))
            HttpContext.Current.Cache.Insert(key, value, null, DateTime.UtcNow.AddHours(2), Cache.NoSlidingExpiration);
        hdnLoginAttempt.Value = token;
        RemoveOtpLoginAttempt(previousToken, project);
    }

    private static void RemoveOtpLoginAttempt(string token, string project)
    {
        Guid parsed;
        if (!string.IsNullOrEmpty(token) && Guid.TryParseExact(token, "N", out parsed))
        {
            string key = OtpLoginAttemptPrefix + token;
            HttpContext.Current.Cache.Remove(key);
            new FDW(project).DeleteKeys(new ArrayList { key });
        }
    }

    private static string[] GetLoginAttempt(string token, bool otpPending, string project = null)
    {
        Guid parsed;
        if (string.IsNullOrEmpty(token) || !Guid.TryParseExact(token, "N", out parsed))
            return null;

        if (otpPending)
        {
            if (string.IsNullOrEmpty(project))
                return null;
            string key = OtpLoginAttemptPrefix + token;
            string value = new FDR(project).ReadKeyNoSchema(key);
            if (string.IsNullOrEmpty(value))
                value = HttpContext.Current.Cache[key] as string;
            if (string.IsNullOrEmpty(value))
                return null;
            string[] attempt = JsonConvert.DeserializeObject<string[]>(value);
            long expires;
            if (attempt == null || attempt.Length != 5 || attempt[2] != "otp" ||
                !string.Equals(attempt[1], project, StringComparison.OrdinalIgnoreCase) ||
                !long.TryParse(attempt[3], out expires) || expires <= DateTime.UtcNow.Ticks ||
                attempt[4] != HttpContext.Current.Session.SessionID)
                return null;
            return attempt;
        }

        string sessionKey = LoginAttemptPrefix + token;
        string[] passwordAttempt = HttpContext.Current.Session[sessionKey] as string[];
        long passwordExpires;
        if (passwordAttempt == null || passwordAttempt.Length != 4 ||
            !long.TryParse(passwordAttempt[3], out passwordExpires) || passwordExpires <= DateTime.UtcNow.Ticks)
        {
            HttpContext.Current.Session.Remove(sessionKey);
            return null;
        }
        return passwordAttempt[2] == "password" ? passwordAttempt : null;
    }

    private bool RestoreSubmittedLogin()
    {
        if (string.IsNullOrEmpty(hdnLoginAttempt.Value))
            return true;
        string[] attempt = GetLoginAttempt(hdnLoginAttempt.Value, false);
        if (attempt == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                "javascript:SetLoginErrorMsg('Login attempt expired. Please start again.');", true);
            return false;
        }
        axUserName.Value = attempt[0];
        hdnProjName.Value = attempt[1];
        return true;
    }

    protected override void InitializeCulture()
    {
        if (ConfigurationManager.AppSettings["proj"] != null && ConfigurationManager.AppSettings["proj"].ToString() != string.Empty)
        {
            language = LoadLanguages();
            string dirLang = string.Empty;
            dirLang = util.SetCulture(language.ToUpper());
            if (!string.IsNullOrEmpty(dirLang))
            {
                direction = dirLang.Split('-')[0];
                langType = dirLang.Split('-')[1];
            }
            FileInfo filcustom = new FileInfo(HttpContext.Current.Server.MapPath("~/Js/lang/content-" + langType + ".js"));
            if (!(filcustom.Exists))
            {
                langType = "en";
                direction = "ltr";
            }
        }
    }

    protected void Pre_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Request.Url.AbsolutePath.ToLower().IndexOf(Request.FilePath.ToLower() + "/") > -1)
            Response.Redirect("~/CusError/AxCustomError.aspx");
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            AntiforgeryChecker.Check(this, _antiforgery);
        }
        catch (Exception ex)
        {
            Response.Redirect("~/CusError/AxCustomError.aspx");
        }
        if (ConfigurationManager.AppSettings["ExecutionTrace"] != null && ConfigurationManager.AppSettings["ExecutionTrace"].ToString() != string.Empty && ConfigurationManager.AppSettings["ExecutionTrace"].ToString() == "true")
            ExecTraceOn = "true";
        else
            ExecTraceOn = "false";
        if (ConfigurationManager.AppSettings["MultipleAccessCode"] != null && ConfigurationManager.AppSettings["MultipleAccessCode"].ToString() != string.Empty && ConfigurationManager.AppSettings["MultipleAccessCode"].ToString() == "true")
            multipleAccessCode = "true";
        else
            multipleAccessCode = "false";
        if (Session["CaptchaEnabled"] != null && Session["CaptchaEnabled"].ToString() == "true")
        {
            pnlCaptcha.Visible = Convert.ToBoolean(Session["CaptchaEnabled"].ToString());
            DynamicCaptcha.CodeLength = Convert.ToInt32(Session["CaptchaLength"].ToString());
            DynamicCaptcha.CodeStyle = (BotDetect.CodeStyle)Enum.Parse(typeof(BotDetect.CodeStyle), Session["CaptchaStyle"].ToString(), true);
            Session["captchaenabledFlag"] = "true";
            Session.Remove("CaptchaEnabled");
            Session.Remove("CaptchaLength");
            Session.Remove("CaptchaStyle");
        }
        else if (!IsPostBack || Session["captchaenabledFlag"] == null || Session["captchaenabledFlag"].ToString() == "false")
        {
            Session["captchaenabledFlag"] = "false";
            pnlCaptcha.Visible = false;
            Session.Remove("CaptchaEnabled");
            Session.Remove("CaptchaLength");
            Session.Remove("CaptchaStyle");
        }

        if (IsPostBack)
        {
            try
            {
                if (Session["loginPrivateKey-" + Session.SessionID] == null && ViewState["loginPrivateKey-Ecnrypt"] != null)
                {
                    Session["loginPrivateKey-" + Session.SessionID] = ViewState["loginPrivateKey-Ecnrypt"];
                    temploginPrivateKey = ViewState["loginPrivateKey-Ecnrypt"].ToString();
                    ViewState.Remove("loginPrivateKey-Ecnrypt");
                }
                if (hdnUserName.Value != "")
                {
                    var payload = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(hdnUserName.Value);
                    string encryptedAesKey = payload.key;
                    string aesEncryptedData = payload.data;

                    using (RSA rsa = RSA.Create())
                    {
                        temploginPrivateKey = Session["loginPrivateKey-" + Session.SessionID].ToString();
                        rsa.FromXmlString(temploginPrivateKey);
                        byte[] encryptedKeyBytes = Convert.FromBase64String(encryptedAesKey);
                        byte[] decryptedKeyBytes = rsa.Decrypt(encryptedKeyBytes, RSAEncryptionPadding.Pkcs1);
                        string aesKeyBase64 = Encoding.UTF8.GetString(decryptedKeyBytes);
                        byte[] keyBytes = Convert.FromBase64String(aesKeyBase64);

                        // Decrypt AES data
                        byte[] aesBytes = Convert.FromBase64String(aesEncryptedData);
                        var decrypted = DecryptWithAesBase64(aesEncryptedData, keyBytes);
                        axUserName.Value = decrypted;
                        hdnUserName.Value = string.Empty;
                    }
                }
                if (hdnPuser.Value != "")
                {
                    var payload = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(hdnPuser.Value);
                    string encryptedAesKey = payload.key;
                    string aesEncryptedData = payload.data;

                    using (RSA rsa = RSA.Create())
                    {
                        temploginPrivateKey = Session["loginPrivateKey-" + Session.SessionID].ToString();
                        rsa.FromXmlString(temploginPrivateKey);
                        byte[] encryptedKeyBytes = Convert.FromBase64String(encryptedAesKey);
                        byte[] decryptedKeyBytes = rsa.Decrypt(encryptedKeyBytes, RSAEncryptionPadding.Pkcs1);
                        string aesKeyBase64 = Encoding.UTF8.GetString(decryptedKeyBytes);
                        byte[] keyBytes = Convert.FromBase64String(aesKeyBase64);

                        // Decrypt AES data
                        byte[] aesBytes = Convert.FromBase64String(aesEncryptedData);
                        var decrypted = DecryptWithAesBase64(aesEncryptedData, keyBytes);
                        if (Request.Form[btnSingleSignIn.UniqueID] != null ||
                            IsSingleSignInEnabled(util, hdnProjName.Value))
                        {
                            singleSignInPassword = decrypted;
                            isSingleSignInLogin = true;
                            hdnPuser.Value = string.Empty;
                        }
                        else
                            hdnPuser.Value = decrypted;
                    }
                }
            }
            catch (Exception)
            {
                hdnUserName.Value = string.Empty;
                ViewState["StopProcessing"] = true;
                string msg = "Could not process the request. Please try again.";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + msg + "\");", true);
                return;
            }
        }
        else
        {
            if (ViewState["StopProcessing"] != null)
                ViewState.Remove("StopProcessing");
            var rsa = new RSACryptoServiceProvider(4096);
            string xmlPublicKey = rsa.ToXmlString(false);
            Session["loginPrivateKey-" + Session.SessionID] = rsa.ToXmlString(true);
            temploginPrivateKey = rsa.ToXmlString(true);
            ViewState["loginPrivateKey-Ecnrypt"] = temploginPrivateKey;
            hdnEncKey.Value = ConvertXmlPublicKeyToPem(xmlPublicKey).Replace("\r", "").Replace("\n", "\\n");
        }


        if (!IsPostBack)
        {
            if (Util.Util.CheckCrossScriptingInString(Request.QueryString.ToString()))
                Response.Redirect("~/CusError/AxCustomError.aspx");
            if (Util.Util.ContainsXSS(Request.QueryString.ToString()))
                Response.Redirect("~/CusError/AxCustomError.aspx");

            if (Session["LoginWith"] != null)
            {
                if (Session["Project"] != null && Session["Project"].ToString() != string.Empty && Session["username"] != null && Session["username"].ToString() != string.Empty)
                {
                    if (util.CheckLoggedUserDetails(Session["Project"].ToString(), Session.SessionID, Session["username"].ToString()) == true)
                    {
                        //ASB.WebService wsObj = new ASB.WebService();
                        //wsObj.SignOut();
                        hdnPrevTab.Value = Session["Project"].ToString() + "~" + Session.SessionID + "~" + Session["username"].ToString();
                    }
                }
                switch (Session["LoginWith"].ToString())
                {
                    case "google":
                        FetchUserSocialDetail("google");
                        break;
                    case "facebook":
                        FetchUserSocialDetail("facebook");
                        break;
                    case "saml":
                        FetchUserSocialDetail("saml");
                        break;
                    case "openid":
                        FetchUserSocialDetail("openid");
                        break;
                }
            }
            else if (Request.QueryString["axi"] != null && Request.QueryString["axi"] != "")
            {
                //AxiUserLogin();
                axiLogin = "true";
                panelAxiLogin.Visible = true;
            }
            else if (Request.QueryString["ssotype"] != null)
            {
                isMobDevice = Request.QueryString["ismobile"].ToString();
                staySignIn = Request.QueryString["ssin"].ToString();
                if (Request.QueryString["ssotype"] == "office365")
                {
                    Session["LoginWith"] = "office365";
                    FetchUserSocialDetail("office365", Request.QueryString["code"].ToString());
                }
                else if (Request.QueryString["ssotype"] == "okta")
                {
                    isOfficeSSO = "true";
                    Session["LoginWith"] = "okta";
                    FetchUserSocialDetail("okta", Request.QueryString["code"].ToString());
                }
            }
            else if (Request.QueryString["duplicateUser"] != null && Session["duplicateUser"] != null)
            {
                divPanelSignin.Style.Add("display", "block");
                SigninTemplate.Style.Add("display", "none");
                panelSignin.Visible = false;
                isMobDevice = Request.QueryString["mobDevice"];
                btforDupLogin = Request.QueryString["hbtforDupLogin"];
                string hdnBwsridNew = Request.QueryString["hdnBwsridNew"];
                string[] duplicateUser = Session["duplicateUser"].ToString().Split('♦');
                Session["duplicateUser"] = null;
                hdnBwsrid.Value = hdnBwsridNew;
                hdnProjName.Value = duplicateUser[3];
                hdnPuser.Value = duplicateUser[2];
                hdnProjLang.Value = duplicateUser[4];
                if (util.GetOTPSettings(duplicateUser[3], "AxOTPAuth") == "true")
                {
                    axOTPAuthFlag = "true";
                    axOTPAuthCahrs = util.GetOTPSettings(duplicateUser[3], "AxOTPAuthCahrs");
                    axOTPAuthExpiry = util.GetOTPSettings(duplicateUser[3], "AxOTPAuthExpiry");
                    string _pwdAuth = "";
                    if (HttpContext.Current.Session != null && HttpContext.Current.Session["PwdAuthLang-" + duplicateUser[1]] != null)
                        _pwdAuth = HttpContext.Current.Session["PwdAuthLang-" + duplicateUser[1]].ToString();
                    else
                        _pwdAuth = GetPwdAuthLang(duplicateUser[1], duplicateUser[3]);
                    if (_pwdAuth != "")
                    {
                        string _otpAuthflag = _pwdAuth.Split('♣')[2];
                        string _pwdAuthflag = _pwdAuth.Split('♣')[1];
                        if (_otpAuthflag != string.Empty && _otpAuthflag.ToLower() == "t")
                            axOTPAuthDbFlag = "true";
                        if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "t")
                            axPwbAuthDbFlag = "true";
                    }
                }
                UserIsLoggedIn(bool.Parse(duplicateUser[0]), duplicateUser[1], duplicateUser[2], duplicateUser[3], duplicateUser[4], duplicateUser[5]);
            }
            else if (Request.QueryString["InternalSSO"] != null)
            {
                FetchUserSocialDetail("InternalSSO", Request.QueryString["InternalSSO"].ToString());
            }
            else
            {
                //if (ConfigurationManager.AppSettings["EnableAxpertConfiguration"] != null && ConfigurationManager.AppSettings["EnableAxpertConfiguration"].ToString() == "true")
                //{
                //    axpertConfig.Visible = true;
                //}
                if (Session["duplicateUser"] != null)
                {
                    Session["duplicateUser"] = null;
                    Session["loggedUserDetails"] = null;
                }
                if (Session["Project"] != null && Session["Project"].ToString() != string.Empty && Session["username"] != null && Session["username"].ToString() != string.Empty)
                {
                    if (util.CheckLoggedUserDetails(Session["Project"].ToString(), Session.SessionID, Session["username"].ToString()) == true)
                    {
                        //ASB.WebService wsObj = new ASB.WebService();
                        //wsObj.SignOut();
                        hdnPrevTab.Value = Session["Project"].ToString() + "~" + Session.SessionID + "~" + Session["username"].ToString();
                    }
                }

                if (ConfigurationManager.AppSettings["HomeSessExpriesUrl"] != null & ConfigurationManager.AppSettings["HomeSessExpriesUrl"].ToString() != "" & Session["AxCloudDB"] != null)
                {
                    string url;
                    Session["AxCloudDB"] = null;
                    url = ConfigurationManager.AppSettings["HomeSessExpriesUrl"];
                    Response.Redirect(url);
                }

                if (Request.QueryString["hybridGUID"] != null)
                    hybridGUID = Request.QueryString["hybridGUID"].ToString();
                else
                    hybridGUID = string.Empty;

                SetAxpertLogo();

                //IsLicExist();

                if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
                    axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();

                //if (ConfigurationManager.AppSettings["staysignin"] != null && ConfigurationManager.AppSettings["staysignin"].ToString() == "true")
                //    axstaysignin.Visible = true;
                //else
                //    axstaysignin.Visible = false;
                if (Session["Project"] != null && Session["Project"].ToString() != string.Empty && Session["username"] != null && Session["username"].ToString() != string.Empty)
                {
                    //Donothing
                }
                else
                {
                    if (Session["Project"] != null)
                        Session["Project"] = null;
                    if (Session["queryProj"] != null)
                        Session["queryProj"] = null;
                }

                if (ConfigurationManager.AppSettings["proj"] != null && ConfigurationManager.AppSettings["proj"].ToString() != string.Empty)
                {
                    Session["Project"] = proj = ConfigurationManager.AppSettings["proj"].ToString();
                    hdnAxProjs.Value = proj;
                    selectProj.Style.Add("display", "none");
                    axSelectProj.Value = proj;
                    EnableCaptcha(proj);
                    EnableSingleSignIn(proj);
                }
                else
                {
                    string dProj = string.Empty;
                    string queryProj = Request.QueryString.ToString();
                    if (queryProj != string.Empty && !queryProj.Contains("&") && !queryProj.Contains("="))
                        dProj = queryProj;
                    else if (queryProj != string.Empty && (queryProj.Contains("&") && !queryProj.Split('&')[0].Contains("=")))
                        dProj = queryProj.Split('&')[0];
                    //else
                    //{
                    //    string subDomain = HttpContext.Current.Request.ApplicationPath;
                    //    string urlDomain = HttpContext.Current.Request.Url.Host;
                    //    if (subDomain != "/")
                    //        dProj = subDomain.Split('/').Last();
                    //    else if (urlDomain != string.Empty && urlDomain.ToLower() != "localhost")
                    //        dProj = urlDomain;
                    //}
                    if (dProj != string.Empty)
                    {
                        GetWebSiteProjectDetails(dProj);
                        util.GetAxIniFileKeys(dProj);
                        hdnKeepMeSigninFlag.Value = util.GetConfigAttrValue(dProj, "AxStaySignIn");
                        EnableCaptcha(dProj);
                        EnableSingleSignIn(dProj);
                    }
                    else
                        GetProjectDetails();
                }

                if (language != string.Empty)
                {
                    string[] _language = language.Split(',');
                    language = _language[0];
                    Session["AxLanguages"] = language;
                    isUserLang = language;
                    hdnLangs.Value = language;
                    //axLangFld.Style.Add("display", "none");
                }
                else if (proj != string.Empty)
                {
                    language = LoadLanguages();
                    if (language == string.Empty)
                        isUserLang = "";
                    else
                        isUserLang = language;
                    StringBuilder axLangs = new StringBuilder();
                    if ((string.IsNullOrEmpty(language)))
                        axLangs.Append("ENGLISH");
                    else
                    {
                        var strLang = language.Split(',');
                        if (strLang.Length > 1 && strLang[1].ToString() != "")
                            axLangs.Append(language);
                    }
                    hdnLangs.Value = axLangs.ToString();
                }

                string copyRightTxt = string.Empty;
                if (proj != string.Empty)
                {
                    copyRightTxt = util.GetConfigAttrValue(proj, "AxCopyRightText", language);
                    if (copyRightTxt == string.Empty)
                        isPowerBy = string.Empty;
                    else
                        isPowerBy = "true";
                    copyRightTxt = copyRightTxt.Replace("#br#", "<br/>");
                    if (copyRightTxt != string.Empty)
                        dvCopyRight.InnerText = copyRightTxt;
                }
                RenderLandingPage();
                //if (ConfigurationManager.AppSettings["ssoredirecturl"] != null && ConfigurationManager.AppSettings["ssoredirecturl"].ToString() != string.Empty)
                //{
                //    ssoredirecturl = ConfigurationManager.AppSettings["ssoredirecturl"].ToString();
                //}
                //if (ConfigurationManager.AppSettings["ssologin"] != null && ConfigurationManager.AppSettings["ssologin"].ToString() != string.Empty)
                //{
                //    string[] ssoclientKey = null;
                //    if (ConfigurationManager.AppSettings["ssoclientKey"] != null && ConfigurationManager.AppSettings["ssoclientKey"].ToString() != string.Empty)
                //    {
                //        string ssoclientKeys = ConfigurationManager.AppSettings["ssoclientKey"].ToString();
                //        ssoclientKey = ssoclientKeys.Split(',');
                //    }
                //    string[] ssoclientsecretKey = null;
                //    if (ConfigurationManager.AppSettings["ssoclientsecretKey"] != null && ConfigurationManager.AppSettings["ssoclientsecretKey"].ToString() != string.Empty)
                //    {
                //        string ssoclientsecretKeys = ConfigurationManager.AppSettings["ssoclientsecretKey"].ToString();
                //        ssoclientsecretKey = ssoclientsecretKeys.Split(',');
                //    }
                //    string ssologin = ConfigurationManager.AppSettings["ssologin"].ToString();
                //    string[] ssologinAcc = ssologin.Split(',');

                //    for (int i = 0; i < ssologinAcc.Count(); i++)
                //    {
                //        if (ssologinAcc[i] == "office365")
                //        {
                //            Office365Btn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //            if (ssoclientKey != null && ssoclientKey[i] != null)
                //                office365clientKey = ssoclientKey[i];
                //            if (ssoclientsecretKey != null && ssoclientsecretKey[i] != null)
                //                office365secretKey = ssoclientsecretKey[i];

                //            if (ConfigurationManager.AppSettings["ssoOptionWindow"] != null && ConfigurationManager.AppSettings["ssoOptionWindow"].ToString() == "onlysso")
                //                onlyssoKey = "office365";
                //        }
                //        else if (ssologinAcc[i] == "okta")
                //        {
                //            OktaBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //            if (ssoclientKey != null && ssoclientKey[i] != null)
                //                oktaclientKey = ssoclientKey[i];
                //            if (ssoclientsecretKey != null && ssoclientsecretKey[i] != null)
                //                oktasecretKey = ssoclientsecretKey[i];
                //            if (ConfigurationManager.AppSettings["ssooktadomain"] != null && ConfigurationManager.AppSettings["ssooktadomain"].ToString() != string.Empty)
                //                oktadomain = ConfigurationManager.AppSettings["ssooktadomain"].ToString();
                //        }
                //        else if (ssologinAcc[i] == "google")
                //        {
                //            GoogleBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //            if (ssoclientKey != null && ssoclientKey[i] != null)
                //                googleclientKey = ssoclientKey[i];
                //            if (ssoclientsecretKey != null && ssoclientsecretKey[i] != null)
                //                googlesecretKey = ssoclientsecretKey[i];
                //        }
                //        else if (ssologinAcc[i] == "facebook")
                //        {
                //            FacebookBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //            if (ssoclientKey != null && ssoclientKey[i] != null)
                //                fbclientKey = ssoclientKey[i];
                //            if (ssoclientsecretKey != null && ssoclientsecretKey[i] != null)
                //                fbsecretKey = ssoclientsecretKey[i];
                //        }
                //        else if (ssologinAcc[i] == "openid")
                //        {
                //            OpenIdBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //            if (ssoclientKey != null && ssoclientKey[i] != null)
                //                openIdclientKey = ssoclientKey[i];
                //            if (ssoclientsecretKey != null && ssoclientsecretKey[i] != null)
                //                openIdsecretKey = ssoclientsecretKey[i];
                //        }
                //        else if (ssologinAcc[i] == "windows")
                //        {
                //            WindowsBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //        }
                //        else if (ssologinAcc[i] == "saml")
                //        {
                //            SamlBtn.Visible = true;
                //            divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                //        }
                //    }
                //}
                if (Session["Project"] != null)
                    SSOButtonsEnable(Session["Project"].ToString());

                if (Request.QueryString["isforgot"] != null && Request.QueryString["isforgot"].ToString() == "true")
                {
                    onlyssoKey = "";
                }

                if (Request.QueryString["deviceid"] != null)
                {
                    string projName = string.Empty;
                    if (Request.QueryString["projname"] != null)
                        projName = Request.QueryString["projname"].ToString();
                    hybridDeviceId = Request.QueryString["deviceid"].ToString();
                    HybridAppKeepSigninDetails(hybridDeviceId, projName);
                    if (Request.QueryString["type"] != null && Request.QueryString["name"] != null)
                        hybridDefaultPage = Request.QueryString["type"].ToString() + "^" + Request.QueryString["name"].ToString();
                    else
                        hybridDefaultPage = string.Empty;
                }
                else
                {
                    hybridDeviceId = string.Empty;
                    hybridDefaultPage = string.Empty;
                }
                string kmsin = "true";
                if (Request.QueryString["keepmesignin"] != null)
                    kmsin = Request.QueryString["keepmesignin"];
                if (hybridDeviceId == string.Empty && (kmsin == "" || kmsin == "true"))
                    KeepMeAutoLoginWeb = "true";
                if (Session["Project"] != null && Session["Project"].ToString() != string.Empty && Session["username"] != null && Session["username"].ToString() != string.Empty)
                {
                    //Donothing
                }
                else
                {
                    try
                    {
                        var lstAutKeys = HttpContext.Current.Session.Keys.Cast<string>().Where(x => x.StartsWith("AxStrConfig-")).ToList();
                        if (lstAutKeys.Count > 0)
                        {
                            foreach (string _key in lstAutKeys)
                                HttpContext.Current.Session.Remove(_key);
                        }
                    }
                    catch (Exception ex) { }
                    Session.Remove("LoginWith");
                }
            }
            //StartTime = DateTime.Now.ToString();//.ToString("dd-MM-yyyy HH:mm:ss.fff");
            hdnSrtforLogin.Value = DateTime.Now.ToString();
        }
        else
        {
            checkSecurityVal(browserElapsTime.Value);
            checkSecurityVal(hdnSrtforLogin.Value);
            string browserElapstm = browserElapsTime.Value;
            requestProcess_logtime += ObjExecTr.WireElapsTime(browserElapstm, hdnSrtforLogin.Value);
            isPostback = "true";
            panelSignin.Visible = false;
        }
        AddCustomLinks();
    }

    protected void EnableCaptcha(string _proj)
    {
        try
        {
            if (Session["captchaenabledFlag"] != null && Session["captchaenabledFlag"].ToString() == "false")
            {
                util.GetAxIniFileKeys(_proj);
                string captcha = util.GetAllSettings(_proj, Constants.AXPCAPTCHA_CONN_KEY);
                if (captcha != "" && captcha != "nooptions")
                {
                    JObject captchaJson = JObject.Parse(captcha);
                    if (captchaJson["CaptchaEnabled"] != null && captchaJson["CaptchaEnabled"].ToString() == "true")
                    {
                        HttpContext.Current.Session["captchaenabledFlag"] = "true";
                        pnlCaptcha.Visible = true;
                        DynamicCaptcha.CodeLength = Convert.ToInt32(captchaJson["CaptchaLength"].ToString());
                        DynamicCaptcha.CodeStyle = (BotDetect.CodeStyle)Enum.Parse(typeof(BotDetect.CodeStyle), captchaJson["CaptchaStyle"].ToString(), true);
                    }
                    else
                    {
                        pnlCaptcha.Visible = false;
                        HttpContext.Current.Session["captchaenabledFlag"] = "false";
                        HttpContext.Current.Session.Remove("CaptchaEnabled");
                        HttpContext.Current.Session.Remove("CaptchaLength");
                        HttpContext.Current.Session.Remove("CaptchaStyle");
                    }
                }
                else
                {
                    pnlCaptcha.Visible = false;
                    HttpContext.Current.Session["captchaenabledFlag"] = "false";
                    HttpContext.Current.Session.Remove("CaptchaEnabled");
                    HttpContext.Current.Session.Remove("CaptchaLength");
                    HttpContext.Current.Session.Remove("CaptchaStyle");
                }
            }
        }
        catch (Exception ex) { }
    }
    public string ConvertXmlPublicKeyToPem(string xml)
    {
        var rsa = new RSACryptoServiceProvider();
        rsa.FromXmlString(xml);
        var parameters = rsa.ExportParameters(false);

        var keyParam = new RsaKeyParameters(
            false, // isPrivate = false
            new BigInteger(1, parameters.Modulus),
            new BigInteger(1, parameters.Exponent)
        );

        using (var sw = new StringWriter())
        {
            var pemWriter = new PemWriter(sw);
            pemWriter.WriteObject(keyParam); // <-- This gives PKCS#8
            pemWriter.Writer.Flush();
            return sw.ToString(); // This can be safely embedded in JS
        }
    }
    public static string DecryptWithAesBase64(string base64Cipher, byte[] keyBytes)
    {
        try
        {
            var cipherBytes = Convert.FromBase64String(base64Cipher);

            using (var aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                byte[] iv = cipherBytes.Take(16).ToArray(); // First 16 bytes = IV
                byte[] actualCipher = cipherBytes.Skip(16).ToArray();

                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                {
                    var decryptedBytes = decryptor.TransformFinalBlock(actualCipher, 0, actualCipher.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }
        catch (Exception)
        {
            throw new Exception("Could not process the request. Please try again.");
        }
    }
    protected void checkSecurityVal(string _curValue)
    {
        try
        {
            if (Util.Util.ContainsXSS(_curValue))
            {
                try
                {
                    Response.Redirect(Constants.LOGINPAGE, true);
                }
                catch (ThreadAbortException ex)
                {
                    Thread.ResetAbort();
                }
            }
        }
        catch (Exception ex)
        {
            try
            {
                Response.Redirect(Constants.LOGINPAGE, true);
            }
            catch (ThreadAbortException tex)
            {
                Thread.ResetAbort();
            }
        }
    }

    private void EnableSingleSignIn(string project)
    {
        hdnSingleSignIn.Value = IsSingleSignInEnabled(util, project) ? "true" : "false";
    }

    private static bool IsSingleSignInEnabled(Util.Util settingsUtil, string project)
    {
        if (string.IsNullOrEmpty(project))
            return false;

        settingsUtil.GetAxIniFileKeys(project);
        string singleSignIn = settingsUtil.GetAllSettings(project, Constants.AXPSINGLESIGNIN_CONN_KEY);
        if (string.IsNullOrEmpty(singleSignIn) || singleSignIn == "nooptions")
            return false;

        JObject singleSignInJson = JObject.Parse(singleSignIn);
        return singleSignInJson["SingleSignIn"] != null &&
            string.Equals(singleSignInJson["SingleSignIn"].ToString(), "true", StringComparison.OrdinalIgnoreCase);
    }

    private static string DecryptLoginDetailsPayload(string encryptedPayload)
    {
        string privateKey = HttpContext.Current.Session["loginPrivateKey-" + HttpContext.Current.Session.SessionID] as string;
        if (string.IsNullOrEmpty(privateKey) || string.IsNullOrWhiteSpace(encryptedPayload) ||
            encryptedPayload.Length > 8192)
            throw new SecurityException("Invalid username payload.");

        JObject payload = JObject.Parse(encryptedPayload);
        JToken encryptedKeyToken = payload["key"];
        JToken encryptedDataToken = payload["data"];
        if (encryptedKeyToken == null || encryptedDataToken == null)
            throw new SecurityException("Invalid username payload.");

        using (RSA rsa = RSA.Create())
        {
            rsa.FromXmlString(privateKey);
            byte[] encryptedKeyBytes = Convert.FromBase64String(encryptedKeyToken.ToString());
            byte[] decryptedKeyBytes = rsa.Decrypt(encryptedKeyBytes, RSAEncryptionPadding.Pkcs1);
            string aesKeyBase64 = Encoding.UTF8.GetString(decryptedKeyBytes);
            byte[] keyBytes = Convert.FromBase64String(aesKeyBase64);
            return DecryptWithAesBase64(encryptedDataToken.ToString(), keyBytes);
        }
    }

    protected void SSOButtonsEnable(string _strProj)
    {
        try
        {
            if (_strProj != string.Empty)
            {
                //FDR fdrObj = new FDR(_strProj);
                //string SSOJsoncontent = fdrObj.StringFromRedis(Constants.AXSSO_CONN_KEY, _strProj);
                string SSOJsoncontent = string.Empty;
                if (_jsoncontents != null && _jsoncontents.ContainsKey(Constants.AXSSO_CONN_KEY))
                    SSOJsoncontent = _jsoncontents[Constants.AXSSO_CONN_KEY];
                else
                {
                    SSOJsoncontent = util.GetAllSettings(_strProj, Constants.AXSSO_CONN_KEY);
                }
                if (SSOJsoncontent == string.Empty)
                {
                    string ScriptsPath = HttpContext.Current.Application["ScriptsPath"].ToString();
                    FileInfo fi = new FileInfo(ScriptsPath + "\\AppSettings.ini");
                    if (fi.Exists)
                    {
                        string scriptsPathAxFile = ScriptsPath + "\\AppSettings.ini";
                        string filePatharm = @" " + scriptsPathAxFile + "";
                        string existingJsonAxFile = File.ReadAllText(filePatharm);
                        JObject jsonAxFile = JObject.Parse(existingJsonAxFile);
                        if (jsonAxFile["appsettings"] != null && jsonAxFile["appsettings"][_strProj] != null && jsonAxFile["appsettings"][_strProj]["SSO"] != null)
                        {
                            SSOJsoncontent = jsonAxFile["appsettings"][_strProj]["SSO"].ToString();
                            enableSSOBtnsKeys(SSOJsoncontent);

                            //FDW fdwObj = FDW.Instance;
                            FDW fdwObj = new FDW(_strProj);
                            //fdwObj.SaveInRedisServer(Constants.AXSSO_CONN_KEY, SSOJsoncontent, Constants.AXSSO_CONN_KEY, _strProj);
                            fdwObj.HashSetKeyWithSchema(Constants.AX_COMMON_APPSETTING_KEY, Constants.AXSSO_CONN_KEY, SSOJsoncontent, _strProj);
                        }
                        else
                        {
                            //FDW fdwObj = FDW.Instance;
                            FDW fdwObj = new FDW(_strProj);
                            //fdwObj.SaveInRedisServer(Constants.AXSSO_CONN_KEY, "nossoconnection", Constants.AXSSO_CONN_KEY, _strProj);
                            fdwObj.HashSetKeyWithSchema(Constants.AX_COMMON_APPSETTING_KEY, Constants.AXSSO_CONN_KEY, "nossoconnection", _strProj);
                        }
                    }
                    else
                    {
                        //FDW fdwObj = FDW.Instance;
                        FDW fdwObj = new FDW(_strProj);
                        //fdwObj.SaveInRedisServer(Constants.AXSSO_CONN_KEY, "nossoconnection", Constants.AXSSO_CONN_KEY, _strProj);
                        fdwObj.HashSetKeyWithSchema(Constants.AX_COMMON_APPSETTING_KEY, Constants.AXSSO_CONN_KEY, "nossoconnection", _strProj);
                    }
                }
                else if (SSOJsoncontent != "nossoconnection")
                {
                    enableSSOBtnsKeys(SSOJsoncontent);
                }
            }
        }
        catch (Exception ex)
        {
            LogFile.Log logobj = new LogFile.Log();
            logobj.CreateLog("Exception in GetAxConfigFileServer - util.cs-" + ex.Message, HttpContext.Current.Session["nsessionid"].ToString(), "GetAxConfigFileServer", "new");
        }
    }
    protected void enableSSOBtnsKeys(string SSOJsoncontent)
    {
        JObject config = JObject.Parse(SSOJsoncontent);
        foreach (var section in config)
        {
            if (section.Key == "windows")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                WindowsBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "ssoWinDomain":
                                Session["windDomain"] = property.Value.ToString();
                                break; ;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "windows" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "saml")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                SamlBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "SamlPartnerIdP":
                                Session["SamlPartnerIdP"] = property.Value.ToString();
                                break;
                            case "SamlIdentifier":
                                Session["SamlIdentifier"] = property.Value.ToString();
                                break;
                            case "SamlCertificate":
                                Session["SamlCertificate"] = property.Value.ToString();
                                break;
                            case "SamlRedirectUrl":
                                ssoredirecturl = property.Value.ToString();
                                Session["SamlRedirectUrl"] = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "saml" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "office365")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                Office365Btn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "of365clientkey":
                                office365clientKey = property.Value.ToString();
                                break;
                            case "of365secretkey":
                                office365secretKey = property.Value.ToString();
                                break;
                            case "of365redirecturl":
                                ssoredirecturl = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "office365" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "okta")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                OktaBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "oktaclientkey":
                                oktaclientKey = property.Value.ToString();
                                break;
                            case "oktasecretkey":
                                oktasecretKey = property.Value.ToString();
                                break;
                            case "oktadomain":
                                oktadomain = property.Value.ToString();
                                break;
                            case "oktaredirecturl":
                                ssoredirecturl = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "okta" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "google")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                GoogleBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "googleclientkey":
                                googleclientKey = property.Value.ToString();
                                break;
                            case "googlesecretkey":
                                googlesecretKey = property.Value.ToString();
                                break;
                            case "googleredirecturl":
                                ssoredirecturl = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "google" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "facebook")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                FacebookBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "fbclientkey":
                                fbclientKey = property.Value.ToString();
                                break;
                            case "fbsecretkey":
                                fbsecretKey = property.Value.ToString();
                                break;
                            case "fbredirecturl":
                                ssoredirecturl = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "facebook" : "";
                                break;
                        }
                    }
                }
            }
            else if (section.Key == "openid")
            {
                JObject sectionObject = section.Value as JObject;
                if (sectionObject != null)
                {
                    foreach (JProperty property in sectionObject.Properties())
                    {
                        switch (property.Name)
                        {
                            case "ssoType":
                                OpenIdBtn.Visible = true;
                                divsso.Attributes["class"] = divsso.Attributes["class"].Replace("d-none", "").Trim();
                                break;
                            case "openidclientkey":
                                openIdclientKey = property.Value.ToString();
                                break;
                            case "openidsecretkey":
                                openIdsecretKey = property.Value.ToString();
                                break;
                            case "openiddomain":
                                Session["openiddomain"] = property.Value.ToString();
                                break;
                            case "openidredirecturl":
                                ssoredirecturl = property.Value.ToString();
                                break;
                            case "onlysso":
                                if (onlyssoKey == "")
                                    onlyssoKey = property.Value.ToString() == "true" ? "openid" : "";
                                break;
                        }
                    }
                }
            }
        }
    }
    protected void SetAxpertLogo()
    {

        main_body.Attributes.Add("Dir", direction);
        string folderPath = Server.MapPath("~/images/Custom");
        DirectoryInfo di = new DirectoryInfo(folderPath);
        FileInfo[] diFileinfo = di.GetFiles();
        var customlogoexist = "False";
        //foreach (var drfile in diFileinfo)
        //{
        //    if (drfile.Length > 0 && drfile.Name.Contains("homelogo_mob"))
        //    {
        //        strFileinfo = drfile.Name;
        //        break;
        //    }
        //}

        //foreach (var drfile in diFileinfo)
        //{
        //    if (drfile.Length > 0 && drfile.Name.Contains("homelogo"))
        //    {
        //        if (drfile.Name.Contains("mp4"))
        //        {
        //            main_body.Attributes.CssStyle.Add("background", "");
        //            bgvid.Attributes.CssStyle.Add("display", "block");
        //            bgvidsource.Attributes.Add("src", "./../images/Custom/homelogo.mp4?v=" + DateTime.Now.ToString("yyyyMMddHHmmss") + "");
        //            customlogoexist = "True";
        //            break;
        //        }
        //        else
        //        {
        //            main_body.Attributes.CssStyle.Add("background", "url(./../images/Custom/" + drfile.Name + "?v=" + DateTime.Now.ToString("yyyyMMddHHmmss") + ") no-repeat center center fixed !important ");
        //            main_body.Attributes.CssStyle.Add("background-size", "cover !important");
        //            main_body.Attributes.CssStyle.Add("height", "100vh !important");
        //            customlogoexist = "True";
        //            break;
        //        }
        //    }
        //}
        if (customlogoexist == "False")
        {
            main_body.Attributes.CssStyle.Add("background", "url(./../AxpImages/login-img.png)");
            main_body.Attributes.CssStyle.Add("background-repeat", "no-repeat");
            main_body.Attributes.CssStyle.Add("background-attachment", "fixed");
            main_body.Attributes.CssStyle.Add("background-position", "bottom");
            main_body.Attributes.CssStyle.Add("background-size", "cover !important");
        }
    }

    private string LoadLanguages()
    {
        string language = string.Empty;
        if (ConfigurationManager.AppSettings["proj"] != null && ConfigurationManager.AppSettings["proj"] != string.Empty)
        {
            string proj = ConfigurationManager.AppSettings["proj"].ToString();
            language = util.GetConfigAttrValue(proj, "AxLanguages");
        }
        return language;
    }

    private void AddCustomLinks()
    {
        Custom cusObj = Custom.Instance;
        for (int i = 0; i <= cusObj.jsPageName.Count - 1; i++)
        {
            string fileName = string.Empty;

            if (cusObj.jsPageName[i].ToString() == "Signin.aspx")
            {
                fileName = cusObj.jsPageFiles[i].ToString();
                FileInfo filtcustom = new FileInfo(HttpContext.Current.Server.MapPath("~/" + (proj != string.Empty ? proj + "/" : "") + fileName));
                if (filtcustom.Exists)
                {
                    HtmlGenericControl js = new HtmlGenericControl("script");
                    js.Attributes["type"] = "text/javascript";
                    string path = "../" + (proj != string.Empty ? proj + "/" : "") + fileName + "?v=" + filtcustom.LastWriteTime.ToString("MMddyyyyHHmmss");
                    js.Attributes["src"] = path;
                    js.Attributes["src"] = path;
                    ScriptManager1.Controls.Add(js);
                }
            }
        }

        for (int j = 0; j <= cusObj.cssPageName.Count - 1; j++)
        {
            string fileName = string.Empty;

            if (cusObj.cssPageName[j].ToString() == "Signin.aspx")
            {
                fileName = cusObj.cssPageFiles[j].ToString();
                FileInfo filtcsscustom = new FileInfo(HttpContext.Current.Server.MapPath("~/" + (proj != string.Empty ? proj + "/" : "") + fileName));
                if (filtcsscustom.Exists)
                {
                    HtmlGenericControl css = new HtmlGenericControl("link");
                    css.Attributes["type"] = "text/css";
                    css.Attributes["rel"] = "stylesheet";
                    string path = "../" + (proj != string.Empty ? proj + "/" : "") + fileName + "?v=" + filtcsscustom.LastWriteTime.ToString("MMddyyyyHHmmss");
                    css.Attributes["href"] = path;
                    ScriptManager1.Controls.Add(css);
                }
            }
        }
    }

    private void GetProjectDetails()
    {
        axProjs = util.CheckForAvailableProjects();
        if (axProjs != string.Empty)
        {
            hdnAxProjs.Value = axProjs;
            var isProjValid = util.IsProjectValid(axProjs);
            if (!isProjValid)
            {
                try
                {
                    Response.Redirect(Constants.LOGINPAGE, true);
                }
                catch (ThreadAbortException)
                {
                    ​​Thread.ResetAbort();
                }
            }
            else
            {
                string _tProj = axProjs;
                _tProj = _tProj.Replace("Select Project,", "");
                if (_tProj != "" && _tProj.IndexOf(',') == -1)
                {
                    GetWebSiteProjectDetails(_tProj);
                    util.GetAxIniFileKeys(_tProj);
                    hdnKeepMeSigninFlag.Value = util.GetConfigAttrValue(_tProj, "AxStaySignIn");
                    EnableCaptcha(_tProj);
                    EnableSingleSignIn(_tProj);
                }
            }
        }
        else
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "showAlertDialog(\"error\", \"Connection details not available.\");", true);
    }

    private void GetWebSiteProjectDetails(string dproject)
    {
        axProjs = util.CheckForAvailableProjects();
        if (axProjs != string.Empty)
        {
            var dsproj = axProjs.Split(',').AsEnumerable().Where(x => x.ToLower() == dproject.ToLower()).ToList();
            if (dsproj.Count() > 0)
            {
                axProjs = dsproj[0];
                var isProjValid = util.IsProjectValid(axProjs);
                if (!isProjValid)
                {
                    try
                    {
                        Response.Redirect(Constants.LOGINPAGE, true);
                    }
                    catch (ThreadAbortException ex)
                    {​​​​​
                      Thread.ResetAbort();
                    }​​​​​
                }
                else
                {
                    Session["Project"] = axProjs;
                    hdnAxProjs.Value = axProjs;
                    selectProj.Style.Add("display", "none");
                    axSelectProj.Value = axProjs;
                    Session["queryProj"] = axProjs;
                    proj = axProjs;
                }
            }
            else
            {
                hdnAxProjs.Value = axProjs;
                var isProjValid = util.IsProjectValid(axProjs);
                if (!isProjValid)
                {
                    try
                    {
                        Response.Redirect(Constants.LOGINPAGE, true);
                    }
                    catch (ThreadAbortException ex)
                    {​​​​​
                      Thread.ResetAbort();
                    }​​​​​
                }
            }
        }
        else
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "showAlertDialog(\"error\", \"Connection details not available.\");", true);
    }

    private void GetSocialCredentials(String provider)
    {
        ISSO ssoObject = SSO.ObjectHelper(provider);
        Session["LoginWith"] = provider;
        checkSecurityVal(hdnProjLang.Value);
        checkSecurityVal(hdnProjName.Value);
        if (proj == string.Empty)
            Session["Project"] = hdnProjName.Value;
        Session["AxLanguages"] = hdnProjLang.Value;
        if (provider == "google")
        {
            ssoObject.clientID = googleclientKey;
            ssoObject.clientSecret = googlesecretKey;
            ssoObject.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
        }
        else if (provider == "facebook")
        {
            ssoObject.clientID = fbclientKey;
            ssoObject.clientSecret = fbsecretKey;
            ssoObject.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
        }
        else if (provider == "openid")
        {
            ssoObject.clientID = openIdclientKey;
            ssoObject.clientSecret = openIdsecretKey;
            ssoObject.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
        }
        Response.Redirect(ssoObject.GetRequestURL());
    }

    private void FetchUserSocialDetail(String provider, string SSOIdUser = "")
    {
        try
        {
            if (provider == "google")
            {
                var url = Request.Url.Query;
                if (!string.IsNullOrEmpty(url))
                {
                    string queryString = url.ToString();
                    string[] words = queryString.Split('=');
                    string code = words[1];
                    if (!string.IsNullOrEmpty(code))
                    {
                        Google.Request request = new Google.Request();
                        request.clientID = googleclientKey;
                        request.clientSecret = googlesecretKey;
                        request.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
                        string parameters = request.GetParameters(code);
                        string response = MakeWebRequest("https://accounts.google.com/o/oauth2/token", "POST", "application/x-www-form-urlencoded", parameters);
                        Google.Token tokenInfo = new JavaScriptSerializer().Deserialize<Google.Token>(response);

                        if (tokenInfo != null)
                        {
                            if (!string.IsNullOrEmpty(tokenInfo.access_token))
                            {
                                var googleInfo = MakeWebRequest("https://www.googleapis.com/oauth2/v1/userinfo?access_token=" + tokenInfo.access_token, "GET");
                                Google.Info profile = new JavaScriptSerializer().Deserialize<Google.Info>(googleInfo);
                                if (Session["Project"] != null && Session["Project"].ToString() != "")
                                    Session["queryProj"] = Session["Project"].ToString();
                                CallLoginService(true, profile.email, hdnPuser.Value, Session["Project"].ToString(), Session["AxLanguages"].ToString(), profile.id);// tokenInfo.access_token);
                            }
                        }
                    }
                }
                Session.Remove("LoginWith");
            }
            else if (provider == "facebook")
            {
                if (Request["code"] != null)
                {
                    Facebook.Request request = new Facebook.Request();
                    request.clientID = fbclientKey;
                    request.clientSecret = fbsecretKey;
                    request.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
                    string url = request.GetParameters(Request["code"]);
                    string tokenResponse = MakeWebRequest(url, "GET");
                    var tokenInfo = new JavaScriptSerializer().Deserialize<Facebook.Token>(tokenResponse);
                    //var facebookInfoJson = MakeWebRequest(ConfigurationManager.AppSettings["FacebookAccessUrl"] + tokenInfo.access_token, "GET");
                    var facebookInfoJson = MakeWebRequest(request.AccessUrl + tokenInfo.access_token, "GET");
                    Facebook.Info objUser = new JavaScriptSerializer().Deserialize<Facebook.Info>(facebookInfoJson);
                    if (Session["Project"] != null && Session["Project"].ToString() != "")
                        Session["queryProj"] = Session["Project"].ToString();
                    CallLoginService(true, objUser.email, hdnPuser.Value, Session["Project"].ToString(), Session["AxLanguages"].ToString(), tokenInfo.access_token);
                }
                Session.Remove("LoginWith");
            }
            else if (provider == "openid")
            {
                try
                {
                    if (Request["code"] != null)
                    {
                        string _thisKeys = GetSSOClientKeys("openid");
                        if (_thisKeys != "")
                        {
                            openIdclientKey = _thisKeys.Split('♦')[0];
                            openIdsecretKey = _thisKeys.Split('♦')[1];
                        }
                        OpenId.Request request = new OpenId.Request();
                        request.clientID = openIdclientKey;
                        request.clientSecret = openIdsecretKey;
                        request.redirectUrl = ssoredirecturl + "aspx/signin.aspx";
                        string parameters = request.GetParameters(Request["code"]);
                        string ssoopeniddomain = Session["openiddomain"].ToString();// ConfigurationManager.AppSettings["ssoopeniddomain"].ToString();
                        string tokenResponse = MakeWebRequest("https://" + ssoopeniddomain + "/token/", "POST", "application/x-www-form-urlencoded", parameters);
                        var tokenInfo = new JavaScriptSerializer().Deserialize<OpenId.Token>(tokenResponse);
                        string token = tokenInfo.id_token;
                        var handler = new JwtSecurityToken(token);
                        string _email = handler.Claims.First(c => c.Type == "upn").Value;
                        if (_email == string.Empty)
                            _email = handler.Claims.First(c => c.Type == "unique_name").Value;
                        string _sid = handler.Claims.First(c => c.Type == "sub").Value;
                        if (Session["Project"] != null && Session["Project"].ToString() != "")
                            Session["queryProj"] = Session["Project"].ToString();
                        CallLoginService(true, _email, "", Session["Project"].ToString(), Session["AxLanguages"].ToString(), _sid);
                    }
                }
                catch (Exception ex) { }
                Session.Remove("LoginWith");
            }
            else if (provider == "office365")
            {
                string officeDetail = SSOIdUser;
                if (officeDetail != string.Empty)
                {
                    string[] officeDetails = officeDetail.Split(new[] { "*$*" }, StringSplitOptions.None);
                    if (Session["Project"] == null)
                    {
                        string dProj = string.Empty;
                        string queryProj = Request.QueryString.ToString();
                        if (queryProj != string.Empty && !queryProj.Contains("&") && !queryProj.Contains("="))
                            dProj = queryProj;
                        else if (queryProj != string.Empty && (queryProj.Contains("&") && !queryProj.Split('&')[0].Contains("=")))
                            dProj = queryProj.Split('&')[0];
                        //else
                        //{
                        //    string subDomain = HttpContext.Current.Request.ApplicationPath;
                        //    string urlDomain = HttpContext.Current.Request.Url.Host;
                        //    if (subDomain != "/")
                        //        dProj = subDomain.Split('/').Last();
                        //    else if (urlDomain != string.Empty && urlDomain.ToLower() != "localhost")
                        //        dProj = urlDomain;
                        //}
                        if (dProj != string.Empty)
                            GetWebSiteProjectDetails(dProj);
                        else
                            GetProjectDetails();
                        if (Session["Project"] != null && Session["Project"].ToString() != "")
                        {
                            string _language = util.GetConfigAttrValue(Session["Project"].ToString(), "AxLanguages");
                            if (_language != string.Empty)
                            {
                                string[] _thislanguage = _language.Split(',');
                                _language = _thislanguage[0];
                                Session["AxLanguages"] = _language;
                            }
                        }
                    }

                    CallLoginService(true, officeDetails[1].ToString(), hdnPuser.Value, Session["Project"].ToString(), Session["AxLanguages"].ToString(), officeDetails[0].ToString());
                }
                Session.Remove("LoginWith");
            }
            else if (provider == "okta")
            {
                string officeDetail = SSOIdUser;
                if (officeDetail != string.Empty)
                {
                    string[] officeDetails = officeDetail.Split(new[] { "*$*" }, StringSplitOptions.None);
                    if (Session["Project"] != null && Session["Project"].ToString() != "")
                        Session["queryProj"] = Session["Project"].ToString();
                    CallLoginService(true, officeDetails[1].ToString(), hdnPuser.Value, Session["Project"].ToString(), Session["AxLanguages"].ToString(), officeDetails[0].ToString());
                }
                Session.Remove("LoginWith");
            }
            else if (provider == "saml")
            {
                try
                {
                    string qstr = util.encrtptDecryptAES(Request.QueryString["res"], false);
                    string[] resQstr = qstr.Split('&');
                    string samlDetail = string.Empty;
                    foreach (var resVar in resQstr)
                    {
                        string[] resStr = resVar.Split('=');
                        if (resStr[0] == "Project")
                        {
                            Session["Project"] = resStr[1];
                            Session["queryProj"] = resStr[1];
                        }
                        else if (resStr[0] == "AxLanguages")
                            Session["AxLanguages"] = resStr[1];
                        else if (resStr[0] == "isMobDevice")
                            isMobDevice = resStr[1];
                        else if (resStr[0] == "staySignIn")
                            staySignIn = resStr[1];
                        else if (resStr[0] == "code")
                            samlDetail = resStr[1];
                    }
                    if (samlDetail != string.Empty)
                    {
                        string[] samlDetails = samlDetail.Split(new[] { "*$*" }, StringSplitOptions.None);
                        CallLoginService(true, samlDetails[1].ToString(), hdnPuser.Value, Session["Project"].ToString(), Session["AxLanguages"].ToString(), samlDetails[0].ToString());
                    }
                }
                catch (Exception ex) { }
                Session.Remove("LoginWith");
            }
            else if (provider == "InternalSSO")
            {
                try
                {
                    string qstr = util.encrtptDecryptAES(Request.QueryString["InternalSSO"], false);
                    string[] resQstr = qstr.Split('&');
                    string interKey = string.Empty;
                    string uName = string.Empty;
                    foreach (var resVar in resQstr)
                    {
                        string[] resStr = resVar.Split('=');
                        if (resStr[0] == "proj")
                        {
                            Session["Project"] = resStr[1];
                            Session["queryProj"] = resStr[1];
                        }
                        else if (resStr[0] == "username")
                            uName = resStr[1];
                        else if (resStr[0] == "uKey")
                            interKey = resStr[1];
                        else if (resStr[0] == "lang")
                            Session["AxLanguages"] = resStr[1];
                    }
                    if (interKey != string.Empty && uName != string.Empty)
                    {
                        Session["LoginWith"] = "InternalSSO";
                        CallLoginService(true, uName, "", Session["Project"].ToString(), Session["AxLanguages"].ToString(), interKey);
                    }
                }
                catch (Exception ex) { }
                Session.Remove("LoginWith");
            }
        }
        catch (Exception ex)
        {
            Session.Remove("LoginWith");
            Response.Redirect("error.aspx");
        }
    }

    /// <summary>
    /// Calling 3rd party web apis. 
    /// </summary>
    /// <param name="destinationUrl"></param>
    /// <param name="methodName"></param>
    /// <param name="requestJSON"></param>
    /// <returns></returns>
    public string MakeWebRequest(string destinationUrl, string methodName, string contentType = "", string requestJSON = "")
    {
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(destinationUrl);
            request.Method = methodName;
            if (methodName == "POST")
            {
                byte[] bytes = System.Text.Encoding.ASCII.GetBytes(requestJSON);
                request.ContentType = contentType;
                request.ContentLength = bytes.Length;
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bytes, 0, bytes.Length);
                }
            }
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }

            return null;
        }
        catch (WebException webEx)
        {
            return webEx.Message;
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (ViewState["StopProcessing"] != null && (bool)ViewState["StopProcessing"])
            return;
        if (!RestoreSubmittedLogin())
            return;
        if (IsSingleSignInEnabled(util, hdnProjName.Value) &&
            (!(sender is Button) || ((Button)sender).ID != "btnSingleSignIn"))
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                "javascript:SetLoginErrorMsg('Invalid login request.');", true);
            return;
        }
        isMobDevice = hdnMobDevice.Value;
        hybridGUID = hdnHybridGUID.Value;
        hybridDeviceId = hdnHybridDeviceId.Value;
        timeZone = hdnTimeZone.Value;
        //if (signedin.Checked)
        //    staySignIn = "true";
        //else
        //    staySignIn = "false";
        staySignIn = hdnKeepMeSignin.Value;
        if (staySignIn == "")
            staySignIn = "false";
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        if (util.GetOTPSettings(hdnProjName.Value, "AxOTPAuth") == "true")
        {
            axOTPAuthFlag = "true";
            axOTPAuthCahrs = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthCahrs");
            axOTPAuthExpiry = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthExpiry");
            string _pwdAuth = "";
            if (HttpContext.Current.Session != null && HttpContext.Current.Session["PwdAuthLang-" + axUserName.Value] != null)
                _pwdAuth = HttpContext.Current.Session["PwdAuthLang-" + axUserName.Value].ToString();
            else
                _pwdAuth = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
            if (_pwdAuth != "")
            {
                string _otpAuthflag = _pwdAuth.Split('♣')[2];
                string _pwdAuthflag = _pwdAuth.Split('♣')[1];
                if (_otpAuthflag != string.Empty && _otpAuthflag.ToLower() == "t")
                    axOTPAuthDbFlag = "true";
                if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "t")
                    axPwbAuthDbFlag = "true";
            }
        }
        //UserIsLoggedIn(false, axUserName.Value, axPassword.Value, hdnProjName.Value, hdnProjLang.Value, staySignIn);
        checkSecurityVal(hdnProjName.Value);
        checkSecurityVal(hdnProjLang.Value);
        string password = isSingleSignInLogin ? singleSignInPassword : hdnPuser.Value;
        UserIsLoggedIn(false, axUserName.Value, password, hdnProjName.Value, hdnProjLang.Value, staySignIn);
    }

    protected bool UserIsLoggedIn(bool isSSO, string userName, string password, string project, string language, string signedIn)
    {
        bool isunlimited = false;
        if (ConfigurationManager.AppSettings["landingPageHTML"] != null && ConfigurationManager.AppSettings["landingPageHTML"].ToString() == "true")
        {
            string axInstance = util.CheckForAvailableProjects();
            if (axInstance != string.Empty)
            {
                var dsproj = axInstance.Split(',').AsEnumerable().Where(x => x.ToLower() == project.ToLower()).ToList();
                if (dsproj.Count() == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('Invalid Schema name.');", true);
                    return false;
                }
                else
                {
                    axProjs = dsproj[0];
                    var isProjValid = util.IsProjectValid(axProjs);
                    if (!isProjValid)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('Invalid Schema name.');", true);
                        return false;
                    }
                    else
                    {
                        Session["Project"] = axProjs;
                        hdnAxProjs.Value = axProjs;
                        selectProj.Style.Add("display", "none");
                        axSelectProj.Value = axProjs;
                        if (Session["queryProj"] != null)
                            Session["queryProj"] = axProjs;
                        project = axProjs;
                    }
                }
            }
        }
        try
        {
            if (Application["lstunlimited"] != null)
            {
                string lstunlimited = Application["lstunlimited"].ToString();
                var lstunlim = lstunlimited.Split(',').Where(x => x == project).ToList();
                if (lstunlim.Count > 0)
                {
                    isunlimited = true;
                }
            }
        }
        catch (Exception ex)
        {
            isunlimited = false;
        }
        if (isunlimited == false)
        {
            string existSid = string.Empty, existUser = string.Empty, existLic = string.Empty;
            existUser = userName;
            string checkValue = util.GetDupUserInfo(project, userName);
            if (checkValue != null && checkValue != "" && checkValue.IndexOf(existUser + "♦") != -1 && Session["loggedUserDetails"] == null)
            {
                Session["loggedUserDetails"] = checkValue;
                Session["duplicateUser"] = isSSO + "♦" + userName + "♦" + password + "♦" + project + "♦" + language + "♦" + signedIn;
                if (hybridDeviceId != string.Empty && Session["loggedUserDetails"] != null)
                {
                    HybridLogin(userName, project, checkValue);
                    CallLoginService(isSSO, userName, password, project, language);
                    return false;
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:CheckIsUserLogged();", true);
                    return true;
                }
            }
            else if (Session["loggedUserDetails"] != null)
            {
                if (Session["axApps"] == null || Session["axApps"].ToString() == "")
                {
                    util.GetAxApps(project);
                }
                existSid = Session["loggedUserDetails"].ToString().Split('♦')[1].Split('♣')[0];
                existLic = Session["loggedUserDetails"].ToString().Split('♣')[1];
                string Svrlic_redis = string.Empty;
                if (existLic == "limited")
                {
                    string redisLicDetails = GetServerLicDetails("true");
                    if (redisLicDetails != string.Empty && !redisLicDetails.StartsWith("error:"))
                        Svrlic_redis = redisLicDetails;
                    if (Svrlic_redis == string.Empty)
                    {
                        HttpContext.Current.Session["AxTrace"] = "true";
                        string result = string.Empty;
                        string _axApps = Session["axApps"].ToString();
                        string _axProps = HttpContext.Current.Application["axProps"].ToString();
                        string errorLog = logobj.CreateLog("Calling Signout ws", existSid, "Signout", "new");
                        if (errorLog != "")
                            errorLog = errorLog.Replace("\\", "\\\\");
                        _axApps = _axApps.Replace(@"\", "\\\\");
                        string signOutJson = "{\"logout\":{\"axpapp\":\"" + project + "\",\"username\":\"" + existUser + "\",\"sessionid\":\"" + existSid + "\"," + Svrlic_redis + " \"trace\":\"" + errorLog + "\"},\"axapps\":\"" + _axApps + "\",\"axprops\":\"" + _axProps + "\"}";
                        string clientIpAddress = string.Empty;
                        if (Session["clientIpAddress"] != null)
                            clientIpAddress = Session["clientIpAddress"].ToString();
                        result = ALCClient.CallALCClientLogout(existUser, signOutJson);
                        if (clientIpAddress != string.Empty)
                            Session["clientIpAddress"] = clientIpAddress;
                    }
                }
                CallLoginService(isSSO, userName, password, project, language);
                return false;
            }
            else
            {
                CallLoginService(isSSO, userName, password, project, language);
                return false;
            }
        }
        else
        {
            CallLoginService(isSSO, userName, password, project, language);
            return false;
        }
    }

    protected void HybridLogin(string existUser, string project, string loggedUserList)
    {
        string existSid = string.Empty, existLic = string.Empty;
        try
        {
            if (Session["axApps"] == null || Session["axApps"].ToString() == "")
            {
                util.GetAxApps(project);
            }
            existSid = Session["loggedUserDetails"].ToString().Split('♦')[1].Split('♣')[0];
            existLic = Session["loggedUserDetails"].ToString().Split('♣')[1];
            string Svrlic_redis = string.Empty;
            if (existLic == "limited")
            {
                string redisLicDetails = GetServerLicDetails("true");
                if (redisLicDetails != string.Empty && !redisLicDetails.StartsWith("error:"))
                    Svrlic_redis = redisLicDetails;
                if (Svrlic_redis == string.Empty)
                {
                    HttpContext.Current.Session["AxTrace"] = "true";
                    string result = string.Empty;
                    string _axApps = Session["axApps"].ToString();
                    string _axProps = HttpContext.Current.Application["axProps"].ToString();
                    string errorLog = logobj.CreateLog("Calling Signout ws", existSid, "Signout", "new");
                    if (errorLog != "")
                        errorLog = errorLog.Replace("\\", "\\\\");
                    _axApps = _axApps.Replace(@"\", "\\\\");
                    string signOutJson = "{\"logout\":{\"axpapp\":\"" + project + "\",\"username\":\"" + existUser + "\",\"sessionid\":\"" + existSid + "\"," + Svrlic_redis + " \"trace\":\"" + errorLog + "\"},\"axapps\":\"" + _axApps + "\",\"axprops\":\"" + _axProps + "\"}";
                    result = ALCClient.CallALCClientLogout(existUser, signOutJson);
                }
            }
        }
        catch (Exception ex) { }
    }

    private void CallLoginService(bool isSSO, string userName, string password, string project, string language, string ssoKey = "", string isotp = "", string _otpauthDb = "", string _pwdAut = "")
    {
        string redisLicDetails = GetServerLicDetails();
        if (redisLicDetails.StartsWith("error:"))
        {
            redisLicDetails = redisLicDetails.Replace("error:", "");
            string loginPath = Application["LoginPath"].ToString();
            //Response.Redirect(loginPath + "?lnmsg=" + redisLicDetails, false);
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + redisLicDetails + "');", true);
            return;
        }
        if (AxiProjectLogin == "true")
            Session["AxiProjectFirst"] = "true";
        string proj = project;
        string browserDetails = GetBrowserDetails();
        LoginHelper login = new LoginHelper(proj, browserDetails);
        login.user = userName;
        login.password = password;
        login.selectedLanguage = language;
        login.isSSO = isSSO;

        SecurityCrossScripting(isMobDevice, hybridGUID, hybridDeviceId, hybridDefaultPage, hdnBwsrid.Value);

        login.isMobile = isMobDevice;
        login.timeZone = timeZone;
        login.hybridGUID = hybridGUID;
        login.hybridDeviceId = hybridDeviceId;
        login.hybridDefaultPage = hybridDefaultPage;
        login.staySignedId = staySignIn;
        login.lic_redis = redisLicDetails;
        login.lastOpenPage = hdnLastOpenpage.Value;
        login.loggedBroserId = hdnBwsrid.Value;
        login.diffTime = GetDiffTime();
        login.clientLocale = GetClientLocale(login.diffTime);
        //login.IsAxi = AxiProjectLogin == "" ? "false" : AxiProjectLogin;
        //login.AxiInfoLogin = AxiInfoLogin;
        if (Session["AxiProjectFirst"] != null)
            Session.Remove("AxiProjectFirst");
        //login.axiPrimary = AxiIsPrimary;
        login.IsAxi = AxiLoginInfoKey;
        isotp = isotp == "" ? axOTPAuthFlag : isotp;
        _otpauthDb = _otpauthDb == "" ? axOTPAuthDbFlag : _otpauthDb;
        _pwdAut = _pwdAut == "" ? axPwbAuthDbFlag : _pwdAut;
        login.otpauth = isotp;
        string jsoncontents = string.Empty;
        if (isotp == "true")
        {
            if (_jsoncontents != null && _jsoncontents.ContainsKey(Constants.AXEMAILSMTP_CONN_KEY))
                jsoncontents = _jsoncontents[Constants.AXEMAILSMTP_CONN_KEY];
            else
            {
                jsoncontents = util.GetAllSettings(proj, Constants.AXEMAILSMTP_CONN_KEY);
            }
            if (jsoncontents != string.Empty && jsoncontents != "noemailsettings")
            {
                JObject _jsonAxEmail = JObject.Parse(jsoncontents);
                if (_jsonAxEmail["arm_url"] != null)
                    login.otpauth = "false";
            }
            else if (jsoncontents == string.Empty)
            {
                jsoncontents = util.GetAxEmailSettings(proj);
                if (jsoncontents != string.Empty && jsoncontents != "noemailsettings")
                {
                    JObject _jsonAxEmail = JObject.Parse(jsoncontents);
                    if (_jsonAxEmail["arm_url"] != null)
                        login.otpauth = "false";
                }
            }
        }
        login.otpAuthCahrs = axOTPAuthCahrs;
        login.otpAuthExpiry = axOTPAuthExpiry;
        if (isSSO)
        {
            switch (Session["LoginWith"].ToString())
            {
                case "google":
                    login.SsoName = "ga";
                    break;
                case "facebook":
                    login.SsoName = "fb";
                    break;
                case "office365":
                    login.SsoName = "of365";
                    break;
                case "okta":
                    login.SsoName = "ot";
                    break;
                case "windows":
                    login.SsoName = "windows";
                    break;
                case "saml":
                    login.SsoName = "saml";
                    break;
                case "InternalSSO":
                    login.SsoName = "InternalSSO";
                    break;
                case "openid":
                    login.SsoName = "openid";
                    break;
            }
            login.SSOType = login.SsoName;
            Session.Remove("LoginWith");
        }
        login.privateSsoToken = ssoKey;
        login.ExecTraceOn = ExecTraceOn;
        try
        {
            bool allowLogin = true;

            //if (IsPostBack && ConfigurationManager.AppSettings["enableCaptcha"] != null && ConfigurationManager.AppSettings["enableCaptcha"].ToString() == "true")
            //{
            //    allowLogin = DynamicCaptcha.Validate();
            //}


            if (allowLogin)
            {
                login.CallLoginService();
                requestProcess_logtime += login.result.Split('♠')[0];
                login.result = login.result.Split('♠')[1];
            }
            else
            {
                login.result = "<error><msg>Wrong Captcha, Please Try Again.</msg></error>";
            }

        }
        catch (Exception ex)
        {
            string strErrMsg = ex.Message;
            if (strErrMsg.ToLower().Contains("ora-"))
            {
                strErrMsg = "Error occurred(2). Please try again or contact administrator.";
            }
            else if (strErrMsg.Length > 50)
            {
                strErrMsg = strErrMsg.Substring(0, 50);
                strErrMsg += "...";
            }
            else
            {
                strErrMsg = ex.Message;
            }
        }
        finally
        { }

        if (login.result == string.Empty || login.result.StartsWith(Constants.ERROR) || login.result.Contains(Constants.ERROR) || login.result.EndsWith(Constants.ERRORCLOSE) || login.result.Contains(Constants.ERRORCLOSE))
        {
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.LoadXml(login.result);
            string msg = string.Empty;
            XmlNode errorNode = xmldoc.SelectSingleNode("/error");
            if (login.result.Contains("\n"))
                login.result = login.result.Replace("\n", "");

            foreach (XmlNode msgNode in errorNode)
            {
                if (msgNode.Name == "msg")
                {
                    msg = msgNode.InnerText;
                    break;
                }
            }

            if (msg == string.Empty && errorNode.InnerText != string.Empty)
                msg = errorNode.InnerText;
            if (msg != string.Empty && msg.Contains("\n"))
                msg = msg.Replace("\n", "").Replace("\r", "");
            string loginPath = Application["LoginPath"].ToString();
            string queryProj = string.Empty;
            if (Session["queryProj"] != null)
                queryProj = Session["queryProj"].ToString();

            //Unique Constraint Violation error
            if (msg.Contains("Duplicate entry") || msg.Contains("Violation of PRIMARY KEY constraint"))
            {
                Session["Project"] = proj;
                Session["nsessionid"] = login.sid;
                try
                {
                    Response.Redirect(HttpContext.Current.Application["SessExpiryPath"] + "?msg=" + msg, true);
                }
                catch (ThreadAbortException ex)
                {​​​​​ 
                 Thread.ResetAbort();
                }​​​​​
            }
            else if (msg.ToLower().Contains("ora-"))
            {
                msg = "Error occurred(2). Please try again or contact administrator.";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + msg + "\");", true);
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + msg + "\");", true);
            }
        }
        else if ((isotp == "true" && _otpauthDb == "true" && (login.result.IndexOf(" firsttime=\"1\"") == -1 && login.result.IndexOf(" firsttime=\"2\"") == -1 && login.result.IndexOf(" firsttime=\"3\"") == -1)) || (isotp == "true" && _otpauthDb == "true" && (login.result.IndexOf(" firsttime=\"1\"") > -1 || login.result.IndexOf(" firsttime=\"2\"") > -1 || login.result.IndexOf(" firsttime=\"3\"") > -1) && _pwdAut == "false"))
        {
            if (Session["loginPrivateKey-" + Session.SessionID] != null && Session["loginPrivateKey-" + Session.SessionID].ToString() != string.Empty)
                ViewState["loginPrivateKey-Ecnrypt"] = Session["loginPrivateKey-" + Session.SessionID].ToString();
            else
                ViewState["loginPrivateKey-Ecnrypt"] = temploginPrivateKey;
            login.otpauthlogin = "T";
            Dictionary<string, string> iniInfo = new Dictionary<string, string>();
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["AppAllSettingsKey-" + project] != null)
            {
                iniInfo = (Dictionary<string, string>)HttpContext.Current.Session["AppAllSettingsKey-" + project];
            }
            login.IniInfo = iniInfo;
            foreach (var item in Session)
            {
                if (!item.ToString().StartsWith(LoginAttemptPrefix, StringComparison.Ordinal) && item.ToString() != "FDR" && item.ToString() != "allUrls" && item.ToString() != "urlIndex" && item.ToString() != "kernelTime")
                    login.sessions.Add(item.ToString(), Session[item.ToString()] != null ? Session[item.ToString()].ToString() : null);
                else if (item.ToString() == "allUrls" || item.ToString() == "urlIndex")
                    login.sessions.Add(item.ToString(), null);
            }
            Guid guid = Guid.NewGuid();
            string guidVal = project + "-" + userName + "-" + guid.ToString();
            try
            {
                //FDW fdwObj = FDW.Instance;
                FDW fdwObj = new FDW(project);
                bool added = fdwObj.WriteKeyNoSchema(guidVal, Newtonsoft.Json.JsonConvert.SerializeObject(login), 5);
                if (added == false)
                    HttpContext.Current.Cache.Insert(guidVal, Newtonsoft.Json.JsonConvert.SerializeObject(login));
            }
            catch (Exception) { }
            SetOtpLoginAttempt(login.user, project, login.sid);
            if (jsoncontents != string.Empty && jsoncontents != "noemailsettings")
            {
                string _isotpNumeric = "true";
                ASB.WebService wsObj = new ASB.WebService();
                string _queueSuccess = wsObj.LoginOTPPushToQueue(project, userName, login.result, axOTPAuthExpiry, axOTPAuthCahrs, _isotpNumeric, jsoncontents);
                if (_queueSuccess.StartsWith("success♣"))
                {
                    string _otpAuth = HttpContext.Current.Session["_otpAuth"].ToString();
                    _otpAuth += "♣" + guidVal + "♣" + login.selectedLanguage + "♣" + login.sid + "♣" + project;
                    util.SaveOTPAuth(_otpAuth, userName, axOTPAuthExpiry, project);
                    panelUser.Visible = false;
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<div class=\"control-group\">");
                    sb.Append("<div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><label ID=\"lblotp\" for=\"axOTPpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" meta:resourcekey=\"lblotp\">Enter OTP</label></div><input id=\"axOTPpwd\" aria-describedby=\"lblotpexpiry\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"text\" autocomplete=\"off\" placeholder=\"\" maxlength=\"" + axOTPAuthCahrs + "\" name=\"axOTPpwd\" aria-describedby=\"lblotpexpiry\" title=\"Enter OTP\" required /></div></div>");
                    sb.Append("<div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><label ID=\"lblotpexpiry\" class=\"form-label fw-boldest text-dark fs-6 mb-0\"></label></div></div></div>");

                    if (staySignInOtp == "true")
                    {
                        sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");
                    }

                    sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnResendotp\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4 d-none\" onclick=\"btnResendOTP();\">Resend OTP</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnOtpAuth\" data-type=\"otp\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkoptauth();\" /></div></div>");
                    sb.Append("</div>");
                    panelSignin.Visible = true;
                    panelUser.Visible = false;
                    panelPwd.Visible = false;
                    panelOtp.Text = sb.ToString();

                    string _emailId = _queueSuccess.Split('♣')[2];
                    string _mobileNo = _queueSuccess.Split('♣')[1];
                    string _otpsuccmsg = string.Empty;
                    if (_emailId != string.Empty && _mobileNo != string.Empty)
                    {
                        _emailId = MaskEmail(_emailId);
                        _mobileNo = MaskMobileNumber(_mobileNo.Trim());
                        if (_mobileNo != string.Empty && _mobileNo.StartsWith("error:"))
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + _mobileNo + "\");", true);
                            return;
                        }
                        else
                            _otpsuccmsg = "An OTP has been sent to your mobile number " + _mobileNo + " and email id " + _emailId + "";
                    }
                    else if (_emailId != string.Empty && _mobileNo == string.Empty)
                    {
                        _emailId = MaskEmail(_emailId);
                        _otpsuccmsg = "An OTP has been sent to your email id " + _emailId + "";
                    }
                    else if (_emailId == string.Empty && _mobileNo != string.Empty)
                    {
                        _mobileNo = MaskMobileNumber(_mobileNo.Trim());
                        if (_mobileNo != string.Empty && _mobileNo.StartsWith("error:"))
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + _mobileNo + "\");", true);
                            return;
                        }
                        else
                            _otpsuccmsg = "An OTP has been sent to your mobile number " + _mobileNo + "";
                    }
                    string setIns = "javascript:otpExpires('" + axOTPAuthExpiry + "','" + _otpsuccmsg + "');";
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns, true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + _queueSuccess + "\");", true);
                }
            }
            else
            {
                string _otpAuth = HttpContext.Current.Session["_otpAuth"].ToString();
                _otpAuth += "♣" + guidVal + "♣" + login.selectedLanguage + "♣" + login.sid + "♣" + project;
                util.SaveOTPAuth(_otpAuth, userName, axOTPAuthExpiry, project);
                panelUser.Visible = false;
                StringBuilder sb = new StringBuilder();
                sb.Append("<div class=\"control-group\">");
                sb.Append("<div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><label ID=\"lblotp\" for=\"axOTPpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" meta:resourcekey=\"lblotp\">Enter OTP</label></div><input id=\"axOTPpwd\" aria-describedby=\"lblotpexpiry\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"text\" autocomplete=\"off\" placeholder=\"\" maxlength=\"" + axOTPAuthCahrs + "\" name=\"axOTPpwd\" aria-describedby=\"lblotpexpiry\" title=\"Enter OTP\" required /></div></div>");
                sb.Append("<div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><label ID=\"lblotpexpiry\" class=\"form-label fw-boldest text-dark fs-6 mb-0\"></label></div></div></div>");

                if (staySignInOtp == "true")
                {
                    sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");
                }

                sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnResendotp\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4 d-none\" onclick=\"btnResendOTP();\">Resend OTP</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnOtpAuth\" data-type=\"otp\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkoptauth();\" /></div></div>");
                sb.Append("</div>");
                panelSignin.Visible = true;
                panelUser.Visible = false;
                panelPwd.Visible = false;
                panelOtp.Text = sb.ToString();

                string _emailId = string.Empty;
                var match = Regex.Match(login.result, "email_id\\s*=\\s*\"([^\"]*)\"");
                if (match.Success)
                    _emailId = match.Groups[1].Value;
                _emailId = MaskEmail(_emailId);
                string _otpsuccmsg = "An OTP has been sent to your email id " + _emailId + "";
                string setIns = "javascript:otpExpires('" + axOTPAuthExpiry + "','" + _otpsuccmsg + "');";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns, true);
            }

            return;
        }
        else
        {
            Dictionary<string, string> iniInfo = new Dictionary<string, string>();
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["AppAllSettingsKey-" + project] != null)
            {
                iniInfo = (Dictionary<string, string>)HttpContext.Current.Session["AppAllSettingsKey-" + project];
            }
            foreach (var item in Session)
            {
                if (!item.ToString().StartsWith(LoginAttemptPrefix, StringComparison.Ordinal) && item.ToString() != "FDR" && item.ToString() != "allUrls" && item.ToString() != "urlIndex" && item.ToString() != "kernelTime")
                    login.sessions.Add(item.ToString(), Session[item.ToString()] != null ? Session[item.ToString()].ToString() : null);
                else if (item.ToString() == "allUrls" || item.ToString() == "urlIndex")
                    login.sessions.Add(item.ToString(), null);
            }
            Guid guid = Guid.NewGuid();
            string guidVal = project + "-" + userName + "-" + guid.ToString();
            try
            {
                //FDW fdwObj = FDW.Instance;
                login.IniInfo = iniInfo;
                FDW fdwObj = new FDW(project);
                bool added = fdwObj.WriteKeyNoSchema(guidVal, Newtonsoft.Json.JsonConvert.SerializeObject(login), 5);
                if (added == false)
                    HttpContext.Current.Cache.Insert(guidVal, Newtonsoft.Json.JsonConvert.SerializeObject(login));
            }
            catch (Exception) { }
            strParams.Append("<input type=hidden name=\"hdnAxGKey\" value=\"" + guidVal + "\">");
            strParams.Append("<input type=hidden name=\"hdnLanguage\" value=\"" + login.selectedLanguage + "\">");
            checkSecurityVal(hdnSrtforLogin.Value);
            strParams.Append("<input type=hidden name=\"hdnSSTime\" value=\"" + hdnSrtforLogin.Value + "\">");

            requestProcess_logtime += ObjExecTr.RequestProcessTime("Response");

            string setIns = string.Empty;
            if (Session["queryProj"] != null)
                setIns = "javascript:SetInstance('" + project + "','" + login.sid + "','true','" + requestProcess_logtime + "','" + ObjExecTr.TotalServerElapsTime() + "');";
            else
                setIns = "javascript:SetInstance('" + project + "','" + login.sid + "','false','" + requestProcess_logtime + "','" + ObjExecTr.TotalServerElapsTime() + "');";
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns + "window.document.form2.submit();", true);
        }
    }

    protected string MaskEmail(string email)
    {
        try
        {
            if (email != string.Empty)
            {
                int atIndex = email.IndexOf('@');
                if (atIndex > 0)
                {
                    string localPart = email.Substring(0, atIndex);
                    string domainPart = email.Substring(atIndex);

                    if (localPart.Length > 2)
                    {
                        string maskedLocalPart = localPart.Substring(0, 2) + new string('*', localPart.Length - 2);
                        return maskedLocalPart + domainPart;
                    }
                }
                return email;
            }
            else
                return string.Empty;
        }
        catch (Exception ex)
        {
            LogFile.Log logObj = new LogFile.Log();
            logObj.CreateLog("MaskEmail - EmailID- " + email + "\n\tError - " + ex.Message, HttpContext.Current.Session.SessionID, "Login-MaskEmail", "new", "true");
            return string.Empty;
        }
    }

    protected string MaskMobileNumber(string mobileNo)
    {
        try
        {
            if (mobileNo != string.Empty)
            {
                if (mobileNo.Length >= 4)
                {
                    string lastFour = mobileNo.Substring(mobileNo.Length - 4);
                    if (!lastFour.All(char.IsDigit))
                        return "error: Invalid mobile number to send OTP : " + mobileNo;
                }

                int lastFourStartIndex = mobileNo.Length - 4;
                string maskedPart = new string('*', lastFourStartIndex - 3);
                return mobileNo.Substring(0, 3) + maskedPart + mobileNo.Substring(lastFourStartIndex);
            }
            else
                return string.Empty;
        }
        catch (Exception ex)
        {
            LogFile.Log logObj = new LogFile.Log();
            logObj.CreateLog("MaskMobileNumber - MobileNo- " + mobileNo + "\n\tError - " + ex.Message, HttpContext.Current.Session.SessionID, "Login-MaskMobileNumber", "new", "true");
            return "error: Invalid mobile number to send OTP : " + mobileNo;
        }
    }

    private void SecurityCrossScripting(string _isMobDevice, string _hybridGUID, string _hybridDeviceId, string _hybridDefaultPage, string _hdnBwsrid)
    {
        try
        {
            if (Util.Util.CheckCrossScriptingInString(_isMobDevice) || Util.Util.CheckCrossScriptingInString(_hybridGUID) || Util.Util.CheckCrossScriptingInString(_hybridDeviceId) || Util.Util.CheckCrossScriptingInString(_hybridDefaultPage) || Util.Util.CheckCrossScriptingInString(_hdnBwsrid) || Util.Util.CheckCrossScriptingInString(Request.Form["_hybridDeviceId"]) || Util.Util.CheckCrossScriptingInString(Request.Form["_hybridDefaultPage"]) || Util.Util.CheckCrossScriptingInString(Request.Form["_hdnBwsrid"]))
            {
                try
                {
                    Response.Redirect(Constants.LOGINPAGE, true);
                }
                catch (ThreadAbortException ex)
                {
                    Thread.ResetAbort();
                }
            }
            if (Util.Util.ContainsXSS(_isMobDevice) || Util.Util.ContainsXSS(_hybridGUID) || Util.Util.ContainsXSS(_hybridDeviceId) || Util.Util.ContainsXSS(_hybridDefaultPage) || Util.Util.ContainsXSS(_hdnBwsrid) || Util.Util.ContainsXSS(Request.Form["_hybridDeviceId"]) || Util.Util.ContainsXSS(Request.Form["_hybridDefaultPage"]) || Util.Util.ContainsXSS(Request.Form["_hdnBwsrid"]))
            {
                try
                {
                    Response.Redirect(Constants.LOGINPAGE, true);
                }
                catch (ThreadAbortException ex)
                {
                    Thread.ResetAbort();
                }
            }
        }
        catch (Exception ex)
        {
            try
            {
                Response.Redirect(Constants.LOGINPAGE, true);
            }
            catch (ThreadAbortException tex)
            {
                Thread.ResetAbort();
            }
        }
    }
    private string GetServerLicDetails(string isRest = "")
    {
        string licdetails = string.Empty;
        try
        {
            string redisIp = string.Empty;
            string redisPwd = string.Empty;
            //if (ConfigurationManager.AppSettings["axpLic_RedisIp"] != null)
            //    redisIp = ConfigurationManager.AppSettings["axpLic_RedisIp"].ToString();

            //if (ConfigurationManager.AppSettings["axpLic_RedisPass"] != null)
            //    redisPwd = ConfigurationManager.AppSettings["axpLic_RedisPass"].ToString();
            if (HttpContext.Current.Session != null && HttpContext.Current.Session["axpLic_RedisIP"] != null && HttpContext.Current.Session["axpLic_RedisIP"].ToString() != "")
            {
                redisIp = HttpContext.Current.Session["axpLic_RedisIP"].ToString();
                if (HttpContext.Current.Session["axpLic_RedisPwd"] != null && HttpContext.Current.Session["axpLic_RedisPwd"].ToString() != "")
                    redisPwd = HttpContext.Current.Session["axpLic_RedisPwd"].ToString();
            }
            else
            {
                string rcDetails = util.GetAxpLicRedisConnDetails();
                if (rcDetails != "")
                {
                    redisIp = rcDetails.Split('♣')[0];
                    redisPwd = rcDetails.Split('♣')[1];
                }
            }

            if (redisIp != string.Empty)
            {
                string rlicConn = util.GetServerLicDetails(redisIp, redisPwd);
                switch (rlicConn)
                {
                    case "notConnected":
                        licdetails = "error:Redis Connection details for Axpert license is not proper. Please contact your support person.";
                        break;
                    case "keyNotExists":
                        licdetails = "error:Server seems to be not licensed. Please contact your support person.";
                        break;
                    case "keyNotMatch":
                        licdetails = "error:Redis IP for Axpert license should be set as 127.0.0.1. Please contact your support person.";
                        break;
                    case "keyExists":
                        if (redisPwd != string.Empty)
                            redisPwd = util.EncryptPWD(redisPwd);
                        if (isRest == "true")
                            licdetails = "lic_redis='" + redisIp + "~" + redisPwd + "'";
                        else
                            licdetails = " \"lic_redis\":\"" + redisIp + "~" + redisPwd + "\",";
                        break;
                }
            }
            else
                licdetails = string.Empty;
        }
        catch (Exception ex)
        {
        }
        return licdetails;
    }

    private void OktaHelper()
    {

    }

    [WebMethod]
    public static string GetCurrLang(string name)
    {
        Util.Util utilObj = new Util.Util();
        utilObj.GetAxIniFileKeys(name, "true");
        string AxStaySignIn = utilObj.GetConfigAttrValue(name, "AxStaySignIn");
        //return utilObj.GetConfigLangInfo(name);
        string uLang = utilObj.GetConfigLangInfo(name);
        string isCaptchaEnabled = "false";
        try
        {
            string captcha = utilObj.GetAllSettings(name, Constants.AXPCAPTCHA_CONN_KEY);
            if (captcha != "" && captcha != "nooptions")
            {
                JObject captchaJson = JObject.Parse(captcha);
                if (captchaJson["CaptchaEnabled"] != null && captchaJson["CaptchaEnabled"].ToString() == "true")
                {
                    isCaptchaEnabled = "true";
                    HttpContext.Current.Session["captchaenabledFlag"] = "true";
                    HttpContext.Current.Session["CaptchaEnabled"] = captchaJson["CaptchaEnabled"].ToString();
                    HttpContext.Current.Session["CaptchaLength"] = captchaJson["CaptchaLength"].ToString();
                    HttpContext.Current.Session["CaptchaStyle"] = captchaJson["CaptchaStyle"].ToString();
                }
                else
                {
                    isCaptchaEnabled = "false";
                    HttpContext.Current.Session["captchaenabledFlag"] = "false";
                    HttpContext.Current.Session.Remove("CaptchaEnabled");
                    HttpContext.Current.Session.Remove("CaptchaLength");
                    HttpContext.Current.Session.Remove("CaptchaStyle");
                }
            }
            else
            {
                isCaptchaEnabled = "false";
                HttpContext.Current.Session["captchaenabledFlag"] = "false";
                HttpContext.Current.Session.Remove("CaptchaEnabled");
                HttpContext.Current.Session.Remove("CaptchaLength");
                HttpContext.Current.Session.Remove("CaptchaStyle");
            }
        }
        catch (Exception ex)
        {
            isCaptchaEnabled = "false";
        }
        return uLang + "♣" + AxStaySignIn + "♥" + isCaptchaEnabled;
    }

    [WebMethod(EnableSession = true)]
    public static string GetSingleSignIn(string name)
    {
        Util.Util utilObj = new Util.Util();
        return IsSingleSignInEnabled(utilObj, name) ? "true" : "false";
    }

    [WebMethod(EnableSession = true)]
    public static string GetSingleSignInUserMode(string project, string encryptedUsername, string csrfToken)
    {
        if (HttpContext.Current.Session["AntiforgeryToken"] == null ||
            csrfToken != HttpContext.Current.Session["AntiforgeryToken"].ToString())
            throw new SecurityException("CSRF validation failed.");
        if (string.IsNullOrWhiteSpace(project) || Util.Util.CheckCrossScriptingInString(project) ||
            Util.Util.ContainsXSS(project))
            return "unknown";

        string username = DecryptLoginDetailsPayload(encryptedUsername);
        if (string.IsNullOrWhiteSpace(username) ||
            Util.Util.CheckCrossScriptingInString(username) || Util.Util.ContainsXSS(username) ||
            !Util.Util.IsValidUserName(username))
            return "unknown";

        Util.Util utilObj = new Util.Util();
        string availableProjects = utilObj.CheckForAvailableProjects();
        if (string.IsNullOrEmpty(availableProjects) ||
            !availableProjects.Split(',').Any(availableProject =>
                string.Equals(availableProject, project, StringComparison.OrdinalIgnoreCase)) ||
            !IsSingleSignInEnabled(utilObj, project))
            return "unknown";

        utilObj.GetAxApps(project);
        string userAuthDetails = GetPwdAuthLang(username, project);
        if (string.IsNullOrEmpty(userAuthDetails))
        {
            userAuthDetails = utilObj.GetUserLevelLangFromDB(username);
            if (!string.IsNullOrEmpty(userAuthDetails) &&
                !userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                SavePwdAuthLangfromDB(userAuthDetails, username, project);
        }
        if (string.IsNullOrEmpty(userAuthDetails))
            return "invalid";
        if (userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
            return userAuthDetails;

        string[] authFields = userAuthDetails.Split('♣');
        if (authFields.Length <= 1)
            return "unavailable";

        if (!string.Equals(authFields[1], "t", StringComparison.OrdinalIgnoreCase))
            return "next";

        bool userCanKeepSignedIn = authFields.Length > 6 &&
            string.Equals(authFields[6], "T", StringComparison.OrdinalIgnoreCase);
        bool projectAllowsKeepSignedIn = string.Equals(
            utilObj.GetConfigAttrValue(project, "AxStaySignIn"), "true", StringComparison.OrdinalIgnoreCase);
        return userCanKeepSignedIn && projectAllowsKeepSignedIn
            ? "password|keep"
            : "password|no-keep";
    }

    [WebMethod(EnableSession = true)]
    public static string ValidateSingleSignInForgotUsername(string project, string encryptedUsername, string csrfToken)
    {
        if (HttpContext.Current.Session["AntiforgeryToken"] == null ||
            csrfToken != HttpContext.Current.Session["AntiforgeryToken"].ToString())
            throw new SecurityException("CSRF validation failed.");
        if (string.IsNullOrWhiteSpace(project) || Util.Util.CheckCrossScriptingInString(project) ||
            Util.Util.ContainsXSS(project))
            return "Invalid User Name.";

        string username = DecryptLoginDetailsPayload(encryptedUsername);
        if (string.IsNullOrWhiteSpace(username) ||
            Util.Util.CheckCrossScriptingInString(username) || Util.Util.ContainsXSS(username) ||
            !Util.Util.IsValidUserName(username))
            return "Invalid User Name.";

        Util.Util utilObj = new Util.Util();
        string availableProjects = utilObj.CheckForAvailableProjects();
        if (!string.IsNullOrEmpty(availableProjects) &&
            !availableProjects.Split(',').Any(availableProject =>
                string.Equals(availableProject, project, StringComparison.OrdinalIgnoreCase)))
            return "Invalid Schema name.";
        if (!IsSingleSignInEnabled(utilObj, project))
            return "Invalid request.";

        utilObj.GetAxApps(project);
        string userAuthDetails = GetPwdAuthLang(username, project);
        if (string.IsNullOrEmpty(userAuthDetails))
        {
            userAuthDetails = utilObj.GetUserLevelLangFromDB(username);
            if (!string.IsNullOrEmpty(userAuthDetails) &&
                !userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                SavePwdAuthLangfromDB(userAuthDetails, username, project);
        }
        if (string.IsNullOrEmpty(userAuthDetails))
            return "Invalid User Name.";
        if (userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
            return userAuthDetails.Substring("error:".Length);

        string[] authFields = userAuthDetails.Split('♣');
        if (authFields.Length > 3 && authFields[3] == "F")
            return "Inactive User.";
        if (authFields.Length > 3 && authFields[3] == "ET")
            return "Username: " + username + " is not activated.";

        string attemptToken = Guid.NewGuid().ToString("N");
        HttpContext.Current.Session[LoginAttemptPrefix + attemptToken] = new string[] {
            username, project, "password", DateTime.UtcNow.AddHours(2).Ticks.ToString()
        };
        return "attempt:" + attemptToken;
    }

    [WebMethod]
    public static string GetCurrCopyRightTxt(string name, string lang)
    {
        Util.Util utilObj = new Util.Util();
        return utilObj.GetConfigAttrValue(name, "AxCopyRightText", lang);
    }

    protected void GoogleBtn_Click(object sender, EventArgs e)
    {
        isMobDevice = hdnMobDevice.Value;
        hybridGUID = hdnHybridGUID.Value;
        hybridDeviceId = hdnHybridDeviceId.Value;
        timeZone = hdnTimeZone.Value;
        //if (signedin.Checked)
        //    staySignIn = "true";
        //else
        //    staySignIn = "false";
        staySignIn = hdnKeepMeSignin.Value;
        if (staySignIn == "")
            staySignIn = "false";
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        GetSocialCredentials("google");
    }

    protected void FacebookBtn_Click(object sender, EventArgs e)
    {
        isMobDevice = hdnMobDevice.Value;
        hybridGUID = hdnHybridGUID.Value;
        hybridDeviceId = hdnHybridDeviceId.Value;
        timeZone = hdnTimeZone.Value;
        //if (signedin.Checked)
        //    staySignIn = "true";
        //else
        //    staySignIn = "false";
        staySignIn = hdnKeepMeSignin.Value;
        if (staySignIn == "")
            staySignIn = "false";
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        GetSocialCredentials("facebook");
    }

    protected void RenderLandingPage()
    {
        string headerPath = string.Empty;
        string headerPathFull = string.Empty;
        string templateText = "";
        string isCustomHtml = "";
        if (ConfigurationManager.AppSettings["landingPageHTML"] != null)
            isCustomHtml = ConfigurationManager.AppSettings["landingPageHTML"].ToString();
        if (isCustomHtml == "true" && hybridGUID == string.Empty)
        {
            try
            {
                if (Session["Project"] != null)
                    headerPath = "~/CustomPages/" + Session["Project"].ToString() + ".html";

                if (headerPath == string.Empty || (headerPath != string.Empty && !File.Exists(Server.MapPath(headerPath))))
                    headerPath = "~/CustomPages/AgBizLandingPage.html";

                if (File.Exists(Server.MapPath(headerPath)))
                    headerPathFull = Server.MapPath(headerPath);

                if (headerPathFull != string.Empty)
                    templateText = File.ReadAllText(headerPathFull);
            }
            catch (Exception ex)
            {
                LogFile.Log logObj = new LogFile.Log();
                logObj.CreateLog("LoginPage Templete - \n\tPath- " + headerPath + "\n\tError - " + ex.Message, HttpContext.Current.Session.SessionID, "LoginPage Templete", "");

            }
            LandPageTemplate.Text = templateText;
        }

        if (templateText == string.Empty)
        {
            divPanelSignin.Style.Add("display", "block");
            SigninTemplate.Style.Add("display", "none");
        }
    }

    private string GetBrowserDetails()
    {
        System.Web.HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
        string browserDetails = string.Empty;
        if (isMobDevice == "True")
        {
            string lattitude = "", longitude = "";
            if (hybridGUID != string.Empty)
            {
                string hybridInfo = string.Empty;
                try
                {
                    FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
                    if (fObj == null)
                    {
                        fObj = new FDR();
                    }
                    hybridInfo = fObj.StringFromRedis(util.GetRedisServerkey(Constants.AXHYBRIDINFO, hybridGUID), "♠");

                }
                catch (Exception ex) { }

                if (hybridInfo != string.Empty)
                {
                    try
                    {
                        JObject parsedHybridInfo = JObject.Parse(hybridInfo);
                        lattitude = parsedHybridInfo["location"]["coords"]["latitude"].ToString();
                        longitude = parsedHybridInfo["location"]["coords"]["longitude"].ToString();

                    }
                    catch (Exception ex) { }
                }
                browserDetails = "hyb" + "~" + hybridGUID + "~" + lattitude + "~" + longitude + "¿" + timeZone + "¿" + browser.Type + "¿" + browser.Browser + "¿"
                   + browser.Version + "¿" + browser.MajorVersion + "¿"
                   + browser.MinorVersion + "¿" + browser.Platform + "¿"
                   + HttpContext.Current.Request.ServerVariables["HTTP_ACCEPT_LANGUAGE"];
            }
            else
            {
                browserDetails = "hyb¿" + timeZone + "¿" + browser.Type + "¿" + browser.Browser + "¿"
                    + browser.Version + "¿" + browser.MajorVersion + "¿"
                    + browser.MinorVersion + "¿" + browser.Platform + "¿"
                    + HttpContext.Current.Request.ServerVariables["HTTP_ACCEPT_LANGUAGE"];
            }
        }
        else
        {
            if (Session["clientBrInfo"] != null)
            {
                browserDetails = Session["clientBrInfo"].ToString();
            }
            else
            {
                browserDetails = timeZone + "¿" + browser.Type + "¿" + browser.Browser + "¿"
                    + browser.Version + "¿" + browser.MajorVersion + "¿"
                    + browser.MinorVersion + "¿" + browser.Platform + "¿"
                    + HttpContext.Current.Request.ServerVariables["HTTP_ACCEPT_LANGUAGE"];
            }
        }

        if (browserDetails.Length > 200)
            browserDetails = browserDetails.Substring(0, 200);

        return browserDetails;
    }

    protected void WindowsBtn_Click(object sender, EventArgs e)
    {
        if (ViewState["StopProcessing"] != null && (bool)ViewState["StopProcessing"])
            return;
        if (!RestoreSubmittedLogin())
            return;
        checkSecurityVal(hdnProjLang.Value);
        checkSecurityVal(hdnProjName.Value);
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        //if (ConfigurationManager.AppSettings["ssowindowsdomain"] != null && ConfigurationManager.AppSettings["ssowindowsdomain"].ToString() != string.Empty)
        //{
        if (Session["windDomain"] != null && Session["windDomain"].ToString() != "")
        {
            string domainName = Session["windDomain"].ToString();// ConfigurationManager.AppSettings["ssowindowsdomain"].ToString();
            string[] dname = domainName.Split('.');
            string adPath = string.Empty;
            if (dname.Length > 0)
            {
                adPath = "LDAP://" + domainName + "/";
                foreach (var dcItem in dname)
                {
                    adPath += "DC=" + dcItem + ",";
                }
                adPath = adPath.Remove(adPath.Length - 1, 1);
            }
            LdapAuthentication adAuth = new LdapAuthentication(adPath);
            try
            {
                Session["LoginWith"] = "windows";
                if (true == adAuth.IsAuthenticated(domainName, axUserName.Value, hdnPuser.Value))
                {
                    string SSOKey = adAuth._guid;
                    string groups = adAuth.GetGroups();
                    FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(1, axUserName.Value, DateTime.Now, DateTime.Now.AddMinutes(60), false, groups);
                    string encryptedTicket = FormsAuthentication.Encrypt(authTicket);
                    HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    Response.Cookies.Add(authCookie);
                    // Response.Redirect(FormsAuthentication.GetRedirectUrl(axUserName.Value, false));

                    isMobDevice = hdnMobDevice.Value;
                    hybridGUID = hdnHybridGUID.Value;
                    hybridDeviceId = hdnHybridDeviceId.Value;
                    timeZone = hdnTimeZone.Value;
                    //if (signedin.Checked)
                    //    staySignIn = "true";
                    //else
                    //    staySignIn = "false";
                    staySignIn = hdnKeepMeSignin.Value;
                    if (staySignIn == "")
                        staySignIn = "false";
                    string thisProj = string.Empty;
                    if (!string.IsNullOrEmpty(hdnLoginAttempt.Value))
                        thisProj = hdnProjName.Value;
                    else if (Session["Project"] != null)
                        thisProj = Session["Project"].ToString();
                    else
                        thisProj = hdnProjName.Value;

                    string thisLang = string.Empty;
                    if (Session["AxLanguages"] != null)
                        thisLang = Session["AxLanguages"].ToString();
                    else
                        thisLang = hdnProjLang.Value;
                    CallLoginService(true, axUserName.Value, hdnPuser.Value, thisProj, thisLang, SSOKey);
                }
                else
                {
                    string loginPath = Application["LoginPath"].ToString();
                    string queryProj = string.Empty;
                    if (Session["queryProj"] != null)
                        queryProj = Session["queryProj"].ToString();
                    string msg = "Authentication failed, check username and password.";
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + msg + "');", true);
                }
                Session.Remove("LoginWith");
            }
            catch (Exception ex)
            {
                Session.Remove("LoginWith");
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + ex.Message.ToString().Replace("\r\n", "") + "');", true);
                return;
            }
        }
        else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('Authentication failed, check windows doamin name.');", true);
            return;
        }
    }

    protected void HybridAppKeepSigninDetails(string hybridDevId, string projName)
    {
        string hybridDetails = string.Empty;
        try
        {
            FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            if (fObj == null)
            {
                fObj = new FDR();
            }
            hybridDetails = fObj.ReadKeyNoSchema(fObj.MakeKeyName(Constants.REDISHYBRIDINFO, hybridDevId));
            if (hybridDetails != string.Empty)
            {
                string urlDomain = System.Web.HttpContext.Current.Request.Url.ToString();
                urlDomain = urlDomain.Substring(0, urlDomain.ToLower().IndexOf("/aspx/"));
                string savedUrl = hybridDetails.Split('~')[5];
                string prjName = hybridDetails.Split('~')[0];
                if (savedUrl == urlDomain && prjName == projName)
                {
                    //signedin.Checked = true;
                    hdnKeepMeSignin.Value = "true";
                    axSelectProj.Value = hybridDetails.Split('~')[0];
                    axUserName.Value = hybridDetails.Split('~')[1];
                    KeepMeAutoPwd = hybridDetails.Split('~')[2];
                    hdnProjLang.Value = hybridDetails.Split('~')[4];
                    KeepMeAutoLogin = "true";
                }
                else
                {
                    KeepMeAutoLogin = "false";
                    //signedin.Checked = true;
                    hdnKeepMeSignin.Value = "true";
                }
            }
            else
            {
                KeepMeAutoLogin = "false";
                //signedin.Checked = true;
                hdnKeepMeSignin.Value = "true";
            }
        }
        catch (Exception ex) { }
    }

    protected string GetDiffTime()
    {
        string diffTime = string.Empty;
        try
        {
            checkSecurityVal(hdnSrtforLogin.Value);
            checkSecurityVal(hdnbtforLogin.Value);
            string btForLogin = hdnbtforLogin.Value;
            if (btForLogin == string.Empty)
            {
                btForLogin = btforDupLogin;
                btforDupLogin = string.Empty;
            }
            DateTime bst = DateTime.Parse(btForLogin);
            diffTime = bst.Subtract(DateTime.Parse(hdnSrtforLogin.Value)).TotalMilliseconds.ToString();
            //logobj.CreateLog("Calling server and client time diff ServerTime:" + hdnSrtforLogin.Value + " ClientTime:" + bst + " DiffTime:" + diffTime + " CurrentServerTime:" + DateTime.Now.ToString(), "difftime", "difftime" + Session.SessionID, "new", "true");
        }
        catch (Exception ex) { }
        return diffTime;
    }

    protected void IsLicExist()
    {
        try
        {
            bool licExist = false;
            string redisLicDetails = GetServerLicDetails();
            if (redisLicDetails != string.Empty && !redisLicDetails.StartsWith("error:"))
                licExist = true;
            else
            {
                string ScriptsPath = HttpContext.Current.Application["ScriptsPath"].ToString();
                string[] files = System.IO.Directory.GetFiles(ScriptsPath, "*.lic");
                if (files.Count() > 0)
                {
                    licExist = true;
                }
            }
            if (licExist == false)
            {
                if (ConfigurationManager.AppSettings["EnableAxpertConfiguration"] != null && ConfigurationManager.AppSettings["EnableAxpertConfiguration"].ToString() == "true")
                    Response.Redirect("AxpertAdmin.aspx", true);
            }
        }
        catch (Exception ex) { }
    }

    protected void SamlBtn_Click(object sender, EventArgs e)
    {
        try
        {
            if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
                axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
            Session["LoginWith"] = "saml";
            isMobDevice = hdnMobDevice.Value;
            hybridGUID = hdnHybridGUID.Value;
            hybridDeviceId = hdnHybridDeviceId.Value;
            timeZone = hdnTimeZone.Value;
            //if (signedin.Checked)
            //    staySignIn = "true";
            //else
            //    staySignIn = "false";
            staySignIn = hdnKeepMeSignin.Value;
            if (staySignIn == "")
                staySignIn = "false";
            checkSecurityVal(hdnProjLang.Value);
            Session["Project"] = axSelectProj.Value == "" ? hdnProjName.Value : axSelectProj.Value;
            Session["AxLanguages"] = hdnProjLang.Value;

            //TODO: specify the SAML provider url here, aka "Endpoint"
            var samlEndpoint = Session["SamlPartnerIdP"].ToString();// ConfigurationManager.AppSettings["SamlPartnerIdP"].ToString();
            string returnUrl = Session["SamlRedirectUrl"].ToString();// ConfigurationManager.AppSettings["ssoredirecturl"].ToString();
            returnUrl += "aspx/samlresponse.aspx?Project=" + Session["Project"].ToString() + "&AxLanguages=" + Session["AxLanguages"].ToString() + "&isMobDevice=" + isMobDevice + "&staySignIn=" + staySignIn;
            string SamlIdentifier = Session["SamlIdentifier"].ToString();// ConfigurationManager.AppSettings["SamlIdentifier"].ToString();
            var request = new AuthRequest(SamlIdentifier, returnUrl);

            //redirect the user to the SAML provider
            //return Redirect(request.GetRedirectUrl(samlEndpoint));
            Response.Redirect(request.GetRedirectUrl(samlEndpoint));
        }
        catch (Exception ex)
        {
            Session.Remove("LoginWith");
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + ex.Message.ToString().Replace("\r\n", "") + "');", true);
            return;
        }
    }


    [WebMethod]
    public static string KeepSigninWebDetailsNew(string jsonData)
    {
        string result = "";
        try
        {
            SignInRequest request = null;
            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings();
                settings.MissingMemberHandling = MissingMemberHandling.Error;
                request = JsonConvert.DeserializeObject<SignInRequest>(jsonData, settings);
            }
            catch
            {
                throw new HttpException(400, "Invalid request.");
            }
            if (request == null || string.IsNullOrWhiteSpace(request.hdnBwsrid) || string.IsNullOrWhiteSpace(request.csrfToken))
            {
                throw new HttpException(400, "Invalid request.");
            }
            if (HttpContext.Current.Session["AntiforgeryToken"] == null || request.csrfToken != HttpContext.Current.Session["AntiforgeryToken"].ToString())
            {
                throw new HttpException(403, "CSRF validation failed.");
            }

            if (Util.Util.CheckCrossScriptingInString(request.hdnBwsrid) || Util.Util.ContainsXSS(request.hdnBwsrid))
            {
                throw new HttpException(400, "Invalid request.");
            }
            Util.Util utilObj = new Util.Util();
            string ipad = utilObj.GetIpAddress();
            ipad = ipad.Replace(".", "1");
            string brOwner = request.hdnBwsrid;
            string urlDomain = HttpContext.Current.Request.Url.ToString();
            urlDomain = urlDomain.Substring(0, urlDomain.ToLower().IndexOf("/aspx/"));
            ipad += "-" + brOwner + "-" + urlDomain;
            FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            if (fObj == null)
            {
                fObj = new FDR(request.projVal);
            }

            string rsKey = fObj.MakeKeyName(Constants.REDISKEEPWEBINFO, ipad);
            var KeysList = fObj.GetAllKeys(rsKey, false);
            if (KeysList.Count > 0)
            {
                ArrayList lstNames = new ArrayList();
                foreach (var nameList in KeysList)
                {
                    lstNames.Add(nameList.ToString().Split(new[] { "keepaliveweb-" }, StringSplitOptions.None)[1]);
                }

                string strNames = string.Join(",", lstNames.ToArray());
                result = "{\"userlist\":\"" + strNames + "\"}";
            }
        }
        catch (HttpException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new HttpException(500, ex.Message);
        }
        return result;
    }

    [WebMethod(EnableSession = true)]
    public static string loginKeepSigninUser(string usrName, string hdnBwsrid, string csrfToken, string projVal)
    {
        string result = "";
        try
        {
            if (HttpContext.Current.Session["AntiforgeryToken"] == null || csrfToken != HttpContext.Current.Session["AntiforgeryToken"].ToString())
            {
                throw new SecurityException("CSRF Attack Detected!");
            }
            if (Util.Util.CheckCrossScriptingInString(hdnBwsrid) || Util.Util.ContainsXSS(hdnBwsrid))
                throw new SecurityException("Invalid format.");
            if (Util.Util.CheckCrossScriptingInString(usrName) || Util.Util.ContainsXSS(usrName))
                throw new SecurityException("Invalid format.");

            Util.Util utilObj = new Util.Util();
            string ipad = utilObj.GetIpAddress();
            ipad = ipad.Replace(".", "1");
            string brOwner = hdnBwsrid;
            string urlDomain = System.Web.HttpContext.Current.Request.Url.ToString();
            urlDomain = urlDomain.Substring(0, urlDomain.ToLower().IndexOf("/aspx/"));
            ipad += "-" + brOwner + "-" + urlDomain;

            FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            if (fObj == null)
            {
                fObj = new FDR(projVal);
            }

            string rsKey = fObj.MakeKeyName(Constants.REDISKEEPWEBINFO, ipad) + "-" + usrName;
            string kaDetails = fObj.ReadKeyNoSchema(rsKey);
            if (kaDetails != string.Empty)
            {
                string[] keepSigninDetails = kaDetails.Split('~');
                if (keepSigninDetails.Length < 8)
                    return result;

                string savedUrl = keepSigninDetails[4];
                if (savedUrl == urlDomain)
                {
                    if (string.IsNullOrEmpty(keepSigninDetails[7]) &&
                        IsSingleSignInEnabled(utilObj, keepSigninDetails[0]))
                    {
                        utilObj.GetAxApps(keepSigninDetails[0]);
                        string userAuthDetails = GetPwdAuthLang(
                            keepSigninDetails[1], keepSigninDetails[0]);
                        if (string.IsNullOrEmpty(userAuthDetails))
                        {
                            userAuthDetails = utilObj.GetUserLevelLangFromDB(keepSigninDetails[1]);
                            if (!string.IsNullOrEmpty(userAuthDetails) &&
                                !userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                                SavePwdAuthLangfromDB(
                                    userAuthDetails, keepSigninDetails[1], keepSigninDetails[0]);
                        }
                        if (string.IsNullOrEmpty(userAuthDetails) ||
                            userAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                            return result;

                        string[] authFields = userAuthDetails.Split('♣');
                        bool passwordAuthEnabled = authFields.Length > 1 &&
                            string.Equals(authFields[1], "t", StringComparison.OrdinalIgnoreCase);
                        bool otpAuthEnabled = authFields.Length > 2 &&
                            string.Equals(authFields[2], "t", StringComparison.OrdinalIgnoreCase) &&
                            utilObj.GetOTPSettings(keepSigninDetails[0], "AxOTPAuth") == "true";
                        var response = new Dictionary<string, string>
                        {
                            { "signedin", "true" },
                            { "axSelectProj", keepSigninDetails[0] },
                            { "axLanguage", keepSigninDetails[3] },
                            { "hdnLastOpenpage", keepSigninDetails[6] },
                            { "ssotype", string.Empty }
                        };

                        if (passwordAuthEnabled)
                        {
                            string token = Guid.NewGuid().ToString("N");
                            HttpContext.Current.Session[KeepSigninLoginAttemptPrefix + token] = new string[]
                            {
                                keepSigninDetails[1],
                                keepSigninDetails[0],
                                keepSigninDetails[2],
                                keepSigninDetails[6],
                                "true",
                                DateTime.UtcNow.AddMinutes(2).Ticks.ToString(),
                                "password"
                            };
                            response.Add("singleSignInLoginToken", token);
                        }
                        else if (otpAuthEnabled)
                        {
                            response.Add("singleSignInOtpOnly", "true");
                            string token = Guid.NewGuid().ToString("N");
                            HttpContext.Current.Session[KeepSigninLoginAttemptPrefix + token] = new string[]
                            {
                                keepSigninDetails[1],
                                keepSigninDetails[0],
                                string.Empty,
                                keepSigninDetails[6],
                                "false",
                                DateTime.UtcNow.AddMinutes(2).Ticks.ToString(),
                                "otp"
                            };
                            response.Add("singleSignInLoginToken", token);
                        }

                        result = JsonConvert.SerializeObject(response);
                    }
                    else
                    {
                        result = "{\"signedin\":\"true\",\"axSelectProj\":\"" + keepSigninDetails[0] + "\",\"axUserName\":\"" + keepSigninDetails[1] + "\",\"KeepMeAutoPwd\":\"" + keepSigninDetails[2] + "\",\"axLanguage\":\"" + keepSigninDetails[3] + "\",\"hdnLastOpenpage\":\"" + keepSigninDetails[6] + "\",\"ssotype\":\"" + keepSigninDetails[7] + "\"}";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            result = "";
        }
        return result;
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (ViewState["StopProcessing"] != null && (bool)ViewState["StopProcessing"])
            return;
        bool allowLogin = true;
        string[] savedSigninCaptchaAttempt = null;
        if (sender is Button && !string.IsNullOrEmpty(hdnKeepSigninLoginToken.Value) &&
            IsSingleSignInEnabled(util, hdnProjName.Value))
        {
            savedSigninCaptchaAttempt = GetKeepSigninLoginAttempt(
                hdnKeepSigninLoginToken.Value, axUserName.Value, hdnProjName.Value);
        }
        bool isSavedKeepSigninLogin = savedSigninCaptchaAttempt != null &&
            (((Button)sender).ID == "btnSingleSignIn" && savedSigninCaptchaAttempt[6] == "password" ||
             ((Button)sender).ID == "btnNext" && savedSigninCaptchaAttempt[6] == "otp");

        axOTPAuthCahrs = string.Empty;
        axOTPAuthExpiry = string.Empty;
        //if (IsPostBack && ConfigurationManager.AppSettings["enableCaptcha"] != null && ConfigurationManager.AppSettings["enableCaptcha"].ToString() == "true")
        if (IsPostBack && !isSavedKeepSigninLogin &&
            Session["captchaenabledFlag"] != null && Session["captchaenabledFlag"].ToString() == "true")
        {
            string captcha = CaptchaCodeTextBox.Text;
            if (!Regex.IsMatch(captcha, "^[A-Za-z0-9]{1,8}$"))
            {
                string msg = "<error><msg>Invalid captcha.</msg></error>";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + msg + "');", true);
                return;
            }
            allowLogin = DynamicCaptcha.Validate();
        }

        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();

        if (allowLogin)
        {
            if (hdnProjName.Value == "")
            {
                string msg = "<error><msg>Invalid Schema name.</msg></error>";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + msg + "');", true);
            }
            else if (axUserName.Value == "")
            {
                string msg = "<error><msg>Please enter your username.</msg></error>";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + msg + "');", true);
            }
            else if (Util.Util.CheckCrossScriptingInString(hdnProjName.Value) || Util.Util.CheckCrossScriptingInString(axUserName.Value))
                throw new SecurityException("Invalid format.");

            else if (Util.Util.ContainsXSS(hdnProjName.Value) || Util.Util.ContainsXSS(axUserName.Value))
                throw new SecurityException("Invalid format.");
            else if (!Util.Util.IsValidUserName(axUserName.Value))
                throw new SecurityException("Invalid format.");
            else
            {
                string axInstance = util.CheckForAvailableProjects();
                if (axInstance != string.Empty)
                {
                    var dsproj = axInstance.Split(',').AsEnumerable().Where(x => x.ToLower() == hdnProjName.Value.ToLower()).ToList();
                    if (dsproj.Count() == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('Invalid Schema name.');", true);
                    }
                    else
                    {
                        SetLoginAttempt(axUserName.Value, hdnProjName.Value);
                        Util.Util utils = new Util.Util();
                        utils.GetAxApps(hdnProjName.Value);
                        bool isSingleSignInSubmission = sender is Button &&
                            ((Button)sender).ID == "btnSingleSignIn" &&
                            IsSingleSignInEnabled(util, hdnProjName.Value);
                        bool isSavedKeepSigninSubmission = sender is Button &&
                            ((Button)sender).ID == "btnNext" &&
                            !string.IsNullOrEmpty(hdnKeepSigninLoginToken.Value) &&
                            IsSingleSignInEnabled(util, hdnProjName.Value);
                        if (isSingleSignInSubmission || isSavedKeepSigninSubmission)
                        {
                            string singleSignInAuthDetails = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
                            if (string.IsNullOrEmpty(singleSignInAuthDetails))
                            {
                                singleSignInAuthDetails = util.GetUserLevelLangFromDB(axUserName.Value);
                                if (!string.IsNullOrEmpty(singleSignInAuthDetails) &&
                                    !singleSignInAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                                    SavePwdAuthLangfromDB(singleSignInAuthDetails, axUserName.Value, hdnProjName.Value);
                            }
                            if (string.IsNullOrEmpty(singleSignInAuthDetails))
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                                    "javascript:SetLoginErrorMsg('Invalid User Name.');", true);
                                return;
                            }
                            if (singleSignInAuthDetails.StartsWith("error:", StringComparison.OrdinalIgnoreCase))
                            {
                                string singleSignInAuthError = singleSignInAuthDetails.Substring("error:".Length);
                                string serializedError = new JavaScriptSerializer().Serialize(singleSignInAuthError);
                                ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                                    "javascript:SetLoginErrorMsg(" + serializedError + ");", true);
                                return;
                            }

                            string singleSignInUserError = checkOtpUserInfo(singleSignInAuthDetails, axUserName.Value,
                                util.GetOTPSettings(hdnProjName.Value, "AxOTPAuth") == "true" ? "" : "nonotp");
                            if (!string.IsNullOrEmpty(singleSignInUserError))
                            {
                                string safeError = singleSignInUserError.Replace("\\", "\\\\").Replace("\"", "'");
                                ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                                    "javascript:SetLoginErrorMsg(\"" + safeError + "\");", true);
                                return;
                            }

                            string[] singleSignInAuthFlags = singleSignInAuthDetails.Split('♣');
                            bool singleSignInPasswordAuthEnabled = singleSignInAuthFlags.Length > 1 &&
                                string.Equals(singleSignInAuthFlags[1], "t", StringComparison.OrdinalIgnoreCase);
                            bool singleSignInOtpAuthEnabled = singleSignInAuthFlags.Length > 2 &&
                                string.Equals(singleSignInAuthFlags[2], "t", StringComparison.OrdinalIgnoreCase);

                            bool singleSignInOtpOnly = !singleSignInPasswordAuthEnabled &&
                                singleSignInOtpAuthEnabled &&
                                util.GetOTPSettings(hdnProjName.Value, "AxOTPAuth") == "true";
                            if (!string.IsNullOrEmpty(hdnKeepSigninLoginToken.Value))
                            {
                                string[] keepSigninAttempt = ConsumeKeepSigninLoginAttempt(
                                    hdnKeepSigninLoginToken.Value, axUserName.Value, hdnProjName.Value);
                                hdnKeepSigninLoginToken.Value = string.Empty;
                                bool passwordTicket = keepSigninAttempt != null &&
                                    keepSigninAttempt[6] == "password" && singleSignInPasswordAuthEnabled;
                                bool otpTicket = keepSigninAttempt != null &&
                                    keepSigninAttempt[6] == "otp" && singleSignInOtpOnly;
                                if (!passwordTicket && !otpTicket)
                                {
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                                        "javascript:SetLoginErrorMsg('Saved sign-in expired. Please try again.');", true);
                                    return;
                                }

                                hdnLastOpenpage.Value = keepSigninAttempt[3];
                                hdnKeepMeSignin.Value = keepSigninAttempt[4];
                                if (passwordTicket)
                                {
                                    singleSignInPassword = keepSigninAttempt[2];
                                    isSingleSignInLogin = true;
                                }
                            }

                            if (!singleSignInOtpOnly)
                            {
                                btnSubmit_Click(sender, e);
                                return;
                            }
                        }

                        string AxUserLevelLang = util.GetConfigAttrValue(hdnProjName.Value, "AxUserLevelLang");
                        string AxOTPAuth = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuth");
                        string AxStaySignIn = util.GetConfigAttrValue(hdnProjName.Value, "AxStaySignIn");
                        string _pwdAuth = string.Empty;
                        if (AxOTPAuth == "true" || AxUserLevelLang == "true")
                            _pwdAuth = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
                        if (AxUserLevelLang == "true")
                        {
                            //DB Call
                            //util.GetAxApps(hdnProjName.Value);
                            //string _dbLangDetails = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
                            if (_pwdAuth != string.Empty && _pwdAuth.Split('♣')[0] != string.Empty)
                            {
                                string ulLang = _pwdAuth.Split('♣')[0];
                                hdnLangs.Value = ulLang;
                            }
                            else if (_pwdAuth != string.Empty && _pwdAuth.Split('♣')[0] == string.Empty)
                            {
                                hdnLangs.Value = util.GetConfigAttrValue(hdnProjName.Value, "AxLanguages");
                            }
                            else
                            {
                                string ulLang = util.GetUserLevelLangFromDB(axUserName.Value);
                                if (ulLang != string.Empty && !ulLang.StartsWith("error:"))
                                {
                                    SavePwdAuthLangfromDB(ulLang, axUserName.Value, hdnProjName.Value);
                                    string _ulLang = ulLang.Split('♣')[0];
                                    if (_ulLang != "")
                                        hdnLangs.Value = ulLang;
                                    else
                                        hdnLangs.Value = util.GetConfigAttrValue(hdnProjName.Value, "AxLanguages");
                                }
                                if (ulLang.StartsWith("error:"))
                                {
                                    ulLang = ulLang.Replace("\"", "'").Replace("error:", "");
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + ulLang + "\");", true);
                                    return;
                                }
                                else
                                    hdnLangs.Value = util.GetConfigAttrValue(hdnProjName.Value, "AxLanguages");
                            }
                        }
                        else
                            hdnLangs.Value = util.GetConfigAttrValue(hdnProjName.Value, "AxLanguages");

                        if (AxOTPAuth == "true")
                        {
                            axOTPAuthCahrs = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthCahrs");
                            axOTPAuthExpiry = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthExpiry");
                            //string _pwdAuth = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
                            if (_pwdAuth != "")
                            {
                                string _pwdAuthflag = _pwdAuth.Split('♣')[1];
                                string _otpAuthflag = _pwdAuth.Split('♣')[2];
                                string _keepMeSignin = _pwdAuth.Split('♣')[6];
                                string usrErrorMessage = checkOtpUserInfo(_pwdAuth, axUserName.Value, "");
                                if (usrErrorMessage != string.Empty)
                                {
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + usrErrorMessage + "\");", true);
                                    return;
                                }
                                if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "t")
                                {
                                    panelUser.Visible = false;
                                    StringBuilder sb = new StringBuilder();
                                    sb.Append("<div class=\"control-group\"><div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><asp:Label ID=\"lblpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" runat=\"server\" meta:resourcekey=\"lblpwd\">Password</asp:Label></div><input id=\"axPassword\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"password\" autocomplete=\"off\" placeholder=\"\" name=\"axPassword\" title=\"Password\" required /><div class=\"fv-plugins-message-container invalid-feedback\"></div></div></div></div>");
                                    sb.Append("<div class=\"control-group my-8 mb-12\"><a href=\"javascript:void(0)\" class=\"link-primary fs-6 fw-boldest\" tabindex=\"0\" onclick=\"OpenForgotPwdNew()\"><asp:label id=\"lblForgot\" runat=\"server\" meta:resourcekey=\"lblForgot\">Forgot password?</asp:label></a></div>");
                                    if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                        sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");

                                    sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnSubmitNew\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkLoginFormHiden();\" /></div></div>");
                                    panelSignin.Visible = true;
                                    panelUser.Visible = false;
                                    panelPwd.Text = sb.ToString();
                                }
                                else if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "f" && _otpAuthflag != string.Empty && _otpAuthflag.ToLower() == "t")
                                {
                                    checkSecurityVal(hdnProjLang.Value);
                                    checkSecurityVal(hdnProjName.Value);
                                    if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                        staySignInOtp = "true";
                                    CallLoginService(false, axUserName.Value, hdnPuser.Value, hdnProjName.Value, hdnProjLang.Value, "", "true", "true", "false");
                                }
                            }
                            else
                            {
                                string _pwdotpdetails = util.GetUserLevelLangFromDB(axUserName.Value);
                                if (_pwdotpdetails != string.Empty && !_pwdotpdetails.StartsWith("error:"))
                                {
                                    checkSecurityVal(hdnProjLang.Value);
                                    checkSecurityVal(hdnProjName.Value);
                                    string _pwdAuthflag = _pwdotpdetails.Split('♣')[1];
                                    string _otpAuthflag = _pwdotpdetails.Split('♣')[2];
                                    string _keepMeSignin = _pwdotpdetails.Split('♣')[6];
                                    string usrErrorMessage = checkOtpUserInfo(_pwdotpdetails, axUserName.Value, "");
                                    if (usrErrorMessage != string.Empty)
                                    {
                                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + usrErrorMessage + "\");", true);
                                        return;
                                    }
                                    else
                                    {
                                        SavePwdAuthLangfromDB(_pwdotpdetails, axUserName.Value, hdnProjName.Value);
                                    }
                                    if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "t")
                                    {
                                        panelUser.Visible = false;
                                        StringBuilder sb = new StringBuilder();
                                        sb.Append("<div class=\"control-group\"><div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><asp:Label ID=\"lblpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" runat=\"server\" meta:resourcekey=\"lblpwd\">Password</asp:Label></div><input id=\"axPassword\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"password\" autocomplete=\"off\" placeholder=\"\" name=\"axPassword\" title=\"Password\" required /><div class=\"fv-plugins-message-container invalid-feedback\"></div></div></div></div>");
                                        sb.Append("<div class=\"control-group my-8 mb-12\"><a href=\"javascript:void(0)\" class=\"link-primary fs-6 fw-boldest\" tabindex=\"0\" onclick=\"OpenForgotPwdNew()\"><asp:label id=\"lblForgot\" runat=\"server\" meta:resourcekey=\"lblForgot\">Forgot password?</asp:label></a></div>");

                                        if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                            sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");

                                        sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnSubmitNew\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkLoginFormHiden();\" /></div></div>");
                                        panelSignin.Visible = true;
                                        panelUser.Visible = false;
                                        panelPwd.Text = sb.ToString();
                                    }
                                    else if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "f" && _otpAuthflag != string.Empty && _otpAuthflag.ToLower() == "t")
                                    {
                                        if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                            staySignInOtp = "true";
                                        CallLoginService(false, axUserName.Value, hdnPuser.Value, hdnProjName.Value, hdnProjLang.Value, "", "true", "true", "false");
                                    }
                                }
                                else
                                {
                                    if (_pwdotpdetails.StartsWith("error:"))
                                    {
                                        _pwdotpdetails = _pwdotpdetails.Replace("\"", "'").Replace("error:", "");
                                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + _pwdotpdetails + "\");", true);
                                        return;
                                    }
                                    else if (_pwdotpdetails == string.Empty)
                                    {
                                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"Invalid User Name.\");", true);
                                        return;
                                    }
                                    string _keepMeSignin = _pwdotpdetails.Split('♣')[6];
                                    panelUser.Visible = false;
                                    StringBuilder sb = new StringBuilder();
                                    sb.Append("<div class=\"control-group\"><div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><asp:Label ID=\"lblpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" runat=\"server\" meta:resourcekey=\"lblpwd\">Password</asp:Label></div><input id=\"axPassword\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"password\" autocomplete=\"off\" placeholder=\"\" name=\"axPassword\" title=\"Password\" required /><div class=\"fv-plugins-message-container invalid-feedback\"></div></div></div></div>");
                                    sb.Append("<div class=\"control-group my-8 mb-12\"><a href=\"javascript:void(0)\" class=\"link-primary fs-6 fw-boldest\" tabindex=\"0\" onclick=\"OpenForgotPwdNew()\"><asp:label id=\"lblForgot\" runat=\"server\" meta:resourcekey=\"lblForgot\">Forgot password?</asp:label></a></div>");

                                    if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                        sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");

                                    sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnSubmitNew\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkLoginFormHiden();\" /></div></div>");
                                    panelSignin.Visible = true;
                                    panelUser.Visible = false;
                                    panelPwd.Text = sb.ToString();
                                }
                            }
                        }
                        else
                        {
                            string _keepMeSignin = "";
                            string _nonOtpuser = GetPwdAuthLang(axUserName.Value, hdnProjName.Value);
                            if (_nonOtpuser != "")
                            {
                                string usrErrorMessage = checkOtpUserInfo(_nonOtpuser, axUserName.Value, "nonotp");
                                if (usrErrorMessage != string.Empty)
                                {
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + usrErrorMessage + "\");", true);
                                    return;
                                }
                                else
                                {
                                    _keepMeSignin = _nonOtpuser.Split('♣')[6];
                                }
                            }
                            else
                            {
                                string _UserDetails = util.GetUserLevelLangFromDB(axUserName.Value);
                                if (_UserDetails != string.Empty && !_UserDetails.StartsWith("error:"))
                                {
                                    string usrErrorMessage = checkOtpUserInfo(_UserDetails, axUserName.Value, "nonotp");
                                    if (usrErrorMessage != string.Empty)
                                    {
                                        ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + usrErrorMessage + "\");", true);
                                        return;
                                    }
                                    else
                                    {
                                        SavePwdAuthLangfromDB(_UserDetails, axUserName.Value, hdnProjName.Value);
                                        _keepMeSignin = _UserDetails.Split('♣')[6];
                                    }
                                }
                                else if (_UserDetails.StartsWith("error:"))
                                {
                                    _UserDetails = _UserDetails.Replace("\"", "'").Replace("error:", "");
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"" + _UserDetails + "\");", true);
                                    return;
                                }
                                else if (_UserDetails == string.Empty)
                                {
                                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"Invalid User Name.\");", true);
                                    return;
                                }
                            }

                            panelUser.Visible = false;
                            StringBuilder sb = new StringBuilder();
                            sb.Append("<div class=\"control-group\"><div class=\"fv-row mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-2\"><asp:Label ID=\"lblpwd\" class=\"form-label fw-boldest text-dark fs-6 mb-0\" runat=\"server\" meta:resourcekey=\"lblpwd\">Password</asp:Label></div><input id=\"axPassword\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-control form-control-solid\" tabindex=\"0\" type=\"password\" autocomplete=\"off\" placeholder=\"\" name=\"axPassword\" title=\"Password\" required /><div class=\"fv-plugins-message-container invalid-feedback\"></div></div></div></div>");
                            //sb.Append("<div class=\"hide control-group\" id=\"axLangFld\" runat=\"server\"><div class=\"fv-row my-8 mb-4 fv-plugins-icon-container\"><div class=\"input-icon left\"><div class=\"d-flex flex-stack mb-1\"><asp:Label ID=\"lblslctlang\" class=\"form-label fs-6 fw-boldest text-dark\" runat=\"server\" meta:resourcekey=\"lblslctlang\">Select Language</asp:Label></div><select class=\"form-select form-select-solid\" data-control=\"select2\" data-placeholder=\"Select Language\" data-allow-clear=\"true\" tabindex=\"0\" id=\"axLanguage\" name=\"axLanguage\" runat=\"server\" value=''></select><div class=\"fv-plugins-message-container invalid-feedback\"></div></div></div></div>");

                            sb.Append("<div class=\"control-group my-8 mb-12\"><a href=\"javascript:void(0)\" class=\"link-primary fs-6 fw-boldest\" tabindex=\"0\" onclick=\"OpenForgotPwdNew()\"><asp:label id=\"lblForgot\" runat=\"server\" meta:resourcekey=\"lblForgot\">Forgot password?</asp:label></a></div>");

                            if (_keepMeSignin == "T" && AxStaySignIn == "true")
                                sb.Append("<div class=\"control-group\"><div class=\"agform form-check form-switch form-check-custom form-check-solid px-1 align-self-end mb-4\" id=\"axstaysignin\" runat=\"server\" visible=\"false\"><div class=\"controls my-2\"><div class=\"input-icon left\"><input type=\"checkbox\" id=\"signedin\" runat=\"server\" class=\"m-wrap placeholder-no-fix form-check-input h-25px w-45px\" tabindex=\"0\" title=\"Keep me sign in?\" /><asp:Label runat=\"server\" ID=\"lblstaysin\" meta:resourcekey=\"lblstaysin\" class=\"form-check-label form-label col-form-label pb-1 fw-boldest text-dark fs-6 mb-0\" for=\"signedin\">Keep me sign in?</asp:Label></div></div></div></div>");

                            sb.Append("<div class=\"form-actions d-flex flex-row flex-column-fluid\"><div class=\"d-flex flex-row-fluid justify-content-between\"><a href=\"javascript:void(0)\" tabindex=\"0\" id=\"btnBackLink\" class=\"text-gray-600 d-flex my-auto fs-4 mt-4\" onclick=\"backToMainDiv()\"><span class=\"material-icons material-icons-style\">chevron_left</span>Back</a><input type=\"button\" value=\"Sign In\" title=\"Sign In\" TabIndex=\"0\" ID=\"btnSubmitNew\" class=\"btn btn-lg btn-primary mb-5 w-50\" onclick=\"return chkLoginFormHiden();\" /></div></div>");
                            panelSignin.Visible = true;
                            panelUser.Visible = false;
                            panelPwd.Text = sb.ToString();

                            //ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetNextExecTime('','');", true);
                            requestProcess_logtime += ObjExecTr.RequestProcessTime("Response");
                            string serverprocesstime = ObjExecTr.TotalServerElapsTime();
                            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetNextExecTime('" + serverprocesstime + "','" + requestProcess_logtime + "');", true);
                        }
                    }
                }
            }
        }
        else
        {
            string msg = "<error><msg>Wrong Captcha, Please Try Again.</msg></error>";
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg('" + msg + "');", true);
        }
    }

    protected string checkOtpUserInfo(string _pwdotpdetails, string _thisUser, string noOtp)
    {
        string msg = string.Empty;
        try
        {
            string _isUserActive = _pwdotpdetails.Split('♣')[3];
            if (_isUserActive == "F")
            {
                msg = "Inactive User.";
                return msg;
            }
            else if (_isUserActive == "ET")
            {
                msg = "Username: " + _thisUser + " is not activated.";
                return msg;
            }
            if (noOtp == "")
            {
                string _userLevelOtp = _pwdotpdetails.Split('♣')[2];
                string _userEmailId = _pwdotpdetails.Split('♣')[4];
                string _userMobileNo = _pwdotpdetails.Split('♣')[5];
                if (_userEmailId == "" && _userMobileNo == "" && _userLevelOtp.ToLower() == "t")
                {
                    msg = _thisUser + " does not set for email id or mobile number to send OTP. Please contact the Administrator to update the User Details.";
                    return msg;
                }
            }
        }
        catch (Exception ex) { }
        return msg;
    }

    protected string GetClientLocale(string timeDiff)
    {
        string strCL = string.Empty;
        try
        {
            checkSecurityVal(hdnClientDt.Value);
            strCL = hdnClientDt.Value;
            strCL = strCL + "*" + timeDiff;
        }
        catch (Exception ex)
        { }
        return strCL;
    }

    protected void OpenIdBtnclick_Click(object sender, EventArgs e)
    {
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        isMobDevice = hdnMobDevice.Value;
        hybridGUID = hdnHybridGUID.Value;
        hybridDeviceId = hdnHybridDeviceId.Value;
        timeZone = hdnTimeZone.Value;
        //if (signedin.Checked)
        //    staySignIn = "true";
        //else
        //    staySignIn = "false";
        staySignIn = hdnKeepMeSignin.Value;
        if (staySignIn == "")
            staySignIn = "false";
        string _thisKeys = GetSSOClientKeys("openid");
        if (_thisKeys != "")
        {
            openIdclientKey = _thisKeys.Split('♦')[0];
            openIdsecretKey = _thisKeys.Split('♦')[1];
        }
        GetSocialCredentials("openid");
    }

    protected string GetSSOClientKeys(string ssotype)
    {
        string keys = string.Empty;
        try
        {
            string _thisclientKey = string.Empty;
            string _thisosecretKey = string.Empty;
            string _strProj = Session["Project"].ToString();
            string SSOJsoncontent = string.Empty;
            if (_jsoncontents != null && _jsoncontents.ContainsKey(Constants.AXSSO_CONN_KEY))
                SSOJsoncontent = _jsoncontents[Constants.AXSSO_CONN_KEY];
            else
            {
                SSOJsoncontent = util.GetAllSettings(_strProj, Constants.AXSSO_CONN_KEY);
            }
            if (SSOJsoncontent != string.Empty)
            {
                JObject config = JObject.Parse(SSOJsoncontent);
                foreach (var section in config)
                {
                    if (section.Key == "openid")
                    {
                        JObject sectionObject = section.Value as JObject;
                        if (sectionObject != null)
                        {
                            foreach (JProperty property in sectionObject.Properties())
                            {
                                switch (property.Name)
                                {
                                    case "openidclientkey":
                                        _thisclientKey = property.Value.ToString();
                                        break;
                                    case "openidsecretkey":
                                        _thisosecretKey = property.Value.ToString();
                                        break;
                                    case "openiddomain":
                                        Session["openiddomain"] = property.Value.ToString();
                                        break;
                                    case "openidredirecturl":
                                        ssoredirecturl = property.Value.ToString();
                                        Session["OpenIdssoredirecturl"] = property.Value.ToString();
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            keys = _thisclientKey + '♦' + _thisosecretKey;
        }
        catch (Exception ex)
        {
            keys = string.Empty;
        }
        return keys;
    }

    protected void btnOTPLogin_Click(object sender, EventArgs e)
    {
        if (ViewState["StopProcessing"] != null && (bool)ViewState["StopProcessing"])
            return;
        string[] attempt = GetLoginAttempt(hdnLoginAttempt.Value, true, hdnProjName.Value);
        if (attempt == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                "javascript:SetLoginErrorMsg('Login attempt expired. Please start again.');", true);
            return;
        }
        if (hdnOtpauth.Value != string.Empty)
        {
            Util.Util utils = new Util.Util();
            if (Session["axApps"] == null || Session["axApps"].ToString() == "")
            {
                utils.GetAxApps(attempt[1]);
            }
            string _otpAuth = utils.GetOTPAuth(attempt[0], attempt[1]);
            if (_otpAuth != string.Empty)
            {
                string[] _thisDetails = _otpAuth.Split('♣');
                checkSecurityVal(hdnOtpauth.Value);
                if (_thisDetails[0] == hdnOtpauth.Value)
                {
                    RemoveOtpLoginAttempt(hdnLoginAttempt.Value, attempt[1]);
                    strParams.Append("<input type=hidden name=\"hdnAxGKey\" value=\"" + _thisDetails[1] + "\">");
                    strParams.Append("<input type=hidden name=\"hdnLanguage\" value=\"" + _thisDetails[2] + "\">");
                    checkSecurityVal(hdnSrtforLogin.Value);
                    strParams.Append("<input type=hidden name=\"hdnSSTime\" value=\"" + hdnSrtforLogin.Value + "\">");
                    if (hdnKeepMeSignin.Value == "true")
                    {
                        strParams.Append("<input type=hidden name=\"hdnKeepMeSignin\" value=\"" + hdnKeepMeSignin.Value + "\">");
                    }
                    requestProcess_logtime += ObjExecTr.RequestProcessTime("Response");

                    string setIns = string.Empty;
                    if (Session["queryProj"] != null)
                        setIns = "javascript:SetInstance('" + _thisDetails[4] + "','" + _thisDetails[3] + "','true','" + requestProcess_logtime + "','" + ObjExecTr.TotalServerElapsTime() + "');";
                    else
                        setIns = "javascript:SetInstance('" + _thisDetails[4] + "','" + _thisDetails[3] + "','false','" + requestProcess_logtime + "','" + ObjExecTr.TotalServerElapsTime() + "');";
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns + "window.document.form2.submit();", true);
                }
                else
                {
                    panelSignin.Visible = true;
                    panelUser.Visible = false;
                    string setIns = "javascript:otpExpiresError('Invalid OTP');";
                    ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns, true);
                }
            }
            else
            {
                panelSignin.Visible = true;
                panelUser.Visible = false;
                string setIns = "javascript:otpExpiresError('OTP expired.');";
                ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns, true);
            }
        }
        else
        {
            panelSignin.Visible = true;
            panelUser.Visible = false;
            string setIns = "javascript:otpExpiresError('Please enter OTP');";
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", setIns, true);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string chkPendingOtp(string stsotpauth, string loginAttempt, string project, string csrfToken)
    {
        if (csrfToken == "" || Util.Util.CheckCrossScriptingInString(csrfToken))
            throw new SecurityException("CSRF Attack Detected!");
        if (Util.Util.CheckCrossScriptingInString(project) || Util.Util.ContainsXSS(project))
            throw new SecurityException("Invalid format.");
        string[] attempt = GetLoginAttempt(loginAttempt, true, project);
        if (attempt == null)
            return "LoginExpired";
        return chkOtp(stsotpauth, attempt[1], attempt[0], csrfToken);
    }

    [WebMethod]
    public static string chkOtp(string stsotpauth, string proj, string username, string csrfToken)
    {
        string res = string.Empty;
        try
        {
        if (csrfToken == "" || Util.Util.CheckCrossScriptingInString(csrfToken) || Util.Util.CheckCrossScriptingInString(stsotpauth) || Util.Util.CheckCrossScriptingInString(proj) || Util.Util.CheckCrossScriptingInString(username))
            throw new SecurityException("Invalid format.");

        if (csrfToken == "" || Util.Util.ContainsXSS(csrfToken) || Util.Util.ContainsXSS(stsotpauth) || Util.Util.ContainsXSS(proj) || Util.Util.ContainsXSS(username))
            throw new SecurityException("Invalid format.");

            if (stsotpauth != null && stsotpauth != string.Empty)
            {
        Util.Util utils = new Util.Util();
        if (HttpContext.Current.Session["axApps"] == null || HttpContext.Current.Session["axApps"].ToString() == "")
                {
            utils.GetAxApps(proj);
    }
                string _otpAuth = utils.GetOTPAuth(username, proj);
                if (_otpAuth != string.Empty)
    {
                    string[] _thisDetails = _otpAuth.Split('♣');
                    if (_thisDetails[0] == stsotpauth)
                    {
                        res = "success";
    }
                    else
                    {
                        res = "InvalidOTP";
                    }
                }
                else
                {
                    res = "OTPexpired";
                }
            }
            else
            {
                res = "PleaseenterOTP";
            }
        }
        catch (Exception ex) { }

        return res;
    }

    [WebMethod]
    public static string Getlang(string proj, string username, string csrfToken)
    {
        if (HttpContext.Current.Session["AntiforgeryToken"] == null || csrfToken != HttpContext.Current.Session["AntiforgeryToken"].ToString())
        {
            throw new SecurityException("CSRF Attack Detected!");
        }
        if (Util.Util.CheckCrossScriptingInString(proj) || Util.Util.CheckCrossScriptingInString(username))
            throw new SecurityException("Invalid format.");
        if (Util.Util.ContainsXSS(proj) || Util.Util.ContainsXSS(username))
            throw new SecurityException("Invalid format.");

        string res = string.Empty;
        Util.Util utils = new Util.Util();
        utils.GetAxApps(proj);
        string _dbLangDetails = GetPwdAuthLang(username, proj);
        if (_dbLangDetails != string.Empty && _dbLangDetails.Split('♣')[0] != string.Empty)
        {
            string ulLang = _dbLangDetails.Split('♣')[0];
            res = ulLang;
        }
        else if (_dbLangDetails != string.Empty && _dbLangDetails.Split('♣')[0] == string.Empty)
        {
            res = utils.GetConfigAttrValue(proj, "AxLanguages");
        }
        else
        {
            string ulLang = utils.GetUserLevelLangFromDB(username);
            if (ulLang != string.Empty && !ulLang.StartsWith("error:"))
            {
                SavePwdAuthLangfromDB(ulLang, username, proj);
                string _ulLang = ulLang.Split('♣')[0];
                if (_ulLang != "")
                    res = ulLang;
                else
                    res = utils.GetConfigAttrValue(proj, "AxLanguages");
            }
            else if (ulLang.StartsWith("error:"))
            {
                ulLang = ulLang.Replace("\"", "'");
                res = ulLang;
            }
            else
                res = utils.GetConfigAttrValue(proj, "AxLanguages");
        }
        return res;
    }
    protected void btnResendOtp_Click(object sender, EventArgs e)
    {
        if (ViewState["StopProcessing"] != null && (bool)ViewState["StopProcessing"])
            return;
        string[] attempt = GetLoginAttempt(hdnLoginAttempt.Value, true, hdnProjName.Value);
        if (attempt == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript",
                "javascript:SetLoginErrorMsg('Login attempt expired. Please start again.');", true);
            return;
        }
        string userName = attempt[0];
        hdnProjName.Value = attempt[1];
        checkSecurityVal(hdnProjLang.Value);
        checkSecurityVal(hdnProjName.Value);
        if (ConfigurationManager.AppSettings["axThemeFolder"] != null && ConfigurationManager.AppSettings["axThemeFolder"].ToString() != "")
            axThemeStyleFolder = ConfigurationManager.AppSettings["axThemeFolder"].ToString();
        axOTPAuthCahrs = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthCahrs");
        axOTPAuthExpiry = util.GetOTPSettings(hdnProjName.Value, "AxOTPAuthExpiry");
        string _pwdAuth = "";
        if (HttpContext.Current.Session != null && HttpContext.Current.Session["PwdAuthLang-" + userName] != null)
            _pwdAuth = HttpContext.Current.Session["PwdAuthLang-" + userName].ToString();
        else
            _pwdAuth = GetPwdAuthLang(userName, hdnProjName.Value);
        if (_pwdAuth != "")
        {
            string _otpAuthflag = _pwdAuth.Split('♣')[2];
            string _pwdAuthflag = _pwdAuth.Split('♣')[1];
            if (_otpAuthflag != string.Empty && _otpAuthflag.ToLower() == "t")
                axOTPAuthDbFlag = "true";
            if (_pwdAuthflag != string.Empty && _pwdAuthflag.ToLower() == "t")
                axPwbAuthDbFlag = "true";
            CallLoginService(false, userName, hdnPuser.Value, hdnProjName.Value, hdnProjLang.Value, "", "true", axOTPAuthDbFlag, axPwbAuthDbFlag);
        }
        else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Javascript", "javascript:SetLoginErrorMsg(\"Error occurred. Please try again or contact administrator.\");", true);
        }
    }

    public static void SavePwdAuthLangfromDB(string strpwdlang, string username, string proj)
    {
        try
        {
            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session["PwdAuthLang-" + proj + "-" + username] = strpwdlang;
                HttpContext.Current.Session["PwdAuthLang-" + username] = strpwdlang;
            }

            Util.Util utils = new Util.Util();
            string fdKeypwdOtpAuth = Constants.REDISPWDOTPAUTHLANG;
            string schemaName = string.Empty;
            if (HttpContext.Current.Session["dbuser"] != null)
            {
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            }
            else
            {
                utils.GetAxApps(proj);
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            }
            //FDW fdwObj = FDW.Instance;
            FDW fdwObj = new FDW(proj);
            fdwObj.SaveInRedisServer(utils.GetRedisServerkey(fdKeypwdOtpAuth, username), strpwdlang, fdKeypwdOtpAuth);
        }
        catch (Exception ex)
        { }
    }

    public static string GetPwdAuthLang(string username, string proj)
    {
        string res = string.Empty;
        try
        {
            string sessionCacheKey = "PwdAuthLang-" + proj + "-" + username;
            if (HttpContext.Current.Session != null &&
                HttpContext.Current.Session[sessionCacheKey] != null)
                return HttpContext.Current.Session[sessionCacheKey].ToString();

            Util.Util utils = new Util.Util();
            string fdKeypwdOtpAuth = Constants.REDISPWDOTPAUTHLANG;
            string schemaName = string.Empty;
            if (HttpContext.Current.Session["dbuser"] != null)
            {
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            }
            else
            {
                utils.GetAxApps(proj);
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            }
            //FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            //if (fObj == null)
            FDR fObj = new FDR(proj);
            if (fObj != null)
            {
                res = fObj.StringFromRedis(utils.GetRedisServerkey(fdKeypwdOtpAuth, username), schemaName);
                if (res != string.Empty)
                {
                    HttpContext.Current.Session[sessionCacheKey] = res;
                    HttpContext.Current.Session["PwdAuthLang-" + username] = res;
                }
            }
        }
        catch (Exception ex)
        { }
        return res;
    }
    [WebMethod]
    public static void browserInfo(string brInfo)
    {
        try
        {
            if (!string.IsNullOrEmpty(brInfo) && HttpContext.Current.Session["loginPrivateKey-" + HttpContext.Current.Session.SessionID] != null)
            {
                var payload = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(brInfo);
                string encryptedAesKey = payload.key;
                string aesEncryptedData = payload.data;

                using (RSA rsa = RSA.Create())
                {
                    rsa.FromXmlString(HttpContext.Current.Session["loginPrivateKey-" + HttpContext.Current.Session.SessionID].ToString());
                    byte[] encryptedKeyBytes = Convert.FromBase64String(encryptedAesKey);
                    byte[] decryptedKeyBytes = rsa.Decrypt(encryptedKeyBytes, RSAEncryptionPadding.Pkcs1);
                    string aesKeyBase64 = Encoding.UTF8.GetString(decryptedKeyBytes);
                    byte[] keyBytes = Convert.FromBase64String(aesKeyBase64);

                    // Decrypt AES data
                    byte[] aesBytes = Convert.FromBase64String(aesEncryptedData);
                    var decrypted = DecryptWithAesBase64(aesEncryptedData, keyBytes);
                    string browserInfo = decrypted;

                    HttpContext.Current.Session["clientIpAddress"] = browserInfo.Split('♣')[0];
                    HttpContext.Current.Session["clientBrInfo"] = browserInfo.Split('♣')[1];
                }
            }
        }
        catch (Exception ex)
        { }
    }

    [WebMethod]
    public static void LoggedPreviTab(string uInfo)
    {
        try
        {
            string project = uInfo.Split('~')[0];
            string existSid = uInfo.Split('~')[1];
            string existUser = uInfo.Split('~')[2];
            HttpContext.Current.Session["AxTrace"] = "true";
            string result = string.Empty;
            string _axApps = HttpContext.Current.Session["axApps"].ToString();
            string _axProps = HttpContext.Current.Application["axProps"].ToString();
            LogFile.Log logobj = new LogFile.Log();
            string errorLog = logobj.CreateLog("Calling Signout ws", existSid, "Signout", "new");
            if (errorLog != "")
                errorLog = errorLog.Replace("\\", "\\\\");
            _axApps = _axApps.Replace(@"\", "\\\\");
            string signOutJson = "{\"logout\":{\"axpapp\":\"" + project + "\",\"username\":\"" + existUser + "\",\"sessionid\":\"" + existSid + "\",\"trace\":\"" + errorLog + "\"},\"axapps\":\"" + _axApps + "\",\"axprops\":\"" + _axProps + "\"}";
            string clientIpAddress = string.Empty;
            result = ALCClient.CallALCClientLogout(existUser, signOutJson);
            try
            {
                Util.Util util = new Util.Util();
                util.RemoveLoggedUserDetails(project, existSid, existUser);
            }
            catch (Exception ex) { }
            if (HttpContext.Current.Session["Project"] != null)
                HttpContext.Current.Session["Project"] = null;
            try
            {
                var lstAutKeys = HttpContext.Current.Session.Keys.Cast<string>().Where(x => x.StartsWith("AxStrConfig-")).ToList();
                if (lstAutKeys.Count > 0)
                {
                    foreach (string _key in lstAutKeys)
                        HttpContext.Current.Session.Remove(_key);
                }
            }
            catch (Exception ex) { }
            HttpContext.Current.Session.Remove("LoginWith");
        }
        catch (Exception ex) { }
    }

    private void AxiUserLogin()
    {
        try
        {
            if (Request.QueryString["axi"] != null && Request.QueryString["axi"] != "")
            {
                System.Web.Configuration.SessionStateSection sessionStateSection = (System.Web.Configuration.SessionStateSection)ConfigurationManager.GetSection("system.web/sessionState");
                string cookieName = sessionStateSection.CookieName;
                HttpCookie mycookie = new HttpCookie(cookieName);
                mycookie.Expires = DateTime.Now.AddDays(-1);
                HttpContext.Current.Response.Cookies.Add(mycookie);
                System.Web.HttpContext.Current.Session.Abandon();
                SessionIDManager manager = new SessionIDManager();
                manager.RemoveSessionID(System.Web.HttpContext.Current);
                var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
                var isRedirected = true;
                var isAdded = true;
                manager.SaveSessionID(System.Web.HttpContext.Current, newId, out isRedirected, out isAdded);
                string axiinfo = "";
                string axiinfoKey = Request.QueryString["axi"].ToString();
                if (axiinfoKey != "")
                {
                    axiinfoKey = util.encrtptDecryptAES(axiinfoKey, false);
                    string schema = axiinfoKey.Split('-')[0];
                    Util.Util utils = new Util.Util();
                    //logobj.CreateLog("Exception in AxiUserLogin - axiinfoKey:" + axiinfoKey, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    try
                    {
                        HttpContext.Current.Session.Remove("AppAllSettingsKey-" + schema);
                    }
                    catch (Exception) { }
                    Session["AxiProjectFirst"] = "true";
                    utils.GetAxApps(schema);
                    //logobj.CreateLog("Exception in AxiUserLogin - after GetAxApps schema:" + schema, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    FDR fObj = new FDR(schema);
                    if (fObj != null)
                    {
                        //logobj.CreateLog("Exception in AxiUserLogin - before ReadKeyStringValueNoSchema:", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                        string res = fObj.ReadKeyStringValueNoSchema(axiinfoKey);
                        //logobj.CreateLog("Exception in AxiUserLogin - after ReadKeyStringValueNoSchema:" + res, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                        if (res != string.Empty)
                        {
                            AxiLoginInfoKey = axiinfoKey;
                            Session["AxiInfoLogin"] = res;
                            axiinfo = util.encrtptDecryptAES(res, false);
                            //logobj.CreateLog("Exception in AxiUserLogin - after axiinfo:" + axiinfo, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                            //FDW fdwObj = new FDW(schema);
                            //ArrayList raxiKey = new ArrayList();
                            //raxiKey.Add(axiinfoKey);
                            //fdwObj.DeleteKeys(raxiKey);
                        }
                    }
                }
                //string axiinfo = Request.QueryString["axi"].ToString();
                //axiinfo = util.encrtptDecryptAES(axiinfo, false);
                if (axiinfo != "")
                {
                    string _SchemaName = axiinfo.Split('~')[0];
                    _SchemaName = _SchemaName.Split('=')[1];
                    string _UName = axiinfo.Split('~')[1];
                    _UName = _UName.Split('=')[1];
                    string _Email = axiinfo.Split('~')[2];
                    _Email = _Email.Split('=')[1];
                    AxiProjectLogin = "true";
                    string isprimary = axiinfo.Split('~')[3];
                    isprimary = isprimary.Split('=')[1];
                    if (isprimary == "T")
                        AxiIsPrimary = "true";
                    else
                        AxiIsPrimary = "false";

                    string _password = axiinfo.Split('~')[4];
                    _password = _password.Split('=')[1];

                    string _keepMeSignin = axiinfo.Split('~')[5];
                    _keepMeSignin = _keepMeSignin.Split('=')[1];
                    if (_keepMeSignin == "true")
                        staySignIn = _keepMeSignin;

                    string _brId = axiinfo.Split('~')[6];
                    _brId = _brId.Split('=')[1];
                    if (_brId != "")
                        hdnBwsrid.Value = _brId;
                    //logobj.CreateLog("Exception in AxiUserLogin - before CallLoginService:", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    try
                    {
                        HttpContext.Current.Session.Remove("AppAllSettingsKey-" + _SchemaName);
                    }
                    catch (Exception) { }
                    CallLoginService(false, _UName, _password, _SchemaName, "English", "");
                }
                else
                {
                    //logobj.CreateLog("Exception in AxiUserLogin - else ", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    string loginPath = util.LOGINPATH;
                    loginPath = loginPath.Substring(3);
                    Response.Redirect(loginPath + "?error=Query string in not valid.");
                }
            }
        }
        catch (Exception ex)
        {
            //logobj.CreateLog("Exception in AxiUserLogin - " + ex.Message, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");

            string loginPath = util.LOGINPATH;
            loginPath = loginPath.Substring(3);
            Response.Redirect(loginPath + "?error=" + ex.Message);
        }
    }

    protected void btnAxiLogin_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["axi"] != null && Request.QueryString["axi"] != "")
            {
                System.Web.Configuration.SessionStateSection sessionStateSection = (System.Web.Configuration.SessionStateSection)ConfigurationManager.GetSection("system.web/sessionState");
                string cookieName = sessionStateSection.CookieName;
                HttpCookie mycookie = new HttpCookie(cookieName);
                mycookie.Expires = DateTime.Now.AddDays(-1);
                HttpContext.Current.Response.Cookies.Add(mycookie);
                System.Web.HttpContext.Current.Session.Abandon();
                SessionIDManager manager = new SessionIDManager();
                manager.RemoveSessionID(System.Web.HttpContext.Current);
                var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
                var isRedirected = true;
                var isAdded = true;
                manager.SaveSessionID(System.Web.HttpContext.Current, newId, out isRedirected, out isAdded);
                string axiinfo = "";
                string axiinfoKey = Request.QueryString["axi"].ToString();
                if (axiinfoKey != "")
                {
                    axiinfoKey = util.encrtptDecryptAES(axiinfoKey, false);
                    string schema = axiinfoKey.Split('-')[0];
                    Util.Util utils = new Util.Util();
                    //logobj.CreateLog("Exception in AxiUserLogin - axiinfoKey:" + axiinfoKey, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    try
                    {
                        HttpContext.Current.Session.Remove("AppAllSettingsKey-" + schema);
                    }
                    catch (Exception) { }
                    Session["AxiProjectFirst"] = "true";
                    utils.GetAxApps(schema);
                    //logobj.CreateLog("Exception in AxiUserLogin - after GetAxApps schema:" + schema, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    FDR fObj = new FDR(schema);
                    if (fObj != null)
                    {
                        //logobj.CreateLog("Exception in AxiUserLogin - before ReadKeyStringValueNoSchema:", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                        string res = fObj.ReadKeyStringValueNoSchema(axiinfoKey);
                        //logobj.CreateLog("Exception in AxiUserLogin - after ReadKeyStringValueNoSchema:" + res, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                        if (res != string.Empty)
                        {
                            AxiLoginInfoKey = axiinfoKey;
                            Session["AxiInfoLogin"] = res;
                            axiinfo = util.encrtptDecryptAES(res, false);
                            //logobj.CreateLog("Exception in AxiUserLogin - after axiinfo:" + axiinfo, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                            //FDW fdwObj = new FDW(schema);
                            //ArrayList raxiKey = new ArrayList();
                            //raxiKey.Add(axiinfoKey);
                            //fdwObj.DeleteKeys(raxiKey);
                        }
                    }
                }
                //string axiinfo = Request.QueryString["axi"].ToString();
                //axiinfo = util.encrtptDecryptAES(axiinfo, false);
                if (axiinfo != "")
                {
                    string _SchemaName = axiinfo.Split('~')[0];
                    _SchemaName = _SchemaName.Split('=')[1];
                    string _UName = axiinfo.Split('~')[1];
                    _UName = _UName.Split('=')[1];
                    string _Email = axiinfo.Split('~')[2];
                    _Email = _Email.Split('=')[1];
                    AxiProjectLogin = "true";
                    string isprimary = axiinfo.Split('~')[3];
                    isprimary = isprimary.Split('=')[1];
                    if (isprimary == "T")
                        AxiIsPrimary = "true";
                    else
                        AxiIsPrimary = "false";

                    string _password = axiinfo.Split('~')[4];
                    _password = _password.Split('=')[1];

                    string _keepMeSignin = axiinfo.Split('~')[5];
                    _keepMeSignin = _keepMeSignin.Split('=')[1];
                    if (_keepMeSignin == "true")
                        staySignIn = _keepMeSignin;

                    string _brId = axiinfo.Split('~')[6];
                    _brId = _brId.Split('=')[1];
                    if (_brId != "")
                        hdnBwsrid.Value = _brId;
                    //logobj.CreateLog("Exception in AxiUserLogin - before CallLoginService:", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    try
                    {
                        HttpContext.Current.Session.Remove("AppAllSettingsKey-" + _SchemaName);
                    }
                    catch (Exception) { }
                    CallLoginService(false, _UName, _password, _SchemaName, "English", "");
                }
                else
                {
                    //logobj.CreateLog("Exception in AxiUserLogin - else ", HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");
                    string loginPath = util.LOGINPATH;
                    loginPath = loginPath.Substring(3);
                    Response.Redirect(loginPath + "?error=Query string in not valid.");
                }
            }
        }
        catch (Exception ex)
        {
            //logobj.CreateLog("Exception in AxiUserLogin - " + ex.Message, HttpContext.Current.Session.SessionID, "AxiUserLogin", "", "true");

            string loginPath = util.LOGINPATH;
            loginPath = loginPath.Substring(3);
            Response.Redirect(loginPath + "?error=" + ex.Message);
        }
    }
}

public class SignInRequest
{
    public string hdnBwsrid { get; set; }
    public string csrfToken { get; set; }
    public string projVal { get; set; }
}
