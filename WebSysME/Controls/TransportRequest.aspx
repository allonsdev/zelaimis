<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TransportRequest.aspx.vb" Inherits="WebSysME.TransportRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transport Requests</h4></td> 
	</tr> 
      <tr>
           <td>Date of Request</td>
           <td>
                  <telerik:RadDatePicker ID="radDate" runat="server" MinDate="2017-01-01"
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
        <td>Requestor</td><td><asp:dropdownlist id="cboRequestor" runat="server" CssClass="form-control"></asp:dropdownlist></td>
         <td>Department</td>
        <td><asp:dropdownlist id="cboDepartment" runat="server" CssClass="form-control"></asp:dropdownlist></td>   
    </tr>
    <tr>
       
    </tr>
    <tr>
        <td>Project</td><td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control"></asp:dropdownlist></td>
        <td>Function</td><td><asp:dropdownlist id="cboFunction" runat="server" CssClass="form-control"></asp:dropdownlist></td>
    </tr>
      
    <tr>
        <td>Destination</td><td><asp:TextBox runat="server" ID="txtDestination" CssClass="form-control"></asp:TextBox></td>
        <td>Purpose of Trip</td><td><asp:TextBox runat="server" ID="txtPurposeOfTrip" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Date of Departure</td>
        <td><telerik:RadDatePicker ID="RadDatePicker1" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker>
         </td>
        <td>Time of Departure</td>
        <td><asp:TextBox runat="server" ID="txtDepartureTime" CssClass="form-control"></asp:TextBox></td>
    </tr>
       	<tr><td>Anticipated Return Date</td><td><telerik:RadDatePicker ID="RadDatePicker2" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td>
             <td>Anticipated Return Time</td><td><asp:TextBox runat="server" ID="txtReturnTime" CssClass="form-control"></asp:TextBox></td>
       	</tr>
      <tr>
          <td>&nbsp</td>
      </tr>
      <tr><td>Movement Chart</td></tr>
      <tr><td></td></tr>
      <tr><td>Required Fuel</td></tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
