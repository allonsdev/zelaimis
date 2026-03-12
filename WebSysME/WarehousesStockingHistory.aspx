<%@ Page Title="Warehouses Stocking History" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WarehousesStockingHistory.aspx.vb" Inherits="WebSysME.WarehousesStockingHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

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
            <td>
                &nbsp
            </td>
        </tr>
        <tr><td></td></tr>
        <tr><td colspan="4">
                 <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                          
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
        <tr>
        <td>
             <asp:LinkButton ID="lnkBack" runat="server" Text="< Back to Warehouses List"></asp:LinkButton>
        </td>
    </tr>
        </table>

        </div>
</asp:Content>
