<%@ Page Title="School Staff Member Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolStaffMemberDetails.aspx.vb" Inherits="WebSysME.SchoolStaffMemberDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

   <div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>School Staff Members</h4></td> 
	</tr> 
    <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr>
        <td><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td>
    </tr>
    <tr><td colspan="4"><h4>Staff List</h4></td></tr>
       <tr><td></td><td colspan="3">

                <telerik:RadGrid ID="radSchoolListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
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
                             <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter column column" HeaderText="Delete" Text="Delete" UniqueName="Delete">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="SchoolStaffId" FilterControlAltText="Filter SchoolStaffId column" HeaderText="SchoolStaffId" UniqueName="SchoolStaffId">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Position" FilterControlAltText="Filter Position column" HeaderText="Position" UniqueName="Position">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Firstname" FilterControlAltText="Filter Firstname column" HeaderText="Firstname" UniqueName="Firstname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" FilterControlAltText="Filter Surname column" HeaderText="Surname" UniqueName="Surname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationalIdNo" FilterControlAltText="Filter NationalIdNo column" HeaderText="NationalIdNo" UniqueName="NationalIdNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" FilterControlAltText="Filter Sex column" HeaderText="Sex" UniqueName="Sex">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Qualification" FilterControlAltText="Filter Qualification column" HeaderText="Qualification" UniqueName="Qualification">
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
            </td></tr>
	<tr><td></td>
        <td colspan="3">
            <table width="100%">
                <tr>
        <td><h4>Staff Member Details</h4></td>
    </tr>
    
	<tr> 
		<td >First Name</td> 
        	<td ><asp:textbox id="txtFirstName" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td> 
		<td >Surname</td> 
        	<td ><asp:textbox id="txtSurname" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td >Sex</td> 
        	<td ><asp:DropDownList id="cboSex" runat="server" CssClass="form-control" Width="250px">
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Male</asp:ListItem>
                <asp:ListItem>Female</asp:ListItem>
                </asp:DropDownList></td> 
		<td >Position/Role</td> 
        	<td ><asp:DropDownList id="cboPosition" runat="server" CssClass="form-control" Width="250px"></asp:DropDownList> </td> 
	</tr> 
    <tr> 
		<td class="auto-style3" >Contact No</td> 
        	<td class="auto-style3" ><asp:textbox id="txtContactNo" runat="server" CssClass="form-control" Width="250px"></asp:textbox> </td> 
        <td>National ID No.</td><td><asp:textbox id="txtNationalIdNo" runat="server" CssClass="form-control" Width="250px"></asp:textbox></td>
         
    </tr>
    <tr>
        <td style="vertical-align:top">Email Address</td> 
        	
        <td><asp:textbox id="txtEmailAddress" runat="server" CssClass="form-control" Width="250px"></asp:textbox></td>
        <td style="vertical-align:top"> </td>
    </tr>
	<tr> 
		<td >Highest Qualification</td> 
        	<td ><asp:DropDownList id="cboQualification" runat="server" CssClass="form-control" Width="250px"></asp:DropDownList> </td> 
		<td class="auto-style3" >Address </td> 
        <td><asp:textbox id="txtAddress" runat="server" CssClass="form-control" Height="67px" TextMode="MultiLine" Width="250px"></asp:textbox></td>
	</tr> 
    <tr>
        <td >&nbsp;</td> 
        	<td >&nbsp;</td> 
      
		<td ><asp:textbox id="txtName" runat="server" CssClass="form-control" Visible="false" Width="250px" ></asp:textbox> </td> 
        	<td ><asp:textbox id="txtStaffMemberID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td>
        </tr>

	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr> 
        <td style="height: 44px"></td>
		<td colspan="3" style="height: 44px"> <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> &nbsp;&nbsp;&nbsp
             <asp:button id="cmdClearCancel" runat="server" Text="Clear/Cancel" CssClass="btn btn-default"></asp:button> </td> 
	</tr> 
                 <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to School Details"></asp:LinkButton>
        </td>
    </tr>
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtStaffID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 


            </table>
        </td>
	</tr>
 
</table> 
</div>




</asp:Content>
