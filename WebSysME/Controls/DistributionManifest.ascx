<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="DistributionManifest.ascx.vb" Inherits="WebSysME.DistributionManifest" %>
 <table cellpadding="4" cellspacing="0" border="0" style="width:80%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Distribution Beneficiaries Details</h4></td> 
	</tr>
    <tr> 
		<td colspan="4"> <br />
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
         <tr>
        <td>Organization</td> 
        	<td  colspan="3"><asp:dropdownlist id="cboOrganization" runat="server" CssClass="form-control" Width="450px"></asp:dropdownlist> </td>
    </tr>
    <tr>
        <td>Project</td> 
        	<td colspan="3"><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" AutoPostBack="True" Width="450px"></asp:dropdownlist> </td> 
    </tr>
    <tr>
        <td>Activity</td> 
        	<td colspan="3"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Width="450px"></asp:dropdownlist> </td> 
    </tr> 
	<tr> 
		<td >Distribution</td> 
        	<td ><asp:dropdownlist id="cboDistribution" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr> 
	<tr> 
		<td >Beneficiary Type</td> 
        	<td ><asp:dropdownlist id="cboBeneficiaryType" runat="server" AutoPostBack="true" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr> 
	<tr> 
		<td >Commodity</td> 
        	<td ><asp:dropdownlist id="cboCommodity" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
		<td >Unit</td> 
        	<td ><asp:dropdownlist id="cboUnit" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr> 
	<tr> 
		<td >Quantity</td> 
        	<td ><asp:textbox id="txtQuantity" runat="server" CssClass="form-control"></asp:textbox> </td> 
    </tr> 
    <tr>
        <td colspan ="4">Beneficiary<br /> <br />
            <telerik:RadGrid ID="radBeneficiaries" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AllowMultiRowSelection="True">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

                        <PagerStyle AlwaysVisible ="True" Position="Top"/>
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ObjectID" UniqueName="ObjectID" HeaderText="ObjectID" Display="false" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ObjectID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from the Distribution?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                           <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect" HeaderText="Intended">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkActualRowSelect" HeaderText="Actual">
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
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                        <Selecting AllowRowSelect="True" />
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td> 
    </tr>
	<tr> 
		<td colspan="4"> <br />
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtDistributionBeneficiaryID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
    <tr>
        <td>
            <td><asp:LinkButton ID="lnkBack" runat="server" Text="<< Back to Distributions" ></asp:LinkButton></td>
        </td>
    </tr>
</table> 