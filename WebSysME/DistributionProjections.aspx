<%@ Page Title="Distribution Projections" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DistributionProjections.aspx.vb" Inherits="WebSysME.DistributionProjections" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-left:2%">
    <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
        <tr><td>Food Distribution Level</td><td><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control" Width="300px">
            <asp:ListItem>--Select--</asp:ListItem>
            <asp:ListItem>Programme Level</asp:ListItem>
            <asp:ListItem>Country Level</asp:ListItem>
            <asp:ListItem>Warehouse Level</asp:ListItem>
            <asp:ListItem>School Level</asp:ListItem>
            </asp:dropdownlist> </td></tr>
        <tr><td>Commodity</td><td><asp:dropdownlist id="cboWard0" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td></tr>
        <tr><td>Unit</td><td><asp:dropdownlist id="cboWard1" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist> </td></tr>
        <tr><td></td></tr>
        <tr><td>No of Meals per Day</td><td><asp:textbox id="txtNoOfMealsPerDay" runat="server" CssClass="form-control"></asp:textbox> </td></tr>
        <tr><td>No of Days</td><td><asp:textbox id="txtNoOfDays" runat="server" CssClass="form-control"></asp:textbox></td></tr>
        <tr><td>&nbsp</td></tr>
        <tr><td>&nbsp</td><td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-detault"></asp:button> 
            </td></tr>
        <tr><td>&nbsp</td><td></td></tr>
             <tr><td>&nbsp</td></tr>
        <tr><td></td><td>
                <telerik:RadGrid ID="radSchoolListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" Visible="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td></tr>

    </table>
        </div>
</asp:Content>
