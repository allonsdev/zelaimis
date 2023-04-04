<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="HouseholdParticipation.ascx.vb" Inherits="WebSysME.HouseholdParticipation" %>
<div style="margin-left:2%">
    <fieldset>
    <table cellpadding="4" width="70%" style="margin-left:15%">
        <tr>
            <td><br /><br /></td>
        </tr>
        <tr>
            <td><b>Interventions</b><br /></td>
            <td><br /></td>
            <td><b>Groups</b><br /></td>
        </tr>
        <tr>
            <td><asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel><br /></td>
        </tr>
        <tr>
            <td style="vertical-align:top">
                <asp:Button runat="server" ID="cmdMapIntervention" Text="Select Project" CssClass="btn btn-default"/><br />
                <telerik:RadGrid ID="radInterventions" runat="server" GridLines="None" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AllowMultiRowSelection="true" >
                     <ClientSettings Selecting-AllowRowSelect ="true">
                        </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="InterventionID" UniqueName="InterventionID" HeaderText="InterventionID"
                                Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                                 UniqueName="chkRowSelect">
                            </telerik:GridClientSelectColumn>
                             <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
            <td>

            </td>
            <td style="vertical-align:top">
                <asp:Button runat="server" ID="cmdSaveGroups" Text="Select Groups" CssClass="btn btn-default"/><br />
                <telerik:RadGrid ID="radGroups" runat="server" GridLines="None" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" PageSize="20">
                    <MasterTableView AutoGenerateColumns="False" AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="GroupID" UniqueName="GroupID" HeaderText="GroupID"
                                Display="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                                 UniqueName="chkRowSelect">
                            </telerik:GridClientSelectColumn>
                             <telerik:GridBoundColumn DataField="GroupName" UniqueName="GroupName" HeaderText="GroupName">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                    <ClientSettings Selecting-AllowRowSelect ="true">
                        </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
        <tr><td>&nbsp</td></tr>
        <tr>
            <td colspan="3"><b>Project Activity Participation</b></td>
        </tr>
        <tr>
            <td colspan="3">

                <telerik:RadGrid ID="RadGridSequencing" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AllowMultiRowSelection="True" AutoGenerateColumns="False" PageSize="20" >
                     <ClientSettings Selecting-AllowRowSelect ="true">
<Selecting AllowRowSelect="True"></Selecting>
                        </ClientSettings>
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="Date" FilterControlAltText="Filter Date column" HeaderText="Date" UniqueName="Date">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Intervention" FilterControlAltText="Filter Intervention column" HeaderText="Intervention" UniqueName="Intervention">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Activity" FilterControlAltText="Filter Activity column" HeaderText="Activity" UniqueName="Activity">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

            </td>
        </tr>
    </table>
        </fieldset>
</div>