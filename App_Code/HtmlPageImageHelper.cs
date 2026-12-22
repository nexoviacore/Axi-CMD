using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;

public static class HtmlPageImageHelper
{
    public static bool RestoreMissingImages()
    {
        return RestoreMissingImages(false);
    }

    public static bool RestoreMissingImages(bool isReactPages)
    {
        return RestoreMissingImages(isReactPages, null);
    }

    public static bool RestoreMissingImages(bool isReactPages, IEnumerable<string> imageFileNames)
    {
        return RestoreMissingImages(isReactPages, imageFileNames, null);
    }

    public static bool RestoreMissingImages(bool isReactPages, IEnumerable<string> imageFileNames, IEnumerable<string> recordIds)
    {
        LogFile.Log logobj = new LogFile.Log();
        try
        {
            string projectName = Convert.ToString(HttpContext.Current.Session["Project"]);
            if (string.IsNullOrWhiteSpace(projectName))
                throw new InvalidOperationException("Invalid HTML Page project.");

            DBContext dbContext = new DBContext();
            HttpContext.Current.Session["AxDirectDBException"] = null;
            string imageTable = isReactPages ? "a__rpdc3_image" : "sectdc3_image";
            List<string> fileNames = imageFileNames == null
                ? new List<string>()
                : imageFileNames
                    .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                    .SelectMany(fileName => fileName.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    .Select(fileName => Path.GetFileName(fileName.Trim()))
                    .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            List<string> imageRecordIds = recordIds == null
                ? new List<string>()
                : recordIds
                    .Where(recordId => !string.IsNullOrWhiteSpace(recordId))
                    .Select(recordId =>
                    {
                        long parsedRecordId;
                        if (!long.TryParse(recordId.Trim(), NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out parsedRecordId) ||
                            parsedRecordId <= 0)
                            throw new InvalidOperationException("Invalid HTML Page image record ID.");
                        return parsedRecordId.ToString(CultureInfo.InvariantCulture);
                    })
                    .Distinct(StringComparer.Ordinal)
                    .ToList();
            string imageQuery = "SELECT img AS image_data, filename AS image_filename FROM " + imageTable;
            if (recordIds != null)
            {
                if (imageRecordIds.Count == 0)
                    return true;

                imageQuery += " WHERE recordid IN (" + string.Join(",", imageRecordIds) + ")";
            }
            else if (imageFileNames != null)
            {
                if (fileNames.Count == 0)
                    return true;

                string fileNameList = string.Join(",", fileNames.Select(fileName =>
                    "LOWER('" + fileName.Replace("'", "''") + "')"));
                imageQuery += " WHERE LOWER(filename) IN (" + fileNameList + ")";
            }

            DataTable imageRows = dbContext.GetDataTableInline(imageQuery);
            if (imageRows == null || imageRows.Rows.Count == 0)
                return true;

            string imageFolder = isReactPages
                ? "~/ReactPages/" + projectName + "/images"
                : "~/" + projectName + "/HTMLPages/images";
            string imageDirectory = HttpContext.Current.Server.MapPath(imageFolder);
            string imageRoot = Path.GetFullPath(imageDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string[] allowedExtensions = { ".bmp", ".gif", ".ico", ".jpeg", ".jpg", ".png", ".svg", ".tif", ".tiff", ".webp" };

            foreach (DataRow imageRow in imageRows.Rows)
            {
                DataColumn imageDataColumn = GetColumn(imageRows, "image_data");
                DataColumn imageFileNameColumn = GetColumn(imageRows, "image_filename");
                if (imageDataColumn == null || imageFileNameColumn == null ||
                    imageRow[imageDataColumn] == DBNull.Value ||
                    imageRow[imageFileNameColumn] == DBNull.Value)
                    continue;

                string fileName = Convert.ToString(imageRow[imageFileNameColumn]);
                if (string.IsNullOrWhiteSpace(fileName) ||
                    !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal) ||
                    fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    throw new InvalidOperationException("Invalid HTML Page image filename.");

                string extension = Path.GetExtension(fileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                    throw new InvalidOperationException("Unsupported HTML Page image format.");

                string imagePath = Path.GetFullPath(Path.Combine(imageDirectory, fileName));
                if (!imagePath.StartsWith(imageRoot, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("HTML Page image path is invalid.");

                if (File.Exists(imagePath))
                    continue;

                byte[] imageBytes = GetImageBytes(imageRow[imageDataColumn]);
                if (imageBytes == null || imageBytes.Length == 0)
                    throw new InvalidOperationException("HTML Page image data is invalid.");

                Directory.CreateDirectory(imageDirectory);
                File.WriteAllBytes(imagePath, imageBytes);
            }

            return true;
        }
        catch (Exception ex)
        {
            string sessionId = HttpContext.Current.Session["nsessionid"] == null
                ? HttpContext.Current.Session.SessionID
                : HttpContext.Current.Session["nsessionid"].ToString();
            string databaseException = Convert.ToString(HttpContext.Current.Session["AxDirectDBException"]);
            string errorMessage = "RestoreMissingImages - " + ex.Message;
            if (!string.IsNullOrWhiteSpace(databaseException))
                errorMessage += " | Database error: " + databaseException;
            logobj.CreateLog(errorMessage, sessionId, "HTMLPage-ImageRestore", "", "true");
            return false;
        }
    }

    public static void DeleteRemovedImages(bool isReactPages, string imageDirectory, IEnumerable<string> removedFileNames)
    {
        if (removedFileNames == null || string.IsNullOrWhiteSpace(imageDirectory))
            return;

        LogFile.Log logobj = new LogFile.Log();
        string sessionId = HttpContext.Current.Session["nsessionid"] == null
            ? HttpContext.Current.Session.SessionID
            : HttpContext.Current.Session["nsessionid"].ToString();
        try
        {
            string[] allowedExtensions = { ".bmp", ".gif", ".ico", ".jpeg", ".jpg", ".png", ".svg", ".tif", ".tiff", ".webp" };
            string imageRoot = Path.GetFullPath(imageDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            List<string> fileNames = removedFileNames
                .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                .Select(fileName => fileName.Trim())
                .Where(fileName => string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal) &&
                    fileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
                    allowedExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (fileNames.Count == 0)
                return;

            // The images folder is shared by all pages, so keep files that are still listed in a page's comma separated dc3_image value.
            string likeConditions = string.Join(" OR ", fileNames.Select(fileName => "LOWER(dc3_image) LIKE '%" + fileName.ToLowerInvariant().Replace("'", "''") + "%'"));
            DBContext dbContext = new DBContext();
            HttpContext.Current.Session["AxDirectDBException"] = null;
            string imageTable = isReactPages ? "axpdef_react_cssjs" : "sect4";
            HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataTable usedRows = dbContext.GetDataTableInline("SELECT dc3_image FROM " + imageTable + " WHERE " + likeConditions);
                if (usedRows != null)
                    foreach (DataRow usedRow in usedRows.Rows)
                        foreach (string usedName in Convert.ToString(usedRow[0]).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                            usedNames.Add(usedName.Trim());
            }
            catch (Exception)
            {
                // No matching rows yields no result table; a real database error is reported in this session value.
                if (!string.IsNullOrWhiteSpace(Convert.ToString(HttpContext.Current.Session["AxDirectDBException"])))
                    throw;
            }

            foreach (string fileName in fileNames)
            {
                if (usedNames.Contains(fileName))
                {
                    logobj.CreateLog("DeleteRemovedImages - skipped '" + fileName + "', still stored in " + imageTable, sessionId, "HTMLPage-ImageDelete", "");
                    continue;
                }
                string imagePath = Path.GetFullPath(Path.Combine(imageDirectory, fileName));
                if (imagePath.StartsWith(imageRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(imagePath))
                    File.Delete(imagePath);
            }
        }
        catch (Exception ex)
        {
            logobj.CreateLog("DeleteRemovedImages - " + ex.Message, sessionId, "HTMLPage-ImageDelete", "", "true");
        }
    }

    private static DataColumn GetColumn(DataTable table, string columnName)
    {
        foreach (DataColumn column in table.Columns)
        {
            if (string.Equals(column.ColumnName, columnName, StringComparison.OrdinalIgnoreCase))
                return column;
        }
        return null;
    }

    private static byte[] GetImageBytes(object imageData)
    {
        byte[] bytes = imageData as byte[];
        if (bytes != null)
            return bytes;

        System.IO.Stream imageStream = imageData as System.IO.Stream;
        if (imageStream != null)
        {
            using (MemoryStream copy = new MemoryStream())
            {
                imageStream.CopyTo(copy);
                return copy.ToArray();
            }
        }

        if (imageData != null)
        {
            System.Reflection.PropertyInfo valueProperty = imageData.GetType().GetProperty("Value");
            if (valueProperty != null)
                return valueProperty.GetValue(imageData, null) as byte[];
        }

        return null;
    }

}

public static class HtmlPageAssetHelper
{
    public static string PrepareReactPageHtml(string htmlContent, string pageNo)
    {
        if (string.IsNullOrEmpty(htmlContent))
            return htmlContent;

        htmlContent = NormalizePageAssetReferences(htmlContent, pageNo);
        return Regex.Replace(htmlContent, @"<base\b(?=[^>]*\bdata-axp-react-assets\s*=\s*['""]true['""])[^>]*>\s*", string.Empty, RegexOptions.IgnoreCase);
    }

    public static string EnsureReactPageAssetReferences(string htmlContent, IEnumerable<string> cssFileNames, IEnumerable<string> jsFileNames)
    {
        if (string.IsNullOrEmpty(htmlContent))
            return htmlContent;

        var cssReferences = new List<string>();
        foreach (string fileName in cssFileNames ?? Enumerable.Empty<string>())
        {
            if (HasReactPageAssetReference(htmlContent, "link", "href", fileName))
                continue;

            cssReferences.Add("<link type=\"text/css\" rel=\"stylesheet\" href=\"Css/" +
                HttpUtility.HtmlAttributeEncode(fileName) + "?v=" + DateTime.UtcNow.Ticks + "\">");
        }

        if (cssReferences.Count > 0)
        {
            Match headEnd = Regex.Match(htmlContent, @"</head\s*>", RegexOptions.IgnoreCase);
            int insertAt = headEnd.Success ? headEnd.Index : 0;
            htmlContent = htmlContent.Insert(insertAt, Environment.NewLine + string.Join(Environment.NewLine, cssReferences) + Environment.NewLine);
        }

        var jsReferences = new List<string>();
        foreach (string fileName in jsFileNames ?? Enumerable.Empty<string>())
        {
            if (HasReactPageAssetReference(htmlContent, "script", "src", fileName))
                continue;

            jsReferences.Add("<script type=\"text/babel\" src=\"Js/" +
                HttpUtility.HtmlAttributeEncode(fileName) + "?v=" + DateTime.UtcNow.Ticks + "\"></script>");
        }

        if (jsReferences.Count > 0)
        {
            Match bodyEnd = Regex.Match(htmlContent, @"</body\s*>", RegexOptions.IgnoreCase);
            int insertAt = bodyEnd.Success ? bodyEnd.Index : htmlContent.Length;
            htmlContent = htmlContent.Insert(insertAt, Environment.NewLine + string.Join(Environment.NewLine, jsReferences) + Environment.NewLine);
        }

        return htmlContent;
    }

    private static bool HasReactPageAssetReference(string htmlContent, string elementName, string attributeName, string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        string pattern = "<" + elementName + @"\b[^>]*\b" + attributeName + @"\s*=\s*['""][^'""]*/?" +
            Regex.Escape(fileName) + @"(?:[?#""']|$)";
        return Regex.IsMatch(htmlContent, pattern, RegexOptions.IgnoreCase);
    }

    public static string EnsureReactRuntimeScripts(string htmlContent)
    {
        if (string.IsNullOrEmpty(htmlContent))
            return htmlContent;

        var runtimeScripts = new List<string>();
        if (!Regex.IsMatch(htmlContent, @"<script\b[^>]*\bsrc\s*=\s*['""][^'""]*(?:react@|react\.development|react\.production)", RegexOptions.IgnoreCase))
            runtimeScripts.Add("<script src=\"https://unpkg.com/react@18/umd/react.production.min.js\"></script>");
        if (!Regex.IsMatch(htmlContent, @"<script\b[^>]*\bsrc\s*=\s*['""][^'""]*(?:react-dom@|react-dom\.development|react-dom\.production)", RegexOptions.IgnoreCase))
            runtimeScripts.Add("<script src=\"https://unpkg.com/react-dom@18/umd/react-dom.production.min.js\"></script>");
        if (!Regex.IsMatch(htmlContent, @"<script\b[^>]*\bsrc\s*=\s*['""][^'""]*babel", RegexOptions.IgnoreCase))
            runtimeScripts.Add("<script src=\"https://unpkg.com/@babel/standalone/babel.min.js\"></script>");

        if (runtimeScripts.Count == 0)
            return htmlContent;

        Match headTag = Regex.Match(htmlContent, @"<head\b[^>]*>", RegexOptions.IgnoreCase);
        if (!headTag.Success)
            return htmlContent;

        return htmlContent.Insert(headTag.Index + headTag.Length, Environment.NewLine + string.Join(Environment.NewLine, runtimeScripts));
    }

    public static string NormalizePageAssetReferences(string htmlContent, string pageNo)
    {
        if (string.IsNullOrEmpty(htmlContent) || string.IsNullOrEmpty(pageNo))
            return htmlContent;

        return Regex.Replace(
            htmlContent,
            "_" + Regex.Escape(pageNo) + @"(?=\.(?:css|js|jsx)(?:[?#""'\s)>]|$))",
            string.Empty,
            RegexOptions.IgnoreCase);
    }

    public static string NormalizePageAssetFileName(string fileName, string pageNo)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(pageNo))
            return fileName;

        string extension = Path.GetExtension(fileName);
        if (!string.Equals(extension, ".css", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(extension, ".js", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(extension, ".jsx", StringComparison.OrdinalIgnoreCase))
            return fileName;

        string suffix = "_" + pageNo + extension;
        if (fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            return fileName.Substring(0, fileName.Length - suffix.Length) + extension;

        return fileName;
    }
}
