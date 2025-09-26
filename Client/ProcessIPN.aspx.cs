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

using System.IO;
using System.Text;
using System.Net;

using model;

namespace jewelleryonpc.Client
{
    public partial class ProcessIPN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            data.Log.debug("PageLoad");

            //Post back to either sandbox or live
            string strPayPalUrl;
            if (ConfigurationManager.AppSettings.Get("PAYPAL") == "SANDBOX")
            {
                strPayPalUrl = "https://www.sandbox.paypal.com/cgi-bin/webscr";
            }
            else
            {
                strPayPalUrl = "https://www.paypal.com/cgi-bin/webscr";
            }

            data.Log.debug("strPayPalUrl = " + strPayPalUrl);

            //dev environment or production machine
            bool isProd = false;
            if (ConfigurationManager.AppSettings.Get("SYSTEM") == "PROD")
            {
                isProd = true;
                data.Log.debug("IS production");
            }
            else
            {
                isProd = false;
                data.Log.debug("IS development");
            }

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(strPayPalUrl);

            //Set values for the request back
            req.Method = "POST";
            req.ContentType = "application/x-www-form-urlencoded";
            byte[] param = Request.BinaryRead(HttpContext.Current.Request.ContentLength);

            string strRequest;
            if (isProd)
            {
                strRequest = Encoding.ASCII.GetString(param);
                strRequest += "&cmd=_notify-validate";
                data.Log.debug("Prod strRequest = " + strRequest);
            }
            else
            {
                strRequest = "test_ipn=1&payment_type=instant&payment_date=18%3A36%3A53+Jan.+26%2C+2009+PST&payment_status=Completed&payer_status=verified&first_name=John&last_name=Smith&payer_email=teodor%40xtra.co.nz&payer_id=TESTBUYERID01&business=teodor%40xtra.co.nz&receiver_email=teodor%40xtra.co.nz&receiver_id=TESTSELLERID1&residence_country=US&item_name=ItemName&item_number=AK-1234&quantity=1&tax=2.02&mc_currency=USD&mc_fee=0.44&mc_gross=15.34&mc_gross1=12.34&mc_handling=2.06&mc_handling1=1.67&mc_shipping=3.02&mc_shipping1=1.02&txn_type=cart&txn_id=53127236&notify_version=2.4&custom=xyz123&invoice=abc1234&charset=windows-1252&verify_sign=AVpeML361chUtRBQ48IYKP.PoLJIABQkl3lLa.7uTndxeDz7.kmUQYcc&cmd=_notify-validate";
                data.Log.debug("Dev strRequest = " + strRequest);
            }

            req.ContentLength = strRequest.Length;
            //for proxy
            //WebProxy proxy = new WebProxy(new Uri("http://url:port#"));
            //req.Proxy = proxy;

            //Send the request to PayPal and get the response
            StreamWriter streamOut = new StreamWriter(req.GetRequestStream(), System.Text.Encoding.ASCII);
            streamOut.Write(strRequest);
            streamOut.Close();

            StreamReader streamIn = new StreamReader(req.GetResponse().GetResponseStream());
            string strResponse;
            if (isProd)
            {
                strResponse = streamIn.ReadToEnd();
            }
            else
            {
                strResponse = "VERIFIED";//you can shoose whatever for test.
            }
            streamIn.Close();

            data.Log.debug("strResponse = " + strResponse);

            IPN ipn = new IPN();

            ipn.str_test_ipn = Request.Form.Get("test_ipn");
            ipn.str_payment_type = Request.Form.Get("payment_type");
            ipn.str_payment_date = Request.Form.Get("payment_date");
            ipn.str_payment_status = Request.Form.Get("payment_status");
            ipn.str_payer_status = Request.Form.Get("payer_status");
            ipn.str_first_name = Request.Form.Get("first_name");
            ipn.str_last_name = Request.Form.Get("last_name");
            ipn.str_payer_email = Request.Form.Get("payer_email");
            ipn.str_payer_id = Request.Form.Get("payer_id");
            ipn.str_business = Request.Form.Get("business");
            ipn.str_receiver_email = Request.Form.Get("receiver_email");
            ipn.str_receiver_id = Request.Form.Get("receiver_id");
            ipn.str_residence_country = Request.Form.Get("residence_country");
            ipn.str_item_name = Request.Form.Get("item_name");
            ipn.str_item_number = Request.Form.Get("item_number");
            ipn.str_quantity = Request.Form.Get("quantity");
            ipn.str_tax = Request.Form.Get("tax");  
            ipn.str_mc_currency = Request.Form.Get("mc_currency");
            ipn.str_mc_fee = Request.Form.Get("mc_fee");
            ipn.str_mc_gross = Request.Form.Get("mc_gross");
            ipn.str_mc_gross1 = Request.Form.Get("mc_gross1");
            ipn.str_mc_handling = Request.Form.Get("mc_handling");
            ipn.str_mc_handling1 = Request.Form.Get("mc_handling1");
            ipn.str_mc_shipping = Request.Form.Get("mc_shipping");
            ipn.str_mc_shipping1 = Request.Form.Get("mc_shipping1");
            ipn.str_txn_type = Request.Form.Get("txn_type");
            ipn.str_txn_id = Request.Form.Get("txn_id");
            ipn.str_notify_version = Request.Form.Get("notify_version");
            ipn.str_custom = Request.Form.Get("custom");
            ipn.str_invoice = Request.Form.Get("invoice");
            ipn.str_charset = Request.Form.Get("charset");
            ipn.str_verify_sign = Request.Form.Get("verify_sign");
            ipn.str_cmd = Request.Form.Get("cmd");

            for (int i = 0; i < Request.Form.Count; i++)
            {
                data.Log.debug("[" + Request.Form.Keys[i] + " = " + Request.Form[i] + "]");
            }


            if (isProd)
            {
                //<add key="PAYPAL" value="SANDBOX"/>
                bool bIsSandbox = (ConfigurationManager.AppSettings.Get("PAYPAL") == "SANDBOX");
                //if it is sandbox it is ok
                if (ipn.str_test_ipn == "1" && !bIsSandbox)
                {
                    data.Log.debug("INVALID, THIS IS TEST PAYMENT");

                    (new IPNProcess()).processInvalidPayment(ipn);
                    //log response/ipn data for manual investigation
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.Clear();
                    Response.ContentType = "text/plain";
                    Response.Write(strResponse);
                    Response.End();
                }
            }
            else
            {
                if (ipn.str_test_ipn != "1")
                {
                    data.Log.debug("INVALID, THIS IS PROD PAYMENT, YOU HAVE TO CHECK PROD");

                    (new IPNProcess()).processInvalidPayment(ipn);
                    //log response/ipn data for manual investigation
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.Clear();
                    Response.ContentType = "text/plain";
                    Response.Write(strResponse);
                    Response.End();

                }
            }

            if (strResponse == "VERIFIED")
            {
                data.Log.debug("VERIFIED");

                int return_value = (new IPNProcess()).processVerifiedPayment(ipn);

                Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write(return_value.ToString());
                Response.End();

            }
            else if (strResponse == "INVALID")
            {
                data.Log.debug("INVALID");

                (new IPNProcess()).processInvalidPayment(ipn);
                //log response/ipn data for manual investigation
                Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write(strResponse);
                Response.End();
            }
            else
            {
                data.Log.debug("UNKNONW RESPONSE");

                (new IPNProcess()).processUnknownPayment(ipn);
                //log response/ipn data for manual investigation
                Response.ClearHeaders();
                Response.ClearContent();
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write(strResponse);
                Response.End();
                //log response/ipn data for manual investigation
            }
        }
    }
}
