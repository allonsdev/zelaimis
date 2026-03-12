<%@ Page Title="Warehouse Receive Stocks" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehouseReceiveStocks.aspx.vb" Inherits="WebSysME.WarehouseReceiveStocks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
      <div style="padding-left:2%">
    <table cellpadding="2" cellspacing="2" border="0" style="width:90%"> 
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Receiving Stocks</h4></td> 
	</tr>   
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td></tr>
         <tr><td>Despatched From</td><td><asp:textbox id="txtWarehouseName" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> 
              </td>
              <td style="width: 14px">Date Despatched</td><td><asp:textbox id="txtDespatchDate" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> 
              </td>
          </tr>
          <tr><td>&nbsp;</td><td>&nbsp;</td>
              <td style="width: 14px">&nbsp;</td><td>&nbsp;</td>
          </tr>
        
          <tr><td>Transporter Name<td><asp:textbox id="txtTransporter" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
           <td>Contact No<td><asp:textbox id="txtTransContactNumber" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
       </tr>  
       <tr><td>Driver's Name<td><asp:textbox id="txtDriver" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
           <td>Contact No<td><asp:textbox id="txtDriverContactNum" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
       </tr> 

         <tr><td>Destination Type</td><td><asp:textbox id="txtDestinationType" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
             <td>Destination </td><td><asp:textbox id="txtDestinationName" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
         </tr> 
        <tr><td colspan="3"><asp:textbox id="txtDestination" runat="server" CssClass="form-control" Enabled="False" Visible="False"></asp:textbox></td></tr>
        <tr><td><br /></td></tr>
        <tr><td>&nbsp</td></tr>

         <tr>
            <td>Delivery Note</td>
            <td>
                <asp:FileUpload runat="server" ID="fuTraining" />
            </td>      
        </tr>

        <tr><td><br></td></tr>

        <tr><td><b>Commodity Details</b></td></tr>
        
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
                <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="From Country" UniqueName="Country" Display="False">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Warehouse" FilterControlAltText="Filter Warehouse column" HeaderText="From Warehouse" UniqueName="Warehouse" Display="False">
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
                <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description" FilterControlAltText="Filter Description column">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="QuantityDispatched" UniqueName="QuantityDispatched" HeaderText="QuantityDispatched" FilterControlAltText="Filter QuantityDispatched column">
                    <ColumnValidationSettings>
                        <ModelErrorMessage Text="" />
                    </ColumnValidationSettings>
                </telerik:GridBoundColumn>
               <telerik:GridTemplateColumn FilterControlAltText="Filter NewStockQty column" HeaderText="Quantity Received" UniqueName="NewStockQty" DataField="NewStockQty">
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
            <td colspan="4"> <asp:button id="Button1" runat="server" Text="Receive" CssClass="btn btn-detault"></asp:button>&nbsp;&nbsp
                &nbsp;&nbsp
                </td>
        </tr>
    </table></div>
  
   
</asp:Content>
