<%@ Page Language="C#" MasterPageFile="~/AppMaster.Master" 
AutoEventWireup="true" CodeBehind="RequiredData.aspx.cs" 
Inherits="jewelleryonpc.Download.RequiredData" 
Title="Required Data" %>
<asp:Content ID="Content1" ContentPlaceHolderID="mainCopy" runat="server">
<DIV class="container">
    <br />
    <h1>
        Required data to download the demo</h1>
    <p>
        In order to download the demo you have to accept the license. You have to also enter
        the name and email.
    </p>
    <br />
    <asp:Button ID="buttonGoBack" runat="server" Font-Size="Medium" Height="25px"
        Text="Go to download page" Width="241px" OnClick="buttonGoBack_Click" 
        BorderColor="#FF8000" BorderStyle="Outset" BorderWidth="2px" /><br />
    <br />
    You can go back and enter all the required details. Please note that if you don't
    accept the license you can't download the demo. Click the above button to go back
    to the download page.<p>
        &nbsp;</p>
    <p>
    &nbsp;</p>
</DIV>

</asp:Content>

