using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;

public partial class openfile : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string fpath = "";
        string zipPath = "";
        string savePath = "";
        string docID = "";
        string dirPath = "";
        string strOpenfile = "";
        string strRequestfromImp = "";
        string strRequestToTemp = "";
        var utilObj = new Util.Util();
        string sid = "";

        if (string.IsNullOrWhiteSpace(Convert.ToString(Session["nsessionid"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(Session["project"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(Session["username"])))
        {
            Response.StatusCode = 401;
            Response.TrySkipIisCustomErrors = true;
            return;
        }

        sid = Session["nsessionid"].ToString();
        if (!IsSafeSessionId(sid))
        {
            Response.StatusCode = 403;
            Response.TrySkipIisCustomErrors = true;
            return;
        }
        if (!utilObj.IsValidQueryString(Request.RawUrl, true))
        {
            Response.Redirect(utilObj.ERRPATH + Constants.INVALIDURL);
            return;
        }

        string strRequest = Request.QueryString["fpath"];
        if (string.IsNullOrEmpty(strRequest))
        {
            Response.StatusCode = 400;
            return;
        }
        strRequest = strRequest.Replace(";bkslh", "\\");
        strRequest = strRequest.Replace("\\\\", "\\");

        try
        {
            strRequest = utilObj.ReplaceUrlSpecialChars(strRequest);
            strRequest = Uri.UnescapeDataString(strRequest);
            if (strRequest.IndexOf("♠", StringComparison.Ordinal) > -1)
            {
                strRequest = strRequest.Replace("♠", "&");
            }

            string iname = Request.QueryString["iname"];
            if (iname != null && iname == "ad_implg")
            {
                string scriptsPath = Convert.ToString(HttpContext.Current.Application["ScriptsPath"]);
                string filePath = ResolveWithinRoot(Path.Combine(scriptsPath, "importedfiles"), strRequest, false);
                strOpenfile = filePath;
                var sfile = new FileInfo(strOpenfile);

                if (sfile.Exists)
                {
                    string downloadName = Path.GetFileName(Request.QueryString["dirname"] ?? sfile.Name);
                    if (string.IsNullOrEmpty(downloadName) ||
                        downloadName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    {
                        throw new UnauthorizedAccessException("Invalid download filename.");
                    }
                    Response.AddHeader("Content-Disposition", "attachment; filename=\"" + downloadName + "\"");
                    Response.AddHeader("Content-Length", sfile.Length.ToString(CultureInfo.InvariantCulture));
                    Response.ContentType = "application/octet-stream";
                    Response.WriteFile(sfile.FullName);
                    Response.Flush();
                }
                return;
            }

            if (Request.QueryString["ImpIview"] != null)
            {
                strRequestToTemp = Request.QueryString["ImpIview"];
            }

            if (strRequest != "")
            {
                string scriptsPath = Convert.ToString(HttpContext.Current.Application["ScriptsPath"]);
                string filePath = "";
                if (sid != "")
                {
                    filePath = ResolveWithinRoot(Path.Combine(scriptsPath, "axpert", sid), strRequest, false);
                }

                if (strRequestToTemp != "" && strRequest == "ImpTemplate" &&
                    Session["AxImpExpTemptPath"] != null)
                {
                    string importTemplatePath = Convert.ToString(Session["AxImpExpTemptPath"]);
                    filePath = ResolveWithinRoot(importTemplatePath, strRequestToTemp + ".xlt", false);
                }
                strOpenfile = filePath;

                if (Request.QueryString["docid"] != null &&
                    utilObj.IsAlphaNum(Request.QueryString["docid"]))
                {
                    docID = Request.QueryString["docid"];
                }
                if (Request.QueryString["path"] != null)
                {
                    savePath = utilObj.ReplaceUrlSpecialChars(Request.QueryString["path"]);
                }
                if (Request.QueryString["dirName"] != null)
                {
                    dirPath = Request.QueryString["dirName"].Replace(";bkslh", "\\");
                    dirPath = utilObj.ReplaceUrlSpecialChars(dirPath);
                }
                if (Request.QueryString["Imp"] != null)
                {
                    strRequestfromImp = Request.QueryString["Imp"];
                }

                var file = new FileInfo(filePath);
                string sessionRoot = Path.Combine(scriptsPath, "axpert", sid);
                string folderPath = ResolveWithinRoot(sessionRoot, dirPath == "" ? "." : dirPath, false);
                if (file.Exists)
                {
                    if (savePath != "")
                    {
                        fpath = ResolveWithinRoot(sessionRoot, savePath + docID, true);
                        var directory = new DirectoryInfo(folderPath);
                        FileInfo[] directoryFiles = directory.GetFiles();
                        string fileName = string.Empty;

                        if (!Directory.Exists(fpath))
                        {
                            Directory.CreateDirectory(fpath);
                        }

                        foreach (FileInfo directoryFile in directoryFiles)
                        {
                            if (directoryFile.ToString() != docID + ".zip")
                            {
                                string source = ResolveWithinRoot(sessionRoot, Path.Combine(folderPath, directoryFile.Name), true);
                                string destination = ResolveWithinRoot(sessionRoot, Path.Combine(fpath, directoryFile.Name), true);
                                File.Copy(source, destination, true);
                                fileName = destination;
                            }
                        }
                        strOpenfile = fileName;
                    }

                    if (Request.QueryString["compress"] != null &&
                        Request.QueryString["compress"].ToLowerInvariant() == "true")
                    {
                        zipPath = savePath != ""
                            ? savePath + (docID != "" ? docID : file.Name)
                            : Path.Combine(folderPath, docID != "" ? docID : file.Name);
                        zipPath = ResolveWithinRoot(sessionRoot, zipPath + ".zip", true);
                        using (Package zip = ZipPackage.Open(zipPath, FileMode.Create, FileAccess.ReadWrite))
                        {
                            AddToArchive(zip, ResolveWithinRoot(sessionRoot, Path.Combine(folderPath, file.Name), true));
                        }
                        strOpenfile = zipPath;
                    }

                    var outputFile = new FileInfo(strOpenfile);
                    if (outputFile.Exists)
                    {
                        if (strRequestfromImp == "t")
                        {
                            Response.AddHeader("Content-Disposition", "attachment; filename=" + outputFile.Name);
                            Response.AddHeader("Content-Length", outputFile.Length.ToString(CultureInfo.InvariantCulture));
                            Response.ContentType = "application/octet-stream";
                            Response.WriteFile(outputFile.FullName);
                            Response.Flush();
                        }
                        else
                        {
                            Response.Clear();
                            Response.AddHeader("Content-Disposition", "inline; filename=" + outputFile.Name);
                            Response.AddHeader("Content-Length", outputFile.Length.ToString(CultureInfo.InvariantCulture));
                            Response.ContentType = "application/pdf";
                            Response.WriteFile(outputFile.FullName);
                            Response.Flush();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("OpenFile failed: {0}", ex);
            Response.Clear();
            Response.StatusCode = ex is UnauthorizedAccessException || ex is ArgumentException ? 400 : 500;
            Response.TrySkipIisCustomErrors = true;
        }
    }

    private static bool IsSafeSessionId(string sid)
    {
        return !string.IsNullOrWhiteSpace(sid) && sid != "." && sid != ".." &&
            sid.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
            sid.IndexOf('\\') < 0 && sid.IndexOf('/') < 0;
    }

    private static string ResolveWithinRoot(string root, string input, bool allowAbsolute)
    {
        if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(input) ||
            (!allowAbsolute && Path.IsPathRooted(input)))
        {
            throw new UnauthorizedAccessException("Invalid file path.");
        }

        string fullRoot = Path.GetFullPath(root).TrimEnd('\\', '/');
        string fullPath = Path.GetFullPath(Path.IsPathRooted(input) ? input : Path.Combine(fullRoot, input));
        if (!fullPath.Equals(fullRoot, StringComparison.OrdinalIgnoreCase) &&
            !fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("File path is outside the permitted directory.");
        }

        string current = fullPath;
        while (true)
        {
            if ((Directory.Exists(current) || File.Exists(current)) &&
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
            {
                throw new UnauthorizedAccessException("Linked paths are not permitted.");
            }
            if (current.Equals(fullRoot, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            current = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(current))
            {
                throw new UnauthorizedAccessException("Invalid file path.");
            }
        }
        return fullPath;
    }

    private static void AddToArchive(Package zip, string fileToAdd)
    {
        try
        {
            string uriFileName = fileToAdd.Replace(" ", "_");
            string zipUri = "/" + Path.GetFileName(uriFileName);
            var partUri = new Uri(zipUri, UriKind.Relative);
            string contentType = System.Net.Mime.MediaTypeNames.Application.Zip;
            PackagePart packagePart = zip.CreatePart(partUri, contentType, CompressionOption.Normal);
            byte[] bytes = File.ReadAllBytes(fileToAdd);
            using (Stream stream = packagePart.GetStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("OpenFile archive failed: {0}", ex);
            throw;
        }
    }

    [WebMethod(EnableSession = true)]
    public static string GetPdfFile(string encryptedRequest)
    {
        var context = HttpContext.Current;
        if (context == null || context.Session == null ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["nsessionid"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["project"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["username"])))
        {
            return "SESSION_EXPIRED";
        }

        string sid = Convert.ToString(context.Session["nsessionid"]);
        if (!IsSafeSessionId(sid))
        {
            return "ACCESS_DENIED";
        }
        if (string.IsNullOrWhiteSpace(encryptedRequest))
        {
            return "INVALID_ENCRYPTED_REQUEST";
        }

        var utilObj = new Util.Util();
        string responseKey = "";
        Func<string, string> encodeResponse = value =>
            string.IsNullOrEmpty(responseKey) ? value : utilObj.EncryptTstResponse(value, responseKey);
        try
        {
            string json = utilObj.DecryptRSAValue("", encryptedRequest, out responseKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return "INVALID_ENCRYPTED_REQUEST";
            }

            Dictionary<string, string> request;
            try
            {
                request = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(json);
            }
            catch (Exception)
            {
                return encodeResponse("INVALID_REQUEST");
            }
            if (request == null)
            {
                return encodeResponse("INVALID_REQUEST");
            }

            string urfpath = request.ContainsKey("urfpath") ? request["urfpath"] : null;
            string urdocid = request.ContainsKey("urdocid") ? request["urdocid"] : null;
            string urpath = request.ContainsKey("urpath") ? request["urpath"] : null;
            string dirName = request.ContainsKey("dirName") ? request["dirName"] : null;
            if (string.IsNullOrWhiteSpace(urfpath))
            {
                return encodeResponse("INVALID_REQUEST");
            }

            string strRequest = urfpath.Replace(";bkslh", "\\").Replace("\\\\", "\\");
            strRequest = utilObj.ReplaceUrlSpecialChars(strRequest);
            strRequest = Uri.UnescapeDataString(strRequest);

            string scriptsPath = Convert.ToString(context.Application["ScriptsPath"]);
            string sessionRoot = Path.Combine(scriptsPath, "axpert", sid);
            string filePath = ResolveWithinRoot(sessionRoot, strRequest, false);
            string docID = !string.IsNullOrEmpty(urdocid) && utilObj.IsAlphaNum(urdocid) ? urdocid : "";
            string savePath = string.IsNullOrEmpty(urpath) ? "" : utilObj.ReplaceUrlSpecialChars(urpath);
            string dirPath = string.IsNullOrEmpty(dirName)
                ? ""
                : utilObj.ReplaceUrlSpecialChars(dirName.Replace(";bkslh", "\\"));
            string folderPath = ResolveWithinRoot(sessionRoot, dirPath == "" ? "." : dirPath, false);
            var file = new FileInfo(filePath);
            if (!file.Exists)
            {
                return encodeResponse("FILE_NOT_FOUND");
            }

            string strOpenfile = filePath;
            if (savePath != "")
            {
                string destinationFolder = ResolveWithinRoot(sessionRoot, savePath + docID, true);
                var directory = new DirectoryInfo(folderPath);
                FileInfo[] directoryFiles = directory.GetFiles();
                string matchedFile = string.Empty;
                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                foreach (FileInfo directoryFile in directoryFiles)
                {
                    if (directoryFile.ToString() != docID + ".zip")
                    {
                        string source = ResolveWithinRoot(sessionRoot, Path.Combine(folderPath, directoryFile.Name), true);
                        string destination = ResolveWithinRoot(sessionRoot, Path.Combine(destinationFolder, directoryFile.Name), true);
                        File.Copy(source, destination, true);
                        if (string.Equals(directoryFile.Name, file.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            matchedFile = destination;
                        }
                    }
                }
                strOpenfile = matchedFile;
            }

            if (string.IsNullOrEmpty(strOpenfile))
            {
                return encodeResponse("FILE_NOT_FOUND");
            }

            var outputFile = new FileInfo(strOpenfile);
            if (!outputFile.Exists || !string.Equals(outputFile.Extension, ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return encodeResponse("INVALID_PDF");
            }

            string downloadsPath = context.Server.MapPath("../downloads/");
            string generatedName = Guid.NewGuid().ToString("N") + ".pdf";
            Directory.CreateDirectory(downloadsPath);
            string destinationPath = ResolveWithinRoot(downloadsPath, generatedName, false);
            File.Copy(ResolveWithinRoot(sessionRoot, outputFile.FullName, true), destinationPath, false);

            List<string> ownedFiles = context.Session["OpenFileGeneratedPdfs"] as List<string>;
            if (ownedFiles == null)
            {
                ownedFiles = new List<string>();
            }
            ownedFiles.Add(generatedName);
            context.Session["OpenFileGeneratedPdfs"] = ownedFiles;
            return encodeResponse("../downloads/" + generatedName);
        }
        catch (Exception ex)
        {
            var logObj = new LogFile.Log();
            logObj.CreateLog("Open PDF:   " + ex.Message, sid, "Openfile", "new");
            try
            {
                return encodeResponse(ex is UnauthorizedAccessException
                    ? "ACCESS_DENIED"
                    : "PDF_GENERATION_FAILED");
            }
            catch
            {
                return "PDF_GENERATION_FAILED";
            }
        }
    }

    [WebMethod(EnableSession = true)]
    public static string DeletePrintPDF(string encryptedRequest)
    {
        var context = HttpContext.Current;
        var util = new Util.Util();
        if (context == null || context.Session == null ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["nsessionid"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["project"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["username"])))
        {
            return "session~" + util.SESSEXPIRYPATH;
        }

        context.Session["LastUpdatedSess"] = DateTime.Now.ToString();
        string responseKey = "";
        Func<string, string> encodeResponse = value =>
            string.IsNullOrEmpty(responseKey) ? value : util.EncryptTstResponse(value, responseKey);
        try
        {
            string json = util.DecryptRSAValue("", encryptedRequest, out responseKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return encodeResponse("INVALID_FILE");
            }
            Dictionary<string, string> request = new JavaScriptSerializer()
                .Deserialize<Dictionary<string, string>>(json);
            string pdfPath = request != null && request.ContainsKey("pdfPath") ? request["pdfPath"] : null;
            if (string.IsNullOrWhiteSpace(pdfPath))
            {
                return encodeResponse("INVALID_FILE");
            }

            string fileName = Path.GetFileName(pdfPath);
            if (!Regex.IsMatch(fileName, "^[a-zA-Z0-9_\\-\\.]+$"))
            {
                return encodeResponse("INVALID_FILE");
            }

            List<string> ownedFiles = context.Session["OpenFileGeneratedPdfs"] as List<string>;
            if (ownedFiles == null || !ownedFiles.Contains(fileName))
            {
                return encodeResponse("ACCESS_DENIED");
            }

            string allowedDirectory = context.Server.MapPath("~/downloads/");
            string fullPath = ResolveWithinRoot(allowedDirectory, fileName, false);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            ownedFiles.Remove(fileName);
            context.Session["OpenFileGeneratedPdfs"] = ownedFiles;
            return encodeResponse("true");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("DeletePrintPDF failed: {0}", ex);
            try
            {
                return encodeResponse("ERROR");
            }
            catch
            {
                return "ERROR";
            }
        }
    }
}
