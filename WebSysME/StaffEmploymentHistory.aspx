<%@ Page Title="Staff Employment History" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffEmploymentHistory.aspx.vb" Inherits="WebSysME.StaffEmploymentHistory1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

      <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="padding-left:2%">
<table width="90%" cellpadding="2">
    <tr>
        <td colspan="3">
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
        <td>&nbsp</td>
    </tr>
     <tr><td>&nbsp</td>
        <td colspan="3">
            <table>
                <tr>
                    <td>From Date</td>
                    <td>To Date</td>
                    <td>Organization</td>
                    <td>Position Held</td>
                    <td>Role</td>
                    <td></td>
                </tr>
                <tr><td>&nbsp</td></tr>
                 <tr>
                    <td style="vertical-align:top">
                           <telerik:RadDatePicker ID="radFromDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
                    <td style="vertical-align:top"><telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
                     <td style="vertical-align:top"><asp:TextBox runat="server" ID="txtOrganization" CssClass="form-control" Width="300px"></asp:TextBox></td>
                    <td style="vertical-align:top"><asp:TextBox runat="server" ID="txtPositionHeld" CssClass="form-control" Width="300px"></asp:TextBox></td>
                    <td style="vertical-align:top">
                        <asp:TextBox runat="server" ID="txtRole" CssClass="form-control" Width="351px" Height="235px" TextMode="MultiLine"></asp:TextBox></td>
                    <td style="vertical-align:top"> <asp:button id="cmdSave" runat="server" Text="Add" CssClass="btn btn-default" Width="83px"></asp:button> </td>
                </tr>
            </table>
        </td>
    </tr>
      <tr>
        <td colspan="4">
            <h3>Qualifications Listing</h3> 
        </td>
    </tr>
    <tr><td>&nbsp</td>
            <td colspan="3">
                <telerik:RadGrid ID="radEmploymentHistory" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
                        <Columns>
                            <telerik:GridBoundColumn DataField="EntryID" UniqueName="EntryID" HeaderText="EntryID"
                                Display="false" FilterControlAltText="Filter EntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="FromDate" UniqueName="FromDate" HeaderText="FromDate" FilterControlAltText="Filter FromDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ToDate" UniqueName="ToDate" HeaderText="ToDate" FilterControlAltText="Filter ToDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Organization" UniqueName="Organization" HeaderText="Organization" FilterControlAltText="Filter Organization column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PositionHeld" UniqueName="PositionHeld" HeaderText="PositionHeld" FilterControlAltText="Filter PositionHeld column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="RolePlayed" UniqueName="RolePlayed" HeaderText="RolePlayed" FilterControlAltText="Filter RolePlayed column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="cmdDelete" FilterControlAltText="Filter column1 column" Text="Delete" UniqueName="column1">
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
                        <PagerStyle Position="Top" AlwaysVisible="true" />
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>

    <tr><td><asp:textbox id="txtStaffID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td></tr>

    </table>
        </div>
</asp:Content>
