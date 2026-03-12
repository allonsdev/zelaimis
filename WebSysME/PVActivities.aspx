<%@ Page Title="Project Activities" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVActivities.aspx.vb" Inherits="WebSysME.PVActivities" %>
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
        height: 42px;
    }
 </style>

<div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="3" class="PageTitle"><h4>Mapping of Activities to Outputs</h4></td> 
	</tr>
     <tr><td colspan="3"><div class="CustomHr">.</div></td></tr>
     <tr> 
		<td colspan="3"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>  
     <tr><td>Project</td><td colspan="2"><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" AutoPostBack="true" ></asp:dropdownlist> </td></tr> 

	<tr>
		<td >Objective</td> 
      	<td colspan="2" ><asp:dropdownlist id="cboObjectives" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
	</tr>
    <tr>
		<td >Outcome</td> 
      	<td colspan="2"><asp:dropdownlist id="cboOutcome" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
	</tr>
	<tr>
		<td >Output</td> 
         	<td colspan="2"><asp:dropdownlist id="cboOutputs" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
	</tr> 
     <tr><td>&nbsp</td></tr>
    <tr><td><b>Add/Update Activity:</b></td><td></td></tr>
    
			          
                <tr><td>Activity Number</td><td><asp:TextBox id="txtActivityNo" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td></tr>               
                 <tr>
                    <td>Activity</td> <td><asp:TextBox id="txtActivity" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td><td>&nbsp;</td>
                </tr>                 
                 <tr>
                     <td>Activity in Short</td><td><asp:TextBox id="txtActivityInShort" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td>
                    <td>&nbsp;</td>
                </tr>                 
                 <tr> <td class="auto-style1">Activity Type</td> <td class="auto-style1"><asp:dropdownlist id="cboActivityType" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist></td>
                   <td class="auto-style1">
                       <table>
                           <tr>
                                 <td><asp:button id="cmdAddNewActivity" runat="server" Text="Save" CssClass="btn btn-default" Width="130px"></asp:button>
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
        <td colspan="3">Show Activities mapped to the selected Output Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
        </td>
    </tr>  
    <tr>
        <td>
            &nbsp;
        </td>
    </tr>
	<tr>
        <td>Activities</td>
    </tr>
    <tr><td>&nbsp</td>
        <td colspan="2">
            <telerik:RadGrid ID="radOutputActivity" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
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
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ActivityID")%>'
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
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Map" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="3"> 
			<asp:TextBox id="txtOutputActivityID" runat="server" Visible="false"></asp:TextBox> 
			<asp:TextBox id="txtActivityID" runat="server" Visible="false"></asp:TextBox> 
		</td> 
	</tr> 
</table>
</div> 
</asp:Content>
