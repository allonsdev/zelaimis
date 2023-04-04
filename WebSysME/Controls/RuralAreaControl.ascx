<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="RuralAreaControl.ascx.vb" Inherits="WebSysME.RuralAreaControl" %>

<table cellpadding="4" cellspacing="0" border="0" style="width:85%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Location Management</h4><br /></td> 
	</tr> 
    <tr> 
		<td colspan="10" style="text-align:center"><center>
            <asp:RadioButtonList runat="server" ID="rbLstSaveOption" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true">
                <asp:ListItem Text="Country" Value="Country" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Province" Value="Province">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="District" Value="District">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Ward" Value="Ward">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Village" Value="Village">&nbsp;&nbsp;&nbsp;</asp:ListItem>
            </asp:RadioButtonList></center>
		</td>
	</tr> 
    <tr><td>&nbsp</td></tr>
    <tr>
        <td >Country</td> 
        	<td ><asp:dropdownlist id="cboCountry" runat="server" AutoPostBack="true" CssClass="form-control" Width="170px"></asp:dropdownlist> </td> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" AutoPostBack="true" CssClass="form-control" Width="170px"></asp:dropdownlist> </td> 
        <td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" AutoPostBack="true" CssClass="form-control" Width="170px"></asp:dropdownlist> </td>
        <td >Ward</td> 
        	<td ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control" Width="170px"></asp:dropdownlist> </td> 
        <td >Village</td> 
        	<td ><asp:dropdownlist id="cboVillage" runat="server" CssClass="form-control" Width="170px"></asp:dropdownlist> </td> 
	</tr> 
    <tr> 
		<td ></td> 
        	<td ><asp:textbox id="txtCountry" runat="server" CssClass="form-control" Width="170px"></asp:textbox> </td> 
        <td ></td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Width="170px"></asp:textbox> </td> 
        <td ></td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Width="170px"></asp:textbox> </td> 
        <td ></td> 
        	<td ><asp:textbox id="txtWard" runat="server" CssClass="form-control" Width="170px"></asp:textbox> </td> 
         <td ></td> 
        	<td ><asp:textbox id="txtVillage" runat="server" CssClass="form-control" Width="170px"></asp:textbox> </td> 
	</tr> 
	
	<tr> <td>&nbsp</td>
		<td colspan="9"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr> <td>&nbsp;</td>
		<td colspan="4"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass ="btn btn-default" Width="110px"></asp:button> 
     </td> 
	</tr>
    <tr><td>&nbsp</td>
        <td colspan="9">
            <telerik:RadGrid ID="radListing" runat="server" AllowFilteringByColumn="True" AllowPaging="True" >
                <ClientSettings>
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                </ClientSettings>
            </telerik:RadGrid>
        </td>
    </tr>
</table> 