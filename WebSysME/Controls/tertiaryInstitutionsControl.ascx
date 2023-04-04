<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="tertiaryInstitutionsControl.ascx.vb" Inherits="WebSysME.tertiaryInstitutionsControl" %>


<style type="text/css">
    .auto-style1 {
        height: 29px;
    }
    .auto-style2 {
        height: 30px;
    }
</style>


<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Institution Details</h4><br /></td> 
	</tr>
    <tr> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" CssClass="form-control" AutoPostBack="true" ></asp:dropdownlist> </td> 
	        <td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
	</tr> 
	<tr>
		<td class="auto-style2" >Ward</td> 
        	<td class="auto-style2" ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	        <td class="auto-style2" >Institution Type</td> 
        	<td class="auto-style2" ><asp:dropdownlist id="cboSchoolType" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
     </tr>
    <tr>         
		<td >Name of Institution</td> 
        	<td ><asp:textbox id="txtName" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >Staff Compliment</td> 
        	<td ><asp:textbox id="txtStaffCompliment" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td >No Of Male Students</td> 
        	<td ><asp:textbox id="txtNoOfMaleStudents" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >No Of Female Students</td> 
        	<td ><asp:textbox id="txtNoOfFemaleStudents" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
		<td >Total Enrollment</td> 
        	<td ><asp:textbox id="txtTotalEnrollment" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >&nbsp</td> 
        	<td >&nbsp </td> 
	</tr> 
	<tr> 
        <td >Longitude</td> 
        	<td ><asp:textbox id="txtLongitude" runat="server" CssClass="form-control"></asp:textbox> </td> 

		<td >Latitude</td> 
        	<td ><asp:textbox id="txtLatitude" runat="server" CssClass="form-control"></asp:textbox><br /></td>
	</tr> 


    <tr>
        <td> Contact Person's Name </td> <td ><asp:textbox id="txtContactPerson" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td> Contact Person's Designation </td> <td ><asp:textbox id="txtDesignation" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr>
        <td> Contact # </td> <td ><asp:textbox id="txtContactNumber" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td> e-mail Address </td> <td ><asp:textbox id="txtEmailAddress" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr> 
		<td colspan="4"><br /> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-detault" Width="191px"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="4" class="auto-style1"> 
			<asp:TextBox id="txtSchoolID" runat="server" Visible="false" ></asp:TextBox> 
		</td> 
	</tr> 

    <tr>
        <td>Map to Organization</td>
        
    </tr>

    <tr>
        <td>Organization Type</td>
        <td><asp:dropdownlist id="cboOrganizationType" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist> </td>
        <td>Organization Name</td>
        <td><asp:dropdownlist id="cboOrganizationName" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
    </tr>

    <tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="btnMap" runat="server" Text="Map" CssClass="btn btn-detault" Width="191px"></asp:button> 
     </td>
    </tr>
    <tr>
        <td colspan ="4" > <center> 
                <asp:LinkButton ID="lnkStudentsList" runat="server" Text="Students List"></asp:LinkButton> &nbsp;&nbsp;&nbsp | &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkStaffMemersList" runat="server" Text="Staff Members List" ></asp:LinkButton>
                </center>
        </td>
    </tr>
   
</table> 
   
</div> 