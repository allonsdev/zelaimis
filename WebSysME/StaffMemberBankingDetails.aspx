<%@ Page Title="Staff Member Banking Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffMemberBankingDetails.aspx.vb" Inherits="WebSysME.StaffMemberBankingDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server"> </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="padding-left:2%">
<table width="90%" cellpadding="2">
    <tr>
        <td>
            <h3>Staff Member Details</h3>
        </td>
    </tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td> Name(s) </td><td><asp:TextBox runat="server" ID="txtName" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Surname </td><td><asp:TextBox runat="server" ID="txtSurname" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>
     <tr>
        <td> National ID Number </td><td><asp:TextBox runat="server" ID="txtNationalIDNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Contact Number </td><td><asp:TextBox runat="server" ID="txtContactNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>

    <tr>
        <td>&nbsp</td>
    </tr>
    <tr>
        <td>Account Type</td><td><asp:DropDownList id="cboAccountType" runat="server" CssClass="form-control"></asp:DropDownList> </td>
    </tr>
     <tr>
        <td >Account Name</td> 
        	<td ><asp:textbox id="txtAccountName" runat="server" CssClass="form-control" Width="300px"></asp:textbox> </td>    
        <td >Account Number</td> 
        	<td ><asp:textbox id="txtAccountNumber" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td> 
    </tr>
     <tr>
        <td >Bank Location (City)</td> 
        	<td ><asp:textbox id="txtBankLocation" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td>   
        <td >Bank Name</td> 
        	<td ><asp:DropDownList id="cboBank" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
    </tr>
     <tr>
        <td >Branch Name</td> 
        	<td ><asp:textbox id="txtBranch" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td>   
        <td >Swift Code</td> 
        	<td ><asp:textbox id="txtSwiftCode" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td> 
    </tr>
    <tr>
        <td colspan="4"><div class="CustomHr">.</div></td>
    </tr>
    <tr>
        <td><asp:textbox id="txtStaffID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td><td> <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="198px"></asp:button> </td>
    </tr>


</table>
</div>
</asp:Content>
