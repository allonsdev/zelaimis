<%@ Page Title="Case Management Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CaseManagementDetails.aspx.vb" Inherits="WebSysME.CaseManagementDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h3>Client Details</h3>
<div style="padding-left:5%">
    <table>
     <tr>
        <td>Firstname</td><td><asp:textbox id="txtFirstName" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Surname</td><td><asp:textbox id="txtSurname" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>DOB</td><td><asp:textbox id="txtDOB" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Sex</td><td><asp:textbox id="txtSex" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Country of Origin</td><td><asp:textbox id="txtCountryOfOrigin" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>National ID No</td><td><asp:textbox id="txtNationalIDNo" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>District of Abode</td><td><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Ward</td><td><asp:textbox id="txtWard" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Section</td><td><asp:textbox id="txtSection" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>School</td><td><asp:textbox id="txtSchool" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Client Code</td><td><asp:textbox id="txtClientCode" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Contact No.</td><td><asp:textbox id="txtContactNo" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>

        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td>
    <tr>
        <td>
            <h4>Case Details</h4>
        </td>
    </tr>
   <tr>
        <td>Date First Reported</td><td> <telerik:RadDatePicker ID="rdDateFirstReported" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker> </td>
        <td>Type of Case</td><td><asp:DropDownList id="cboCaseType" runat="server" CssClass="form-control"></asp:DropDownList> </td>

    </tr>
        <tr>
        <td>Case Details</td><td colspan="3"><asp:textbox id="txtCaseDetails" runat="server" CssClass="form-control" Height="64px" TextMode="MultiLine" Width="476px"></asp:textbox></td>
        
    </tr>
        <tr><td>&nbsp</td><td>
            <asp:Button ID="btnSaveHeader" runat="server" Text="Save" />
            </td></tr>
   <tr>
        <td>Action Taken</td><td>Action Date</td><td>Comments</td><td>&nbsp</td>
    </tr>
        <tr>
        <td><asp:textbox id="Textbox5" runat="server" CssClass="form-control"></asp:textbox></td>
        <td> <telerik:RadDatePicker ID="radDateofBirth" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker> </td><td colspan="2"><asp:textbox id="Textbox6" runat="server" CssClass="form-control" Height="50px" TextMode="MultiLine" Width="249px"></asp:textbox></td>
    </tr>
    <tr>
        <td>&nbsp;</td><td>&nbsp;</td><td>
        <asp:Button ID="btnSaveActions" runat="server" Text="Save" />
        </td>
       
    </tr>
        <tr>
            <td colspan="4">

                <telerik:RadGrid ID="radBenListing" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="BeneficiaryID" UniqueName="BeneficiaryID" HeaderText="BeneficiaryID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" UniqueName="NationalIDNo" HeaderText="NationalIDNo">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="MaritalStatus" UniqueName="MaritalStatus" HeaderText="MaritalStatus">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn FilterControlAltText="Filter column1 column" UniqueName="column1">
                            </telerik:GridButtonColumn>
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
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

            </td>
        </tr>



    </table>
</div>

</asp:Content>
