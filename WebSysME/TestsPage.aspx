<%@ Page Title="TestsPage" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TestsPage.aspx.vb" Inherits="WebSysME.TestsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h3>Testing</h3>
   <div style="margin-left:2%">
            <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
      <tr><td>
                <telerik:RadTreeView ID="tvwReportsCategories" CausesValidation="false" runat="server"
                    Width="200px" OnClientNodeClicking="OnReportClick" Enabled="true">
                </telerik:RadTreeView>
                </td><td></td></tr>
      <tr><td></td><td></td></tr>
                <tr>
                    <td>

                    </td>
                </tr>
      <tr><td colspan="4">
        <telerik:RadGrid ID="radLabelValues" runat="server" AllowMultiRowSelection="True" CellPadding="0" GridLines="None" Height="100%" Width="80%">
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True" AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                <CommandItemSettings ExportToPdfText="Export to Pdf" />
                <Columns>
                    <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column" UniqueName="chkRowSelect">
                    </telerik:GridClientSelectColumn>
                    <telerik:GridTemplateColumn UniqueName="Delete">
                        <ItemTemplate>
                                                </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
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
            </MasterTableView>
            <FilterMenu EnableImageSprites="False">
            </FilterMenu>
        </telerik:RadGrid>
          </td><td></td></tr>
  </table>
     </div>    
</asp:Content>
