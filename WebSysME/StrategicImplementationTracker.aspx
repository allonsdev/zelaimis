<%@ Page Title="Strategic Implementation Tracker" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StrategicImplementationTracker.aspx.vb" Inherits="WebSysME.StrategicImplementationTracker" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
    
<div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Strategic Implementation Tracker</h4></td> 
	</tr>
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
     <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>  
  <tr>
      <td> <asp:Button ID="cmdAddNew" runat="server"  Text="Add New Implementation Tracking Record" CssClass="btn btn-default" Width="337px"/><br /><br /></td>
  </tr>
        <tr>
        <td colspan="4">
            <telerik:RadGrid ID="radStrategicImplementationTracker" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
        <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>
        <MasterTableView AutoGenerateColumns="False"  AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
            <CommandItemSettings ExportToPdfText="Export to Pdf">
            </CommandItemSettings>
            <Columns>
                <telerik:GridBoundColumn DataField="EntryID" UniqueName="EntryID" HeaderText="EntryID"
                                Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="Edit">
                            </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="yYear" UniqueName="yYear" HeaderText="Year">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="strQuarter" UniqueName="strQuarter" HeaderText="Quarter">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="OrganizationalObjective" UniqueName="OrganizationalObjective" HeaderText="OrganizationalObjective">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="OrganizationalKeyExpectedResult" UniqueName="OrganizationalKeyExpectedResult" HeaderText="OrganizationalKeyExpectedResult">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="OrganizationalGoalArea" UniqueName="OrganizationalGoalArea" HeaderText="OrganizationalGoalArea">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StratKeyPerformanceIndicator" UniqueName="StratKeyPerformanceIndicator" HeaderText="StratKeyPerformanceIndicator">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProgressUpdate" UniqueName="ProgressUpdate" HeaderText="ProgressUpdate">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="commentsOnQuarterlyProgress" UniqueName="commentsOnQuarterlyProgress" HeaderText="commentsOnQuarterlyProgress">
                            </telerik:GridBoundColumn>
                 <telerik:GridBoundColumn DataField="commentsOnCummulativeProgress" UniqueName="commentsOnCummulativeProgress" HeaderText="commentsOnCummulativeProgress">
                            </telerik:GridBoundColumn>
                 <telerik:GridBoundColumn DataField="strStatus" UniqueName="strStatus" HeaderText="Status">
                            </telerik:GridBoundColumn>        
                <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:button ID="imgEdit" Text="Delete" runat="server" CausesValidation="False" CssClass="btn-danger"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "EntryID")%>'
                                    CommandName="Delete" OnClientClick="javascript:return confirm('Are you sure you want to delete this tracker?')"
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
    </table>
    </div>
   
   
   
</asp:Content>
