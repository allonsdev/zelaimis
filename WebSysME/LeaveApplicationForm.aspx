<%@ Page Title="Leave Application Form" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="LeaveApplicationForm.aspx.vb" Inherits="WebSysME.LeaveApplicationForm" %>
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
            <h4>Leave Application Details</h4>
        </td>
    </tr>
    <tr>
        <td>Will be Approved By</td><td><asp:TextBox runat="server" ID="txtWorkStation0" CssClass="form-control" Width="250px"></asp:TextBox></td>
    </tr>
     <tr>
        <td> Type of Leave </td><td>
                            <asp:DropDownList runat="server" ID="cboPosition" CssClass="form-control" Width="120px">
                                <asp:ListItem>Annual</asp:ListItem>
                                <asp:ListItem>Sick Leave</asp:ListItem>
                                <asp:ListItem>Study Leave</asp:ListItem>
                                <asp:ListItem>Maternity/Paternity</asp:ListItem>
                                <asp:ListItem>Compassionate</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                            </asp:DropDownList></td>    
        <td> &nbsp;</td><td>&nbsp;</td>      
    </tr>
    <tr><td>&nbsp;</td><td colspan="3">&nbsp;</td></tr>
     <tr>
        <td> From Date </td><td><telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
        <td> To Date </td><td><telerik:RadDatePicker ID="radToDate0" runat="server" MinDate="1900-01-01"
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
         <td> Contact number</td><td><asp:TextBox runat="server" ID="txtWorkStation" CssClass="form-control" Width="250px"></asp:TextBox></td>   
        <td> Contact Address</td><td><asp:TextBox runat="server" ID="txtWorkStation1" CssClass="form-control" Width="250px" Height="74px" TextMode="MultiLine"></asp:TextBox></td>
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
