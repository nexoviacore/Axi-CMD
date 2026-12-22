using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.IO;
using System.Linq;
//using System.Net.Http;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;

public partial class PluginCustomCode : System.Web.UI.Page
{
    public static string[] allowedExtensions = { ".js", ".css", ".html", ".json", ".png", ".svg", ".jpeg", ".jpg", ".jsx" };
    public static long maxFileSize = 10 * 1024 * 1024; // 10MB
    Util.Util util;
    protected void Page_Load(object sender, EventArgs e)
    {
        util = new Util.Util();

        if (HttpContext.Current.Session["project"] == null || HttpContext.Current.Session["project"].ToString() == "")
        {
            SessionExpired();
        }
        else
        {
            if (!util.CheckValidLogin())
            {
                SessionExpired();
                return;
            }
            string strutureJson = GetStructuresDetails();
            if (strutureJson.IndexOf("{\"error\":{\"msg\"") != -1)
            {
                var jsonObj = JObject.Parse(strutureJson);
                string msg = jsonObj["error"]["msg"].ToString();

                Response.Redirect(Constants.ERRPATH + msg);
            }

            hdnStructures.Value = strutureJson;

            string headerPath = util.GetAdvConfigs("ApplicationTemplate");
            if (!string.IsNullOrEmpty(headerPath))
            {
                hdnApplicationTemplate.Value = headerPath;
            }
        }
    }

    private string GetStructuresDetails()
    {
        string dbType = System.Web.HttpContext.Current.Session["axdb"].ToString();

        string _sqlQuery = "select name, caption caption, 'tstruct' as type from tstructs t  union all select name, caption caption, 'report' as type from iviews i union all select name, caption caption, 'html' as type from axpages where pagetype = 'web' order by caption ASC";

        if (dbType.ToLower().Replace(" ", "") == "mssql")
            _sqlQuery = "select name, caption collate Arabic_CI_AS caption, 'tstruct' as type from tstructs t  union all select name, caption collate Arabic_CI_AS caption, 'report' as type from iviews i union all select name, caption collate Arabic_CI_AS caption, 'html' as type from axpages where pagetype = 'web' order by caption ASC";

        ASBExt.WebServiceExt asbExt = new ASBExt.WebServiceExt();
        string result = asbExt.ExecuteSQL("homecards", _sqlQuery, "JSON");
        return result;
    }

    public void SessionExpired()
    {
        string url = util.SESSEXPIRYPATH;
        Response.Write("<script language='javascript'>");
        Response.Write("parent.parent.location.href='" + url + "';");
        Response.Write("</script>");
    }

    [WebMethod]
    public static string CreateFolder(string parentFolder, string folderName)
    {
        try
        {
            if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
            {
                return Constants.SESSIONTIMEOUT;
            }

            string applicationPath = HttpRuntime.AppDomainAppPath;
            string folderPath = Path.Combine(applicationPath, parentFolder);

            string validFolder = validateFolder(folderPath);
            if (validFolder == "Valid")
            {
                string newFolderPath = Path.Combine(folderPath, folderName);
                Directory.CreateDirectory(newFolderPath);
                return "Folder created successfully.";
            }
            else
                return validFolder;
        }
        catch (Exception ex)
        {
            return "Error creating folder: " + ex.Message;
        }
    }

