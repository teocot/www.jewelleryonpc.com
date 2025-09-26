//
//
//
//all replies are in text because th client is a windows program with no html
//
//first find abstract license for the user details
/*
 SELECT id
 FROM License
 WHERE (generatedkey = 'M091-J9IX-36D4-K0X1') 
 AND (customerid = '53127236x') 
 AND (productid = '1236678865') 
 AND (productname = 'ringonpc') 
 AND (productversion = '1.0')
*/

//then based on license id , insert a new record in activation
// INSERT INTO Activation
// (licenseid, pcid)
// VALUES     (14, '1234567890123456789')

//-----------------------------------------------------------------------------
// nothing activated yet, we should probably say activated before sending the files, 
// or on aknowledge from the program. the program should not run until the 2 way
// communication finished.
// and we have to make sure that the program is running in order to set 
// the field to activate
// 
// Website = W
// Program = P
// Website W_UNKNOWN
// Website W_ERROR (not available, database or somehing)
// Program P_UNKNOWN
// Program P_ERROR (can't read data, closed down or something)
// Program P_NOTACTIVATED
// Program P_ACTIVATION_REQUESTED
// Website W_ACTIVATION_CREATED
// Website W_ACTIVATION_SENT
// Program P_ACTIVATION_RECEIVED
// Program P_ACTIVATION_CONFIRMATION_AKNOWLEDGE_SENT
// Website W_ACTIVATION_DONE  (= date set plus flag set)
// Website W_ACTIVATION_DONE_AKNOWLEDGE_SENT
// Program P_ACTIVATED (on receive aknowledgement)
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

namespace jewelleryonpc.Client
{

    public partial class ActivateProgram : System.Web.UI.Page
    {
        string m_strProductId = "";
        string m_strGeneratedKey = "";
        string m_strProductName = "";
        string m_strProductVersion = "";
        string m_strPcId = "";
        string m_strLicenseId = "";
        string m_strPcStatus = "P_UNKNOWN";
        string m_strWebsiteStatus = "W_UNKNOWN";

        protected void Page_Load(object sender, EventArgs e)
        {
            data.Log.debug("ActivateProgram page load");

            initFromRequest();

            //second request goes here, after the program received the activation
            if (m_strPcStatus == "P_ACTIVATION_CONFIRMATION_AKNOWLEDGE_SENT")
            {
                data.Log.debug("P_ACTIVATION_CONFIRMATION_AKNOWLEDGE_SENT");

                if (updateConfirmationFlag())
                {
                    data.Log.debug("before sending activateAknowledge");
                    sendActivatedAknowledge();
                }
                else
                {
                    data.Log.debug("can't finish the update bu it should be ok");
                    sendCantFinishButShouldBeOk();
                }
            }

            //first request goes here
            if (!licenseIsValid())
            {
                data.Log.debug("invalid license");
                sendInvalidLicense();
            }

            //if someone started using more licenses we expire it
            if (licenseIsExpired())
            {
                data.Log.debug("license is expired");
                sendExpiredLicense();
            }

            if (isAlreadyActivatedOnAnotherPC())
            {
                data.Log.debug("already installed on another pc");
                sendAlreadyActivatedOnAnotherPC();
            }

            //we set the state before, because the request response may crash
            m_strWebsiteStatus = "W_ACTIVATION_CREATED";
            if (createActivation() == -1)
            {
                data.Log.debug("W_ERROR in createActivation");
                m_strWebsiteStatus = "W_ERROR";
                sendCantActivateAtThisTime();
            }


            if (!sendActivation())
            {
                data.Log.debug("W_ERROR in sendActivation");
                m_strWebsiteStatus = "W_ERROR";
                this.sendCantActivateAtThisTime();
            }
            data.Log.debug("m_strWebsiteStatus = " + m_strWebsiteStatus);
            //never gets here unless there was an error above.
            return;

        }

        //that will end the second request
        //-------------------------------------------------------------------------
        private void sendActivatedAknowledge()
        {
            data.Log.debug("sendActivatedAknowledge");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("W_ACTIVATION_DONE_AKNOWLEDGE_SENT");
            Response.End();
        }


