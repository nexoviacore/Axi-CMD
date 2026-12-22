using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class aspx_adminconsole : System.Web.UI.Page
{
    Util.Util util;
    public string direction = "ltr";
    public string langType = "en";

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
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));
        Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        Response.AppendHeader("Pragma", "no-cache");

        if (!IsPostBack)
        {
            string fetchDest = Request.Headers["Sec-Fetch-Dest"];
            if (!string.IsNullOrEmpty(fetchDest) && !string.Equals(fetchDest, "iframe", StringComparison.OrdinalIgnoreCase))
            {
                SessionExpired();
                return;
            }
        }
        if (Session["project"] == null)
        {
            SessionExpired();
            return;
        }
    }
    public void SessionExpired()
    {
        Util.Util util = new Util.Util();
        string url = util.SESSEXPIRYPATH;
        Response.Write("<script language='javascript'>");
        Response.Write("parent.parent.location.href='" + url + "';");
        Response.Write("</script>");
    }
}
