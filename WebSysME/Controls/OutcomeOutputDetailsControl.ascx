<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="OutcomeOutputDetailsControl.ascx.vb" Inherits="WebSysME.OutcomeOutputDetailsControl" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />

<div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Mapping Outputs to Outcomes</h4></td> 
	</tr> 
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
     <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr><td>&nbsp</td></tr>
	<tr>
		<td >Project</td>     
        	<td ><asp:dropdownlist id="cboProjects" runat="server" CssClass="form-control" AutoPostBack="true" Width="600px"></asp:dropdownlist> </td> 
	</tr>
     <tr>
		<td >Objective</td>     
        	<td ><asp:dropdownlist id="cboObjectives" runat="server" CssClass="form-control" AutoPostBack="true" Width="600px"></asp:dropdownlist> </td> 
	</tr>
    <tr>
		<td >Outcome</td>     
        	<td ><asp:dropdownlist id="cboOutcomes" runat="server" CssClass="form-control" AutoPostBack="true" Width="600px"></asp:dropdownlist> </td> 
	</tr>   
    <tr><td>&nbsp</td></tr>
      <tr><td>Add/Update Output</td><td> 
			<table>
                <tr>
                    <td><asp:TextBox id="txtOutput" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td><td class="auto-style1"> 
            		
                    </td>
                    <td><asp:button id="cmdAddNewObjective" runat="server" Text="Save" CssClass="btn btn-default" Width="130px"></asp:button>
                        </td>
                    <td>
                        <asp:button id="cmdUpDateObjective" runat="server" Text="Update" CssClass="btn btn-default" Width="130px"></asp:button>                       
                    </td>
                    <td>
                       <asp:button id="cmdCancel" runat="server" Text="Cancel/Clear" CssClass="btn btn-default" Width="130px"></asp:button>
                    </td>
                </tr>
			</table>
		</td></tr>
    <tr><td>&nbsp</td></tr>
     <tr>
        <td colspan="2">Show Outputs mapped to the selected Outcome Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" Checked="True" />
        </td>
    </tr>   
	<tr>
        <td>Outputs</td>
    </tr>
    <tr><td>&nbsp</td>
        <td colspan="3">
            <telerik:RadGrid ID="radOutputs" runat="server" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="80%">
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
                            <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "OutputID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Selection?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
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
            		<asp:button id="cmdSave" runat="server" Text="Map" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtProjectObjectiveID" runat="server" Visible="false"></asp:TextBox> 
		</td> 
	</tr> 
</table>
</div> 
