<%@ Page Title="Primary Health Care Services Provision" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PrimaryHealthCareServicesProvision.aspx.vb" Inherits="WebSysME.PrimaryHealthCareServicesProvision" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div style="padding-left:2%">

     <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>HealthCentre Primary Healthcare Provision Details</h4><br /></td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" AutoPostBack="true" CssClass="form-control"></asp:dropdownlist> </td> 
	    <td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" AutoPostBack="true" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr>
	<tr> 
		<td >Ward</td> 
        	<td ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr>
    <tr>
  		<td >Health Center Type</td> 
        	<td ><asp:dropdownlist id="cboHealthCenterType" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
		<td >Name</td> 
        	<td ><asp:textbox id="txtName" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
        <td>&nbsp</td>
    </tr>
    <tr> 
        <td>PRIMARY SERVICE CARE PROVISION</td>
    </tr>

    <tr>
        <td>Date</td><td></td>
    </tr>
         <tr>
        <td>Patient Name</td><td><asp:textbox id="txtName1" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>
         <tr>
        <td>Patient ID</td><td><asp:textbox id="txtName0" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>
    <tr> 
        <td>Provided Service Category</td><td><asp:dropdownlist id="Dropdownlist1" runat="server" CssClass="form-control">
        <asp:ListItem>Immunization</asp:ListItem>
        <asp:ListItem>Paedeatric Services</asp:ListItem>
        <asp:ListItem>Communicable Diseases </asp:ListItem>
        <asp:ListItem>Diahorrhea</asp:ListItem>
        <asp:ListItem>Malaria</asp:ListItem>
        <asp:ListItem>Pre/Post Antenatal Services</asp:ListItem>
        </asp:dropdownlist></td>
    </tr>
     <tr> 
        <td>Referral</td>
         <td><asp:dropdownlist id="Dropdownlist2" runat="server" CssClass="form-control">
        <asp:ListItem>To Specialist</asp:ListItem>
        <asp:ListItem>To District</asp:ListItem>
        <asp:ListItem>Other </asp:ListItem>
        </asp:dropdownlist></td>
    </tr>
    <tr> 
        <td>Screening</td>
         <td><asp:dropdownlist id="Dropdownlist3" runat="server" CssClass="form-control">
        <asp:ListItem>Cancer Screened</asp:ListItem>
        <asp:ListItem>TB Screened</asp:ListItem>
        <asp:ListItem>Prostate Cancer Screened </asp:ListItem>
        </asp:dropdownlist></td>
    </tr>

     <tr> 
        <td></td>
    </tr>

     <tr> 
        <td colspan="4">List</td>
    </tr>
    </table>
    </div>
</asp:Content>
