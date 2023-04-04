<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="SchoolsDetailsControl.ascx.vb" Inherits="WebSysME.SchoolsDetailsControl" %>

<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />

<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>School Details</h4><br /></td> 
	</tr>
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
    <tr> 
		<td colspan="4">
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
   
    <tr><td>Country</td><td><asp:dropdownlist id="cboCountry" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px" ></asp:dropdownlist></td></tr>
    <tr> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px" ></asp:dropdownlist> </td> 
	   <td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px"></asp:dropdownlist> </td> 
	</tr> 
	<tr>
		<td >Ward</td> 
        	<td ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td> 
		<td >School Type</td> 
        	<td ><asp:dropdownlist id="cboSchoolType" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td> 
     </tr>
    <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtName" runat="server" CssClass="form-control" Width="300px"></asp:textbox> </td> 
		<td >Staff Compliment</td> 
        	<td ><asp:textbox id="txtStaffCompliment" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td>No Of Male Students</td> 
        	<td ><asp:textbox id="txtNoOfMaleStudents" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >No Of Female Students</td> 
        	<td ><asp:textbox id="txtNoOfFemaleStudents" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td>Total Enrollment</td> 
        	<td ><asp:textbox id="txtTotalEnrollment" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td ></td> 
        	<td>&nbsp </td> 
	</tr> 
	<tr> 
        <td >Longitude</td> 
        	<td ><asp:textbox id="txtLongitude" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td> Latitude</td> 
        	<td ><asp:textbox id="txtLatitude" runat="server" CssClass="form-control"></asp:textbox> 
            		<asp:button id="cmdPickCoordinates" runat="server" Text="..." CssClass="btn btn-detault"></asp:button> 
                </td>        
	</tr> 
      <tr>
        <td> Contact Person's Name </td> <td ><asp:textbox id="txtContactPerson" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td> Contact Person's Designation </td> <td ><asp:textbox id="txtDesignation" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr>
        <td> Contact # </td> <td ><asp:textbox id="txtContactNumber" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td> e-mail Address </td> <td ><asp:textbox id="txtEmailAddress" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

	
	<tr> <td>&nbsp</td>
		<td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-detault" Width="150px"></asp:button> 
     </td> 
        <td> 
			<asp:TextBox id="txtSchoolID" runat="server" Visible="false" ></asp:TextBox> 
		</td>
	</tr> 
	
   
    <tr>
        <td colspan="4">
            <center>
                <asp:LinkButton ID="lnkInfrustructure" runat="server" Text="Infrustructure"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkStaffList" runat="server" Text="Staff List" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkStudentsList" runat="server" Text="Students List" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkEnrollmentHistory" runat="server" Text="Enrolment & Attendance" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkSoftware" runat="server" Text="Project Activities" ></asp:LinkButton>   &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkSchoolWarehouse" runat="server" Text="SchoolWarehousing" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkSchoolGroups" runat="server" Text="Groups" ></asp:LinkButton>
             </center>
        </td>
    </tr>
      <tr>
            <td colspan="4">

                <telerik:RadGrid ID="radSchoolListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False" Visible="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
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
                        <Columns>
                            <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter column column" HeaderText="Edit Details" Text="View" UniqueName="column">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="BeneficiaryID" FilterControlAltText="Filter BeneficiaryID column" HeaderText="BeneficiaryID" UniqueName="BeneficiaryID">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" FilterControlAltText="Filter Surname column" HeaderText="Surname" UniqueName="Surname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FirstName" FilterControlAltText="Filter FirstName column" HeaderText="FirstName" UniqueName="FirstName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" FilterControlAltText="Filter Sex column" HeaderText="Sex" UniqueName="Sex">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DateOfBirth" FilterControlAltText="Filter DateOfBirth column" HeaderText="DateOfBirth" UniqueName="DateOfBirth">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" FilterControlAltText="Filter NationlIDNo column" HeaderText="NationlIDNo" UniqueName="NationlIDNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ContactNo" FilterControlAltText="Filter ContactNo column" HeaderText="ContactNo" UniqueName="ContactNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
    <tr><td colspan="4">  <asp:LinkButton ID="lnkSponsorship" runat="server" Text="Sponsorship" Visible="false" ></asp:LinkButton></td></tr>
    </table>
</div> 