    [WebMethod]
    public static string AddorEditHTMLPlugin(string name, string context, string htmlText, string action)
    {
        string result = String.Empty;
        try
        {
            if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
            {
                return Constants.SESSIONTIMEOUT;
            }
            AnalyticsUtils _aUtils = new AnalyticsUtils();
            string apiUrl = _aUtils.ARM_URL + "/ARM_APIs/api/v1/AddorEditHTMLPlugin";

            var inputJson = new
            {
                ARMSessionId = _aUtils.ARMSessionId,
                AxSessionId = HttpContext.Current.Session.SessionID,
                Trace = Convert.ToBoolean(HttpContext.Current.Session["AxTrace"].ToString() ?? "false"),
                AppName = HttpContext.Current.Session["project"].ToString(),
                Roles = HttpContext.Current.Session["AxRole"].ToString(),
                UserName = HttpContext.Current.Session["username"].ToString(),
                Name = name,
                Context = context,
                HTMLText = htmlText,
                Action = action
            };

            try
            {
                Util.Util _util = new Util.Util();
                FDW fdwObj = new FDW();
                FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
                if (fObj == null)
                    fObj = new FDR();
                string fdData = Constants.REDISARMAXCARDSLIST;
                var dbVarKeys = fObj.GetWildCardKeyNames(_util.GetRedisServerkey(fdData, ""));
                fdwObj.DeleteKeys(dbVarKeys);
            }
            catch (Exception ex) { }

            result = _aUtils.CallWebAPI(apiUrl, "POST", "application/json", JsonConvert.SerializeObject(inputJson));
            return result;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string AddorEditHTMLTemplate(string name, string htmlText, string filePath, string action)
    {
        string result = String.Empty;
        try
        {
            if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
            {
                return Constants.SESSIONTIMEOUT;
            }

            string applicationPath = HttpRuntime.AppDomainAppPath;
            string fullFilePath = Path.Combine(applicationPath, filePath, name + ".html");

            string validFile = validateFile(fullFilePath);
            if (validFile == "Valid")
            {

                if (File.Exists(fullFilePath))
                {
                    return "File already exists.";
                }

                try
                {
                    string directory = Path.GetDirectoryName(fullFilePath);
                    Directory.CreateDirectory(directory);
                    File.WriteAllText(fullFilePath, htmlText);
                    return "File created successfully.";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            else
                return validFile;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string GetHTMLPlugins()
    {
        string result = String.Empty;
        try
        {
            if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
            {
                return Constants.SESSIONTIMEOUT;
            }
            AnalyticsUtils _aUtils = new AnalyticsUtils();
            string apiUrl = _aUtils.ARM_URL + "/ARM_APIs/api/v1/GetHTMLPlugins";

            var inputJson = new
            {
                ARMSessionId = _aUtils.ARMSessionId,
                AxSessionId = HttpContext.Current.Session.SessionID,
                Trace = Convert.ToBoolean(HttpContext.Current.Session["AxTrace"].ToString() ?? "false"),
                AppName = HttpContext.Current.Session["project"].ToString(),
                Roles = HttpContext.Current.Session["AxRole"].ToString(),
                UserName = HttpContext.Current.Session["username"].ToString()
            };

            var plugins = _aUtils.CallWebAPI(apiUrl, "POST", "application/json", JsonConvert.SerializeObject(inputJson));
            return plugins;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }


    [WebMethod]
    public static string UploadFile(string fileData, string customFileName, string targetFolder)
    {
        try
        {
            string applicationPath = HttpRuntime.AppDomainAppPath;
            string folderPath = Path.Combine(applicationPath, targetFolder);

            string validFolder = validateFolder(folderPath);

            if (validFolder != "Valid")
            {
                return validFolder;
            }

            if (string.IsNullOrWhiteSpace(fileData))
            {
                return "No file data was provided.";
            }

            // Decode the Base64 string to byte array
            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(fileData);
            }
            catch
            {
                return "Invalid file data.";
            }

            // Determine the filename
            string fileExtension = string.Empty;
            if (!string.IsNullOrWhiteSpace(customFileName))
            {
                fileExtension = Path.GetExtension(customFileName).ToLower();
            }
            else
            {
                return "Invalid custom file name.";
            }

            // Validate file extension
            if (string.IsNullOrWhiteSpace(fileExtension) || !allowedExtensions.Contains(fileExtension))
            {
                return "Invalid or unsupported file extension.";
            }

            // Clean the filename
            string fileName = CleanFileName(customFileName);
            string finalFileFilePath = Path.Combine(folderPath, fileName);

            string validFile = validateFile(finalFileFilePath);
            if (validFile != "Valid")
            {
                return validFile;
            }

            if (!Directory.Exists(folderPath))
            {
                return "Target folder does not exist.";
            }

            try
            {
                // Save the file
                File.WriteAllBytes(finalFileFilePath, fileBytes);

                // Verify file was saved
                if (!File.Exists(finalFileFilePath))
                {
                    throw new Exception("File failed to save properly.");
                }

                // Return success response
                return "File uploaded successfully.";
            }
            catch (Exception ex)
            {
                // Clean up if file save failed
                if (File.Exists(finalFileFilePath))
                {
                    File.Delete(finalFileFilePath);
                }
                return "Error saving file: " + ex.Message;
            }
        }
        catch (Exception ex)
        {
            return "Error uploading file: " + ex.Message;
        }
    }

    private static string CleanFileName(string fileName)
    {
        // Remove invalid characters
        string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
        foreach (char c in invalidChars)
        {
            fileName = fileName.Replace(c.ToString(), "");
        }

        // Replace spaces with underscores
        fileName = fileName.Replace(" ", "_");

        // Ensure filename isn't too long
        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);
        if (fileNameWithoutExt.Length > 50)
        {
            fileNameWithoutExt = fileNameWithoutExt.Substring(0, 50);
            fileName = fileNameWithoutExt + extension;
        }

        return fileName;
    }

    [WebMethod]
    public static string GetFilesAndFolders()
    {
        if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
        {
            return Constants.SESSIONTIMEOUT;
        }

        string applicationPath = HttpRuntime.AppDomainAppPath;
        string applicationPath_Custome = HttpRuntime.AppDomainAppPath;
        string project = Convert.ToString(HttpContext.Current.Session["project"]);
        string[] folderPaths = {
            applicationPath + "\\AxpertPlugins",
            applicationPath + "\\CustomPages",
            applicationPath + "\\" + project
        };

        string skipHTMLPagesFolder = applicationPath_Custome + "\\" + project + "\\HTMLPages\\";
        string[] folderPaths_Custom = {
            applicationPath_Custome + "\\" + project+"\\HTMLPages\\",
            applicationPath_Custome + "\\ReactPages\\" + project
        };

        List<FileDetails> fileList = new List<FileDetails>();
        List<FolderDetails> folderList = new List<FolderDetails>();
        string[] skipFolders = { ".vs" }; // Mention folder names in lowercase;

        foreach (string folderPath in folderPaths)
        {
            if (Directory.Exists(folderPath))
            {
                DirectoryInfo parentDirInfo = new DirectoryInfo(folderPath);
                folderList.Add(new FolderDetails
                {
                    FolderName = parentDirInfo.FullName.Replace(applicationPath, ""),
                    FullPath = parentDirInfo.FullName.Replace(applicationPath, ""),
                    CreatedOn = parentDirInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedOn = parentDirInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                });

                // Add folders to folderList
                foreach (string subFolder in Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(subFolder);
                    if (Array.Exists(skipFolders, folder => subFolder.ToLower().Contains(folder)))
                    {
                        continue;
                    }
                    if (subFolder.StartsWith(skipHTMLPagesFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    folderList.Add(new FolderDetails
                    {
                        FolderName = dirInfo.FullName.Replace(applicationPath, ""),
                        FullPath = dirInfo.FullName.Replace(applicationPath, ""),
                        CreatedOn = dirInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        ModifiedOn = dirInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                // Add files to fileList
                foreach (string file in Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories))
                {
                    FileInfo fileInfo = new FileInfo(file);
                    if (Array.Exists(skipFolders, folder => fileInfo.DirectoryName.ToLower().Contains(folder)))
                    {
                        continue;
                    }

                    if (file.StartsWith(skipHTMLPagesFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (Array.Exists(allowedExtensions, ext => ext.Equals(fileInfo.Extension, StringComparison.OrdinalIgnoreCase)))
                    {
                        fileList.Add(new FileDetails
                        {
                            FolderName = fileInfo.Directory.FullName.Replace(applicationPath, ""),
                            FileName = fileInfo.Name,
                            FullFilePath = fileInfo.FullName.Replace(applicationPath, ""),
                            FileType = fileInfo.Extension,
                            FileSize = Math.Round(fileInfo.Length / 1024.0, 2),
                            CreatedOn = fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ModifiedOn = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    }
                }
            }
        }

        foreach (string folderPath in folderPaths_Custom)
        {
            bool isReactPages = folderPath.IndexOf("\\ReactPages\\", StringComparison.OrdinalIgnoreCase) > -1;
            if (!Directory.Exists(folderPath))
            {
                if (isReactPages)
                    continue;
                Directory.CreateDirectory(folderPath);
            }

            if (Directory.Exists(folderPath))
            {
                DirectoryInfo parentDirInfo = new DirectoryInfo(folderPath);
                folderList.Add(new FolderDetails
                {
                    FolderName = parentDirInfo.FullName.Replace(applicationPath, ""),
                    FullPath = parentDirInfo.FullName.Replace(applicationPath, ""),
                    CreatedOn = parentDirInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedOn = parentDirInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                });
                foreach (string subFolder in Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(subFolder);
                    if (Array.Exists(skipFolders, folder => subFolder.ToLower().Contains(folder)))
                    {
                        continue;
                    }
                    folderList.Add(new FolderDetails
                    {
                        FolderName = dirInfo.FullName.Replace(applicationPath, ""),
                        FullPath = dirInfo.FullName.Replace(applicationPath, ""),
                        CreatedOn = dirInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        ModifiedOn = dirInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                string dbXML = string.Empty;
                if (isReactPages)
                    dbXML = GetHTMLPagesListDB("false");
                else
                    dbXML = GetHTMLPagesListDB("true");
                if (!string.IsNullOrEmpty(dbXML) && dbXML != "error")
                {
                    XDocument dbDoc = XDocument.Parse(dbXML);
                    List<XElement> dbRows = dbDoc.Descendants("row").ToList();
                    List<string> imageRecordIds = new List<string>();
                    foreach (XElement row in dbRows)
                    {
                        string caption = GetXmlValue(row, "caption");
                        string pageNo = GetXmlValue(row, "pageno");
                        if (string.IsNullOrWhiteSpace(caption) || string.IsNullOrWhiteSpace(pageNo))
                            continue;

                        string htmlFileName = caption.Trim().Replace(" ", "_") + "_" + pageNo + ".html";
                        if (File.Exists(Path.Combine(folderPath, htmlFileName)))
                            continue;

                        string imageRecordId = GetXmlValue(row, "htmlsectionsid", "axpdef_reacthdrid");
                        if (!string.IsNullOrWhiteSpace(imageRecordId))
                            imageRecordIds.Add(imageRecordId);
                    }
                    HtmlPageImageHelper.RestoreMissingImages(isReactPages, null, imageRecordIds);

                    foreach (XElement row in dbRows)
                    {
                        string htmlsectionsid = GetXmlValue(row, "htmlsectionsid", "axpdef_reacthdrid");
                        string caption = GetXmlValue(row, "caption");
                        string pageNo = GetXmlValue(row, "pageno");
                        string htmlContent = GetXmlValue(row, "html_editor_htmlsrc");
                        string fileName = GetXmlValue(row, "filename");
                        string fileType = GetXmlValue(row, "filetype");
                        string cssJsSrc = GetXmlValue(row, "css_js_src");
                        if (string.IsNullOrWhiteSpace(caption) || string.IsNullOrWhiteSpace(pageNo))
                        {
                            continue;
                        }
                        string pageName = caption.Trim().Replace(" ", "_") + "_" + pageNo;
                        string htmlFileName = pageName + ".html";
                        string htmlFilePath = Path.Combine(folderPath, htmlFileName);
                        if (!File.Exists(htmlFilePath))
                        {
                            File.WriteAllText(htmlFilePath, htmlContent ?? string.Empty, Encoding.UTF8);
                        }
                        RestorePageAsset(folderPath, pageName, pageNo, fileName, fileType, cssJsSrc, isReactPages);
                        FileInfo htmlFileInfo = new FileInfo(htmlFilePath);
                        fileList.Add(new FileDetails
                        {
                            FolderName = htmlFileInfo.Directory.FullName.Replace(applicationPath, ""),
                            FileName = caption,
                            FullFilePath = htmlFileInfo.FullName.Replace(applicationPath, ""),
                            FileType = ".html",
                            FileSize = Math.Round(htmlFileInfo.Length / 1024.0, 2),
                            CreatedOn = htmlFileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ModifiedOn = htmlFileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            RecId = htmlsectionsid,
                            ReactPage = isReactPages == true ? "true" : "false"
                        });
                    }
                }
            }
        }
        var result = new
        {
            files = fileList,
            folders = folderList
        };
        return JsonConvert.SerializeObject(result);
    }

    protected static string GetHTMLPagesListDB(string isHtmlPages)
    {
        LogFile.Log logobj = new LogFile.Log();
        try
        {
            Util.Util util = new Util.Util();
            string schemaName = string.Empty;
            if (HttpContext.Current.Session["dbuser"] != null)
                schemaName = HttpContext.Current.Session["dbuser"].ToString();
            string projectName = HttpContext.Current.Session["Project"].ToString();

            FDR fObj = (FDR)HttpContext.Current.Session["FDR"];
            if (fObj != null)
            {
                if (isHtmlPages == "true")
                {
                    string nocontent = fObj.StringFromRedis(util.GetRedisServerkey(Constants.HTMLPAGESDBXML, "HTML"), schemaName);
                    if (!string.IsNullOrEmpty(nocontent) && nocontent == "noxml")
                        return "";
                    else if (!string.IsNullOrEmpty(nocontent) && nocontent != "noxml" &&
                        nocontent.IndexOf("<dc3_image", StringComparison.OrdinalIgnoreCase) >= 0)
                        return nocontent;
                }
                else
                {
                    string nocontent = fObj.StringFromRedis(util.GetRedisServerkey(Constants.REACTPAGESDBXML, "REACT"), schemaName);
                    if (!string.IsNullOrEmpty(nocontent) && nocontent == "noxml")
                        return "";
                    else if (!string.IsNullOrEmpty(nocontent) && nocontent != "noxml" &&
                        nocontent.IndexOf("<dc3_image", StringComparison.OrdinalIgnoreCase) >= 0)
                        return nocontent;
                }
            }

            ASBExt.WebServiceExt asbExt = new ASBExt.WebServiceExt();
            string sqlResult = string.Empty;
            string sqlQuery = string.Empty;
            string userName = HttpContext.Current.Session["username"].ToString();
            string sessionId = HttpContext.Current.Session.SessionID;

            string errorLog = logobj.CreateLog("CallGetFileNames - Call Get HTML File Name Get Choices", sessionId, "HTMLPage", "new");
            string inputXML = "<sqlresultset axpapp='" + projectName + "' sessionid='" + sessionId + "' trace='" + errorLog + "' appsessionkey='" + HttpContext.Current.Session["AppSessionKey"].ToString() + "' username='" + userName + "' ><sql>";
            if (isHtmlPages == "true")
                sqlQuery = "SELECT c.htmlsectionsid,c.pageno,c.caption, a.html_editor_htmlsrc, b.filename, b.filetype, b.css_js_src, b.dc3_image FROM sect2 a JOIN htmlsections c ON a.htmlsectionsid = c.htmlsectionsid LEFT JOIN sect4 b ON b.htmlsectionsid = c.htmlsectionsid";
            else
                sqlQuery = "SELECT c.axpdef_reacthdrid,c.pageno,c.caption, a.html_editor_htmlsrc, b.filename, b.filetype, b.css_js_src, b.dc3_image FROM axpdef_react_html a JOIN axpdef_reacthdr c ON a.axpdef_reacthdrid = c.axpdef_reacthdrid LEFT JOIN axpdef_react_cssjs b ON b.axpdef_reacthdrid = c.axpdef_reacthdrid";
            sqlQuery = util.CheckSpecialChars(sqlQuery);
            inputXML += sqlQuery + " </sql>" + HttpContext.Current.Session["axApps"].ToString() + HttpContext.Current.Application["axProps"].ToString() + HttpContext.Current.Session["axGlobalVars"].ToString() + HttpContext.Current.Session["axUserVars"].ToString() + "</sqlresultset>";
            logobj.CreateLog("Call Get HTML File Name Get Choices WS" + inputXML, sessionId, "CallGetFileName-HTMLPages-Ws", "");
            sqlResult = asbExt.CallGetChoiceWS("", inputXML);

            if (sqlResult == string.Empty)
            {
                try
                {
                    FDW fdwObj = new FDW();
                    if (isHtmlPages == "true")
                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.HTMLPAGESDBXML, "HTML"), "noxml", Constants.HTMLPAGESDBXML, schemaName);
                    else
                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.REACTPAGESDBXML, "REACT"), "noxml", Constants.REACTPAGESDBXML, schemaName);
                }
                catch (Exception ex)
                { }
                return "";
            }
            else if (sqlResult.StartsWith("<error>") && sqlResult.EndsWith("</error>"))
            {
                return "error";
            }
            else
            {
                try
                {
                    FDW fdwObj = new FDW();
                    if (isHtmlPages == "true")
                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.HTMLPAGESDBXML, "HTML"), sqlResult, Constants.HTMLPAGESDBXML, schemaName);
                    else
                        fdwObj.SaveInRedisServer(util.GetRedisServerkey(Constants.REACTPAGESDBXML, "REACT"), sqlResult, Constants.REACTPAGESDBXML, schemaName);
                }
                catch (Exception ex)
                { }
                return sqlResult;
            }
        }
        catch (Exception ex)
        {
            logobj.CreateLog("GetHTMLPagesFromDB - Call Get HTML Page's received information doesn't exist.", HttpContext.Current.Session.SessionID, "HTMLPage-GetHTMLPagesFromDB", "", "true");
            return "error";
        }
    }
    private static void RestorePageAsset(string folderPath, string pageName, string pageNo, string fileName, string fileType, string content, bool isReactPages)
    {
        if (string.IsNullOrWhiteSpace(content))
            return;

        bool usePageName = string.IsNullOrWhiteSpace(fileName);
        string assetName = usePageName ? pageName : fileName.Replace(" ", "_");
        if (assetName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            !string.Equals(Path.GetFileName(assetName), assetName, StringComparison.Ordinal))
        {
            LogPageAssetError("Invalid page asset filename: " + assetName);
            return;
        }

        bool inferExtension = string.IsNullOrWhiteSpace(fileType);
        string extension = inferExtension ? Path.GetExtension(assetName) : fileType.Trim();
        if (!extension.StartsWith("."))
            extension = "." + extension;
        if (isReactPages && extension.Equals(".js", StringComparison.OrdinalIgnoreCase))
            extension = ".jsx";
        if (!extension.Equals(".css", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(isReactPages ? ".jsx" : ".js", StringComparison.OrdinalIgnoreCase))
        {
            LogPageAssetError("Invalid page asset type for: " + assetName);
            return;
        }

        string assetFileName = inferExtension ? Path.ChangeExtension(assetName, extension) : assetName + extension;
        if (!usePageName)
            assetFileName = HtmlPageAssetHelper.NormalizePageAssetFileName(assetFileName, pageNo);
        string directory = Path.Combine(folderPath, extension.Equals(".css", StringComparison.OrdinalIgnoreCase) ? "Css" : "Js");
        string assetPath = Path.Combine(directory, assetFileName);
        try
        {
            if (!File.Exists(assetPath))
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(assetPath, content, Encoding.UTF8);
            }
        }
        catch (IOException ex)
        {
            LogPageAssetError("Unable to restore page asset " + assetFileName + ": " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogPageAssetError("Unable to restore page asset " + assetFileName + ": " + ex.Message);
        }
    }

    private static void LogPageAssetError(string message)
    {
        new LogFile.Log().CreateLog(message, HttpContext.Current.Session.SessionID, "GetFilesAndFolders", "", "true");
    }

    private static string GetXmlValue(XElement row, params string[] elementNames)
    {
        XElement element = row.Elements().FirstOrDefault(x => elementNames.Any(name => x.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase)));
        return element != null ? element.Value : string.Empty;
    }

    [WebMethod]
    public static string GetFileContent(string filePath)
    {
        string applicationPath = HttpRuntime.AppDomainAppPath;
        string fullFilePath = Path.Combine(applicationPath, filePath);

        string validFile = validateFile(fullFilePath);

        if (validFile == "Valid")
        {

            if (File.Exists(fullFilePath))
            {
                return File.ReadAllText(fullFilePath);
            }
            else
            {
                string project = HttpContext.Current.Session["project"].ToString();
                string tmpPath = filePath.ToLower().Replace(project.ToLower(), "app");
                string tempFilePath = "";
                Util.Util util = new Util.Util();
                string headerPath = util.GetAdvConfigs("ApplicationTemplate");
                if (string.IsNullOrEmpty(headerPath))
                {
                    headerPath = string.Empty;
                }

                if (tmpPath.ToLower() == "custompages\\" + headerPath.ToLower())
                {
                    tempFilePath = Path.Combine(applicationPath, "aspx\\mainhomeconfigtemplate.html");
                }
                else
                {
                    switch (tmpPath.ToLower())
                    {
                        case "custompages\\agilebizmainpage.html":
                        case "custompages\\app-mainpage.html":
                            tempFilePath = Path.Combine(applicationPath, "aspx\\mainhomeconfigtemplate.html");
                            break;
                        default:
                            break;
                    }
                }

                if (tempFilePath != "" && File.Exists(tempFilePath))
                {
                    return File.ReadAllText(tempFilePath);
                }
            }
            return "File not found.";
        }
        else
            return validFile;
    }

    [WebMethod]
    public static string DeleteFile(string filePath)
    {
        string applicationPath = HttpRuntime.AppDomainAppPath;
        string fullFilePath = Path.Combine(applicationPath, filePath);

        string validFile = validateFile(fullFilePath);

        if (validFile == "Valid")
        {

            if (File.Exists(fullFilePath))
            {
                string project = HttpContext.Current.Session["project"].ToString();
                string backupFilePath = Path.Combine(applicationPath, "UI-Plugin-Backups", project);
                Directory.CreateDirectory(backupFilePath);

                string fileName = Path.GetFileName(fullFilePath);
                fileName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + fileName;

                string targetPath = Path.Combine(backupFilePath, fileName);

                File.Move(fullFilePath, targetPath);

                return "File is deleted.";
            }
            else
            {
                return "File not found.";
            }

        }
        else
            return validFile;
    }


    [WebMethod]
    public static string SaveFileContent(string filePath, string content)
    {
        string applicationPath = HttpRuntime.AppDomainAppPath;
        string fullFilePath = Path.Combine(applicationPath, filePath);

        string validFile = validateFile(fullFilePath);

        if (validFile == "Valid")
        {
            try
            {
                string directory = Path.GetDirectoryName(fullFilePath);
                Directory.CreateDirectory(directory);
                File.WriteAllText(fullFilePath, content);

                FileInfo fileInfo = new FileInfo(fullFilePath);
                var fileProps = new FileDetails
                {
                    FolderName = fileInfo.Directory.FullName.Replace(applicationPath, ""),
                    FileName = fileInfo.Name,
                    FullFilePath = fileInfo.FullName.Replace(applicationPath, ""),
                    FileType = fileInfo.Extension,
                    FileSize = Math.Round(fileInfo.Length / 1024.0, 2),
                    CreatedOn = fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedOn = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss")
                };

                return "File saved successfully.~~" + JsonConvert.SerializeObject(fileProps);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        else
            return validFile;
    }

    [WebMethod]
    public static string CreateFile(string pageType, string fileName, string fileType, string content, string filePath)
    {
        string applicationPath = HttpRuntime.AppDomainAppPath;
        string fullFilePath = Path.Combine(applicationPath, filePath, fileName + fileType);

        string validFile = validateFile(fullFilePath);
        if (validFile == "Valid")
        {

            if (File.Exists(fullFilePath))
            {
                return "File already exists.";
            }

            try
            {
                string directory = Path.GetDirectoryName(fullFilePath);
                Directory.CreateDirectory(directory);
                File.WriteAllText(fullFilePath, content);
                return "File created successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        else
            return validFile;
    }

    private static string validateFile(string fullFilePath)
    {

        if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
        {
            return Constants.SESSIONTIMEOUT;
        }

        string extension = Path.GetExtension(fullFilePath);
        string[] allowedExtensions = { ".js", ".css", ".html", ".json", ".png", ".svg", ".jpeg", ".jpg", ".jsx" };
        if (string.IsNullOrWhiteSpace(extension) || !extension.StartsWith(".") || !Array.Exists(allowedExtensions, ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase)))
        {
            return "Invalid file type. Allowed types are: .js, .css, .html, .json, .jsx";
        }

        string fileName = Path.GetFileName(fullFilePath);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "File name cannot be empty.";
        }


        string applicationPath = HttpRuntime.AppDomainAppPath;
        string project = HttpContext.Current.Session["project"].ToString();
        string axpertPluginsPath = Path.Combine(applicationPath, "AxpertPlugins");
        string customPagesPath = Path.Combine(applicationPath, "CustomPages");
        string projectPath = Path.Combine(applicationPath, project);
        string reactProjectPath = Path.Combine(applicationPath, "ReactPages", project);
        string backupPath = Path.Combine(applicationPath, "UI-Plugin-Backups" + "\\" + project);

        if (!fullFilePath.StartsWith(axpertPluginsPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(customPagesPath, StringComparison.OrdinalIgnoreCase) &&
            !fullFilePath.StartsWith(projectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(reactProjectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(backupPath, StringComparison.OrdinalIgnoreCase))
        {
            return "Access denied. Folder is not accessible.";
        }

        return "Valid";
    }
    private static string validateImage(string fullFilePath)
    {

        if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
        {
            return Constants.SESSIONTIMEOUT;
        }

        string extension = Path.GetExtension(fullFilePath);
        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg" };
        if (string.IsNullOrWhiteSpace(extension) || !extension.StartsWith(".") || !Array.Exists(allowedExtensions, ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase)))
        {
            return "Invalid file type. Allowed types are: .jpg, .jpeg, .png, .gif, .bmp, .svg";
        }

        string fileName = Path.GetFileName(fullFilePath);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "File name cannot be empty.";
        }


        string applicationPath = HttpRuntime.AppDomainAppPath;
        string project = HttpContext.Current.Session["project"].ToString();
        string axpertPluginsPath = Path.Combine(applicationPath, "AxpertPlugins");
        string customPagesPath = Path.Combine(applicationPath, "CustomPages");
        string projectPath = Path.Combine(applicationPath, project);
        string reactProjectPath = Path.Combine(applicationPath, "ReactPages", project);
        string backupPath = Path.Combine(applicationPath, "UI-Plugin-Backups" + "\\" + project);

        if (!fullFilePath.StartsWith(axpertPluginsPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(customPagesPath, StringComparison.OrdinalIgnoreCase) &&
            !fullFilePath.StartsWith(projectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(reactProjectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(backupPath, StringComparison.OrdinalIgnoreCase))
        {
            return "Access denied. Folder is not accessible.";
        }

        return "Valid";
    }


    private static string validateFolder(string fullFilePath)
    {

        if (HttpContext.Current.Session["project"] == null || Convert.ToString(HttpContext.Current.Session["project"]) == string.Empty)
        {
            return Constants.SESSIONTIMEOUT;
        }


        string applicationPath = HttpRuntime.AppDomainAppPath;
        string project = HttpContext.Current.Session["project"].ToString();
        string axpertPluginsPath = Path.Combine(applicationPath, "AxpertPlugins");
        string customPagesPath = Path.Combine(applicationPath, "CustomPages");
        string projectPath = Path.Combine(applicationPath, project);
        string reactProjectPath = Path.Combine(applicationPath, "ReactPages", project);
        string backupPath = Path.Combine(applicationPath, "UI-Plugin-Backups" + "\\" + project);

        if (!fullFilePath.StartsWith(axpertPluginsPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(customPagesPath, StringComparison.OrdinalIgnoreCase) &&
            !fullFilePath.StartsWith(projectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(reactProjectPath, StringComparison.OrdinalIgnoreCase) && !fullFilePath.StartsWith(backupPath, StringComparison.OrdinalIgnoreCase))
        {
            return "Access denied. Folder is not accessible.";
        }

        return "Valid";
    }


    [WebMethod]
    public static string GetImages(string filePath)
    {
        try
        {
            string applicationPath = HttpRuntime.AppDomainAppPath;
            string imageFolderPath = Path.Combine(applicationPath, filePath);

            string validFolder = validateFolder(imageFolderPath);
            if (validFolder == "Valid")
            {

                if (!Directory.Exists(imageFolderPath))
                {
                    Directory.CreateDirectory(imageFolderPath);
                }

                var imageFiles = Directory.GetFiles(imageFolderPath)
                        .Select(path => new
                        {
                            FileName = Path.GetFileName(path),
                            FullFilePath = path.Replace(applicationPath, ""),
                            FileSize = new FileInfo(path).Length,
                            LastModified = File.GetLastWriteTime(path)
                        })
                        .OrderBy(f => f.FileName)
                        .ToList();

                return JsonConvert.SerializeObject(imageFiles);
            }
            return validFolder;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string UploadImage(string fileName, string filePath, byte[] fileData)
    {
        try
        {
            string applicationPath = HttpRuntime.AppDomainAppPath;
            string imageFilePath = Path.Combine(applicationPath, filePath, fileName);

            string validImage = validateImage(imageFilePath);
            if (validImage == "Valid")
            {

                if (fileData == null || fileData.Length == 0)
                {
                    return "File content is empty";
                }

                string directory = Path.GetDirectoryName(imageFilePath);
                Directory.CreateDirectory(directory);
                File.WriteAllBytes(imageFilePath, fileData);
                return "Image uploaded successfully.";
            }
            return validImage;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string DeleteImage(string filePath)
    {
        try
        {
            string applicationPath = HttpRuntime.AppDomainAppPath;
            string imageFilePath = Path.Combine(applicationPath, filePath);

            string validImage = validateImage(imageFilePath);
            if (validImage == "Valid")
            {

                if (File.Exists(imageFilePath))
                {
                    File.Delete(imageFilePath);
                    return "Image deleted successfully.";
                }
                else
                {
                    return "File not found";
                }
            }
            return validImage;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    public class FileDetails
    {
        public string FolderName { get; set; }
        public string FileName { get; set; }
        public string FullFilePath { get; set; }
        public string FileType { get; set; }
        public double FileSize { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedOn { get; set; }
        public string RecId { get; set; }
        public string ReactPage { get; set; }
    }
    public class FolderDetails
    {
        public string FolderName { get; set; }
        public string FullPath { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedOn { get; set; }
    }
}
