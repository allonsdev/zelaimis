<%@ Page Title="Health Centre Infrastructure" Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="HealthCentreInfrastructure.aspx.vb" Inherits="WebSysME.HealthCentreInfrastructure" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
<div style="padding-left:2%">

     <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>HealthCenter Primary Healthcare Provision Details</h4><br /></td> 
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
        <td>INFRASTRUCTURE DETAILS</td>
    </tr>

    <tr>
        <td>Description</td><td><asp:textbox id="Textbox1" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>
    
     <tr> 
       <td>Picture Attachment</td>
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
