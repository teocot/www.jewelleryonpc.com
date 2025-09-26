<%@ Page Language="C#" 
    MasterPageFile="~/AppMaster.Master" 
    AutoEventWireup="true" 
    CodeBehind="Default.aspx.cs" 
    Inherits="jewelleryonpc.Download.Default" 
    Title="Download ringonpc Birthstone Demo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="mainCopy" runat="server">
<script language="javascript" type="text/javascript">
// <!CDATA[

// ]]>
</script>


<DIV class="container">
    <br />
    <h1>
        Download Demo Version&nbsp;<br />
    </h1>
        <span><em><strong>
            <br />
            Required:</strong> </em></span>You must accept the license agreement and provide your contact details*,
    in order &nbsp;to download the product.&nbsp;<br />
    <br />
    By entering your details in the form, below, you agree to be contacted by email
    in regards to Abacasoft software products.<br />
    &nbsp;<DIV id="contactForm">
        <FIELDSET style="WIDTH: 327px">
            <LEGEND>Who you are</LEGEND>
            <asp:Label id="LabelName" runat="server" Text="<u>N</u>ame" AssociatedControlID="txtName"></asp:Label><BR />
            <asp:TextBox accessKey="n" id="txtName" tabIndex=10 runat="server" Width="209px"></asp:TextBox><BR />
            <asp:Label id="LabelEmail" runat="server" Text="E<u>m</u>ail address" AssociatedControlID="txtEmail"></asp:Label><BR />
            <asp:TextBox accessKey="m" id="txtEmail" tabIndex=11 runat="server" Width="208px"></asp:TextBox>
        </FIELDSET> 
        <FIELDSET style="WIDTH: 328px">
            <LEGEND>License</LEGEND>Please click the check box below if you accept the license.
            If you don't accept the license you can't download the demo.<br />
            <br />
            <asp:Label id="LabelAcceptLicense" runat="server" Text="I accept the license" ></asp:Label> 
            <asp:CheckBox id="bAccept" runat="server" Width="83px" />
            <asp:Button ID="ButtonViewLicense" runat="server" Text="View License" Width="111px" Height="23px" OnClick="ButtonViewLicense_Click" PostBackUrl="~/Download/DemoLicense.aspx" BorderColor="#FF8000" BorderStyle="Outset" BorderWidth="2px" /><br />
            <br />
            You can see the license agreement by clicking the "View License" button above.&nbsp;
        </FIELDSET> 
        <br />
        <br />
        Click the button below in order to download the demo:<br />

        <DIV style="MARGIN-TOP: 1em">
            <SPAN style="FONT-SIZE: 0.8em"><SPAN style="COLOR: #0000ff">
            <asp:Button accessKey="d" id="btnSubmitDownload" tabIndex=16 
                        onclick="btnSubmitDownload_Click" runat="server" 
                        Text="Download Demo" Width="168px" Font-Size="Medium" 
                        Height="25px" BorderColor="#FF8000" BorderStyle="Outset" 
                        BorderWidth="2px"></asp:Button><br />
                <br />
                <br />
                
                ----------<br />*</SPAN>
            ABACASOFT LIMITED will not disclose the details provided by you on www.jewelleryonpc.com 
            web site, unless there are legal reasons to do so.   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </SPAN>
        </DIV>
    </DIV>
</DIV>
</asp:Content>
