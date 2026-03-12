<%@ Page Title="ISAL Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ISALDetails.aspx.vb" Inherits="WebSysME.ISALDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

      <table cellpadding="3" cellspacing="0" border="0" style="width:70%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>ISAL Group Details</h4></td> 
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
        <td>Linked to External Savings</td><td>
        <asp:CheckBox ID="CheckBox2" runat="server" />
        </td>
    </tr>
    <tr>
        <td>Linked to External Credit</td><td>
        <asp:CheckBox ID="CheckBox1" runat="server" />
        </td>
    </tr>
    <tr>
        <td>Date of First Training Meeting</td><td>
            <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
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
        <td>Trained By</td><td><asp:textbox id="Textbox1" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Date Savings Started this Cycle</td><td>
            <telerik:RadDatePicker ID="radDate1" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>
    </tr>
    
    <tr>
        <td>No. of Members at Start of Cycle</td><td><asp:textbox id="Textbox2" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Date of Data Collection</td><td>
            <telerik:RadDatePicker ID="radDate0" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>
    </tr>
    <tr>
        <td>Registered Members at Present</td><td><asp:textbox id="Textbox3" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Registered Men at Present</td><td><asp:textbox id="Textbox4" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Registered Women at Present</td><td><asp:textbox id="Textbox5" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>No. of members attending group meetings</td><td><asp:textbox id="Textbox6" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>No. of drop outs this Cycle</td><td><asp:textbox id="Textbox7" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Value of Savings this Cycle</td><td><asp:textbox id="Textbox8" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>No. of Loans Outstanding</td><td><asp:textbox id="Textbox9" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Value of Loans Outstanding</td><td><asp:textbox id="Textbox10" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Unpaid balance of late loans</td><td><asp:textbox id="Textbox11" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Write-Offs this Cycle</td><td><asp:textbox id="Textbox12" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Loan Fun: Cash in Box/Bank</td><td><asp:textbox id="Textbox13" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Cash in Other Funds</td><td><asp:textbox id="Textbox14" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Property at start of Cycle</td><td><asp:textbox id="Textbox15" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Property Now</td><td><asp:textbox id="Textbox16" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>
    <tr>
        <td>Debts</td><td><asp:textbox id="Textbox17" runat="server" CssClass="form-control"></asp:textbox></td>
    </tr>

    

</asp:Content>
