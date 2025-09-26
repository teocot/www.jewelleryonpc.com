using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Net;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Xml;
using license;

namespace model
{
    /// <summary>
    /// Summary description for EmailDownload
    /// </summary>
    public class EmailDownload
    {
        Customer m_customer = null;
        License m_license = null;

        string m_strBody = "";
        string m_strTo = "";
        string m_strFrom = "";
        string m_strSubject = "";
        string m_strSmtpServer = "";

        public EmailDownload(Customer customer, License lic)
        {
            m_customer = customer;
            m_license = lic;
            m_strTo = customer.m_ipn.str_payer_email;
            m_strFrom = ConfigurationManager.AppSettings.Get("SENDER_EMAIL_PROD");
        }

        public void readMailConfig()
        {
            m_strTo = m_customer.m_ipn.str_payer_email;
            m_strFrom = ConfigurationManager.AppSettings.Get("SENDER_EMAIL_PROD");
            m_strSubject = "Ringonpc Birtstone Registration";
            string strSystem = ConfigurationManager.AppSettings.Get("SYSTEM");
            if (strSystem == "DEV")
            {
                m_strSmtpServer = "SMTP_HOST_DEV";
            }
            else if (strSystem == "PROD")
            {
                m_strSmtpServer = "SMTP_HOST_PROD";
            }
            else
            {
                data.Log.debug("UNKNOWN configuration");
            }

        }

        public void writeToFile(string strFilePath)
        {
        }

        public int send()
        {
         
            MailMessage mailMessage = createEmail();
            string strSmtpServer = ConfigurationManager.AppSettings.Get(m_strSmtpServer);
            data.Log.debug("strSmtpServer = " + strSmtpServer);

            SmtpClient client = new SmtpClient(strSmtpServer, 25);


            string strSystem = ConfigurationManager.AppSettings.Get("SYSTEM");
            if (strSystem == "DEV")
            {
                data.Log.debug("this is DEV ");
                client.Host = ConfigurationManager.AppSettings.Get("SMTP_HOST_DEV");
                data.Log.debug("client.Host = " + client.Host);
            }
            else if (strSystem == "PROD")
            {
                data.Log.debug("this is PROD ");
                client.Host = ConfigurationManager.AppSettings.Get("SMTP_HOST_PROD");
                data.Log.debug("client.Host = " + client.Host);
            }
            else
            {
                data.Log.debug("this is not DEV and not PROD. It is UNKNOWN ");
                return -1;
            }

            client.Port = 25;

            if (strSystem == "DEV")
            {
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = "D:/dev/mail";
            }
            else if (strSystem == "PROD")
            {
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
            }
            else
            {
                return -1;
            }

            mailMessage.Priority = MailPriority.High;
            MailAddress bcc = new MailAddress("helenw.williams@xtra.co.nz");
            mailMessage.Bcc.Add(bcc);

            string strCredentialsUser = "";
            string strCredentialsPassword = "";
            if (strSystem == "DEV")
            {
                strCredentialsUser = ConfigurationManager.AppSettings.Get("NET_USER_LOGIN_DEV");
                strCredentialsPassword = ConfigurationManager.AppSettings.Get("NET_USER_PASS_DEV");

            }
            else if (strSystem == "PROD")
            {
                strCredentialsUser = ConfigurationManager.AppSettings.Get("NET_USER_LOGIN_PROD");
                strCredentialsPassword = ConfigurationManager.AppSettings.Get("NET_USER_PASS_PROD");
            }
            else
            {
                data.Log.debug("ERROR in credentials and password");
                return -1;
            }
            data.Log.debug("strCredentialsUser = " + strCredentialsUser);
            data.Log.debug("strCredentialsPassword = " + strCredentialsPassword);

            client.Credentials = new System.Net.NetworkCredential(strCredentialsUser, strCredentialsPassword);
            try
            {
                data.Log.debug("try to send email");
                client.Send(mailMessage);
                data.Log.debug("email sent");
            }
            catch (System.Net.Mail.SmtpFailedRecipientException ex)
            {
                data.Log.debug("SmtpFailedRecipientException in sending email: " + ex.Message.ToString());
                return -1;
            }
            catch (System.Exception e)
            {
                data.Log.debug("Exception in sending email: " + e.Message.ToString());
                return -1;
            }

            return 0;
        }

        private MailMessage createEmail()
        {
            data.Log.debug("Create email started");

            MailAddress toAddress = new System.Net.Mail.MailAddress(m_strTo);
            MailAddress fromAddress = new MailAddress(m_strFrom);

            MailMessage msg = new MailMessage(fromAddress, toAddress);
            msg.IsBodyHtml = false;
            msg.BodyEncoding = System.Text.Encoding.ASCII;

            //here we should load it
            string strHead = HttpContext.Current.Server.MapPath("~/App_Data/mail_message/Head.txt");
            string strBody = HttpContext.Current.Server.MapPath("~/App_Data/mail_message/Body.txt");
            string strFoot = HttpContext.Current.Server.MapPath("~/App_Data/mail_message/Foot.txt");
            //            string strPath = HttpContext.Current.Server.MapPath(@"DownloadEmail.html");
            System.IO.StreamReader myFileHead = new System.IO.StreamReader(strHead);
            System.IO.StreamReader myFileBody = new System.IO.StreamReader(strBody);
            System.IO.StreamReader myFileFoot = new System.IO.StreamReader(strFoot);
            m_strBody = myFileHead.ReadToEnd();

            m_strBody += "Customer name: \"";
            m_strBody += m_customer.m_ipn.str_first_name + " " + 
                            m_customer.m_ipn.str_last_name + "\"\n";
            m_strBody += "The product number: \"" + m_license.s_strProductID  + "\"\n";
            m_strBody += "The product key: \"" + m_license.s_strSoftwareKey + "\"\n";

            // now we have to create the download link
            string strLicenseId = m_customer.getLicenseId(m_license);
            string strCustomerId = m_customer.m_ipn.str_txn_id;

            string strDownloadUrlPrefix = "";
            if (ConfigurationManager.AppSettings.Get("SYSTEM") == "DEV")
            {
                strDownloadUrlPrefix = ConfigurationManager.AppSettings.Get("SERVER_DEV");
            }
            else
            {
                strDownloadUrlPrefix = ConfigurationManager.AppSettings.Get("SERVER_PROD");
            }

            string strDownloadUrl = strDownloadUrlPrefix + "/Client/DownloadInstallerMSI.aspx?" +
                "cid=" + strCustomerId +
                "&" + "lid=" + strLicenseId +
                "&" + "pid=" + m_license.s_strProductID
                ;

            m_strBody += "Plese download the software from : \n";
            m_strBody += strDownloadUrl;
            m_strBody += "\n";

            m_strBody += myFileBody.ReadToEnd();
//            m_strBody += myFileFoot.ReadToEnd();
            myFileHead.Close();
            myFileBody.Close();
            myFileFoot.Close();
                        
            msg.Body = m_strBody;
            msg.Subject = m_strSubject;

            data.Log.debug("Createemail ended");

            return msg;
        }

    }
}