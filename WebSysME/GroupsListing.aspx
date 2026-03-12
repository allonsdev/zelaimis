<%@ Page Title="Groups Listing" Language="vb" AutoEventWireup="false" CodeBehind="GroupsListing.aspx.vb" Inherits="WebSysME.GroupsListing" MasterPageFile="~/Site.Master"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
   <div style="margin-left:2%">
     <table>
        <tr>
            <td colspan="4"> <h4>Groups</h4></td>
        </tr> 
         <tr>
             <td colspan="4">
                 <div class="CustomHr">.</div>
             </td>
         </tr>      
          <tr> 
		<td colspan="4">
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr>  
         <tr>
             <td>
                  <asp:Button ID="cmdNew" runat="server" CssClass="btn btn-default" Text="AddNew" Width="221px" /><br /><br />
             </td>
         </tr>
          <tr>
             <td colspan="4">
                  <telerik:RadGrid ID="radGroupListing" runat="server" GridLines="None" Height="80%" 
                    CellPadding="0" Width="90%" PageSize="20">
                    <MasterTableView AutoGenerateColumns="False" AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="GroupID" UniqueName="GroupID" HeaderText="GroupID"
                                Display="false">
                            </telerik:GridBoundColumn>
                             <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="District" UniqueName="District" HeaderText="District">
                            </telerik:GridBoundColumn> 
                             <telerik:GridBoundColumn DataField="GroupType" UniqueName="GroupType" HeaderText="GroupType"  >
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="GroupName" UniqueName="GroupName" HeaderText="GroupName"  >
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="GroupSize" UniqueName="GroupSize" HeaderText="GroupSize">
                            </telerik:GridBoundColumn>
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Delete" CausesValidation="False"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "GroupID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to delete?')"
                                    ToolTip="Click to delete " />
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid><br />
             </td>
         </tr>
    </table>


    
   
       
    
   
    </div>
</asp:Content>

