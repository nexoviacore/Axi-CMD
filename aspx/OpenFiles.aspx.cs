using System;
using System.Data;
using System.IO;
using System.IO.Packaging;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ionic.Zip;

public partial class aspx_OpenFiles : System.Web.UI.Page
{
    private readonly Util.Util objUtil = new Util.Util();
    private readonly string scriptsPath = HttpContext.Current.Application["ScriptsPath"].ToString();

    protected override void OnInit(EventArgs e)
    {
        if (Session == null ||
            string.IsNullOrWhiteSpace(Convert.ToString(Session["nsessionid"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(Session["project"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(Session["username"])))
            throw new HttpException(401, "Session expired.");

        if (!IsFileName(Session["nsessionid"].ToString()))
            throw new HttpException(403, "Invalid session.");

        ViewStateUserKey = Session.SessionID;
        base.OnInit(e);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        objUtil.IsValidSession();

        if (IsPostBack)
            return;

        string alPath = Request.QueryString["alPath"];
        if (alPath != null)
        {
            DownloadAxLang(alPath);
            return;
        }

        string dir = Request.QueryString["dirName"] ?? "";
        dir = objUtil.ReplaceUrlSpecialChars(dir.Replace(";bkslh", "\\"));
        if (dir == "undefined")
            dir = "";
        ViewState["dir"] = dir;
        GetFolderPath();

        string docId = Request.QueryString["docid"] ?? "";
        if (docId.Length > 0 && !IsFileName(docId))
            throw new HttpException(400, "Invalid document identifier.");
        ViewState["Docid"] = docId;

        string savePath = objUtil.ReplaceUrlSpecialChars(Request.QueryString["path"] ?? "");
        ViewState["savePath"] = savePath;
        if (savePath.Length > 0)
            ResolvePath(savePath + docId, true);

        btnDownloadZip.Visible = string.Equals(Request.QueryString["compress"], "true", StringComparison.OrdinalIgnoreCase);
        btnSaveFiles.Visible = savePath.Length > 0;

        DataTable dtFiles = new DataTable();
        string[] sentFiles = (Request.QueryString["fpath"] ?? "").Split('|');
        DirectoryInfo directory = new DirectoryInfo(GetFolderPath());
        if (directory.Exists)
        {
            foreach (FileInfo file in directory.GetFiles())
            {
                foreach (string sentFile in sentFiles)
                {
                    if (file.Name == sentFile)
                    {
                        BindDataGrid(sentFile, dtFiles);
                        break;
                    }
                }
            }
        }
        gvFiles.DataSource = dtFiles;
        gvFiles.DataBind();
    }

    private string SessionRoot
    {
        get { return Path.Combine(scriptsPath, "Axpert", Session["nsessionid"].ToString()); }
    }

    private string ResolvePath(string path, bool allowAbsolute)
    {
        try
        {
            return ResolveWithinRoot(SessionRoot, path, allowAbsolute);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new HttpException(400, "Invalid file path.", ex);
        }
        catch (ArgumentException ex)
        {
            throw new HttpException(400, "Invalid file path.", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new HttpException(400, "Invalid file path.", ex);
        }
    }

    private string GetFolderPath()
    {
        string dir = Convert.ToString(ViewState["dir"]);
        return ResolvePath(string.IsNullOrEmpty(dir) ? "." : dir, false);
    }

    private static bool IsFileName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name != "." && name != ".." &&
            name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
            name.IndexOf('\\') < 0 && name.IndexOf('/') < 0;
    }

    private static string ResolveWithinRoot(string root, string input, bool allowAbsolute)
    {
        if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(input) ||
            (!allowAbsolute && Path.IsPathRooted(input)))
            throw new UnauthorizedAccessException("Invalid file path.");

        string fullRoot = Path.GetFullPath(root).TrimEnd('\\', '/');
        string fullPath = Path.GetFullPath(Path.IsPathRooted(input) ? input : Path.Combine(fullRoot, input));
        if (!fullPath.Equals(fullRoot, StringComparison.OrdinalIgnoreCase) &&
            !fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("File path is outside the permitted directory.");

        string current = fullPath;
        while (true)
        {
            if ((Directory.Exists(current) || File.Exists(current)) &&
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new UnauthorizedAccessException("Linked paths are not permitted.");
            if (current.Equals(fullRoot, StringComparison.OrdinalIgnoreCase))
                break;
            current = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(current))
                throw new UnauthorizedAccessException("Invalid file path.");
        }
        return fullPath;
    }

    private void BindDataGrid(string filename, DataTable dtFiles)
    {
        if (!dtFiles.Columns.Contains("FileName"))
            dtFiles.Columns.Add("FileName");
        if (!dtFiles.Columns.Contains("link"))
            dtFiles.Columns.Add("link");
        DataRow row = dtFiles.NewRow();
        row["Filename"] = filename;
        row["link"] = filename;
        dtFiles.Rows.Add(row);
    }

    protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
            OpenFiles(Convert.ToString(e.CommandArgument));
    }

    private void OpenFiles(string linkname)
    {
        if (!IsFileName(linkname))
            throw new HttpException(400, "Invalid file name.");
        string path = ResolvePath(Path.Combine(GetFolderPath(), linkname), true);
        SendFile(path, "application/x-download");
    }

    protected void btnDownloadZip_Click(object sender, EventArgs e)
    {
        string zipPath = GetZipPath();
        SaveAsZip(zipPath);
        SendFile(zipPath, "application/x-zip-compressed");
    }

    private string GetZipPath()
    {
        string savePath = Convert.ToString(ViewState["savePath"]);
        string docId = Convert.ToString(ViewState["Docid"]);
        string zipPath = string.IsNullOrEmpty(savePath)
            ? Path.Combine(GetFolderPath(), docId + ".zip")
            : savePath + docId + ".zip";
        return ResolvePath(zipPath, true);
    }

    private void SaveAsZip(string zipPath)
    {
        string folderPath = GetFolderPath();
        using (Package zip = ZipPackage.Open(zipPath, FileMode.Create, FileAccess.ReadWrite))
        {
            foreach (FileInfo file in new DirectoryInfo(folderPath).GetFiles())
            {
                if (string.Equals(file.Extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                    AddToArchive(zip, ResolvePath(file.FullName, true));
            }
        }
    }

    private static void AddToArchive(Package zip, string fileToAdd)
    {
        string uriFileName = fileToAdd.Replace(" ", "_");
        Uri partUri = new Uri(String.Concat("/", Path.GetFileName(uriFileName)), UriKind.Relative);
        PackagePart part = zip.CreatePart(partUri, System.Net.Mime.MediaTypeNames.Application.Zip, CompressionOption.Normal);
        using (Stream partStream = part.GetStream())
        using (FileStream input = File.OpenRead(fileToAdd))
            input.CopyTo(partStream);
    }

    protected void btnSaveFiles_Click(object sender, EventArgs e)
    {
        string savePath = Convert.ToString(ViewState["savePath"]);
        if (string.IsNullOrEmpty(savePath))
            throw new HttpException(400, "No save destination was supplied.");

        string docId = Convert.ToString(ViewState["Docid"]);
        string destination = ResolvePath(savePath + docId, true);
        Directory.CreateDirectory(destination);
        foreach (FileInfo file in new DirectoryInfo(GetFolderPath()).GetFiles())
        {
            if (file.Name != docId + ".zip")
            {
                string source = ResolvePath(file.FullName, true);
                string target = ResolvePath(Path.Combine(destination, file.Name), true);
                File.Copy(source, target, true);
            }
        }
        Response.Write("<script>showAlertDialog('success',4013,'client');</script>");
        Response.Write("<script>window.close();</script>");
        Response.End();
    }

    private void SendFile(string path, string contentType)
    {
        FileInfo file = new FileInfo(ResolvePath(path, true));
        if (!file.Exists)
            throw new HttpException(404, "File not found.");
        Response.Clear();
        Response.AddHeader("Content-Disposition", "attachment; filename=\"" + file.Name + "\"");
        Response.AddHeader("Content-Length", file.Length.ToString());
        Response.ContentType = contentType;
        Response.WriteFile(file.FullName);
        Response.End();
    }

    public void DownloadAxLang(string fpath)
    {
        string languagePath = ResolvePath(objUtil.ReplaceUrlSpecialChars(fpath.Replace(";bkslh", "\\")), true);
        string downloadPath = ResolvePath(Path.Combine(languagePath, "download"), true);
        DirectoryInfo directory = new DirectoryInfo(downloadPath);
        if (!directory.Exists)
            throw new HttpException(404, "Language export not found.");

        using (ZipFile zip = new ZipFile())
        {
            zip.AlternateEncodingUsage = ZipOption.AsNecessary;
            zip.AddDirectoryByName("AxLanguages");
            foreach (FileInfo file in directory.GetFiles())
            {
                switch (file.Name)
                {
                    case "tstruct.xlsx":
                    case "iviews.xlsx":
                    case "axpages.xlsx":
                    case "errorcodes.xlsx":
                    case "cards.xlsx":
                        zip.AddFile(ResolvePath(file.FullName, true), "AxLanguages");
                        break;
                }
            }
            Response.Clear();
            Response.ContentType = "application/zip";
            string zipName = String.Format("AxLanguages_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
            Response.AddHeader("Content-Disposition", "attachment; filename=" + zipName);
            using (MemoryStream zipStream = new MemoryStream())
            {
                zip.Save(zipStream);
                zipStream.Position = 0;
                zipStream.CopyTo(Response.OutputStream);
            }
            Response.End();
        }
    }
}