        //-------------------------------------------------------------------------
        private void sendCantFinishButShouldBeOk()
        {
            data.Log.debug("sendCantFinishButShouldBeOk");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("W_PROGRAM_DECIDES");
            Response.End();
        }
        //-------------------------------------------------------------------------
        private bool updateConfirmationFlag()
        {
            data.Log.debug("updateConfirmationFlag start");
            //        if (m_strLicenseId != this.getLicenseNumber())
            //        {
            //            m_strLicenseId = "";
            //        }

            m_strLicenseId = this.getLicenseNumber();
            data.Log.debug("m_strLicenseId = " + m_strLicenseId);

            if (m_strLicenseId == "")
            {
                return false;
            }

            string strSqlStatement =
                        " UPDATE Activation set confirmation = 1 " +
                        " WHERE licenseid = '" + m_strLicenseId + "'" +
                        " AND   pcid =  '" + m_strPcId + "' ; ";

            data.Log.debug("updateActivationFlag strSqlStatement = " + strSqlStatement);

            try
            {
                data.Database.writeToDataBase(strSqlStatement);
                data.Log.debug("write to database done ok.");
                return true;
            }
            catch (Exception e)
            {
                data.Log.debug("database exception e = " + e.Message.ToString());
                return false;
            }
        }

        //-------------------------------------------------------------------------
        private void sendInvalidLicense()
        {
            data.Log.debug("sendInvalidLicense");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("LICENSE_INVALID");
            Response.End();
        }

        //-------------------------------------------------------------------------
        private void sendExpiredLicense()
        {
            data.Log.debug("sendExpiredLicense");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("LICENSE_EXPIRED");
            Response.End();
        }

        //-------------------------------------------------------------------------
        private void sendAlreadyActivatedOnAnotherPC()
        {
            data.Log.debug("sendAlreadyActivatedOnAnotherPC");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("LICENSE_ACTIVATED_ON_ANOTHER_PC");
            Response.End();
        }

        //-------------------------------------------------------------------------
        private void sendCantActivateAtThisTime()
        {
            data.Log.debug("sendCantActivateAtThisTime");

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("CANT_ACTIVATE_NOW");
            Response.End();
        }

        //-------------------------------------------------------------------------
        private string initFromRequest()
        {

            data.Log.debug("initFromRequest");

            m_strProductId = Request.Form.Get("product_id");
            data.Log.debug("m_strProductId = " + m_strProductId);
            if (null != m_strProductId)
            {
                m_strProductId = m_strProductId.Trim();
            }
            else
            {
                return "BADREQUEST_NOPRODUCTID";
            }

            m_strGeneratedKey = Request.Form.Get("generated_key");
            data.Log.debug("m_strGeneratedKey = " + m_strGeneratedKey);
            if (null != m_strGeneratedKey)
            {
                m_strGeneratedKey = m_strGeneratedKey.Trim();
            }
            else
            {
                return "BADREQUEST_NOGENERATEDKEY";
            }

            m_strProductName = Request.Form.Get("product_name");
            data.Log.debug("m_strProductName = " + m_strProductName);
            if (null != m_strProductName)
            {
                m_strProductName = m_strProductName.Trim();
            }
            else
            {
                return "BADREQUEST_NOPRODUCTNAME";
            }

            m_strProductVersion = Request.Form.Get("product_version");
            data.Log.debug("m_strProductVersion = " + m_strProductVersion);
            if (null != m_strProductVersion)
            {
                m_strProductVersion = m_strProductVersion.Trim();
            }
            else
            {
                return "BADREQUEST_NOPRODUCTVERSION";
            }

            m_strPcId = Request.Form.Get("pc_id");
            data.Log.debug("m_strPcId = " + m_strPcId);
            if (null != m_strPcId)
            {
                m_strPcId = m_strPcId.Trim();
            }
            else
            {
                return "BADREQUEST_NOPCID";
            }

            m_strPcStatus = Request.Form.Get("pc_status");
            data.Log.debug("m_strPcStatus = " + m_strPcStatus);
            if (null != m_strPcStatus)
            {
                m_strPcStatus = m_strPcStatus.Trim();
            }
            else
            {
                return "BADREQUEST_NOPCSTATUS";
            }

            return m_strPcStatus;

        }

        //-------------------------------------------------------------------------
        private bool licenseIsValid()
        {
            string strIsValid = getLicenseNumber();
            data.Log.debug("licenseIsValid = [" + strIsValid + "]");

            if (strIsValid == "")
            {
                return false;
            }

            return true;
        }

        //-------------------------------------------------------------------------
        private bool licenseIsExpired()
        {
            data.Log.debug("licenseIsExpired start");

            bool isExpired = true;
            string strLicenseId = "";

            string strSqlStatement = " SELECT id FROM License " +
                 " WHERE " +
                 "     (generatedkey =      '" + m_strGeneratedKey + "')" +
                 " AND (productid =         '" + m_strProductId + "')" +
                 " AND (productname =   '" + m_strProductName + "')" +
                 " AND (expired     =   '1')" + //this means that we expired it at hand
                //but we leave it there , not deleted
                 " AND (productversion ='" + m_strProductVersion + "');";

            data.Log.debug("strSqlStatement = " + strSqlStatement);

            try
            {
                strLicenseId = data.Database.readFromDataBase(strSqlStatement);
                data.Log.debug("strLicenseId = " + strLicenseId);
            }
            catch (Exception e)
            {
                data.Log.debug("set to expired, excetpion e = " + e.Message.ToString());
                strLicenseId = "EXPIRED";
            }

            if (strLicenseId == "")
            {
                isExpired = false;
            }
            else
            {
                isExpired = true;
            }

            data.Log.debug("return isExpired = " + isExpired.ToString());

            return isExpired;
        }

