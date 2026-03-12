<%@ Page Title="School Based Project Activity Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolBasedProjectActivityDetails.aspx.vb" Inherits="WebSysME.SchoolBasedProjectActivityDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <h4>School Based Project Activity Details</h4>
    <div style="padding-left:2%">

   <table cellpadding="2" cellspacing="2" border="0" style="width:70%">
       <tr>
           <td colspan="4"> 
            		<asp:Panel id="Panel1" width="90%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
       </tr>
         <tr>         
		<td >Name of School</td> 
        	<td style="width: 330px" ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td style="width: 330px" ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr><td><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td></tr>
	
    <tr><td>&nbsp</td></tr>

                <tr><td></td><td colspan="3">
                    <telerik:RadGrid ID="radSchoolListing" runat="server" AutoGenerateColumns="False" CellPadding="0" Height="80%" Width="100%">
                        <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="true" AllowPaging="True" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px" />
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px" />
                            </ExpandCollapseColumn>
                            <EditFormSettings>
                                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                </EditColumn>
                            </EditFormSettings>
                            <Columns>
                                <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter column column" HeaderText="Edit Details" Text="View" UniqueName="column">
                                </telerik:GridButtonColumn>
                                <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete">
                                </telerik:GridButtonColumn>
                                <telerik:GridBoundColumn DataField="EntryId" Display="False" FilterControlAltText="Filter EntryId column" HeaderText="EntryId" UniqueName="EntryId">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Activity" FilterControlAltText="Filter Activity column" HeaderText="Activity" UniqueName="Activity">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ActivityLevel" FilterControlAltText="Filter ActivityLevel column" HeaderText="ActivityLevel" UniqueName="ActivityLevel">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LeadStaffMember" FilterControlAltText="Filter LeadStaffMember column" HeaderText="LeadStaffMember" UniqueName="LeadStaffMember">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="StartDate" FilterControlAltText="Filter StartDate column" HeaderText="StartDate" UniqueName="StartDate">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="EndDate" FilterControlAltText="Filter EndDate column" HeaderText="EndDate" UniqueName="EndDate">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ActivityStatus" FilterControlAltText="Filter ActivityStatus column" HeaderText="ActivityStatus" UniqueName="ActivityStatus">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridButtonColumn CommandName="Participants" FilterControlAltText="Filter Participants column" HeaderText="Participants" Text="Participants/Recipients" UniqueName="Participants">
                                </telerik:GridButtonColumn>
                                <telerik:GridButtonColumn CommandName="Files" FilterControlAltText="Filter Files column" Text="Activity Files" UniqueName="Files">
                                </telerik:GridButtonColumn>
                            </Columns>
                            <PagerStyle AlwaysVisible="true" Position="Top" />
                        </MasterTableView>
                        <ClientSettings EnablePostBackOnRowClick="true">
                        </ClientSettings>
                        <FilterMenu EnableImageSprites="False">
                        </FilterMenu>
                    </telerik:RadGrid>
                    </td></tr>

<tr>
    <td><br /><br /></td>
</tr>  
                
      <tr>
          <td></td>
          <td colspan="3">
              <table>
                   <tr> 
		<td >Organization</td> 
        	<td colspan="3"><asp:dropdownlist id="cboOrganization" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist> </td> 
	</tr> 
    <tr>
             <td>Project</td><td colspan="3" style="width: 330px"><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist></td>
         </tr>     
    <tr> 
		<td >Activity</td> 
        	<td colspan="3"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 
	</tr>
    <tr>
        <td>Activity Level</td><td><asp:dropdownlist id="cboLevel" runat="server" CssClass="form-control" Width="200px">
              <asp:ListItem>School</asp:ListItem>
              <asp:ListItem>School Staff</asp:ListItem>
              <asp:ListItem>School Development Committee</asp:ListItem>
              <asp:ListItem>School Clubs</asp:ListItem>
              <asp:ListItem>School Prefects</asp:ListItem>
              <asp:ListItem>Infrastructure</asp:ListItem>
              <asp:ListItem>Stream</asp:ListItem>
              <asp:ListItem>Class</asp:ListItem>
              <asp:ListItem>Individual</asp:ListItem>
              </asp:dropdownlist></td>
    </tr> 
    <tr>
        <td >Leading Staff Member</td> 
        	<td style="width: 330px" ><asp:dropdownlist id="cboStaff" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td>
    </tr>
	
    <tr>
        <td>Start Date</td>
        <td style="width: 330px">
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
         <td style="height: 26px">End Date</td>
        <td style="height: 26px; width: 330px;">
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
        <td>Activity Status</td>
        <td style="width: 330px"><asp:dropdownlist id="cboActivityStatus" runat="server" CssClass="form-control" Width="300px">
            <asp:ListItem>Impending</asp:ListItem>
            <asp:ListItem>Pending</asp:ListItem>
            <asp:ListItem>Completed Successfully</asp:ListItem>
            <asp:ListItem>Abandoned</asp:ListItem>
            </asp:dropdownlist> </td>
    </tr>
         <tr>
        <td >Notes/Comments</td> 
        	<td colspan="3"><asp:textbox id="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Width="600px"></asp:textbox> </td> 
    </tr>
	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> &nbsp
                    <asp:button id="cmdClear" runat="server" Text="Clear" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtGeneralActivityID" runat="server" CssClass="HiddenControl"></asp:TextBox> <br />
		</td> 
	</tr> 
   
              </table>
          </td>
      </tr> 
       <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to School Details"></asp:LinkButton>
        </td>
    </tr>  
   </table>

</asp:Content>
