<%@ Page Title="Despatched Commodities View" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DespatchedCommoditiesView.aspx.vb" Inherits="WebSysME.DespatchedCommoditiesView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div style="padding-left:4%">
     <table cellpadding="2" cellspacing="2" border="0" style="width:90%">   
      <tr> 
		<td class="PageTitle" colspan="4"><h4>Commodities in Transit</h4></td> 
	</tr>
           <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td></tr>
        
     <tr>
         <td colspan="4">
                   <telerik:RadGrid ID="radDespatchCommodities" runat="server" Height="80%" 
                    CellPadding="0" Width="90%" AutoGenerateColumns="False" GroupPanelPosition="Top" >
                    <MasterTableView  AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" DataKeyNames="DespatchId"
                        HierarchyLoadMode="Client" >
                         <Columns>
                             
                            <telerik:GridBoundColumn DataField="DespatchId" UniqueName="DespatchId" HeaderText="DespatchId" FilterControlAltText="Filter DespatchId column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridButtonColumn Display="False" HeaderText="Receive" Text="Receive" UniqueName="Receive"
                                    CommandName="Receive" FilterControlAltText="Filter Receive column">
                                        </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="DespatchingWarehouse" UniqueName="DespatchingWarehouse" HeaderText="DespatchingWarehouse" FilterControlAltText="Filter DespatchingWarehouse column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="DespatchDate" UniqueName="DespatchDate" HeaderText="DespatchDate" FilterControlAltText="Filter DespatchDate column" >
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Transporter" UniqueName="Transporter" HeaderText="Transporter" FilterControlAltText="Filter Transporter column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TransporterContactNo" FilterControlAltText="Filter TransporterContactNo column" HeaderText="TransporterContactNo" UniqueName="TransporterContactNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Driver" FilterControlAltText="Filter Driver column" HeaderText="Driver" UniqueName="Driver">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="DriverContactNo" FilterControlAltText="Filter DriverContactNo column" HeaderText="DriverContactNo" UniqueName="DriverContactNo">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="DestinationType" FilterControlAltText="Filter DestinationType column" HeaderText="DestinationType" UniqueName="DestinationType">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Destination" FilterControlAltText="Filter Destination column" HeaderText="Destination" UniqueName="Destination">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                        </Columns>                       
                       
                          <DetailTables>                           
                            <telerik:GridTableView Name="dsDetails">                                
                                <Columns>

                                        <telerik:GridBoundColumn DataField="DespatchId" UniqueName="DespatchId" HeaderText="DespatchId" Display="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="entryId" UniqueName="entryId" HeaderText="entryId">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Commodity" UniqueName="Commodity" HeaderText="Commodity">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="Unit">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="QuantityDispatched" UniqueName="QuantityDispatched" HeaderText="QuantityDispatched">
                                        </telerik:GridBoundColumn>
                                </Columns>
                            </telerik:GridTableView>
                        </DetailTables>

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
         <tr><td><br /></td></tr>
         </table>
          <fieldset id="fsReceivingControls">
              <asp:Panel id="pnlControls" width="95%" runat="server" EnableViewState="False" Visible="false">
              <table>
     <tr>
         <td colspan="4"><b>Receive Commodities/Materials</b></td>
     </tr>
         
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
        <tr><td>Dispatch Date</td><td> <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px" Enabled="False">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td></tr>
          <tr><td>Transporter Name<td><asp:textbox id="txtTransporter" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
           <td>Contact No<td><asp:textbox id="txtTransContactNumber" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
       </tr>  
       <tr><td>Driver's Name<td><asp:textbox id="txtDriver" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
           <td>Contact No<td><asp:textbox id="txtDriverContactNum" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
       </tr> 
         <tr><td>Destination Type</td><td><asp:textbox id="txtDestinationType" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
             <td>Destination </td><td><asp:textbox id="txtDestination" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
         </tr> 
         <tr><td>&nbsp</td></tr>
         <tr><td>&nbsp</td><td> 
            		&nbsp;</td><td></td><td><asp:textbox id="txtDispatchId" runat="server" Width="400px" CssClass="form-control" Visible="False"></asp:textbox></td></tr>
         <tr><td>&nbsp</td></tr>
         <tr><td colspan="4"><b>Commodities Received :</b></td></tr>

          <tr><td>Commodity</td><td><asp:textbox id="txtCommodity" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td>
              <td>Unit</td><td><asp:textbox id="txtUnit" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox> </td>
               
         </tr>
          <tr><td>Description</td><td><asp:textbox id="txtDescription" runat="server" Width="400px" CssClass="form-control" Height="80px" TextMode="MultiLine" Enabled="False"></asp:textbox></td></tr>
          <tr><td style="height: 54px">Quantity Sent</td><td style="height: 54px"><asp:textbox id="txtQuantitySent" runat="server" Width="400px" CssClass="form-control" Enabled="false"></asp:textbox></td>
              
          </tr> 
         <tr><td style="height: 54px">Quantity Received</td><td style="height: 54px"><asp:textbox id="txtQtyReceived" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td><td>Date Received</td>

             <td> <telerik:RadDatePicker ID="radDateReceived" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
            

         </tr>        
          <tr><td>Comments/Narration</td><td><asp:textbox id="txtComments" runat="server" Width="400px" CssClass="form-control" Height="80px" TextMode="MultiLine"></asp:textbox></td></tr>

        <tr><td>&nbsp;</td><td>&nbsp;</td>
            <td style="width: 14px">&nbsp;</td><td>&nbsp;</td>
        </tr>
            
          <tr><td></td><td> 
            		<asp:button id="cmdSaveStockDispatch" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td></tr>
        <tr><td></td></tr> 
     </table></asp:Panel>
              </fieldset>
    </div>
</asp:Content>
