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

namespace jewelleryonpc.Client
{
    public partial class BinaryData : System.Web.UI.Page
    {
        private void Page_Load(object sender, System.EventArgs e)
        {
            //Set the appropriate ContentType.
            Response.ContentType = "text/plain";
            //        string FilePath1 = MapPath("bin/meshes/cuts/Brilliant.3vn");
            string strSqlValue = data.Database.readFromDataBase("select content from cut where file_name = 'Brilliant.3vn'");
            model.Encryption encrypt = new model.Encryption();
            string strValueEncrypted = encrypt.encryptString(strSqlValue, "123456");

            //Write file to browser
            Response.ContentType = "application/octet-stream";
            //        Response.AddHeader("Content-Disposition",
            //                          "attachment; filename=Brilliant.3vn");
            try
            {
                Response.Write(strValueEncrypted);
                //            Response.TransmitFile(FilePath1);
            }
            catch (Exception ex)
            {
                //Redirect to error opening file
                Response.Write(ex.Message);
            }

            Response.End();
        }

    }
}