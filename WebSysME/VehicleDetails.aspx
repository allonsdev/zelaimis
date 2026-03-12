<%@ Page Title="Vehicle Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="VehicleDetails.aspx.vb" Inherits="WebSysME.VehicleDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transport Requests</h4></td> 
	</tr> 
<tr><td>Make</td><td><asp:dropdownlist id="cboMake" runat="server" CssClass="form-control"></asp:dropdownlist></td>
    <td>Model</td><td><asp:dropdownlist id="cboModel" runat="server" CssClass="form-control"></asp:dropdownlist></td>
</tr>

        <tr><td>Registration Number</td><td><asp:TextBox runat="server" ID="txtRegNumber" CssClass="form-control"></asp:TextBox></td>
            <td>Year Manufatured</td><td><asp:TextBox runat="server" ID="txtYearManufactured" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td>Engine Number</td><td><asp:TextBox runat="server" ID="txtEngineNumber" CssClass="form-control"></asp:TextBox></td>
            <td>Chasis Number</td><td><asp:TextBox runat="server" ID="txtChasisNumber" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td>Engine Capacity</td><td><asp:TextBox runat="server" ID="txtEngCapacity" CssClass="form-control"></asp:TextBox></td>
            <td>Fuel Type</td><td><asp:dropdownlist id="cboFuelType" runat="server" CssClass="form-control"></asp:dropdownlist></td></tr>
        <tr><td>Tank Capacity (litres)</td><td><asp:TextBox runat="server" ID="txtTankCapacity" CssClass="form-control"></asp:TextBox></td>
            <td>Fuel Consumption (kms/l)</td><td><asp:TextBox runat="server" ID="txtFuelConsumption" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td>Vehicle Color</td><td><asp:TextBox runat="server" ID="txtVehicleColor" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>
        <tr><td>Current Mileage</td><td><asp:TextBox runat="server" ID="txtCurrentMileage" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>
        <tr><td>Purchasing Details</td><td></td><td></td><td></td></tr>
        <tr><td>Date Purchase</td><td> <telerik:RadDatePicker ID="radDate" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td>
            <td>Purchase Currency</td><td><asp:dropdownlist id="cboPurchaseCurrency" runat="server" CssClass="form-control"></asp:dropdownlist></td></tr>
        <tr><td>Purchase Value</td><td><asp:TextBox runat="server" ID="txtPurchaseValue" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>


        <tr><td></td></tr>
        <tr><td>Ownership</td></tr>
        <tr><td>Office/Station</td><td><asp:dropdownlist id="cboOfficeStation" runat="server" CssClass="form-control"></asp:dropdownlist></td><td></td><td></td></tr>
        <tr><td>Project</td><td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control"></asp:dropdownlist></td>
            <td>Function</td><td><asp:dropdownlist id="cboFunction" runat="server" CssClass="form-control"></asp:dropdownlist></td></tr>
        <tr><td></td><td></td><td></td><td></td></tr>

        <tr><td>Service Details</td><td></td><td></td><td></td></tr>
        <tr><td>Service Mileage</td><td><asp:TextBox runat="server" ID="txtServiceMileage" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>
        <tr><td>Last Service Date</td><td> <telerik:RadDatePicker ID="radDate0" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td><td></td><td></td></tr>
        <tr><td>Mileage on Last Service</td><td><asp:TextBox runat="server" ID="txtMileageOnLastService" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>
        
        <tr><td></td><td></td><td></td><td></td></tr>




        
   </table>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
