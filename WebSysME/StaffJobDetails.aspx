<%@ Page Title="Staff Job Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffJobDetails.aspx.vb" Inherits="WebSysME.StaffJobDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
      <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="padding-left:2%">
    <table width="90%" cellpadding="2">
    <tr>
        <td>
            <h3>Staff Member Details</h3>
        </td>
    </tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td> Name(s) </td><td><asp:TextBox runat="server" ID="txtName" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Surname </td><td><asp:TextBox runat="server" ID="txtSurname" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>
     <tr>
        <td> National ID Number </td><td><asp:TextBox runat="server" ID="txtNationalIDNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Contact Number </td><td><asp:TextBox runat="server" ID="txtContactNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>
   
     <tr>
        <td colspan="3">
            <h4>Staff Member Job Details</h4>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
     <tr>
        <td> Position </td><td>
                            <asp:DropDownList runat="server" ID="cboPosition" CssClass="form-control" Width="120px"></asp:DropDownList></td>    
        <td> Salary (USD) </td><td><asp:TextBox runat="server" ID="txtSalaray" CssClass="form-control" Width="250px"></asp:TextBox></td>      
    </tr>
    <tr><td>Job Description</td><td colspan="3"><asp:TextBox runat="server" ID="txtJD" CssClass="form-control" Width="854px" Height="171px" TextMode="MultiLine"></asp:TextBox></td></tr>
     <tr>
        <td> Contract Start Date </td><td><telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
        <td> Contract End Dsate </td><td><telerik:RadDatePicker ID="radToDate0" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
    </tr>
     <tr>
        <td> Department </td><td>
                            <asp:DropDownList runat="server" ID="cboDepartment" CssClass="form-control" Width="120px"></asp:DropDownList></td>
        <td> Supervisor </td><td>
                            <asp:DropDownList runat="server" ID="cboSupervisor" CssClass="form-control" Width="120px"></asp:DropDownList></td>
    </tr>
    <tr>
         <td> Work Station </td><td><asp:TextBox runat="server" ID="txtWorkStation" CssClass="form-control" Width="250px"></asp:TextBox></td>   
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>

    <tr>
        <td><asp:textbox id="txtStaffID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td><td> <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="275px"></asp:button> </td>
    </tr>
    <tr>
    <td></td>
    </tr>
    </table>
    </div>
</asp:Content>
