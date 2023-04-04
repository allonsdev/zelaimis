<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectGeographicalLocal.ascx.vb" Inherits="WebSysME.ProjectGeographicalLocal" %>
<style type="text/css">
    .auto-style1 {
        height: 34px;
    }
</style>
<div>
    <table cellpadding="4" cellspacing="0" border="0" style="width:85%;margin-left:2%"> 
        <tr> <td>&nbsp</td>
		<td colspan="9"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
        <tr>
        <td>Global Project Name</td><td colspan="5">
                <asp:textbox id="txtGlobalProjectName" runat="server"  CssClass="form-control" Width="350px" Enabled="False"></asp:textbox> 
        </td>
        <td>&nbsp;</td><td>
                &nbsp;</td>
    </tr>
    <tr><td>Country</td><td colspan="5">
                <asp:textbox id="txtCountryName" runat="server"  CssClass="form-control" Width="350px" Enabled="False"></asp:textbox> 
        </td></tr>
   
	<tr> 
		<td class="auto-style2" >Country Project Name</td> 
        	<td colspan="5"><asp:textbox id="txtCountryProjectName" runat="server"  CssClass="form-control" Width="350px" Enabled="False"></asp:textbox> </td> 
	</tr>
        <tr><td><br /><br /></td><td><asp:textbox id="txtCountryProjectId" runat="server"  CssClass="form-control" Enabled="False" Visible="False"></asp:textbox> </td></tr>
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Geographical Coverage</h4></td> 
	</tr> 
    <tr> 
		<td colspan="10" style="text-align:center" class="auto-style1"><center>
            <asp:RadioButtonList runat="server" ID="rbLstSaveOption" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true">
                <asp:ListItem Text="Country" Value="Country" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Province" Value="Province">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="District" Value="District">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Ward" Value="Ward" Enabled="false">&nbsp;&nbsp;&nbsp;</asp:ListItem>              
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
       
	</tr> 
    <tr> 
        <td></td><td colspan="7">
            <telerik:RadGrid ID="radListing" runat="server" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                        </Columns>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <EditFormSettings>
                            <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                            </EditColumn>
                        </EditFormSettings>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
        <tr><td>&nbsp</td></tr>
        <tr><td></td><td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> 
                    </td></tr>
    </table>
</div>