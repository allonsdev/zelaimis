<%@ Page Title="Transporter Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TransporterDetails.aspx.vb" Inherits="WebSysME.TransporterDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
    .CustomHr {
    display: block;
    position: relative;
    padding: 0;
    margin: 8px auto;
    height: 0;
    width: 100%;
    max-height: 0;
    font-size: 1px;
    line-height: 0;
    clear: both;
    border: none;
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
}
</style>

    <div style="padding-left:2%">
    <table cellpadding="4" cellspacing="0" border="0" style="width:90%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transporter Details</h4><br /></td> 
	</tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
    <tr>
        <td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False">
                        <asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label><br />
            		</asp:Panel></td>
    </tr>
        <tr>
            <td>Transporter Name</td><td><asp:textbox id="txtTransporterName" runat="server" CssClass="form-control" Width="500px"></asp:textbox> </td>
        </tr>
        <tr>
            <td>Country</td><td><asp:dropdownlist id="cboCountry" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px" ></asp:dropdownlist></td>
        </tr>
        <tr>
            <td style="height: 28px">Contact Person</td><td style="height: 28px"><asp:textbox id="txtContactPerson" runat="server" CssClass="form-control"></asp:textbox> </td><td style="height: 28px">Contact No.</td><td style="height: 28px"><asp:textbox id="txtContactNo" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td>
        </tr>
        <tr>
            <td>email Address</td><td><asp:textbox id="txtEmailAddress" runat="server" CssClass="form-control" Width="500px"></asp:textbox> </td>
        </tr>
        <tr>
            <td>Address</td><td><asp:textbox id="txtAddress" runat="server" CssClass="form-control" Height="80px" TextMode="MultiLine" Width="300px"></asp:textbox> </td>
        </tr>
        <tr>
            <td></td><td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> &nbsp;&nbsp&nbsp
            <asp:Button runat="server" ID="cmdNew" Text="Clear to Add New" CssClass="btn btn-default"/>
            </td>
        </tr>
         <tr>
        <td colspan="4">
            <asp:LinkButton ID="lnkBack" runat="server" Text="<< Back to Transporters List" ></asp:LinkButton>
        </td>
    </tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
    </table>
       </div>
</asp:Content>
