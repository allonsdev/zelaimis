<%@ Page Title="Map Groups To School" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MapGroupsToSchool.aspx.vb" Inherits="WebSysME.MapGroupsToSchool" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    
  <h4>School Based Project Activity Details</h4>
    <div style="padding-left:2%">

            <table cellpadding="2" cellspacing="2" border="0" style="width:70%">
       <tr>
           <td colspan="4"> 
            		<asp:Panel id="Panel1" width="95%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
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
    <tr>
        <td></td><td></td>
    </tr>
    <tr>
        <td></td><td></td>
    </tr>

	</table>
    </div>
</asp:Content>
