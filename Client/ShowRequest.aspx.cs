using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class ShowRequest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        string strResponse = "";

        for (int i = 0; i < Request.Form.Count; i++)
        {
            strResponse += ("[" + Request.Form.Keys[i] + " = " + Request.Form[i] + "]\n");
        }

        data.Log.debug(strResponse);

        Response.ClearHeaders();
        Response.ClearContent();
        Response.Clear();
        Response.ContentType = "text/plain";
        Response.Write(strResponse);
        Response.End();

    }
}
