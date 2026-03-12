<%@ Page Title="School Warehousing Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolWarehousingDetails.aspx.vb" Inherits="WebSysME.SchoolWarehousingDetails" %>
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
           <td colspan="4"> 
            		<asp:Panel id="Panel1" width="90%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
       </tr>
         <tr>         
		<td style="width: 133px" >Name of School</td> 
        	<td style="width: 330px" ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td style="width: 133px" >Province</td> 
        	<td style="width: 330px" ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr><td style="width: 133px"><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td></tr>
	
    <tr><td style="width: 133px">&nbsp;</td></tr>
 <tr style="align-content:center">     
        <td colspan="4" style="align-content:center"><center>
        <asp:LinkButton ID="lnkUpdateStocks" runat="server" Text="Update Stocks"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkDispatchStocks" runat="server" Text="Dispatch Stocks" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkReceiveStocks" runat="server" Text="Receive Stocks" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkStockingHistory" runat="server" Text="Stocking History" ></asp:LinkButton>
                                                     </center>  </td>
   </tr>  

        <tr><td style="width: 133px">&nbsp;</td></tr>
     <tr><td style="width: 133px">&nbsp;</td></tr>
              <tr><td colspan="4">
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
       <tr><td style="width: 133px"></td></tr>
       <tr><td style="width: 133px">Date</td><td> <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td></tr>
          <tr><td style="width: 133px">Commodity</td><td><asp:dropdownlist id="cboCommodity" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist></td>
              <td>Unit</td><td><asp:dropdownlist id="cboUnit" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist> </td>
               
         </tr>
          <tr><td style="width: 133px">Description/Narration/Comments</td><td><asp:textbox id="txtDescription" runat="server" Width="400px" CssClass="form-control" Height="80px" TextMode="MultiLine"></asp:textbox></td></tr>
          <tr><td style="width: 133px">Quantity in Stock</td><td><asp:textbox id="txtQuantityInStock" runat="server" Width="400px" CssClass="form-control" Enabled="false"></asp:textbox></td></tr>  
        
        <tr><td style="width: 133px">Mode</td><td><asp:dropdownlist id="cboMode" runat="server" CssClass="form-control" AutoPostBack="True">
            <asp:ListItem>--Select--</asp:ListItem>
            <asp:ListItem>Increase Stock</asp:ListItem>
            <asp:ListItem>Decrease Stock</asp:ListItem>
            </asp:dropdownlist></td>
            <td>
                <asp:Label ID="lblStockQuantity" runat="server"></asp:Label>
            </td><td><asp:textbox id="txtUpdateQuantity" runat="server" Width="400px" CssClass="form-control" Enabled="False"></asp:textbox></td></tr> 
          <tr><td style="width: 133px">Restocking Quantity<td><asp:textbox id="txtRestockQty" runat="server" Width="400px" CssClass="form-control"></asp:textbox></td></tr>  

        
          <tr><td style="width: 133px"></td><td> 
            		<asp:button id="cmdUpdateStock" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td></tr>
        <tr><td style="width: 133px"></td></tr>
       </table>
        </div>

</asp:Content>