        //-------------------------------------------------------------------------
        /*
         * Example that runs on the database to get the license id
         * 
         SELECT id
         FROM License
         WHERE (generatedkey = 'M091-J9IX-36D4-K0X1') 
         AND (productid = '1236678865') 
         AND (productname = 'ringonpc') 
         AND (productversion = '1.0')
        */
        //-------------------------------------------------------------------------
        private string getLicenseNumber()
        {
            data.Log.debug("getLicenseNumber start");

            string strSqlStatement = " SELECT id FROM License " +
                 " WHERE " +
                 "     (generatedkey =      '" + m_strGeneratedKey + "')" +
                 " AND (productid =         '" + m_strProductId + "')" +
                 " AND (productname =       '" + m_strProductName + "')" +
                 " AND (productversion =    '" + m_strProductVersion + "');";

            data.Log.debug("strSqlStatement = " + strSqlStatement);

            try
            {
                m_strLicenseId = data.Database.readFromDataBase(strSqlStatement);
                data.Log.debug("m_strLicenseId = " + m_strLicenseId);
            }
            catch (Exception e)
            {
                data.Log.debug("exception e = " + e.Message.ToString());
                m_strLicenseId = "";
            }

            data.Log.debug("return m_strLicenseId = " + m_strLicenseId);
            return m_strLicenseId;
        }

        //----------------------------------------------------------------------------
        //returns 0 on success, -1 otherwise
        //
        //example of sql insert for new activation
        // INSERT INTO Activation
        // (licenseid, pcid)
        // VALUES     (14, '1234567890123456789')    }
        //actualy we can set activate to 1, because from he same pc we allow
        //to activate many times
        //----------------------------------------------------------------------------
        private int createActivation()
        {
            data.Log.debug("createActivation start");

            //        string strSqlStatement =
            //                  " INSERT INTO Activation (licenseid, pcid) " +
            //                " VALUES ('" + m_strLicenseId + "' , '" + m_strPcId + "') ; ";

            //this would insert the activated flag too early, but may we want this in the future
            string strSqlStatement =
                        " INSERT INTO Activation (licenseid, pcid, activated) " +
                        " VALUES ('" + m_strLicenseId + "' , '" + m_strPcId + "', 1) ; ";

            data.Log.debug("strSqlStatement = " + strSqlStatement);

            try
            {
                data.Database.writeToDataBase(strSqlStatement);
            }
            catch (Exception e)
            {
                data.Log.debug("createActivation exception e = " + e.Message.ToString());
                return -1;
            }

            data.Log.debug("return 0 ");
            return 0;
        }

