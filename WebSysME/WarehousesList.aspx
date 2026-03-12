<%@ Page Title="Warehouses List" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehousesList.aspx.vb" Inherits="WebSysME.WarehousesList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-left:2%">
<table width="95%">
    <tr>
        <td>
            <h3>Warehouses Listing</h3>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
    <td>
        <table><tr><td><asp:Button runat="server" ID="cmdNew" Text="Add New" CssClass="btn btn-default"/></td>
            <td><asp:Button runat="server" ID="cmdStocks" Text="View Warehouse Stocks" CssClass="btn btn-default"/></td>
            <td><asp:Button ID="Button1" runat="server" CssClass="btn btn-default" Text="Update Stocks" /></td>
            <td><asp:Button ID="cmdViewStocksHistory" runat="server" CssClass="btn btn-default" Text="Stocks Histories" /></td>
            <td><asp:Button ID="cmdCommoditiesInTransit" runat="server" CssClass="btn btn-default" Text="Commodities in Transit" /></td>
            <td><asp:Button ID="cmdExportToExcel" runat="server" CssClass="btn btn-default" Text="Export to Excel" /></td>
            <td><asp:Button ID="cmdTests" runat="server" CssClass="btn btn-default" Text="Tests" Visible="False" /></td></tr></table>
    </td>
    <tr>
        <td>
     &nbsp
            </td>
    </tr>
    <tr><td>
                <telerik:RadGrid ID="radWarehousesListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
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
                        <Columns>
                            <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter column column" HeaderText="Edit Details" Text="View" UniqueName="column">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="CountryName" FilterControlAltText="Filter CountryName column" HeaderText="CountryName" UniqueName="CountryName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="wareHouseId" FilterControlAltText="Filter wareHouseId column" HeaderText="WarehouseId" UniqueName="wareHouseId" Display="False">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contactPerson" FilterControlAltText="Filter contactPerson column" HeaderText="Contact Person" UniqueName="contactPerson">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="warehouseName" FilterControlAltText="Filter warehouseName column" HeaderText="Warehouse Name" UniqueName="warehouseName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="warehouseLocation" FilterControlAltText="Filter warehouseLocation column" HeaderText="Warehouse Location" UniqueName="warehouseLocation">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contactNumber" FilterControlAltText="Filter contactNumber column" HeaderText="Contact Number" UniqueName="physicalAddress">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="warehouseSize" FilterControlAltText="Filter warehouseSize column" HeaderText="Warehouse Size" UniqueName="warehouseSize">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="warehouseDescription" FilterControlAltText="Filter warehouseDescription column" HeaderText="Warehouse Description" UniqueName="warehouseDescription">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

        </td></tr>
    <tr><td>&nbsp;</td></tr>
    </table>
        </div>
</asp:Content>
