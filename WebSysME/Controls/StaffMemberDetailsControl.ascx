<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="StaffMemberDetailsControl.ascx.vb" Inherits="WebSysME.StaffMemberDetailsControl" %>

<div style="margin-left:2%">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table cellpadding="4" cellspacing="0" border="0" style="width:100%"> 
    <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Staff Members List"></asp:LinkButton>
        </td>
    </tr> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Individual Stakeholder Information</h4></td> 
	</tr> 
      <tr><td>&nbsp</td><td colspan="3">
            <asp:LinkButton runat="server" ID="lnkJobInfo" Text="Job Info."></asp:LinkButton>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
            <asp:LinkButton runat="server" ID="lnkQualifications" Text="Academic/Professional Qualificationss"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
            <asp:LinkButton runat="server" ID="lnkEmploymentHistory" Text="Employment History"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
            <asp:LinkButton runat="server" ID="lnkBanking" Text="Banking Details"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
            <asp:LinkButton runat="server" ID="lnkNextOfKin" Text="Next of Kin Details"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
            <asp:LinkButton runat="server" ID="lnkFiles" Text="Files"></asp:LinkButton>
        </td></tr>
    <tr>
        <td colspan="4">
            <div class="CustomHr">.</div>
        </td></tr>
   
    <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
   
    <tr>
         <td >OrganizationType</td> 
        <td ><asp:DropDownList id="cboOrganizationType" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList> </td>
   
		<td >Organization Name</td> 
        	<td ><asp:DropDownList id="cboOrganization" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList> </td>        

	</tr> 

	<tr> 
		<td >First Name</td> 
        	<td ><asp:textbox id="txtFirstName" runat="server" CssClass="form-control"></asp:textbox> </td> 
				<td >National ID Number</td> 
        	<td ><asp:textbox id="txtNationalIDNum" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
        <td >Surname</td> 
        	<td ><asp:textbox id="txtSurname" runat="server" CssClass="form-control"></asp:textbox> </td> 
 
                <td style="vertical-align:top">Phone Number</td> 
        	<td style="vertical-align:top"><asp:textbox id="txtContactNo" runat="server" CssClass="form-control" TextMode ="Number"  ></asp:textbox> </td> 
	</tr> 
    <tr> 
        		<td >Gender</td> 
        	<td ><asp:DropDownList id="cboSex" runat="server" CssClass="form-control">
                       <asp:ListItem Text="" Value=""></asp:ListItem>
                       <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                       <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
        	     </asp:DropDownList> </td>

         <td >Department</td>
        	<td ><asp:DropDownList id="cboDepartment" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList> </td> 
        		
    </tr>
	<tr> 
		<td >Email Address</td> 
        	<td ><asp:textbox id="txtEmailAddress" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td >Position</td> 
        	<td ><asp:DropDownList id="cboPosition" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
		
	</tr> 
    <tr>
       <td >Address</td> 
        <td><asp:textbox id="txtAddress" runat="server" CssClass="form-control" Height="67px" TextMode="MultiLine"></asp:textbox> </td>
    </tr>
	 <tr>
        <td colspan="4">
            <div class="CustomHr">.</div>
        </td></tr>
	<tr> 
        <td>&nbsp</td>
		<td colspan="3"> <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="198px"></asp:button> </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtStaffID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		    <asp:textbox id="txtName" runat="server" CssClass="form-control" Visible="false" ></asp:textbox>  
		</td> 
	</tr> 
   
    <tr><td>&nbsp</td>
        <td colspan="3" style="text-align:center">
            <asp:FileUpload ID="fupCV" Text="CV" runat="server" Visible="False"></asp:FileUpload><asp:Button ID="cmdUpload" Text="UploadCV" runat="server" CssClass="btn btn-default" Visible="False"/>
        </td>
    </tr>
     <tr>
        <td>
            <asp:Label ID="lblProjectName" runat="server" BackColor="LightGray" Visible="false" ></asp:Label><br />
        </td>
    </tr>
</table> 
</div>