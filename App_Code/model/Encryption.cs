using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace model
{
    /// <summary>
    /// Summary description for Encrypt
    /// </summary>
    public class Encryption
    {
        public Encryption()
        {

        }

        //-----------------------------------------------------------------------------
        int iPreviousLineReminder = 0;
        public string encryptString(string strLine, string strKey)
        {
            if (strLine == null || strKey == null)
            {
                return "Wrong request";
            }

//            string strFirstPass = "";
            string strEncrypted = "";
            char[] cKey = strKey.ToCharArray();
            char[] cLine = strLine.ToCharArray();
            int keyCounter = 0;

            for (int i = 0; i < cLine.Length; i++)
            {
                int cNewValue = (int)cLine[i] + cKey[iPreviousLineReminder] - 
                                i % 2;
//                int cNewValue = (int)cLine[i] + cKey[keyCounter % 18] - i % 7;
                strEncrypted += (char)cNewValue;
                keyCounter++;
                iPreviousLineReminder++;
                //here we better use a number prime
                iPreviousLineReminder = iPreviousLineReminder % strKey.Length;
                continue;
/*                switch (cLine[i])
                {
                    case ' ':
                        break;
                    case '0':
                        break;
                    case '1':
                        break;
                    case '2':
                        break;
                    case '3':
                        break;
                    case '4':
                        break;
                    case '5':
                        break;
                    case '6':
                        break;
                    case '7':
                        break;
                    case '8':
                        break;
                    case '9':
                        break;
                    case ',':
                        break;
                    case '-':
                        break;
                    default:
                        ; //do nothing
                        break;

                }
 */
            }

            

	        return strEncrypted;
        }


    }
}
