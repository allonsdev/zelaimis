<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="CountryLevelProjectDetailsControl.ascx.vb" Inherits="WebSysME.CountryLevelProjectDetailsControl" %>

<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Country Level Project Details</h4></td> 
	</tr>
    <tr>
        <td colspan="2"> 
        </td>
    </tr>    
	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td>Global Project Name</td><td colspan="3">
                <asp:DropDownList ID="cboGlobalProject" runat="server" CssClass="form-control" Width="600px">
                </asp:DropDownList>
        </td>
       
    </tr>
    <tr><td>Country</td><td>
                <asp:DropDownList ID="cboCountry" runat="server" CssClass="form-control" Width="350px">
                </asp:DropDownList>
        </td></tr>
   
	<tr> 
		<td class="auto-style2" >Country Project Name</td> 
        	<td colspan="3"><asp:textbox id="txtNameProject" runat="server"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
	</tr>
    <tr>
        <td class="auto-style1" >Project Code</td> 
        	<td class="auto-style1" ><asp:textbox id="txtProjectCode" runat="server"  CssClass="form-control" Width="350px"></asp:textbox> </td>
        <td class="auto-style1">Acronym</td><td class="auto-style1"><asp:textbox id="txtAcronym" runat="server"  CssClass="form-control"></asp:textbox> </td>
    </tr>
    <tr> 
		<td class="auto-style2" >&nbsp;</td> 
        	<td >&nbsp;</td> 
        <td class="auto-style2" >&nbsp;</td> 
        	<td >&nbsp;</td> 
	</tr> 
	<tr> 
		<td class="auto-style2" >Project Manager</td> 
        	<td >
                <asp:DropDownList ID="cboProjectManager" runat="server" CssClass="form-control" Width="350px">
                </asp:DropDownList>
        </td> 
		<td >Contact No</td> 
        	<td >
                <asp:textbox id="txtProjectManagerContactNo" runat="server"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
	</tr> 
	
	<tr> 
		<td class="auto-style2" >Start Date</td> 
        	<td > <telerik:RadDatePicker ID="radStartDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 


        <td class="auto-style2" >End Date</td> 
        	<td > <telerik:RadDatePicker ID="RadEndDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 
		
	</tr> 
	<tr> 
		<td >&nbsp;</td> 
        	<td > &nbsp;</td> 
	</tr>     
    <tr>
        <td colspan="4"><b>Budget Details</b></td>
    </tr>
    <tr>
        <td>Total Project Budget</td><td><asp:textbox id="txtProjectBudget" runat="server"  CssClass="form-control"></asp:textbox> </td>
        <td>&nbsp;</td><td>&nbsp;</td>
    </tr>   
    <tr>
        <td>Total Received</td><td>
        <asp:TextBox ID="txtTotalReceived" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
        <td>Total Spent</td><td><asp:textbox id="txtTotalSpent" runat="server"  CssClass="form-control"></asp:textbox></td>
    </tr>   
    <tr>
        <td>Balance</td><td>
        <asp:TextBox ID="txtBudgetBalance" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td></td><td></td>
    </tr>
    <tr><td>&nbsp;</td></tr>
    <tr><td><b>Beneficiaries</b></td></tr>
    <tr> 
		<td class="auto-style1" >Beneficiary Description</td> 
        	<td><asp:textbox id="txtBenDescription" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
            <td class="auto-style1" >Stakeholder Description</td> 
        	<td><asp:textbox id="txtStakeholderDescription" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
         </tr>
    
    <tr> 
		<td class="auto-style2" >Targeted No Of Direct Beneficiaries</td> 
        	<td ><asp:textbox id="txtTargetedNoOfBeneficiaries" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >&nbsp;</td> 
        	<td >&nbsp;</td> 
	</tr> 
    <tr>
        <td>Males</td><td>
        <asp:TextBox ID="txtMaleBeneficiaries" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td>Females</td><td>
        <asp:TextBox ID="txtFemaleBeficiaries" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>Other Categories</td><td>
                <asp:DropDownList ID="cboTargetBeneficiaryCategories" runat="server" CssClass="form-control" Width="350px">
                </asp:DropDownList>
        </td><td> 
            		<asp:button id="cmdSaveCategory" runat="server" Text="Save" CssClass="btn btn-default" Width="75px"></asp:button> </td><td>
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
   
    <tr> 
		<td class="auto-style1" >Final Goal Statement</td> 
        	<td colspan="3"><asp:textbox id="txtFinalGStatement" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control"></asp:textbox> </td> 
    </tr>
    <tr> 
		<td class="auto-style1" >&nbsp;</td> 
        	<td colspan="3">&nbsp;</td> 
    </tr>
    <tr>
        <td colspan="4">&nbsp;</td>
    </tr>
	<tr> <td></td>
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="75px"></asp:button> &nbsp;&nbsp
                    &nbsp;&nbsp
            <asp:button id="cmdDelete" runat="server" Text="Delete" CssClass="btn btn-default" Width="75px" 
                OnClientClick="javascript:return confirm('Are you sure you want to delete this project?')"></asp:button> 
        </td>
	</tr> 
	<tr> 
		<td colspan="2"> 
			<asp:textbox id="txtProject" runat="server" Visible="false"></asp:textbox> 
			<asp:textbox id="txtCountryProjectId" runat="server" Visible="false"></asp:textbox> 
		</td> 
	</tr> 
    


    <tr>
        <td>&nbsp</td>
    </tr>
    <tr> 
		<td colspan="4" class="PageTitle"><h4>Geographical Coverage</h4></td> 
	</tr> 
    <tr> <td>&nbsp</td>
		<td colspan="3" style="text-align:center" class="auto-style1"><center>
            <asp:RadioButtonList runat="server" ID="rbLstSaveOption" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true">
                <asp:ListItem Text="Provinces" Value="Province">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Districts" Value="District">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Wards" Value="Ward" Enabled="false">&nbsp;&nbsp;&nbsp;</asp:ListItem>              
            </asp:RadioButtonList></center>
		</td>
	</tr> 
    <tr><td>&nbsp</td>
        <td colspan="3">
            <telerik:RadGrid ID="radGeoCoverage" runat="server" Height="100%" AllowMultiRowSelection="True"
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
    <tr><td>&nbsp</td><td> 
            		<asp:button id="cmdSaveGeoCoverage" runat="server" Text="Save" CssClass="btn btn-default" Width="75px"></asp:button> </td></tr>
</table>
    </div>