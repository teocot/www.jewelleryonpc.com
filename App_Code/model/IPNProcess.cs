using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using data;
using license;

namespace model
{
    /// <summary>
    /// Summary description for IPNProcess
    /// </summary>
    public class IPNProcess
    {
        public int processVerifiedPayment(IPN ipn)
        {
            data.Log.debug("processVerifiedPayment started");

            int return_value = 0;
            //check the payment_status is Completed
            if (!paymentIsCompleted(ipn.str_payment_status))
            {
                data.Log.debug("payment is not completed");

                return_value = 1;
                goto invalidPayment;

            }

            //check that txn_id has not been previously processed
            if(paymentAlreadyProcessed(ipn.str_txn_id))
            {
                data.Log.debug("payment is already processed");

                return_value = 2;
                //                ipn.str_txn_id = ipn.str_txn_id + "x";
                //all done previously
                //or we can send another email to the customer?
                //NO because Paypal may send again and again
                return return_value;
            }

            //check that receiver_email is your Primary PayPal email
            if(!receiverEmailIsPrimaryEmail(ipn.str_receiver_email))
            {
                data.Log.debug("receiver email = " +  ipn.str_receiver_email + "is not the primary email");

                return_value = 3;
                goto invalidPayment;
            }
            
            //check that payment_amount/payment_currency are correct
 //           if (!paymentAmountIsCorrect(ipn.str_mc_gross, ipn.str_mc_currency))
            if(!paymentAmountIsCorrectInDb(ipn.str_item_name, ipn.str_item_number,
                                            ipn.str_mc_gross, ipn.str_mc_currency))
            {

                data.Log.debug("payment amount is incorrect = " + ipn.str_mc_gross);
                data.Log.debug("payment currency is:  = " + ipn.str_mc_currency);
                //here we can send an email saying that the amount was incorrect
                // r deliver ThemeableAttribute software when it is bigger
                return_value = 4;
                goto invalidPayment;
            }

            //------------------------------------------------------
            // process payment; store in the database first
            //------------------------------------------------------
            model.Customer cust = new model.Customer(ipn);
            data.Log.debug("cust.writeToDataBase call");
            cust.writeToDataBase();
            data.Log.debug("cust.writeToDataBase done");

            //------------------------------------------------------
            // create a license for the customer
            // set this license and store it in the database as well.
            // so now we have a license for the customer that bought that product
            //------------------------------------------------------
            License lic = new License();
            data.Log.debug("cust.atachLicense call");
            cust.attachLicense(lic);
            data.Log.debug("cust.atachLicense done");

            //------------------------------------------------------
            // send confirmation email, now that all is good
            //------------------------------------------------------
            EmailDownload email = new EmailDownload(cust, lic);
//            string strFilePath = "Somefile";
            email.readMailConfig();

            data.Log.debug("email.send call");
            int returnValue = email.send();
            data.Log.debug("email.send done");
            if (returnValue == 0) //email ok
            {
                data.Log.debug("email.send ok");
                cust.updateLicenseEmailDate(true, lic);
            }
            else //email not ok
            {
                return_value = 5;

                data.Log.debug("email.send failed");
                cust.updateLicenseEmailDate(false, lic);
                //should notify us
                return return_value;
            }

            return return_value;

//invalid data
invalidPayment:

            data.Log.debug("InvalidPayment");
            //process payment; store in the database first
            model.Customer invalidCust = new model.Customer(ipn);
            data.Log.debug("wriote invalid payment to database call");
            invalidCust.writeToDataBase();
            data.Log.debug("wriote invalid payment to database done");
            processInvalidPayment(ipn);

            return return_value;

        }

        private bool paymentIsCompleted(string paymentStatus)
        {
            if (paymentStatus == "Completed")
                return true;
            return false;
        }

        private bool paymentAlreadyProcessed(string txn_id)
        {
            return Database.wasPaymentAlreadyProcessed(txn_id);
        }

        private bool receiverEmailIsPrimaryEmail(string str_receiver_email)
        {
            string strReceiverEmail = ConfigurationManager.AppSettings["RECEIVER_EMAIL"];
            data.Log.debug(strReceiverEmail);
            data.Log.debug("Receiver email from config is: " + strReceiverEmail);

            if (str_receiver_email == strReceiverEmail)
                return true;
            return false;
        }

        //problem here is that it can be another currency, wahtever teh 
        //customer used
        private bool paymentAmountIsCorrect(string str_mc_gross, string str_mc_currency)
        {
            try
            {
                string strAmount = ConfigurationManager.AppSettings["AMOUNT"];
                double iAmount = Double.Parse(strAmount);
                data.Log.debug("Amount of payment should be: " + iAmount.ToString());

                string strCurrency = ConfigurationManager.AppSettings["CURRENCY"];
                double mc_gross = Double.Parse(str_mc_gross);
                data.Log.debug("Amount of payment is: " + mc_gross.ToString());

                if ((mc_gross >= iAmount) && (str_mc_currency == strCurrency))
                //            if ((str_mc_gross == strAmount) && (str_mc_currency == strCurrency))
                {
                    data.Log.debug("payed ok in the righrt currency");
                    return true;
                }
                data.Log.debug("payed incorrect or wrong currency");
                return false;
            }
            catch (Exception e)
            {
                data.Log.debug("exception in paymentAmount is incorrect" + e.Message.ToString());
                return false;
            }
        }

        //problem here is that it can be another currency, wahtever teh 
        //customer used
        private bool paymentAmountIsCorrectInDb(string str_item_name,
                                                string str_item_number, 
                                                string str_mc_gross, 
                                                string str_mc_currency)
        {
            try
            {
                //database data
                string strAmount = data.Database.getProductAmount(str_item_name, str_item_number);
                double iAmount = Double.Parse(strAmount);
                data.Log.debug("DB Amount of payment should be: " + iAmount.ToString());

                string strCurrency = data.Database.getProductCurrency(str_item_name, str_item_number);

                //customer data
                double mc_gross = Double.Parse(str_mc_gross);
                data.Log.debug("Amount of payment is: " + mc_gross.ToString());

                if ((mc_gross >= iAmount) && (str_mc_currency == strCurrency))
                //            if ((str_mc_gross == strAmount) && (str_mc_currency == strCurrency))
                {
                    data.Log.debug("payed ok in the righrt currency");
                    return true;
                }
                data.Log.debug("payed incorrect or wrong currency");
                return false;
            }
            catch (Exception e)
            {
                data.Log.debug("exception in paymentAmount is incorrect" + e.Message.ToString());
                return false;
            }
        }

        //---------------------------------------------------------------------
        // NEVER IMPLEMENT OR EDIT THESE ONES
        //---------------------------------------------------------------------
        public void processInvalidPayment(IPN ipn)
        {
            // NEVER EDIT THESE ONES
            //hey don't send a key for an invalid payment
        }
        //---------------------------------------------------------------------
        // NEVER IMPLEMENT OR EDIT THESE ONES
        //---------------------------------------------------------------------
        public void processUnknownPayment(IPN ipn)
        {
            // NEVER EDIT THESE ONES
        }
        //---------------------------------------------------------------------
    }
}
