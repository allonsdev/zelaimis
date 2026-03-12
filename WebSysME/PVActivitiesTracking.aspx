<%@ Page Title="Activities Tracking" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVActivitiesTracking.aspx.vb" Inherits="WebSysME.PVActivitiesTracking" %>
<%@ Register src="~/Controls/ProjectviewActivityDetailsControl.ascx" tagname="ProjectviewActivityDetailsControl" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<div style="margin-left:2%">        
<table>
<tr><td colspan="6"><h4>Activities</h4></td></tr>
<tr><td colspan="6" style="height: 22px"><div class="CustomHr">.</div></td></tr> 
     <tr> 
     <td colspan="6"> 
     <asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
         

     </td> 
	</tr> 
    <tr><td colspan="6" >

        <asp:Panel ID="pnlAddNew" runat="server" Visible="False">
        <table cellpadding="3" cellspacing="0" border="0" style="width:70%" id="tblAddNew">  
           

     <tr> 
		<td >Organization</td> 
        	<td><asp:dropdownlist id="cboOrganization" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist> </td> 
	</tr> 
     <tr> 
		<td >Project</td> 
        	<td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True" Enabled="False"></asp:dropdownlist> </td> 
	</tr> 
    <tr> 
		<td class="auto-style1" >District</td> 
        	<td class="auto-style1"><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control" Width="600px"></asp:dropdownlist> </td> 
	</tr>     
	<tr> 
		<td class="auto-style1" >Activity</td> 
        	<td class="auto-style1"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist> </td> 
	</tr> 
            <tr> <td>Activity Type</td> <td><asp:dropdownlist id="cboActivityType" runat="server" CssClass="form-control" AutoPostBack="true" Enabled="False"></asp:dropdownlist></td>
    <tr>
        <td >Leading Staff Member</td> 
        	<td ><asp:dropdownlist id="cboStaff" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
       
    </tr>
            <tr>
                 <td >Facilitators</td> 
        	<td >
                <telerik:RadGrid ID="radGridFacilitators" runat="server" AutoGenerateColumns="False" PagerStyle-AlwaysVisible="True" PagerStyle-Mode="NextPrevNumericAndAdvanced" AllowSorting="True" AllowFilteringByColumn="True" AllowMultiRowSelection="True">
                      <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="4">
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                            <telerik:GridBoundColumn DataField="StaffID" FilterControlAltText="Filter StaffID column" HeaderText="Staff ID" UniqueName="StaffID">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Name" FilterControlAltText="Filter Name column" HeaderText="Name" UniqueName="Name">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Organisation" FilterControlAltText="Filter Organisation column" HeaderText="Organisation" UniqueName="Organisation">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>

        	</td>
            </tr>
	<tr> 
		<td >Subject</td> 
        	<td ><asp:textbox id="txtSubject" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
    <tr>
        <td >Description</td> 
        	<td><asp:textbox id="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Width="600px"></asp:textbox> </td> 
    </tr>
    <tr>
        <td class="auto-style1">Place/Site</td>
        <td class="auto-style1"> <asp:textbox id="txtActivitySite" runat="server" CssClass="form-control"></asp:textbox>  </td>
    </tr>
    <tr>
        <td>Start Date</td>
        <td>
            <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>
        
    </tr> 
    <tr>
         <td>End Date</td>
        <td>
            <telerik:RadDatePicker ID="radEnd" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>

    </tr>
    <tr>
        <td class="auto-style2">Activity Status</td>
        <td class="auto-style2"><asp:dropdownlist id="cboActivityStatus" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
    </tr>
	
	<tr> <td>&nbsp;</td>
		<td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> &nbsp
                    <asp:button id="cmdClear" runat="server" Text="Clear" CssClass="btn btn-default"></asp:button> &nbsp
            <asp:button id="cmdCancel" runat="server" Text="Close" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="2" class="auto-style2"> 
			<asp:TextBox id="txtGeneralActivityID" runat="server" CssClass="HiddenControl"></asp:TextBox> <asp:dropdownlist id="cboCountry" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True" Visible="False"></asp:dropdownlist> <br />
		</td> 
	</tr> 
     
</table>
         </asp:Panel>

        

    <tr><td colspan="6" style="height: 22px"><div class="DottedHr">.</div></td></tr> 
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
                    CellPadding="0" Width="95%" AutoGenerateColumns="False" AllowPaging ="true" >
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
                            <telerik:GridBoundColumn DataField="ActivityType" UniqueName="ActivityType" HeaderText="Activity Type" Display="True">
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
                            <telerik:GridBoundColumn DataField="Facilitators" FilterControlAltText="Filter Facilitators column" HeaderText="No of Facilitators" UniqueName="Facilitators">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn HeaderText="Participants" UniqueName="ParticipantsColumn">
                                <ItemTemplate>
                                    <asp:LinkButton ID="ParticipantsButton" runat="server" Text='<%# Eval("Participants") %>' CommandName="Participants"></asp:LinkButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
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
