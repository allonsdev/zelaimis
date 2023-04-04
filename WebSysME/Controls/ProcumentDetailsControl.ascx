<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProcumentDetailsControl.ascx.vb" Inherits="WebSysME.ProcumentDetailsControl" %>
<table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Procument Details</h4></td> 
	</tr> 
    <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td>Serial Number</td> <td><asp:textbox id="txtSN" runat="server" CssClass="form-control"></asp:textbox> </td> <td>AWPB</td> <td><asp:textbox id="txtAWPBActivities" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr>
        <td>Lot Number</td> <td><asp:textbox id="txtlotNumber" runat="server" CssClass="form-control"></asp:textbox> </td> <td>Description</td> <td><asp:textbox id="txtDescription" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr>
        <td>Quantity</td> <td><asp:textbox id="txtQuantity" runat="server" CssClass="form-control"></asp:textbox> </td> <td>Estimated USD Amt/Unit</td> <td><asp:textbox id="txtEstAmtPerUnit" runat="server" CssClass="form-control"></asp:textbox> </td>
    </tr>

    <tr>
        <td>Total Amount</td> <td><asp:textbox id="txtTotalAmt" runat="server" CssClass="form-control"></asp:textbox> </td> <td>Procurement Method</td> <td><asp:dropdownlist id="cboProcurementMethod" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
    </tr>
      <tr>
        <td>Pre or Post Review</td> <td><asp:dropdownlist id="cboPrePostReview" runat="server" CssClass="form-control">
          <asp:ListItem>Post Review</asp:ListItem>
          <asp:ListItem>Pre Review</asp:ListItem>
          </asp:dropdownlist> </td> <td>Plan VS Actual</td> <td><asp:dropdownlist id="cboPlanVsActual" runat="server" CssClass="form-control">
          <asp:ListItem>Original Plan</asp:ListItem>
          <asp:ListItem>Revised</asp:ListItem>
          <asp:ListItem>Actual</asp:ListItem>
          </asp:dropdownlist> </td>
    </tr>  <tr>
        <td>Comments</td> <td colspan="3"><asp:textbox id="txtComments" runat="server" CssClass="form-control" Width="929px"></asp:textbox> </td>
    </tr>  <tr>
        <td></td> <td>

            <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="118px"></asp:button> &nbsp;&nbsp
                    <asp:button id="cmdNew" runat="server" Text="New" CssClass="btn btn-default" Width="118px"></asp:button>

                  </td> <td></td> <td></td>
    </tr>
      <tr>
        <td colspan="4">
             <telerik:RadGrid ID="radProcumentListing" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
<telerik:GridBoundColumn DataField="EntryID" HeaderText="EntryID" Display="False" UniqueName="EntryID" FilterControlAltText="Filter EntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
</telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo" FilterControlAltText="Filter SerialNo column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AWPBActivities" UniqueName="AWPBActivities" HeaderText="AWPBActivities" FilterControlAltText="Filter AWPBActivities column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="lotNumber" UniqueName="lotNumber" HeaderText="lotNumber" FilterControlAltText="Filter lotNumber column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description" FilterControlAltText="Filter Description column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Quantity" UniqueName="Quantity" HeaderText="Quantity" FilterControlAltText="Filter Quantity column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EstAmtInUSDPerUnit" UniqueName="EstAmtInUSDPerUnit" HeaderText="EstAmtInUSDPerUnit" FilterControlAltText="Filter EstAmtInUSDPerUnit column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalAmount" UniqueName="TotalAmount" HeaderText="TotalAmount" FilterControlAltText="Filter TotalAmount column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProcMethod" UniqueName="ProcMethod" HeaderText="ProcMethod" FilterControlAltText="Filter ProcMethod column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PrePostPreview" UniqueName="PrePostPreview" HeaderText="PrePostPreview" FilterControlAltText="Filter PrePostPreview column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PlanVsActual" FilterControlAltText="Filter PlanVsActual column" HeaderText="PlanVsActual" UniqueName="PlanVsActual">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="Delete" UniqueName="Delete"
                                    CommandName="Delete" FilterControlAltText="Filter Delete column">
                               </telerik:GridButtonColumn> 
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
	
	<tr> 
		<td colspan="4"> 
            		
     </td> 
	</tr> 
	
  <tr>
        <td colspan="4">
            <center>
                <asp:LinkButton ID="lnkTenderingPrep" runat="server" Text="Tendering Process Prep"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|
                <asp:LinkButton ID="lnkBiddingProcess" runat="server" Text="Bidding Process"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|
                <asp:LinkButton ID="lnkEvaluationProcess" runat="server" Text="Evaluation Process"></asp:LinkButton>&nbsp;&nbsp;&nbsp;|
                <asp:LinkButton ID="lnkContract" runat="server" Text="Contract"></asp:LinkButton>
            </center>
        </td>
    </tr>
    <tr><td colspan="4">
        <asp:Panel runat="server" ID="pnlTenderingPrep">
            <table>
                <tr><td>Preparation of Tendering Process</td><td>
                    <telerik:RadDatePicker ID="radDateofBirth" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
        
                <tr><td>Request No Objection</td><td><asp:textbox id="Textbox1" runat="server" CssClass="form-control" Width="929px"></asp:textbox></td></tr>
            <tr><td>Receipt No Obj</td><td><asp:textbox id="Textbox2" runat="server" CssClass="form-control" Width="929px"></asp:textbox></td></tr>
  
                 </table>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlBiddingProcess">
            <table>
                <tr><td>Publication</td><td>
                    <asp:TextBox ID="Textbox9" runat="server" CssClass="form-control" Width="929px"></asp:TextBox>
                    </td></tr>
        
                <tr><td>Issue of Invitation for Bids</td><td>
                    <telerik:RadDatePicker ID="radDateofBirth0" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar5" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput5" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
            <tr><td>Closing/Opening</td><td>
                <telerik:RadDatePicker ID="radDateofBirth1" runat="server" MinDate="1900-01-01" Width="150px">
                    <Calendar ID="Calendar6" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput6" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                </td></tr>
  
                 </table>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlEvaluationProcess">
            <table>
                <tr><td>Technical Evaluation Date</td><td>
                    <telerik:RadDatePicker ID="RadDatePicker2" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
        
                <tr><td>Commercial Evaluation Date</td><td>
                    <telerik:RadDatePicker ID="radDateofBirth2" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar7" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput7" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
            <tr><td>Final Report</td><td>
                <telerik:RadDatePicker ID="radDateofBirth3" runat="server" MinDate="1900-01-01" Width="150px">
                    <Calendar ID="Calendar8" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput8" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                </td></tr>
  
                 </table>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlContract">
            <table>
                <tr><td>Notification of Award</td><td>
                    <telerik:RadDatePicker ID="RadDatePicker3" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
        
                <tr><td>Due Delivery</td><td>
                    <telerik:RadDatePicker ID="radDateofBirth4" runat="server" MinDate="1900-01-01" Width="150px">
                        <Calendar ID="Calendar9" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                        </Calendar>
                        <DateInput ID="Dateinput9" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                        </DateInput>
                    </telerik:RadDatePicker>
                    </td></tr>
            <tr><td>Ending Date</td><td>
                <telerik:RadDatePicker ID="radDateofBirth5" runat="server" MinDate="1900-01-01" Width="150px">
                    <Calendar ID="Calendar10" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput10" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                </td></tr>
  
                 </table>
        </asp:Panel>


        </td></tr>
  
</table> 


