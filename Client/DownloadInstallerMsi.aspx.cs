//-----------------------------------------------------------------------------
//
// Copyright Abacasoft Ltd 2009, All rights reserved
//
// DownloadInstallerMSI.aspx.cs
// 
// manages the donwload logic. If the user is not registered
// we display an error page and provide a link to buy page.
// alternativelly the customer can contact through email.
//
//-----------------------------------------------------------------------------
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
using model;
//-----------------------------------------------------------------------------
namespace jewelleryonpc.Client
{
    public partial class DownloadInstallerMsi : System.Web.UI.Page
    {
        DownloadInstaller m_downloadInstaller = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            data.Log.debug("DownloadInstallerMSI page load start");

            string strCustomerId = Request.QueryString["cid"];
            string strLicenseId = Request.QueryString["lid"];
            string strProductId = Request.QueryString["pid"];
            string strPage = Request.QueryString["page"];

            data.Log.debug("Request: [" + strCustomerId + "," + strLicenseId + "," + strProductId + "," + strPage + "]");

            //one per session, then, or request 
            m_downloadInstaller = new DownloadInstaller(strCustomerId,
                                                        strLicenseId,
                                                        strProductId);

            if (strPage != "0")
            {
                data.Log.debug("strPage != 0 = " + strPage);

                bool isValidDate = m_downloadInstaller.isValidDateIntervalForDownload();
                if (!isValidDate)
                {
                    data.Log.debug("displayDownloadExpired");

                    displayDownloadExpired();
                    return;
                }

                // Clear the content of the response
                Response.ClearContent();
                Response.Write("Please click on the following link: \n");
                string strUrl = "cid=" + strCustomerId + "&lid=" + strLicenseId + "&pid=" + strProductId;

                data.Log.debug("presents the download link: url = " + strUrl);

                Response.Write("<a href=\"./DownloadInstallerMSI.aspx?page=0&" +
                                    strUrl + "\">Click here to download File</a>");
                Response.End();
                return;
            }

            if (isValidLicense())
            {
                data.Log.debug("license is valid, load and send the file = ");

                loadAndSendFile();
            }
            else
            {
                data.Log.debug("invalid license or customer");
                displayInvalidCustomerForDownload();
            }
        }
        //-----------------------------------------------------------------------------
        public bool isValidLicense()
        {
            bool isValid = false;

            isValid = m_downloadInstaller.isValidLicense();

            data.Log.debug("isLicenseValid? = " + isValid.ToString());

            return isValid;
        }
        //-----------------------------------------------------------------------------
        public int loadAndSendFile()
        {
            data.Log.debug("loadAndSendFile start");

            bool isValidDate = m_downloadInstaller.isValidDateIntervalForDownload();
            data.Log.debug("isValidDate? = " + isValidDate.ToString());

            if (!isValidDate)
            {
                displayDownloadExpired();
                return 0;
            }

            String filePath = m_downloadInstaller.getFilePath();
            String fileRealName = m_downloadInstaller.getFileRealName(filePath);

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
                displayDonwloadFileNotFound();
            }

            return 0;
        }
        //-----------------------------------------------------------------------------
        public void displayInvalidCustomerForDownload()
        {
            data.Log.debug("displayInvalidCustomerForDownload");

            String filePath = Server.MapPath("~/Client/messages/InvalidCustomerForDownload.html");
            System.IO.FileInfo file = new System.IO.FileInfo(filePath);
            Response.ClearContent();
            Response.WriteFile(filePath);
            Response.End();
        }
        //-----------------------------------------------------------------------------
        public void displayDownloadExpired()
        {
            data.Log.debug("displayDownloadExpired");

            String filePath = Server.MapPath("~/Client/messages/DownloadExpired.html");
            System.IO.FileInfo file = new System.IO.FileInfo(filePath);
            Response.ClearContent();
            Response.WriteFile(filePath);
            Response.End();
        }
        //-----------------------------------------------------------------------------
        public void displayDonwloadFileNotFound()
        {
            data.Log.debug("displayDonwloadFileNotFound");

            String filePath = Server.MapPath("~/Client/messages/DownloadFileNotFound.html");
            System.IO.FileInfo file = new System.IO.FileInfo(filePath);
            Response.ClearContent();
            Response.WriteFile(filePath);
            Response.End();
        }
        //-----------------------------------------------------------------------------
    }
    //-----------------------------------------------------------------------------
}