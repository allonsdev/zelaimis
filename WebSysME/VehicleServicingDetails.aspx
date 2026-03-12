<%@ Page Title="Vehicle Servicing Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="VehicleServicingDetails.aspx.vb" Inherits="WebSysME.VehicleServicingDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Vehicle Servicing Details</h4></td> 
	</tr> 
<tr><td>Make</td><td><asp:dropdownlist id="cboMake" runat="server" CssClass="form-control"></asp:dropdownlist></td>
    <td>Model</td><td><asp:dropdownlist id="cboModel" runat="server" CssClass="form-control"></asp:dropdownlist></td>
</tr>

        <tr><td>Registration Number</td><td><asp:TextBox runat="server" ID="txtRegNumber" CssClass="form-control"></asp:TextBox></td>
            <td>Year Manufactured</td><td><asp:TextBox runat="server" ID="txtYearManufactured" CssClass="form-control"></asp:TextBox></td></tr>
                 <tr><td>Last Service Details</td><td></td><td></td><td></td></tr>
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
         <tr><td style="height: 28px"></td><td style="height: 28px"></td><td style="height: 28px"></td><td style="height: 28px"></td></tr>
         <tr><td>Date in for Service</td><td> <telerik:RadDatePicker ID="radDate1" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td>
             <td>Date out of Service</td><td> <telerik:RadDatePicker ID="radDate2" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td></tr>
         <tr><td>Type of Service</td><td><asp:dropdownlist id="cboTypeOfService" runat="server" CssClass="form-control" Width="411px"></asp:dropdownlist></td><td>Service Frequency</td><td><asp:dropdownlist id="cboServiceFrequency" runat="server" CssClass="form-control" Width="411px"></asp:dropdownlist></td></tr>
         <tr><td></td><td></td><td></td><td></td></tr>




         <tr><td colspan="2"><table><tr><td>Work Details</td></tr><tr><td>Work Done</td></tr><tr><td><asp:dropdownlist id="cboWorkDone" runat="server" CssClass="form-control" Width="411px"></asp:dropdownlist></td></tr></table></td>
             
             
             
             
             
         <td colspan="2"><table><tr><td colspan="5">Materials Used</td></tr>
                                <tr><td>Description</td><td>Quantity</td><td>Unit Price</td><td>Total</td><td style="width: 151px"></td></tr>
             <tr><td><asp:dropdownlist id="cboDescription" runat="server" CssClass="form-control" Width="329px"></asp:dropdownlist></td>
                 <td><asp:TextBox runat="server" ID="txtQuantity" CssClass="form-control"></asp:TextBox></td>
                 <td><asp:TextBox runat="server" ID="txtUnitPrice" CssClass="form-control"></asp:TextBox></td>
                 <td><asp:TextBox runat="server" ID="txtTotal" CssClass="form-control"></asp:TextBox></td>
                 <td style="width: 151px"><asp:button id="btnAdd" runat="server" Text="Add" CssClass="btn btn-default"></asp:button></td></tr></table></td></tr>
             
         <tr><td></td><td></td><td></td><td></td></tr>

             
         <tr><td colspan="5"> <telerik:RadGrid ID="RadGrid1" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ServiceEntryID" UniqueName="ServiceEntryID" HeaderText="ServiceEntryID"
                                Display="false" FilterControlAltText="Filter ServiceEntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="Edit" UniqueName="Edit"
                                    CommandName="Edit" FilterControlAltText="Filter Delete column">
                               </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="Work Done" FilterControlAltText="Filter WorkDone column" HeaderText="Work Done" UniqueName="WorkDone">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Description" UniqueName="Description">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="QuantityUsed" FilterControlAltText="Filter QuantityUsed column" HeaderText="QuantityUsed" UniqueName="QuantityUsed">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="UnitPrice" FilterControlAltText="Filter UnitPrice column" HeaderText="UnitPrice" UniqueName="UnitPrice">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Total" FilterControlAltText="Filter Total column" HeaderText="Total" UniqueName="Total">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <EditFormSettings>
                            <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                            </EditColumn>
                        </EditFormSettings>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid></td></tr>
         <tr><td></td><td></td><td></td><td></td></tr>
         <tr><td>Total time taken</td><td><asp:TextBox runat="server" ID="txtTotalTimeTaken" CssClass="form-control"></asp:TextBox></td><td></td><td></td></tr>
         <tr><td>Other Costs</td><td></td><td></td><td></td></tr>
         <tr><td>&nbsp;</td><td>Description</td><td>Cost</td><td></td></tr>

         <tr><td>&nbsp;</td>
             <td><asp:TextBox runat="server" ID="txtOtherCostDescription" CssClass="form-control"></asp:TextBox></td><td><asp:TextBox runat="server" ID="txtOtherCostsCost" CssClass="form-control"></asp:TextBox></td><td></td></tr>
         <tr><td>&nbsp;</td>
             <td><asp:TextBox runat="server" ID="txtSundriesDesc" CssClass="form-control"></asp:TextBox></td><td><asp:TextBox runat="server" ID="txtSundriesCost" CssClass="form-control"></asp:TextBox></td><td></td></tr>
         <tr><td></td></tr>
         <tr><td>GRAND TOTAL</td><td><asp:TextBox runat="server" ID="txtGrandTotal" CssClass="form-control"></asp:TextBox></td></tr>

         <tr><td></td></tr>
         <tr><td><asp:button id="btnSave" runat="server" Text="Add" CssClass="btn btn-default"></asp:button></td></tr>
          </table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
