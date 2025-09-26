using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for IPN
/// </summary>
public class IPN
{
    public string str_test_ipn      = "1";

    public string str_payment_type  = "Default payment_type";
    public string str_payment_date  = "Default payment_date";
    public string str_payment_status = "Default payment_status";
    public string str_payer_status  = "Default payer_status";

    public string str_first_name    = "Default first_name";
    public string str_last_name     = "Default last_name";
    public string str_payer_email   = "Default payer_email";
    public string str_payer_id      = "Default payer_id";
    public string str_business      = "Default business";

    public string str_receiver_email    = "Default Value receiver email";
    public string str_receiver_id       = "Default Value receiver_id";

    public string str_residence_country = "Default residence_country";
    public string str_item_name        = "Default item_name";
    public string str_item_number      = "Default item_number";
    public string str_quantity         = "Default quantity";

    public string str_tax               = "Default tax";

    public string str_mc_currency       = "Default mc_currency";
    public string str_mc_fee            = "Default mc_fee";
    public string str_mc_gross          = "Default mc_gross";
    public string str_mc_gross1         = "Default mc_gross1" ;
    public string str_mc_handling       = "Default mc_handling" ;
    public string str_mc_handling1      = "Default mc_handling1";
    public string str_mc_shipping       = "Default mc_shipping";
    public string str_mc_shipping1      = "Default mc_shipping1";

    public string str_txn_type          = "Default txn_type";
    public string str_txn_id            = "Default txn_id";

    public string str_notify_version    = "Default notify_version" ;
    public string str_custom            = "Default custom";
    public string str_invoice           = "Default invoice";
    public string str_charset           = "Default charset" ;
    public string str_verify_sign       = "Default verify_sign";
    public string str_cmd               = "Default cmd";
    
    public IPN()
    {
        //
        // TODO: Add constructor logic here
        //
    }


}
