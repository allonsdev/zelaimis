<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="OrganizationDetailsControl.ascx.vb" Inherits="WebSysME.OrganizationDetailsControl" %>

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
    .auto-style1 {
        height: 30px;
    }
</style>

<table cellpadding="4" cellspacing="0" border="0" style="width:80%;margin-left:2%"> 
    <tr><td colspan="4">
         <asp:LinkButton ID="lnkOrganizationsList" runat="server" Text="OrganizationsList"></asp:LinkButton>
        </td></tr>
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Organizational Stakeholder Details</h4></td> 
	</tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
    	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
       
        <td >Organization Type</td> 
        	<td ><asp:dropdownlist id="cboOrganizationType" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td> 
    </tr>
    <tr> 
		<td class="auto-style1" >Organisation Name</td> 
        	<td class="auto-style1" ><asp:textbox id="txtName" runat="server" CssClass="form-control" Width="300px"></asp:textbox> </td> 
		<td class="auto-style1" >Organisational Summary</td> 
        	<td class="auto-style1" ><asp:textbox id="txtDescription" runat="server" ToolTip="Summary's length should not exceed 255 characters." CssClass="form-control" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr>  
		<td >Primary Contact Person</td> 
        	<td ><asp:textbox id="txtContactName" runat="server" CssClass="form-control" Width="300px"></asp:textbox> </td> 
		<td >Phone Number</td> 
        	<td ><asp:textbox id="txtContactNo" runat="server" CssClass="form-control"></asp:textbox> <br /></td>
    </tr> 
    <tr>  
		<td class="auto-style2" >Address</td> 
        	<td class="auto-style2" ><asp:textbox id="txtAddress" runat="server" CssClass="form-control" Height="80px" TextMode="MultiLine" Width="300px"></asp:textbox> </td> 
		<td class="auto-style2" >Email</td> 
        	<td class="auto-style2" ><asp:textbox id="txtEmail" runat="server" CssClass="form-control" Width="300px"></asp:textbox><br /></td>
    </tr> 
    <tr>
		<td >Longitude</td> 
        	<td ><asp:textbox id="txtLongitude" runat="server" CssClass="form-control" TextMode ="Number" ></asp:textbox> </td>
        <td >Latitude</td> 
        	<td ><asp:textbox id="txtLatitude" runat="server" CssClass="form-control" TextMode ="Number"></asp:textbox> </td> 
	</tr> 
	<tr> <td>&nbsp</td>
		<td colspan="3"><br />
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="150px"></asp:button> &nbsp;&nbsp
                    <asp:button id="cmdNew" runat="server" Text="New" CssClass="btn btn-default" Width="150px"></asp:button>
     </td> 
	</tr> 
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtOrganizationID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
                <asp:DropDownList ID="cboCountry" runat="server" CssClass="form-control" Width="350px" Visible="False">
                </asp:DropDownList>
		</td> 
	</tr> 
    <tr>
        <td>
            <asp:LinkButton ID="lnkSubOffices" runat="server" Text="Add Sub Office" Visible="false"></asp:LinkButton>
        </td>
    </tr>
    	

</table> 
