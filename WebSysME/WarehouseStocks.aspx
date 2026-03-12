<%@ Page Title="Warehouse Stocks" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehouseStocks.aspx.vb" Inherits="WebSysME.WarehouseStocks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div style="margin-left:2%">
<table width="95%">
    <tr>
        <td>
            <h3>Warehouse Stocks</h3>
        </td>
    </tr>
   
    <tr>
        <td>
            <asp:Button ID="cmdExportToExcel" runat="server" CssClass="btn btn-default" Text="Export to Excel" /></td>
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
                            <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="Country" UniqueName="Country">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="wareHouseId" FilterControlAltText="Filter wareHouseId column" HeaderText="WarehouseId" UniqueName="wareHouseId">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                           <telerik:GridBoundColumn DataField="Commodity" UniqueName="Commodity" HeaderText="Commodity" FilterControlAltText="Filter Commodity column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="Unit" FilterControlAltText="Filter Unit column" >
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="QuantityInStock" UniqueName="QuantityInStock" HeaderText="QuantityInStock" FilterControlAltText="Filter QuantityInStock column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="RestockingQuantity" UniqueName="RestockingQuantity" HeaderText="RestockingQuantity" FilterControlAltText="Filter RestockingQuantity column">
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
    <tr><td>&nbsp</td></tr>
    <tr>
        <td>
             <asp:LinkButton ID="lnkBack" runat="server" Text="< Back to Warehouses List"></asp:LinkButton>
        </td>
    </tr>
    </table>
        </div>
</asp:Content>
