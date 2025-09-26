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
    public partial class Default : System.Web.UI.Page
    {
        string str_txtName = "teo";
        string str_txtEmail = "teodor@xtra.co.nz";
        string str_bLicenseAccepted = "false";
        bool bChecked = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                txtName.Focus();
        }

        public void showRequest()
        {
            string strResponse = "";

            str_txtName = txtName.Text;
            str_txtEmail = txtEmail.Text;
            str_bLicenseAccepted = bAccept.ToString();
            bChecked = bAccept.Checked;

            strResponse += str_txtName;
            strResponse += str_txtEmail;
            strResponse += str_bLicenseAccepted;

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write(strResponse);
            Response.End();

        }

        protected void getValues()
        {
            str_txtName = txtName.Text;
            str_txtEmail = txtEmail.Text;
//            str_bLicenseAccepted = bAccept.ToString();
            bChecked = bAccept.Checked;
        }

        protected void btnSubmitDownload_Click(object sender, EventArgs e)
        {
            getValues();
            if (!bChecked || str_txtName == "" || str_txtEmail == "")
            {
                Response.Redirect("~/Download/RequiredData.aspx");


/* //testing,               
 *              Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("Please enter: name, email and accept the license, in order to download");
                Response.End();
 */
            }
            else
            {
                //download the file and send an email.
                model.DownloadDemo email = new model.DownloadDemo(str_txtName, str_txtEmail, bChecked);
                email.send();
                loadAndSendDemoFile();
            }
        }

        //-----------------------------------------------------------------------------
        public int loadAndSendDemoFile()
        {
            data.Log.debug("loadAndSendDemoFile start");

            String filePath = "~/App_Data/images/RingonpcbirthstoneDemoSetup.msi";
            String fileRealName = "RingonpcbirthstoneDemoSetup.msi";

            data.Log.debug("filePath = " + filePath);

            string strSystemFilePath = Server.MapPath(filePath);
            System.IO.FileInfo file = new System.IO.FileInfo(strSystemFilePath);

            if (file.Exists)
            {
                Response.ClearContent();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileRealName);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.WriteFile(file.FullName);
                Response.End();
            }
            else
            {
                data.Log.debug("file not found = " + file.FullName);
            }

            return 0;
        }

        protected void ButtonViewLicense_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Download/DemoLicense.aspx");
        }
    }
}
