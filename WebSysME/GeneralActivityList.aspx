<%@ Page Title="General Activity List" Language="vb" AutoEventWireup="false" CodeBehind="GeneralActivityList.aspx.vb" Inherits="WebSysME.GeneralActivityList" MasterPageFile="~/Site.Master"%>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="margin-left:2%">        
<table><tr><td></td></tr>
<tr><td colspan="6"><h4>Activities</h4></td></tr>
<tr><td colspan="6" style="height: 22px"><div class="CustomHr">.</div></td></tr> 
 <tr> 
		<td colspan="6"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
    
                    <tr>
                        <td><asp:Button ID="cmdNew" runat="server" Text="Add New Activity" CssClass="btn btn-default" Width="223px"/></td>
                        <td style="height: 22px">Load Activities From Date : </td>
                        <td style="height: 22px"><telerik:RadDatePicker ID="radFromDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td><td style="height: 22px">To Date : </td><td style="height: 22px">
                    <telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
                        <td> <asp:Button ID="cmdLoadActivitiesByDates" runat="server" Text="Load Activities" CssClass="btn btn-default" Width="223px"/></td>
                        
                    </tr>
                      <tr><td colspan="6" style="height: 22px"><div class="DottedHr">.</div></td></tr> 

   <tr><td colspan="6">   <br />
    <telerik:RadGrid ID="radActivities" runat="server" Height="80%" 
                    CellPadding="0" Width="95%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="ID" UniqueName="GeneralActivityID" HeaderText="GeneralActivityID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>   
                             <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>                         
                             <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Organization" FilterControlAltText="Filter Organization column" HeaderText="Organization" UniqueName="Organization">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Activity" UniqueName="Activity" HeaderText="Activity"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Subject" UniqueName="Subject" HeaderText="Subject" Display="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description" Display="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivitySite" FilterControlAltText="Filter ActivitySite column" HeaderText="ActivitySite" UniqueName="ActivitySite">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Start" UniqueName="Start" HeaderText="Start Date">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="End" UniqueName="EndDate" HeaderText="EndDate"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="LeadStaffFacilitator" FilterControlAltText="Filter LeadStaffFacilitator column" HeaderText="Facilitator" UniqueName="LeadStaffFacilitator">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityStatus" FilterControlAltText="Filter ActivityStatus column" HeaderText="ActivityStatus" UniqueName="ActivityStatus">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="TotalParticipants" FilterControlAltText="Filter TotalParticipants column" HeaderText="TotalParticipants" UniqueName="TotalParticipants">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Register" UniqueName="Participants"
                                CommandName="Participants" HeaderText="Registers">
                            </telerik:GridButtonColumn> 
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Activity Files" UniqueName="FilesView"
                                CommandName="FilesView">
                            </telerik:GridButtonColumn> 
                            <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete" > 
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid><br />
    </td></tr>
  </table>
  </div>




</asp:Content>

