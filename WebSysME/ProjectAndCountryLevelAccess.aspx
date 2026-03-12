<%@ Page Title="Project And Country Level Access" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectAndCountryLevelAccess.aspx.vb" Inherits="WebSysME.ProjectAndCountryLevelAccess" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4>Project and Country Level Access</h4>
    <div style="padding-left:2%">
    <table>
        <tr><td>&nbsp</td></tr>
        <tr><td></td><td colspan="2">
            <asp:Label ID="lblSelectedUserLabel" runat="server" Text="Selected User:  "></asp:Label>&nbsp
                <asp:Label ID="lblSelectedUser" runat="server" ForeColor="#0099CC"></asp:Label>
                <asp:Label ID="lblSelectedUserId" runat="server" Text="" Visible="false"></asp:Label>
                     </td></tr>
        <tr><td>&nbsp</td></tr>
        <tr><td>Users List</td><td>Assigned Countries</td><td>Assigned Projects</td></tr>
         <tr><td style="vertical-align:top">
            <asp:ListBox ID="lstUsers" runat="server" AutoPostBack="True" Height="400px" Width="250px" CssClass="form-control">
            </asp:ListBox>
             </td><td style="vertical-align:top">
           <telerik:RadGrid ID="gwCountries" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="290px" PageSize="20" AutoGenerateColumns="False">
                <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <CommandItemSettings ExportToPdfText="Export to Pdf" />
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <EditFormSettings>
                        <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                        </EditColumn>
                    </EditFormSettings>

                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter Select column" HeaderText="Select" UniqueName="Select">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="CountryID" FilterControlAltText="Filter CountryID column" HeaderText="CountryID" UniqueName="CountryID">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="Country" UniqueName="Country">
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <ClientSettings EnablePostBackOnRowClick="true" Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
                        </td><td style="vertical-align:top">
            <telerik:RadGrid ID="gwProjects" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="290px" PageSize="20" AutoGenerateColumns="False">
                <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <CommandItemSettings ExportToPdfText="Export to Pdf" />
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <EditFormSettings>
                        <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                        </EditColumn>
                    </EditFormSettings>

                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter Select column" HeaderText="Select" UniqueName="Select">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="ID" FilterControlAltText="Filter ID column" HeaderText="ID" UniqueName="ID">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <ClientSettings EnablePostBackOnRowClick="true" Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
                        </td></tr>
         <tr><td colspan="3"><hr /></td></tr>
        <tr><td></td><td>
            
            </td><td><asp:Button ID="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="56px" /></td></tr>
    </table>
        </div>
</asp:Content>
