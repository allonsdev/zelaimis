<%@ Page Title="Warehouse Stocks Update" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehouseStocksUpdate.aspx.vb" Inherits="WebSysME.WarehouseStocksUpdate" %>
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
        
          <tr><td>Warehouse Name</td><td><asp:textbox id="txtWarehouseName" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> 
              </td>
              <td style="width: 14px"></td><td><asp:textbox id="txtWarehouseId" runat="server" Width="400px" CssClass="form-control" Enabled="False" Visible="False"></asp:textbox> 
              </td>
          </tr>
          <tr><td>Country</td><td><asp:textbox id="txtCountry" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> 
              </td>
              <td style="width: 14px">District</td><td><asp:textbox id="txtDistrict" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> 
              </td>
          </tr>
        <tr><td>&nbsp</td></tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
        <tr><td><br /></td></tr>
        <tr><td colspan="4"><b>Details</b><br /><br /></td></tr>
        <tr><td>Date</td><td> <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td></tr>
          <tr><td>Commodity</td><td><asp:dropdownlist id="cboCommodity" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist></td>
              <td>Unit</td><td><asp:dropdownlist id="cboUnit" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist> </td>
               
         </tr>
          <tr><td>&nbsp;</td><td>&nbsp;</td></tr>
          <tr><td>Quantity in Stock</td><td><asp:textbox id="txtQuantityInStock" runat="server" Width="400px" CssClass="form-control" Enabled="false"></asp:textbox></td></tr>  
        
        <tr><td>Mode</td><td><asp:dropdownlist id="cboMode" runat="server" CssClass="form-control" AutoPostBack="True">
            <asp:ListItem>--Select--</asp:ListItem>
            <asp:ListItem>Increase Stock</asp:ListItem>
            <asp:ListItem>Decrease Stock</asp:ListItem>
            </asp:dropdownlist></td>
            <td>
                <asp:Label ID="lblStockQuantity" runat="server"></asp:Label>
            </td><td><asp:textbox id="txtUpdateQuantity" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td></tr> 
        <tr><td>Narration/Comments</td><td><asp:textbox id="txtNarration" runat="server" Width="400px" CssClass="form-control" Height="80px" TextMode="MultiLine"></asp:textbox></td>
            <td style="width: 14px">&nbsp;</td><td><asp:textbox id="txtDescription" runat="server" Width="400px" CssClass="form-control" Height="80px" TextMode="MultiLine" Visible="False"></asp:textbox></td>
        </tr>
       <tr><td>Restocking Quantity<td><asp:textbox id="txtRestockQty" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td></tr>  

        
          <tr><td></td><td> 
            		<asp:button id="cmdUpdateStock" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td></tr>
        <tr><td>&nbsp<br /></td></tr>         
        <tr><td style="vertical-align:top"><b>Stocks</b></td><td colspan="3">
                 <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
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
        <tr><td>&nbsp</td></tr>
        <tr>
        <td colspan="4">
             <asp:LinkButton ID="lnkBack" runat="server" Text="< Back to Warehouses Details"></asp:LinkButton>
        </td>
    </tr>
    </table>
    </div>
</asp:Content>
