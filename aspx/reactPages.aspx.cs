using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class aspx_reactPages : System.Web.UI.Page
{
    public string direction = "ltr";
    public string langType = "en";
    Util.Util util;
    protected override void InitializeCulture()
    {
        if (Session["language"] != null)
        {
            util = new Util.Util();
            string dirLang = string.Empty;
            dirLang = util.SetCulture(Session["language"].ToString().ToUpper());
            if (!string.IsNullOrEmpty(dirLang))
            {
                direction = dirLang.Split('-')[0];
                langType = dirLang.Split('-')[1];
            }
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Util.Util util = new Util.Util();
        if (Session["project"] == null)
        {
            SessionExpired();
            return;
        }
        else if (!util.CheckValidLogin())
        {
            SessionExpired();
            return;
        }

        string pageId = string.Empty;
        string pageCaption = string.Empty;
        string loadtemplate = string.Empty;
        string loadInbox = string.Empty;

        string path = string.Empty;
        string htmlFileName = string.Empty;
        string htmlTemplateName = string.Empty;
        string htmlPageId = string.Empty;
        string axpertWebUrl = string.Empty;
        string projectName = HttpContext.Current.Session["Project"].ToString();
        string schemaName = HttpContext.Current.Session["dbuser"].ToString();
        string sessionId = HttpContext.Current.Session.SessionID;
        string errorLog = string.Empty;

        string dbType = string.Empty;
        if (!string.IsNullOrEmpty(HttpContext.Current.Session["axdb"].ToString()))
            dbType = HttpContext.Current.Session["axdb"].ToString().ToLower();

        LogFile.Log logobj = new LogFile.Log();
        ASBExt.WebServiceExt asbExt = new ASBExt.WebServiceExt();

        if (Request.QueryString != null && Request.QueryString["load"] != null)
        {
            pageId = Request.QueryString["load"].ToString();
        }

        if (Request.QueryString != null && Request.QueryString["loadcaption"] != null)
        {
            pageCaption = Request.QueryString["loadcaption"].ToString();
        }
        if (Request.QueryString != null && Request.QueryString["loadtemplate"] != null)
        {
            loadtemplate = Request.QueryString["loadtemplate"].ToString();
        }
        if (Request.QueryString != null && Request.QueryString["inbox"] != null)
        {
            loadInbox = Request.QueryString["inbox"].ToString();
        }

        if (pageId != string.Empty)
        {
            string sqlResult = string.Empty;
            string sqlQuery = string.Empty;
            string userName = HttpContext.Current.Session["username"].ToString();

            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File Name Get Choices", sessionId, "HTMLPage", "new");
            string inputXML = "<sqlresultset axpapp='" + projectName + "' sessionid='" + sessionId + "' trace='" + errorLog + "' appsessionkey='" + HttpContext.Current.Session["AppSessionKey"].ToString() + "' username='" + userName + "' ><sql>";
            if (dbType.ToLower() == "oracle")
            {
                sqlQuery = "select replace(caption, ' ', '_') || '_' || replace(name, 'RP', '') || '.html' as htmlfilename from axpages where name='RP" + pageId + "'";
            }
            else // DbType is "ms sql" OR "postgresql" OR "postgre" OR "mariadb" OR "mysql"
            {
                sqlQuery = "select concat(replace(caption, ' ', '_'), '_', replace(name, 'RP', ''), '.html') as htmlfilename from axpages where name='RP" + pageId + "'";
            }
            sqlQuery = util.CheckSpecialChars(sqlQuery);
            inputXML += sqlQuery + " </sql>" + HttpContext.Current.Session["axApps"].ToString() + HttpContext.Current.Application["axProps"].ToString() + HttpContext.Current.Session["axGlobalVars"].ToString() + HttpContext.Current.Session["axUserVars"].ToString() + "</sqlresultset>";
            logobj.CreateLog("Call Get HTML File Name Get Choices WS" + inputXML, sessionId, "CallGetFileName-ReactPages-Ws", "");
            sqlResult = asbExt.CallGetChoiceWS("", inputXML);

            if (sqlResult == string.Empty || (sqlResult.StartsWith("<error>")) || (sqlResult.Contains("error")))
            {
                Response.Redirect("err.aspx?errmsg=" + util.ParseXmlErrorMsgNode(sqlResult));
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(sqlResult);
                XmlNodeList xml = doc.SelectNodes("//row//HTMLFILENAME | //row//htmlfilename");
                htmlPageId = pageId;

                string result = string.Empty;
                if (xml.Count > 0)
                {
                    result = xml[0].InnerText;
                }

                if (result.EndsWith(".html"))
                {
                    htmlFileName = result;
                }
            }
        }
        else if (pageCaption != string.Empty)
        {
            string sqlResult = string.Empty;
            string sqlQuery = string.Empty;
            string userName = HttpContext.Current.Session["username"].ToString();

            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File Name Get Choices", sessionId, "HTMLPage", "new");
            string inputXML = "<sqlresultset axpapp='" + projectName + "' sessionid='" + sessionId + "' trace='" + errorLog + "' appsessionkey='" + HttpContext.Current.Session["AppSessionKey"].ToString() + "' username='" + userName + "' ><sql>";
            if (dbType.ToLower() == "oracle")
            {
                sqlQuery = "select replace(caption, ' ', '_') || '_' || replace(name, 'RP', '') || '.html' as htmlfilename,replace(name, 'RP', '') as pageId  from axpages where lower(caption) = lower('" + pageCaption + "') and name like 'RP%'";
            }
            else // DbType is "ms sql" OR "postgresql" OR "postgre" OR "mariadb" OR "mysql"
            {
                sqlQuery = "select concat(replace(caption, ' ', '_'), '_', replace(name, 'RP', ''), '.html') as htmlfilename,replace(name, 'RP', '') as pageId from axpages where lower(caption) = lower('" + pageCaption + "') and name like 'RP%'";
            }
            sqlQuery = util.CheckSpecialChars(sqlQuery);
            inputXML += sqlQuery + " </sql>" + HttpContext.Current.Session["axApps"].ToString() + HttpContext.Current.Application["axProps"].ToString() + HttpContext.Current.Session["axGlobalVars"].ToString() + HttpContext.Current.Session["axUserVars"].ToString() + "</sqlresultset>";
            logobj.CreateLog("Call Get React File Name Get Choices WS" + inputXML, sessionId, "CallGetFileName-ReactPages-Ws", "");
            sqlResult = asbExt.CallGetChoiceWS("", inputXML);

            if (sqlResult == string.Empty || (sqlResult.StartsWith("<error>")) || (sqlResult.Contains("error")))
            {
                Response.Redirect("err.aspx?errmsg=" + util.ParseXmlErrorMsgNode(sqlResult));
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(sqlResult);
                XmlNodeList xml = doc.SelectNodes("//row//HTMLFILENAME | //row//htmlfilename");
                XmlNodeList _xmlPageId = doc.SelectNodes("//row//PAGEID | //row//pageid");
                string result = string.Empty;
                if (xml.Count > 0)
                {
                    result = xml[0].InnerText;
                }
                if (_xmlPageId.Count > 0)
                {
                    htmlPageId = _xmlPageId[0].InnerText;
                }

                if (result.EndsWith(".html"))
                {
                    htmlFileName = result;
                }
            }
        }
        else if (loadInbox != string.Empty)
        {
            string sqlResult = string.Empty;
            string sqlQuery = string.Empty;
            string userName = HttpContext.Current.Session["username"].ToString();

            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File Name Get Choices", sessionId, "HTMLPage", "new");
            string inputXML = "<sqlresultset axpapp='" + projectName + "' sessionid='" + sessionId + "' trace='" + errorLog + "' appsessionkey='" + HttpContext.Current.Session["AppSessionKey"].ToString() + "' username='" + userName + "' ><sql>";
            if (dbType.ToLower() == "oracle")
            {
                sqlQuery = "select replace(caption, ' ', '_') || '_' || replace(name, 'RP', '') || '.html' as htmlfilename,replace(name, 'RP', '') as pageId  from axpages where lower(caption) = lower('inbox') and name like 'RP%'";
            }
            else // DbType is "ms sql" OR "postgresql" OR "postgre" OR "mariadb" OR "mysql"
            {
                sqlQuery = "select concat(replace(caption, ' ', '_'), '_', replace(name, 'RP', ''), '.html') as htmlfilename,replace(name, 'RP', '') as pageId from axpages where lower(caption) = lower('inbox') and name like 'RP%'";
            }
            sqlQuery = util.CheckSpecialChars(sqlQuery);
            inputXML += sqlQuery + " </sql>" + HttpContext.Current.Session["axApps"].ToString() + HttpContext.Current.Application["axProps"].ToString() + HttpContext.Current.Session["axGlobalVars"].ToString() + HttpContext.Current.Session["axUserVars"].ToString() + "</sqlresultset>";
            logobj.CreateLog("Call Get React File Name Get Choices WS" + inputXML, sessionId, "CallGetFileName-ReactPages-Ws", "");
            sqlResult = asbExt.CallGetChoiceWS("", inputXML);

            if (sqlResult == string.Empty || (sqlResult.StartsWith("<error>")) || (sqlResult.Contains("error")))
            {
                Response.Redirect("err.aspx?errmsg=" + util.ParseXmlErrorMsgNode(sqlResult));
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(sqlResult);
                XmlNodeList xml = doc.SelectNodes("//row//HTMLFILENAME | //row//htmlfilename");
                XmlNodeList _xmlPageId = doc.SelectNodes("//row//PAGEID | //row//pageid");
                string result = string.Empty;
                if (xml.Count > 0)
                {
                    result = xml[0].InnerText;
                }
                if (_xmlPageId.Count > 0)
                {
                    htmlPageId = _xmlPageId[0].InnerText;
                }

                if (result.EndsWith(".html"))
                {
                    htmlFileName = result;
                }
            }
        }
        else if (loadtemplate != string.Empty)
        {
            htmlTemplateName = loadtemplate;
        }
        else
        {
            errorLog = logobj.CreateLog("CallGetFileNames - Call Get React Page's received information doesn't exist.", sessionId, "ReactPage", "");
            Response.Redirect("err.aspx?errmsg=HTML Page's received information doesn't exist.");
        }

        if (htmlFileName != string.Empty)
        {
            axpertWebUrl = "";// Request.Url.AbsoluteUri.Substring(0, Request.Url.AbsoluteUri.ToLower().IndexOf("/aspx/") + 1);
            try
            {
                string extraParams = string.Empty;
                try
                {
                    extraParams = Request.Url.Query.Substring(Request.Url.Query.IndexOf("&"));

                    ArrayList targetList = new ArrayList();
                    string[] qs = extraParams.Split('&');
                    foreach (string param in qs)
                    {
                        if (param != string.Empty)
                        {
                            string[] paramList = param.Split('=');
                            if (paramList.Length == 2 && paramList[0] != string.Empty && paramList[0] != "hltype" && paramList[0] != "hdnbElapsTime")
                            {
                                targetList.Add(param);
                            }
                        }
                    }

                    extraParams = String.Join("&", targetList.ToArray());

                    if (extraParams != string.Empty)
                    {
                        extraParams = "&" + extraParams;
                    }
                }
                catch (Exception ex) { }
                path = axpertWebUrl.TrimEnd('/') + "/AxReact/" + projectName + "/" + htmlFileName + "?v=" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "&load=" + pageId + extraParams;

                FileInfo _htmlFile = new FileInfo(HttpContext.Current.Server.MapPath("~/ReactPages/" + projectName + "/" + htmlFileName));
                if (_htmlFile.Exists)
                {
                    if (path != string.Empty)
                    {
                        //set params in redis
                        try
                        {
                            string userName = HttpContext.Current.Session["username"].ToString();

                            FDW fdwObj = new FDW();

                            fdwObj.ClearRedisServerDataByKey(util.GetRedisServerkey(Constants.REACTPAGESQUERY, htmlPageId, userName), "", false, schemaName);

                            if (extraParams != string.Empty)
                            {
                                fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.REACTPAGESQUERY, htmlPageId, userName), extraParams, Constants.REACTPAGESQUERY, schemaName);
                            }
                        }
                        catch (Exception ex)
                        { }

                        //redirect to file
                        try
                        {
                            path = path.TrimStart('/');
                            Response.Write(@"<script language='javascript'> document.location.href='../" + path + "'; window.parent.callParentNew('closeFrame()','function');</script>");
                        }
                        catch (Exception ex)
                        {
                            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File loading exception for available file => " + ex.Message, sessionId, "HTMLPage", "");
                            Response.Redirect("err.aspx?errmsg=HTML Page content not available. Please contact administrator.");
                        }
                    }
                }
                else
                {
                    if (GetReactPagesFromDB(htmlFileName, htmlPageId))
                    {
                        path = axpertWebUrl.TrimEnd('/') + "/AxReact/" + projectName + "/" + htmlFileName + "?v=" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "&load=" + pageId + extraParams;
                        _htmlFile = new FileInfo(HttpContext.Current.Server.MapPath("~/ReactPages/" + projectName + "/" + htmlFileName));
                        if (_htmlFile.Exists)
                        {
                            if (path != string.Empty)
                            {
                                try
                                {
                                    string userName = HttpContext.Current.Session["username"].ToString();

                                    FDW fdwObj = new FDW();

                                    fdwObj.ClearRedisServerDataByKey(util.GetRedisServerkey(Constants.REACTPAGESQUERY, htmlPageId, userName), "", false, schemaName);

                                    if (extraParams != string.Empty)
                                    {
                                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.REACTPAGESQUERY, htmlPageId, userName), extraParams, Constants.REACTPAGESQUERY, schemaName);
                                    }
                                }
                                catch (Exception ex)
                                { }
                                try
                                {
                                    path = path.TrimStart('/');
                                    Response.Write(@"<script language='javascript'> document.location.href='../" + path + "'; window.parent.callParentNew('closeFrame()','function');</script>");
                                }
                                catch (Exception ex)
                                {
                                    errorLog = logobj.CreateLog("CallGetFileNames - Call Get React File loading exception for available file => " + ex.Message, sessionId, "ReactsPage", "");
                                    Response.Redirect("err.aspx?errmsg=React Page content not available. Please contact administrator.");
                                }
                            }
                        }
                    }
                    else
                    {
                        errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File is not found in the given path => " + path, sessionId, "HTMLPage", "");
                        Response.Redirect("err.aspx?errmsg=HTML Page content not available. Please contact administrator");
                    }
                }
            }
            catch (Exception ex)
            {
                errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File loading exception => " + ex.Message, sessionId, "HTMLPage", "");
                Response.Redirect("err.aspx?errmsg=HTML Page content not available. Please contact administrator.");
            }
        }
        else if (htmlTemplateName != string.Empty)
        {
            try
            {
                axpertWebUrl = "";
                path = axpertWebUrl + "/CustomPages/HomePageTemplate.HTML?v=" + DateTime.Now.ToString("ddMMyyyyHHmmss");
                FileInfo _htmlFile = new FileInfo(HttpContext.Current.Server.MapPath("~/CustomPages/HomePageTemplate.HTML"));
                if (_htmlFile.Exists)
                {
                    if (path != string.Empty)
                    {
                        try
                        {
                            Response.Write(@"<script language='javascript'> document.location.href='../" + path + "'; window.parent.callParentNew('closeFrame()','function');</script>");
                        }
                        catch (Exception ex)
                        {
                            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File loading exception for available file => " + ex.Message, sessionId, "HomePageTemplate", "", "true");
                            //Response.Redirect("err.aspx?errmsg=Exception while loading this page.");
                        }
                    }
                }
                else
                {
                    errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File is not found in the given path => " + path, sessionId, "HomePageTemplate", "", "true");
                    //Response.Redirect("err.aspx?errmsg=File doesn't exist in the path.");
                }
            }
            catch (Exception ex) { }
        }
        else
        {
            errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File name doesn't exist.", sessionId, "HTMLPage", "");
            Response.Redirect("err.aspx?errmsg=File name doesn't exist");
        }
    }

    protected bool GetReactPagesFromDB(string htmlFileName, string pageNo)
    {
        LogFile.Log logobj = new LogFile.Log();
        try
        {
            string schemaName = string.Empty;
            if (HttpContext.Current.Session["dbuser"] != null)
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            string projectName = HttpContext.Current.Session["Project"].ToString();
            FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            if (fObj != null)
            {
                string nocontent = fObj.StringFromRedis(util.GetRedisServerkey(Constants.REACTPAGESCONTENT, pageNo), schemaName);
                if (!string.IsNullOrEmpty(nocontent) && nocontent == "contentnotavailable")
                    return false;
            }
            ASBExt.WebServiceExt asbExt = new ASBExt.WebServiceExt();
            string sqlResult = string.Empty;
            string sqlQuery = string.Empty;
            string userName = HttpContext.Current.Session["username"].ToString();
            string sessionId = HttpContext.Current.Session.SessionID;

            string errorLog = logobj.CreateLog("CallGetFileNames - Call Get React File Name Get Choices", sessionId, "ReactPage", "new", "true");
            string inputXML = "<sqlresultset axpapp='" + projectName + "' sessionid='" + sessionId + "' trace='" + errorLog + "' appsessionkey='" + HttpContext.Current.Session["AppSessionKey"].ToString() + "' username='" + userName + "' ><sql>";
            sqlQuery = "SELECT c.axpdef_reacthdrid, a.html_editor_htmlsrc, b.filename, b.filetype, b.css_js_src FROM axpdef_react_html a JOIN axpdef_reacthdr c ON a.axpdef_reacthdrid = c.axpdef_reacthdrid LEFT JOIN axpdef_react_cssjs b ON b.axpdef_reacthdrid = c.axpdef_reacthdrid WHERE c.pageno = '" + pageNo + "'";
            sqlQuery = util.CheckSpecialChars(sqlQuery);
            inputXML += sqlQuery + " </sql>" + HttpContext.Current.Session["axApps"].ToString() + HttpContext.Current.Application["axProps"].ToString() + HttpContext.Current.Session["axGlobalVars"].ToString() + HttpContext.Current.Session["axUserVars"].ToString() + "</sqlresultset>";
            logobj.CreateLog("Call Get HTML File Name Get Choices WS" + inputXML, sessionId, "CallGetFileName-HTMLPages-Ws", "");
            sqlResult = asbExt.CallGetChoiceWS("", inputXML);

            if (sqlResult == string.Empty || sqlResult.StartsWith("<error>"))
            {
                Response.Redirect("err.aspx?errmsg=" + util.ParseXmlErrorMsgNode(sqlResult));
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(sqlResult);
                XmlNodeList xml = doc.SelectNodes("//row//HTML_EDITOR_HTMLSRC | //row//html_editor_htmlsrc");
                XmlNodeList xml_page_ids = doc.SelectNodes("//row//AXPDEF_REACTHDRID | //row//axpdef_reacthdrid");
                XmlNodeList xml_filename = doc.SelectNodes("//row//FILENAME | //row//filename");
                XmlNodeList xml_filetype = doc.SelectNodes("//row//FILETYPE | //row//filetype");
                XmlNodeList xml_css_js_src = doc.SelectNodes("//row//CSS_JS_SRC | //row//css_js_src");
                bool fileContent = false;
                string htmlresult = string.Empty;
                string htmlFolderPath = HttpContext.Current.Server.MapPath("~/ReactPages/" + projectName);
                string htmlFilePath = Path.Combine(htmlFolderPath, htmlFileName);
                var cssFileNames = new List<string>();
                var jsFileNames = new List<string>();
                if (xml.Count > 0)
                {
                    fileContent = true;
                    htmlresult = HtmlPageAssetHelper.NormalizePageAssetReferences(xml[0].InnerText, pageNo);
                    string imageRecordId = xml_page_ids.Count > 0 ? xml_page_ids[0].InnerText : string.Empty;
                    HtmlPageImageHelper.RestoreMissingImages(true, null, new[] { imageRecordId });
                }
                if (xml_css_js_src.Count > 0)
                {
                    fileContent = true;
                    string folderPath = HttpContext.Current.Server.MapPath("~/ReactPages/" + projectName + "/js/");
                    Directory.CreateDirectory(folderPath);
                    string cssfolderPath = HttpContext.Current.Server.MapPath("~/ReactPages/" + projectName + "/css/");
                    Directory.CreateDirectory(cssfolderPath);
                    for (int i = 0; i < xml_css_js_src.Count; i++)
                    {
                        string jscssFileName = xml_filename[i].InnerText.Trim();
                        string fileType = xml_filetype[i].InnerText.Trim().ToLower();
                        string jscssFileContent = xml_css_js_src[i].InnerText;
                        if (fileType.ToLower() == "js" && !string.IsNullOrWhiteSpace(jscssFileContent) && !string.IsNullOrWhiteSpace(jscssFileName))
                        {
                            jscssFileName = HtmlPageAssetHelper.NormalizePageAssetFileName(jscssFileName + ".jsx", pageNo);
                            string filePath = Path.Combine(folderPath, jscssFileName);
                            File.WriteAllText(filePath, jscssFileContent, Encoding.UTF8);
                            jsFileNames.Add(jscssFileName);
                        }
                        else if (fileType.ToLower() == "css" && !string.IsNullOrWhiteSpace(jscssFileContent) && !string.IsNullOrWhiteSpace(jscssFileName))
                        {
                            jscssFileName = HtmlPageAssetHelper.NormalizePageAssetFileName(jscssFileName + ".css", pageNo);
                            string filePath = Path.Combine(cssfolderPath, jscssFileName);
                            File.WriteAllText(filePath, jscssFileContent, Encoding.UTF8);
                            cssFileNames.Add(jscssFileName);
                        }
                    }
                }

                if (xml.Count > 0)
                {
                    htmlresult = HtmlPageAssetHelper.EnsureReactPageAssetReferences(htmlresult, cssFileNames, jsFileNames);
                    htmlresult = HtmlPageAssetHelper.PrepareReactPageHtml(htmlresult, pageNo);
                    htmlresult = HtmlPageAssetHelper.EnsureReactRuntimeScripts(htmlresult);
                    Directory.CreateDirectory(htmlFolderPath);
                    File.WriteAllText(htmlFilePath, htmlresult, Encoding.UTF8);
                }

                if (!fileContent)
                {
                    try
                    {
                        FDW fdwObj = new FDW();
                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.REACTPAGESCONTENT, pageNo), "contentnotavailable", Constants.REACTPAGESCONTENT, schemaName);
                    }
                    catch (Exception ex)
                    { }
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            logobj.CreateLog("GetReactPagesFromDB - Call Get React Page's received information doesn't exist.", Session.SessionID, "ReactPage-GetReactPagesFromDB", "", "true");
            return false;
        }
    }

    public void SessionExpired()
    {
        string url = util.SESSEXPIRYPATH;
        Response.Write("<script language='javascript'>");
        Response.Write("parent.parent.location.href='" + url + "';");
        Response.Write("</script>");
    }
}