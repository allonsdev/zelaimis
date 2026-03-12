<%@ Page Title="Group Sponsorship Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="GroupSponsorshipDetails.aspx.vb" Inherits="WebSysME.GroupSponsorshipDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table cellpadding="3" cellspacing="0" border="0" style="width:70%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Group Sponsorship Details</h4></td> 
	</tr> 
         <tr>
        <td >Group ID</td> 
        <td ><asp:textbox id="txtRole" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>
	<tr> 
		<td style="height: 54px">Group Type</td> <td style="height: 54px" ><asp:textbox id="txtFirstName" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td style="height: 54px">Group Name</td><td style="height: 54px" ><asp:textbox id="txtSurname" runat="server" CssClass="form-control"></asp:textbox> </td> 
    </tr> 
    <tr> 
        <td>District</td><td><asp:dropdownlist id="cboSex" runat="server" CssClass="form-control" Width="100px"></asp:dropdownlist></td>
        <td>Ward</td><td ><asp:textbox id="txtContactNumber" runat="server" CssClass="form-control"></asp:textbox> </td> 
    </tr>
    
	     <tr>
             <td>Project</td><td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" Width="100px"></asp:dropdownlist></td>
         </tr>
         
     <tr>
          
              <td>&nbsp</td>
    <td colspan="3">
     <table>
                 <tr><td>&nbsp</td><td>Date</td><td>Description</td><td>Unit</td><td>Quantity</td><td>Value</td></tr>
                 <tr>
                     <td></td>
                     <td>
                          <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01" Width="150px">
                                <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                                        ViewSelectorText="x">
                                </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                     </td>
                     <td><asp:textbox id="txtDescription" runat="server" CssClass="form-control"></asp:textbox></td>
                     <td><asp:textbox id="txtUnit" runat="server" CssClass="form-control"></asp:textbox></td>
                     <td><asp:textbox id="txtQuantity" runat="server" CssClass="form-control"></asp:textbox></td>
                     <td><asp:textbox id="txtValue" runat="server" CssClass="form-control"></asp:textbox></td>
                 </tr>
            </table>
            </td>
      </tr>
   </table>
</asp:Content>
