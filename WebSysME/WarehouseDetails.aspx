<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehouseDetails.aspx.vb" Inherits="WebSysME.WarehouseDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="padding-left:2%">
    <table cellpadding="2" cellspacing="2" border="0" style="width:90%"> 
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td></tr>
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Warehouse/Stores Details</h4></td> 
	</tr> 
        <tr>  
		<td >&nbsp;</td> 
        	<td >&nbsp;</td>
    </tr>
    <tr>  
        <td >Country</td> 
        	<td ><asp:dropdownlist id="cboCountry" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist></td>
		<td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control"></asp:dropdownlist></td>
     </tr>
	<tr>  
		<td >Warehouse Name</td> 
        	<td ><asp:textbox id="txtWarehouseName" runat="server" Width="400px" CssClass="form-control"></asp:textbox> 
        </td>
        <td>
            Location
        </td> 
         <td>
             <asp:textbox id="txtLocation" runat="server" Width="400px" CssClass="form-control"></asp:textbox>
        </td> 
	</tr> 
    <tr>  
		<td style="vertical-align:top" >Warehouse Size</td> 
         <td style="vertical-align:top" >
             <asp:textbox id="txtWarehouseSize" runat="server" Width="400px" CssClass="form-control"></asp:textbox>
        </td> 
        <td style="vertical-align:top" >Description/Comments</td> 
         <td>
             <asp:textbox id="txtDescriptionComments" runat="server" Width="400px" CssClass="form-control" Height="60px" TextMode="MultiLine"></asp:textbox>
    </td>

    </tr>
        <tr>  
		<td >Contact Person</td> 
        	<td ><asp:textbox id="txtContactPerson" runat="server" Width="400px" CssClass="form-control"></asp:textbox> 
        </td>
        <td>
            Contact Number
        </td> 
         <td>
             <asp:textbox id="txtContactNumber" runat="server" Width="400px" CssClass="form-control"></asp:textbox>
        </td> 
	</tr> 
         <tr><td>&nbsp</td></tr>   
         <tr><td>&nbsp</td><td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td><td>
                        <td><asp:textbox id="txtWarehouseId" runat="server" Width="400px" CssClass="form-control" Enabled="False" Visible="False"></asp:textbox> 
             </td>
   </tr> 
        <tr><td>&nbsp</td></tr>             
   <tr style="align-content:center">     
        <td colspan="4" style="align-content:center"><center>
            <asp:LinkButton ID="lnkNewStocks" runat="server" Text="New Stocks"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkUpdateStocks" runat="server" Text="Update Stocks"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkDispatchStocks" runat="server" Text="Dispatch Stocks" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkReceiveStocks" runat="server" Text="Receive Stocks" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkStockingHistory" runat="server" Text="Stocking History" ></asp:LinkButton>
                                                     </center>  </td>
   </tr>         
        <tr><td>&nbsp</td></tr>
     <tr><td>&nbsp</td></tr>
              <tr><td style="vertical-align:top"><b>Stocks</b></td><td colspan="4"> <telerik:RadGrid ID="radWarehousesListing" runat="server" Height="80%" 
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
                <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter column column" HeaderText="Edit Details" Text="View" UniqueName="column" Display="False">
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
                <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="Country" UniqueName="Country" Display="False">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Warehouse" FilterControlAltText="Filter Warehouse column" HeaderText="Warehouse" UniqueName="Warehouse" Display="False">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="wareHouseId" Display="False" FilterControlAltText="Filter wareHouseId column" HeaderText="WarehouseId" UniqueName="wareHouseId">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District" Display="False">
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
    </telerik:RadGrid></td></tr>
        <tr><td>&nbsp</td><td colspan="3"> 
            		<asp:button id="cmdUpdateStocks" runat="server" Text="Update Stocks" CssClass="btn btn-primary" Width="120px"></asp:button> &nbsp;&nbsp
        <asp:Button runat="server" ID="cmdHideColumns" Text="Hide Update Columns" CssClass="btn btn-default"/> </td></tr>
   <tr><td>&nbsp</td></tr>
         <tr>
        <td colspan="4">
             <asp:LinkButton ID="lnkBack" runat="server" Text="< Back to Warehouses List"></asp:LinkButton>
        </td>
    </tr>
    </table>
   </div>

</asp:Content>
