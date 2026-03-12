<%@ Page Title="Vehicle Accident Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="vehicleAccidentDetails.aspx.vb" Inherits="WebSysME.vehicleAccidentDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Vehicle Accident Details</h4></td> 
	</tr> 

<tr><td style="width: 230px">Accident Date</td><td style="width: 442px"></td></tr>
<tr><td style="width: 230px">Place of Accident</td><td style="width: 442px"><asp:TextBox runat="server" ID="txtPlaceOfAccident" CssClass="form-control"></asp:TextBox></td></tr>


<tr><td style="width: 230px"><b>Driver Details</b></td></tr>
        <tr><td style="width: 230px">Name</td><td style="width: 442px"><asp:TextBox runat="server" ID="txtDriver" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td style="width: 230px">License Number</td><td style="width: 442px"><asp:TextBox runat="server" ID="txtLicenseNum" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td style="width: 230px">Details</td><td style="width: 442px" ><asp:TextBox runat="server" ID="txtRegNumber1" CssClass="form-control" Width="777px" Height="119px" TextMode="MultiLine"></asp:TextBox></td><asp:TextBox runat="server" ID="txtDriverAccDetails" CssClass="form-control"></asp:TextBox></tr>
        <tr><td>&nbsp</td></tr>
        <tr><td><b>Vehicle Details</b></td></tr>
<tr><td style="width: 230px">Make</td><td style="width: 442px"><asp:dropdownlist id="cboMake" runat="server" CssClass="form-control"></asp:dropdownlist></td>
    <td>Model</td><td><asp:dropdownlist id="cboModel" runat="server" CssClass="form-control"></asp:dropdownlist></td>
</tr>
        <tr><td>Registration Number</td><td style="width: 442px"><asp:TextBox runat="server" ID="txtRegNumber" CssClass="form-control"></asp:TextBox></td></tr>
<tr><td>Details</td><td colspan="3"><asp:TextBox runat="server" ID="txtRegNumber0" CssClass="form-control" Width="777px" Height="119px" TextMode="MultiLine"></asp:TextBox></td><asp:TextBox runat="server" ID="txtVehicleAccDetails" CssClass="form-control"></asp:TextBox></tr>
        <tr><td></td></tr>
        <tr><td colspan="4"><b>Attachments (Pictures, Police Reports, Insurance, Repair Quotations, etc)</b></td></tr>
        <tr><td></td><td colspan="3"> <telerik:RadGrid ID="RadGrid1" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ServiceEntryID" UniqueName="ServiceEntryID" HeaderText="FileID"
                                Display="false" FilterControlAltText="Filter ServiceEntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="Edit" UniqueName="Edit"
                                    CommandName="Edit" FilterControlAltText="Filter Delete column">
                               </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="FileType" FilterControlAltText="Filter FileType column" HeaderText="File Type" UniqueName="FileType">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Description" UniqueName="Description">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Company" FilterControlAltText="Filter Company column" HeaderText="Company" UniqueName="Company">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Date" FilterControlAltText="Filter Date column" HeaderText="Date" UniqueName="Date">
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
        <tr><td colspan="4"></td></tr>
 </table>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
