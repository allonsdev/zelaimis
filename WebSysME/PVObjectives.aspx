<%@ Page Title="Project Objectives" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVObjectives.aspx.vb" Inherits="WebSysME.PVObjectives" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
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
    .auto-style1 {
        width: 171px;
    }
    .auto-style2 {
        height: 33px;
    }
 </style>

<div style="padding-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Project Objectives</h4></td> 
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
        	<td ><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" AutoPostBack="true" ></asp:dropdownlist> </td> 
	</tr>
    <tr><td>&nbsp</td></tr> 
     <tr><td>Add/Update Objective</td><td> 
			<table>
                <tr>
                    <td><asp:TextBox id="txtProjectObjective" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td><td class="auto-style1"> 
            		
                    </td>
                    <td><asp:button id="cmdAddNewObjective" runat="server" Text="Save" CssClass="btn btn-default" Width="130px"></asp:button>
                        </td>
                    <td>
                        <asp:button id="cmdUpDateObjective" runat="server" Text="Update" CssClass="btn btn-default" Width="130px" Visible="False"></asp:button>                       
                    </td>
                    <td>
                       <asp:button id="cmdCancel" runat="server" Text="Cancel/Clear" CssClass="btn btn-default" Width="130px"></asp:button>
                    </td>
                </tr>
			</table>
		</td></tr>
    <tr><td>&nbsp</td></tr>
    <tr>
        <td colspan="2">Show Objectives mapped to this Project Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>	
    <tr> <td style="vertical-align:top"><b>Objectives List</b></td>
        <td colspan="3">
            <telerik:RadGrid ID="radProjectObjective" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%" Skin="Silk">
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
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ObjectiveID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from selection?')"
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
		<td > 
            		<asp:button id="cmdSave" runat="server" Text="Save Mapping" CssClass="btn btn-default" Width="186px"></asp:button>
     </td> 
	</tr> 
    <tr><td>&nbsp</td></tr>
    <tr><td>&nbsp</td><td></td></tr>
   
	<tr> 
		<td colspan="2" class="auto-style2"> 
			<asp:TextBox id="txtProjectObjectiveID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
</table>
</div> 
</asp:Content>
