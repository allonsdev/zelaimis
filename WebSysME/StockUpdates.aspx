<%@ Page Title="Stock Updates" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StockUpdates.aspx.vb" Inherits="WebSysME.WebForm3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
    .CustomHr {
    display: block;
    position: relative;
    padding: 0;
    margin: 8px auto;
    height: 0;
    width: 100%;
    max-height: 0;
    font-size: 1px;
    line-height: 0;
    clear: both;
    border: none;
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
}
</style>

    <div style="padding-left:2%">
    <table cellpadding="2" cellspacing="2" border="0" style="width:90%"> 
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Warehouse Inventory Update</h4></td> 
	</tr>   
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td></tr>
        <tr>
            <td colspan="4"> <telerik:RadGrid ID="radWarehousesListing" runat="server" Height="80%" 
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
                <telerik:GridBoundColumn DataField="CommodityUnitID" FilterControlAltText="Filter CommodityUnitID column" HeaderText="CommodityUnitID" UniqueName="CommodityUnitID" Display="False">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="CommodityId" FilterControlAltText="Filter CommodityId column" HeaderText="CommodityId" UniqueName="CommodityId" Display="False">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="Country" UniqueName="Country">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Warehouse" FilterControlAltText="Filter Warehouse column" HeaderText="Warehouse" UniqueName="Warehouse">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="wareHouseId" Display="False" FilterControlAltText="Filter wareHouseId column" HeaderText="WarehouseId" UniqueName="wareHouseId">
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
               <telerik:GridTemplateColumn FilterControlAltText="Filter NewStockQty column" HeaderText="NewStockQty" UniqueName="NewStockQty" DataField="NewStockQty">
                          <ItemTemplate>
                                <asp:TextBox ID="NewStockQty" runat="server" Width="200px"></asp:TextBox>
                            </ItemTemplate>
                         </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn FilterControlAltText="Filter Narration column" HeaderText="Narration" UniqueName="Narration" DataField="Narration">
                          <ItemTemplate>
                                <asp:TextBox ID="Narration" runat="server" Width="200px"></asp:TextBox>
                            </ItemTemplate>
                         </telerik:GridTemplateColumn>
            </Columns>
            <PagerStyle Position="Top" AlwaysVisible="true"/>
        </MasterTableView>
        <ClientSettings EnablePostBackOnRowClick="true">
        </ClientSettings>
        <FilterMenu EnableImageSprites="False">
        </FilterMenu>
    </telerik:RadGrid></td>
        </tr>
        <tr>
            <td colspan="4"> <asp:button id="Button1" runat="server" Text="Save" CssClass="btn btn-detault"></asp:button>&nbsp;&nbsp
                <asp:button id="cmdShow" runat="server" Text="Edit Mode" CssClass="btn btn-detault"></asp:button>&nbsp;&nbsp
                <asp:button id="cmdHide" runat="server" Text="Non-Edit Mode" CssClass="btn btn-detault"></asp:button>
            </td>
        </tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
        <tr>
        <td colspan="4">
             <asp:LinkButton ID="lnkBack" runat="server" Text="< Back to Warehouses List"></asp:LinkButton>
        </td>
    </tr>
    </table></div>
  
   
        
</asp:Content>
