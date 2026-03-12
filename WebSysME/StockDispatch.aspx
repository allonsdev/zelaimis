<%@ Page Title="Stock Dispatch" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StockDispatch.aspx.vb" Inherits="WebSysME.StockDispatch" %>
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
		<td colspan="4" class="PageTitle"><h4>Warehouse Stock Dispatch</h4></td> 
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
         <tr><td><br /></td></tr>
   <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 

        <tr><td colspan="4"><b>Despatch Details</b><br /><br /></td></tr>
        <tr><td>Dispatch Date</td><td> <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td></tr>
          <tr><td>Transporter Name<td><asp:dropdownlist id="cboTransporters" runat="server" CssClass="form-control" AutoPostBack="True" Width="400px">
             </asp:dropdownlist></td>
           <td>Contact No<td><asp:textbox id="txtTransContactNumber" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
       </tr>  
       <tr><td>Driver's Name<td><asp:textbox id="txtDriver" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td>
           <td>Contact No<td><asp:textbox id="txtDriverContactNum" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td>
       </tr> 
         <tr><td>Destination Type</td><td><asp:dropdownlist id="cboDestinationType" runat="server" CssClass="form-control" AutoPostBack="True">
             <asp:ListItem>--Select--</asp:ListItem>
             <asp:ListItem>Warehouse</asp:ListItem>
             <asp:ListItem>School</asp:ListItem>
             <asp:ListItem>Other</asp:ListItem>
             </asp:dropdownlist></td>
             <td>Destination </td><td><asp:dropdownlist id="cboDestination" runat="server" CssClass="form-control" AutoPostBack="True">             
             </asp:dropdownlist></td>
         </tr> 
         <tr><td>&nbsp</td><td><asp:textbox id="txtTransporter" runat="server" CssClass="form-control" Visible="False"></asp:textbox></td></tr>
         <tr><td>&nbsp;</td><td> 
            		<asp:button id="cmdSaveDispatch" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td><td>&nbsp;</td><td><asp:textbox id="txtDispatchId" runat="server" Width="400px" CssClass="form-control" Visible="False"></asp:textbox></td></tr>
         <tr><td>&nbsp</td></tr>
         <tr><td>&nbsp</td><td colspan="3"><div class="CustomHr">.</div></td></tr> 
         <tr><td colspan="4"><b>Commodities to Dispatch :</b></td></tr>

          <tr><td>Commodity</td><td><asp:dropdownlist id="cboCommodity" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist></td>
              <td>Unit</td><td><asp:dropdownlist id="cboUnit" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist> </td>
               
         </tr>
          <tr><td>&nbsp;</td><td>&nbsp;</td></tr>
          <tr><td style="height: 54px">Quantity in Stock</td><td style="height: 54px"><asp:textbox id="txtQuantityInStock" runat="server" Width="400px" CssClass="form-control" Enabled="false"></asp:textbox></td>
              <td style="height: 54px">Quantity To Dispatch</td><td style="height: 54px"><asp:textbox id="txtUpdateQuantity" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td>
          </tr>         
       
        <tr><td class="auto-style2"></td><td class="auto-style2"></td>
            <td class="auto-style3"></td><td class="auto-style2"></td>
        </tr>
            
          <tr><td class="auto-style1"><asp:textbox id="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Visible="False"></asp:textbox></td><td class="auto-style1"> 
            		<asp:button id="cmdSaveStockDispatch" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td></tr>
        <tr><td></td></tr> 
         <tr>
             <td><asp:Label ID="Label1" runat="server" Text="Commodities to Dispatch" Width="180px"></asp:Label>
             </td>
             <td colspan="3">
                 <telerik:RadGrid ID="radDespatchCommodities" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="entryId" UniqueName="entryId" HeaderText="EntryId" FilterControlAltText="Filter entryId column">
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
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description" FilterControlAltText="Filter Description column" Display="False">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="QuantityDispatched" FilterControlAltText="Filter QuantityDispatched column" HeaderText="QuantityDispatched" UniqueName="QuantityDispatched">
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
             </td>
         </tr>
         <tr><td></td><td>
            <asp:Button ID="cmdPrint" runat="server" CssClass="btn btn-default" Text="Generate Dispatch Note" />
             </td></tr>
         <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
         </table>
        </div>
</asp:Content>
