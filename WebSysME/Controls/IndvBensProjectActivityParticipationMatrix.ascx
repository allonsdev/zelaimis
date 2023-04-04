<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="IndvBensProjectActivityParticipationMatrix.ascx.vb" Inherits="WebSysME.IndvBensProjectActivityParticipationMatrix" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <style type="text/css">
        .auto-style1 {
            height: 150px;
        }
    </style>
    <table style="margin-left:2%" width="90%">
        
        <tr><td colspan="2"><div class="CustomHr">.</div></td></tr>
        <tr> 
		<td colspan="2"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
         <tr><td>District
            </td><td><asp:DropDownList ID="cboDistrict" runat="server" AutoPostBack="true" CssClass="form-control">
            </asp:DropDownList></td></tr>
        <tr><td>Project
            </td><td><asp:DropDownList ID="cboProject" runat="server" AutoPostBack="true" CssClass="form-control">
            </asp:DropDownList></td></tr>
        <tr><td>&nbsp</td></tr>
        <tr><td class="auto-style1"></td>
            <td class="auto-style1">
                 <telerik:RadGrid ID="radBenListing" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="80%" PageSize="50" BorderStyle="None">
                     <ExportSettings ExportOnlyData="True" FileName="BeneficiaryProjectActivityParticipationMatrix">
                         <Excel Format="ExcelML" />
                     </ExportSettings>
        <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>
        <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                               <CommandItemSettings ShowExportToExcelButton="true" ShowExportToPdfButton="True" ShowAddNewRecordButton="false" ShowRefreshButton="false" ExportToPdfText="Export to Pdf"></CommandItemSettings>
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
        </MasterTableView>
        <FilterMenu EnableImageSprites="False">
        </FilterMenu>
    </telerik:RadGrid>
            </td>
        </tr>
        <tr>
            <td>&nbsp</td>
        </tr>
         <tr><td>&nbsp</td>
        <td>
            <asp:Button ID="cmdExportToExcel" runat="server" CssClass="btn btn-default" Text="Export to Excel" /></td>
    </tr>
    </table>  