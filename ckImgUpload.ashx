<%@ WebHandler Language="C#" Class="ckImgUpload" %>

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;

public class ckImgUpload : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        int callback;
        if (!int.TryParse(context.Request.QueryString["CKEditorFuncNum"], NumberStyles.None, CultureInfo.InvariantCulture, out callback) || callback < 0)
        {
            context.Response.StatusCode = 400;
            context.Response.TrySkipIisCustomErrors = true;
            return;
        }

        if (context.Session == null || string.IsNullOrWhiteSpace(Convert.ToString(context.Session["nsessionid"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["project"])) ||
            string.IsNullOrWhiteSpace(Convert.ToString(context.Session["username"])))
        {
            Reply(context, callback, "", "Your session has expired. Please sign in again.");
            return;
        }

        if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
        {
            Reply(context, callback, "", "Invalid upload request.");
            return;
        }

        HttpCookie csrfCookie = context.Request.Cookies["ckCsrfToken"];
        string csrfToken = context.Request.Form["ckCsrfToken"];
        if (csrfCookie == null || string.IsNullOrEmpty(csrfToken) ||
            !string.Equals(csrfCookie.Value, csrfToken, StringComparison.Ordinal))
        {
            Reply(context, callback, "", "Invalid upload request.");
            return;
        }

        HttpPostedFile upload = context.Request.Files["upload"];
        if (upload == null || upload.ContentLength <= 0 || upload.ContentLength > 1000000)
        {
            Reply(context, callback, "", "Select an image no larger than 1 MB.");
            return;
        }

        string extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
        if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" &&
            extension != ".gif" && extension != ".bmp")
        {
            Reply(context, callback, "", "Invalid image file extension.");
            return;
        }

        string transId = context.Request.QueryString["transId"];
        string fieldId = context.Request.QueryString["fldName"];
        if (string.IsNullOrEmpty(transId) || !Regex.IsMatch(transId, @"\A[a-zA-Z0-9_-]+\z") ||
            string.IsNullOrEmpty(fieldId) || !Regex.IsMatch(fieldId, @"\A[a-zA-Z0-9_-]+\z"))
        {
            Reply(context, callback, "", "Invalid upload destination.");
            return;
        }
        int fieldSuffix = fieldId.LastIndexOf('F');
        if (fieldSuffix < 3)
        {
            Reply(context, callback, "", "Invalid upload destination.");
            return;
        }
        string fieldName = fieldId.Substring(0, fieldSuffix - 3);
        if (fieldName.Length == 0)
        {
            Reply(context, callback, "", "Invalid upload destination.");
            return;
        }
        try
        {
            using (Image image = Image.FromStream(upload.InputStream, true, true))
            {
                bool formatMatches =
                    ((extension == ".jpg" || extension == ".jpeg") && image.RawFormat.Guid == ImageFormat.Jpeg.Guid) ||
                    (extension == ".png" && image.RawFormat.Guid == ImageFormat.Png.Guid) ||
                    (extension == ".gif" && image.RawFormat.Guid == ImageFormat.Gif.Guid) ||
                    (extension == ".bmp" && image.RawFormat.Guid == ImageFormat.Bmp.Guid);
                if (!formatMatches)
                {
                    Reply(context, callback, "", "Invalid image file.");
                    return;
                }
                if (image.Width <= 0 || image.Height <= 0 ||
                    image.Width > 8192 || image.Height > 8192 || (long)image.Width * image.Height > 16000000)
                {
                    Reply(context, callback, "", "Invalid or oversized image.");
                    return;
                }

                string folder = Guid.NewGuid().ToString("N");
                string directory = Path.Combine(context.Server.MapPath("~/filemanager"), transId, fieldName, folder);
                string root = context.Server.MapPath("~/filemanager");
                foreach (string part in new[] { root, Path.Combine(root, transId), Path.Combine(root, transId, fieldName) })
                {
                    if (Directory.Exists(part) && (File.GetAttributes(part) & FileAttributes.ReparsePoint) != 0)
                    {
                        Reply(context, callback, "", "Invalid upload destination.");
                        return;
                    }
                }
                Directory.CreateDirectory(directory);
                string filename = Guid.NewGuid().ToString("N") + ".png";
                using (Bitmap cleanImage = new Bitmap(image.Width, image.Height))
                using (Graphics graphics = Graphics.FromImage(cleanImage))
                {
                    graphics.DrawImage(image, 0, 0, image.Width, image.Height);
                    cleanImage.Save(Path.Combine(directory, filename), ImageFormat.Png);
                }

                string relativeUrl = VirtualPathUtility.ToAbsolute("~/filemanager/" + transId + "/" + fieldName + "/" + folder + "/" + filename);
                Reply(context, callback, context.Request.Url.GetLeftPart(UriPartial.Authority) + relativeUrl, "");
            }
        }
        catch (ArgumentException)
        {
            Reply(context, callback, "", "Invalid image file.");
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            Reply(context, callback, "", "Image could not be processed.");
        }
        catch (OutOfMemoryException)
        {
            Reply(context, callback, "", "Invalid or oversized image.");
        }
    }

    private static void Reply(HttpContext context, int callback, string url, string message)
    {
        context.Response.ContentType = "text/html";
        context.Response.Write("<script>window.parent.CKEDITOR.tools.callFunction(" +
            callback.ToString(CultureInfo.InvariantCulture) + ", \"" + HttpUtility.JavaScriptStringEncode(url) +
            "\", \"" + HttpUtility.JavaScriptStringEncode(message) + "\");</script>");
    }

    public bool IsReusable { get { return false; } }
}
