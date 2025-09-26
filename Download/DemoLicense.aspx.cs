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

namespace jewelleryonpc.Download
{
    public partial class DemoLicense : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void buttonContinueTop_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Download/Default.aspx");
        }

        protected void buttonContinueBottom_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Download/Default.aspx");
        }
    }
}
