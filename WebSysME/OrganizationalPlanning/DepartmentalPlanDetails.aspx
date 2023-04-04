<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DepartmentalPlanDetails.aspx.vb" Inherits="WebSysME.DepartmentalPlanDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
       <table style="margin-left:2%">
        <tr>
            <td colspan="6">
                <h4>Departmental Activity Details</h4>
            </td>
        </tr>
           <tr>
               <td colspan="6"><div class="CustomHr">.</div></td>
           </tr>
            <tr> 
		<td colspan="6"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
           <tr>
               <td>
                   Year
               </td><td>
                   <asp:DropDownList ID="cboYear" runat="server"  Width="150px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td>
               <td>Quarter</td><td>
                   <asp:DropDownList ID="cboQuarter" runat="server"  Width="150px" CssClass="form-control" >
                       <asp:ListItem Value="1">Q1</asp:ListItem>
                       <asp:ListItem Value="2">Q2</asp:ListItem>
                       <asp:ListItem Value="3">Q3</asp:ListItem>
                       <asp:ListItem Value="4">Q4</asp:ListItem>                      
                </asp:DropDownList>
               </td>              
           </tr>
           <tr><td style="height: 32px">Department</td><td style="height: 32px">
                   <asp:DropDownList ID="cboDepartment" runat="server"  Width="150px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td></tr>
           <tr><td style="height: 32px">Departmental Plan Activity</td><td style="height: 32px">
                   <asp:DropDownList ID="cboDepartmentalActivity" runat="server"  Width="150px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td></tr>
           <tr><td>Activity Status</td><td>
                   <asp:DropDownList ID="cboActivityStatus" runat="server"  Width="150px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td></tr>
           <tr><td>Comments</td><td><asp:textbox id="txtComments" runat="server" CssClass="form-control" Width="250px" Height="63px" TextMode="MultiLine"></asp:textbox></td></tr>
           <tr>
               <td style="height: 32px">Related Annual Plan Activity</td><td colspan="3" style="height: 32px">
                   <asp:DropDownList ID="cboRelatedAnnualPlanActivity" runat="server"  Width="684px" CssClass="form-control" >                      
                </asp:DropDownList>
               </td>
           </tr>
           <tr>
               <td style="height: 22px">
                   </td>
           </tr>
           <tr><td>&nbsp</td><td>
             <asp:Button ID="cmdSave" runat="server" CssClass="btn btn-primary"    Text  ="Save" Width="208px" /></td></tr>
            <tr><td></td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td><td colspan="3">
                <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
                        <Columns>
                            <telerik:GridBoundColumn DataField="EntryID" UniqueName="EntryID" HeaderText="EntryID"
                                Display="false" FilterControlAltText="Filter EntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year" FilterControlAltText="Filter Year column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Quarter" UniqueName="Quarter" HeaderText="Quarter" FilterControlAltText="Filter Quarter column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department" FilterControlAltText="Filter Department  column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DepartmentalPlanActivity" UniqueName="DepartmentalPlanActivity" HeaderText="DepartmentalPlanActivity" FilterControlAltText="Filter DepartmentalPlanActivity column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityStatus" UniqueName="ActivityStatus" HeaderText="ActivityStatus" FilterControlAltText="Filter ActivityStatus column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Comments" UniqueName="Comments" HeaderText="Comments" FilterControlAltText="Filter Comments column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Delete" UniqueName="Delete"
                                CommandName="cmdDelete" FilterControlAltText="Filter Delete column">
                            </telerik:GridButtonColumn>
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
                        <PagerStyle Position="Top" AlwaysVisible="true" />
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                </td></tr>
           <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
           </table>
</asp:Content>
