<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProgrammeDetailsControl.ascx.vb" Inherits="WebSysME.ProgrammeDetailsControl" %>

<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Programme Details</h4></td> 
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
		<td class="auto-style2" >Programme Name</td> 
        	<td ><asp:textbox id="txtName" runat="server"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
        <td class="auto-style2" >Acronym</td> 
        	<td ><asp:textbox id="txtAcronym" runat="server"  CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td class="auto-style2" >Programme Manager</td> 
        	<td >
                <asp:DropDownList ID="cboProjectManager" runat="server" CssClass="form-control" Width="350px">
                </asp:DropDownList>
        </td> 
		<td >&nbsp;</td> 
        	<td >
                <asp:DropDownList ID="cboStrategicObjective" runat="server" CssClass="form-control" Visible="False">
                </asp:DropDownList>
        </td> 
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
		<td >Final Evaluation Date</td> 
        	<td > <telerik:RadDatePicker ID="radFinalEvlDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 
	</tr> 

    <tr><td>&nbsp</td></tr>
    <tr>
        <td colspan="4"><b>Budget Details</b></td>
    </tr>
    <tr>
        <td>Total Budget</td><td><asp:textbox id="txtProjectBudget" runat="server"  CssClass="form-control"></asp:textbox> </td>
        <td>&nbsp;</td><td>&nbsp;</td>
    </tr>   
    <tr>
        <td>Total Received</td><td>
        <asp:TextBox ID="Textbox6" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
        <td>Total Spent</td><td><asp:textbox id="Textbox5" runat="server"  CssClass="form-control"></asp:textbox></td>
    </tr>   
    <tr>
        <td>Balance</td><td>
        <asp:TextBox ID="txtProjectBudget0" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td></td><td></td>
    </tr>
    <tr><td>&nbsp;</td></tr>
    <tr><td colspan="4"><b>Beneficiaries</b></td></tr>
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
        	<td ><asp:textbox id="txtActualBeneficiaries" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td> 
	</tr> 
    <tr>
        <td>Males/Boys</td><td>
        <asp:TextBox ID="txtTargetedNoOfMales" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td>Females/Girls</td><td>
        <asp:TextBox ID="txtTargetedNoOfFemales" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
    </tr>
      
    <tr> 
		<td class="auto-style1" >Final Goal Statement</td> 
        	<td colspan="3"><asp:textbox id="txtFinalGStatement" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control"></asp:textbox> </td> 
    </tr>
    <tr> 
		<td class="auto-style1" >&nbsp;</td> 
        	<td colspan="3">&nbsp;</td> 
    </tr>
    <tr>
        <td colspan="4"><asp:PlaceHolder ID="phCustomFields" runat="server"></asp:PlaceHolder></td>
    </tr>
	<tr> <td></td>
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="75px"></asp:button> &nbsp;&nbsp
            <asp:button id="cmdClear" runat="server" Text="New" CssClass="btn btn-default" Width="75px"></asp:button>  &nbsp;&nbsp
            <asp:button id="cmdDelete" runat="server" Text="Delete" CssClass="btn btn-default" Width="75px" 
                OnClientClick="javascript:return confirm('Are you sure you want to delete this project?')"></asp:button> 
        </td>
	</tr> 
	<tr> 
		<td colspan="2"> 
			<asp:textbox id="txtProject" runat="server" Visible="false"></asp:textbox> 
		</td> 
	</tr>     
    <tr> 
		<td colspan="4" class="PageTitle"><h4>Projects Mapped to Programme</h4></td> 
	</tr> 
    <tr>
        <td colspan="4"></td>
    </tr>    
   
    <tr><td>&nbsp</td>
            <td colspan="3">
                <input type="text" id="radGridClickedRowIndex" name="radGridClickedRowIndex" class="HiddenControl"/>
            <asp:TextBox ID="txtContext" runat="server" CssClass="HiddenControl" Visible="false">0</asp:TextBox>
            <asp:TextBox ID="txtMenuID" runat="server" Visible="false" >0</asp:TextBox>
            <telerik:RadGrid ID="radProjectListing" runat="server" Height="100%" CellPadding="0" Width="100%" AllowMultiRowSelection="True">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

                        <PagerStyle AlwaysVisible ="True" Position="Top"/>
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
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
		<td colspan="4" class="PageTitle"><h4>Geographical Coverage</h4></td> 
	</tr> 
    <tr> <td>&nbsp</td>
		<td colspan="3" style="text-align:center" class="auto-style1">
            <asp:RadioButtonList runat="server" ID="rbLstSaveOption" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true">
                <asp:ListItem Text="Countries" Value="Country">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Provinces" Value="Province">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Districts" Value="District">&nbsp;&nbsp;&nbsp;</asp:ListItem>                          
            </asp:RadioButtonList>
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
    <tr><td>&nbsp</td></tr>
</table>
</div>
