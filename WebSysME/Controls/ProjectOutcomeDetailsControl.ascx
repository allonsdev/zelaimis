<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectOutcomeDetailsControl.ascx.vb" Inherits="WebSysME.ProjectOutcomeDetailsControl" %>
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
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
        top: 0px;
        left: 0px;
        border-left-style: none;
        border-left-color: inherit;
        border-left-width: medium;
        border-right-style: none;
        border-right-color: inherit;
        border-right-width: medium;
    }
 </style>
<div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h3>Mapping Project Specific Outcomes to Project Specific Objectives</h3></td> 
	</tr> 
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
    <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr>
		<td class="auto-style1" >Project Specific Objective</td> 
        	<td class="auto-style1" ><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control"></asp:dropdownlist><br /> </td> 
	</tr> 
    <tr><td>&nbsp</td></tr>
     <tr>
        <td colspan="2">Show Project Outcomes mapped to the selected Project Objective Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
        </td>
    </tr>  
     <tr><td>&nbsp</td></tr>
	<tr><td style="vertical-align:top">Project Specific Outcomes</td>
        <td><telerik:RadGrid ID="radOutcomes" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="100%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="OutComeID" UniqueName="OutComeID" HeaderText="OutComeID"
                                Display="false">                            
                            </telerik:GridBoundColumn>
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
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
	</tr>
	
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtObjectiveOutcomeID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
</table>
</div> 
