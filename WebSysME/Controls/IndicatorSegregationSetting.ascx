

<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="IndicatorSegregationSetting.ascx.vb" Inherits="WebSysME.IndicatorSegregationSetting" %>


<asp:Panel ID="pnlProjects" runat="server" Width="100%">
<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Indicator Segregation Setting</h4></td> 
	</tr>
     <tr>
        <td class="auto-style2" >Indicator</td> 
        	<td colspan="3" ><asp:dropdownlist id="cboIndicator" runat="server" AutoPostBack="true" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 
    
    </tr>
    <tr>
        <td></td><td>
        <telerik:RadGrid ID="radLabelValues" runat="server" AllowMultiRowSelection="True" CellPadding="0" GridLines="None" Height="100%" Width="80%">
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True" AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                <CommandItemSettings ExportToPdfText="Export to Pdf" />
                <Columns>
                    <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column" UniqueName="chkRowSelect">
                    </telerik:GridClientSelectColumn>
                    <telerik:GridTemplateColumn UniqueName="Delete">
                        <ItemTemplate>
                                                </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
                <RowIndicatorColumn>
                    <HeaderStyle Width="20px" />
                </RowIndicatorColumn>
                <ExpandCollapseColumn>
                    <HeaderStyle Width="20px" />
                </ExpandCollapseColumn>
                <EditFormSettings>
                    <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                    </EditColumn>
                </EditFormSettings>
            </MasterTableView>
            <FilterMenu EnableImageSprites="False">
            </FilterMenu>
        </telerik:RadGrid>
        </td>
    </tr>
</table>
</div>
</asp:Panel>