        //----------------------------------------------------------------------------
        private bool isAlreadyActivatedOnAnotherPC()
        {
            data.Log.debug("isAlreadyActivatedOnAnotherPC start");

            string strActivationId = "";

            string strSqlStatement = " SELECT id FROM Activation " +
                 " WHERE " +
                 "     (pcid       !=    '" + m_strPcId + "')" +
                 " AND (activated   =    '" + 1 + "')" +
                 " AND (uninstalled =    '" + 0 + "')" +
                 " AND (licenseid   =    '" + m_strLicenseId + "');";

            data.Log.debug("strSqlStatement = " + strSqlStatement);

            try
            {
                strActivationId = data.Database.readFromDataBase(strSqlStatement);
            }
            catch (Exception e)
            {
                data.Log.debug("exception e = " + e.Message.ToString());
                strActivationId = "";
                //this may not be true, but we play safe
                return true;
            }

            if (strActivationId == "")
            {
                data.Log.debug("false isAlreadyActivatedOnAnotherPC");
                return false;
            }
            else
            {
                data.Log.debug("true isAlreadyActivatedOnAnotherPC");
                return true;
            }
        }
        //----------------------------------------------------------------------------
        //based on the program requesting the activation we use the specific method.
        //----------------------------------------------------------------------------
        private bool sendActivation()
        {
            data.Log.debug("sendActivation start product name is: " + m_strProductName);
            bool bReturn = false;

            //this applies when we have a separate product
            switch (m_strProductName)
            {
                case "ringonpc":
                    bReturn = sendRingonpcBirthstoneActivation();
                    break;
                case "ringonpcbirthstone":
                    bReturn = sendRingonpcBirthstoneActivation();
                    break;
                case "gemactivation":
                    bReturn = sendCutGemActivation();
                    break;
                default:
                    data.Log.debug("Can't find product, it should be ringonpc, ringonpcbirthstone or gemactivation");
                    bReturn = false;
                    break;
            }

            return bReturn;
        }
        //----------------------------------------------------------------------------
        private bool sendCutGemActivation()
        {
            data.Log.debug("sendCutGemActivation start");

            try
            {
                data.Log.debug("get cuts");
                Cuts cuts = new Cuts();
                int iNoCutFiles = cuts.getNoFiles();

                data.Log.debug("get gems");
                Gemstones gems = new Gemstones();
                int iNoGemFiles = gems.getNoFiles();

                string strAllCutFiles = "";
                string strAllGemFiles = "";

                for (int i = 0; i < iNoCutFiles; i++)
                {
                    string strFileName = cuts.getCutFileName(i);
                    data.Log.debug("strFileName = " + strFileName);
                    string strFileContent = cuts.getCutFileContent(i, m_strPcId);
                    data.Log.debug("strFileContent = " + strFileContent);
                    strAllCutFiles += strFileName + " " + "X" + strFileContent + "\n";
                }
                data.Log.debug("strAllCutFiles = " + strAllCutFiles);

                for (int i = 0; i < iNoGemFiles; i++)
                {
                    string strFileName = gems.getGemstoneFileName(i);
                    data.Log.debug("strFileName = " + strFileName);
                    string strFileContent = gems.getGemstoneFileContent(i, m_strPcId);
                    data.Log.debug("strFileContent = " + strFileContent);
                    strAllGemFiles += strFileName + " " + "X" + strFileContent + "\n";
                }

                data.Log.debug("strAllGemFiles = " + strAllGemFiles);

                //            string strPath = HttpContext.Current.Server.MapPath(@"temp.txt");
                string strPath = HttpContext.Current.Server.MapPath("~/App_Data/temp.txt");
                System.IO.StreamWriter outFile = new System.IO.StreamWriter(strPath);
                outFile.Write("STARTCUTS\n");
                outFile.Write(strAllCutFiles);
                outFile.Write("ENDCUTS\n");
                outFile.Write("STARTGEMS\n");
                outFile.Write(strAllGemFiles);
                outFile.Write("ENDGEMS");
                outFile.Close();

                //            data.Log.debug("strAllCutFiles = " + strAllCutFiles);
                //          data.Log.debug("strAllGemFiles = " + strAllGemFiles);
                data.Log.debug("sendActivation looks ok before http response sent");

                Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.TransmitFile(strPath);

                m_strWebsiteStatus = "W_ACTIVATION_SENT";

                Response.End();

                //never gets here
                return true;
            }
            catch (Exception e)
            {
                data.Log.debug("sendActivation exception e = " + e.Message.ToString());
                return false;
            }
        }
        //----------------------------------------------------------------------------
        private bool sendRingonpcBirthstoneActivation()
        {
            data.Log.debug("sendRingonpcBirthstoneActivation start");

            try
            {
                data.Log.debug("get files");
                Meshes meshes = new Meshes();
                int iNoMeshFiles = meshes.getNoFiles();

                string strAllMeshFiles = "";

                for (int i = 0; i < iNoMeshFiles; i++)
                {
                    string strFileName = meshes.getMeshFileName(i);
                    data.Log.debug("strFileName = " + strFileName);
                    string strFileData = meshes.getMeshFileData(i, m_strPcId);
//                    data.Log.debug("strFileData = " + strFileData);
                    strAllMeshFiles += strFileName + " " + strFileData + "\n";
                }
//                data.Log.debug("strAllMeshFiles = " + strAllMeshFiles);

                string strPath = HttpContext.Current.Server.MapPath("~/App_Data/temp.txt");
                System.IO.StreamWriter outFile = new System.IO.StreamWriter(strPath);
                outFile.Write("START\n");
                outFile.Write(strAllMeshFiles);
                outFile.Write("EOF\n");
                outFile.Close();

//                data.Log.debug("strAllMeshFiles = " + strAllMeshFiles);
                data.Log.debug("sendActivation looks ok before http response sent");

                Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.TransmitFile(strPath);

                m_strWebsiteStatus = "W_ACTIVATION_SENT";

                Response.End();

                //never gets here
                return true;
            }
            catch (Exception e)
            {
                data.Log.debug("sendRingonpcBirthstoneActivation exception e = " + 
                                e.Message.ToString());
                return false;
            }
        }
        //----------------------------------------------------------------------------
    }
    //----------------------------------------------------------------------------
}
