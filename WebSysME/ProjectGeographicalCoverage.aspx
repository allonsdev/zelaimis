<%@ Page Title="Project Geographical Coverage" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectGeographicalCoverage.aspx.vb" Inherits="WebSysME.ProjectGeographicalCoverage" %>
<%@ Register Src="~/Controls/ProjectSites.ascx" TagPrefix="uc1" TagName="ProjectSites" %>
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
    <div style="margin-left:2%">
    <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Project Geographical Coverage</h4></td> 
	</tr>
         <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       
        <tr>
            <td>Project Name</td><td colspan="3"><asp:textbox id="txtProjectName" runat="server"  CssClass="form-control" Width="700px" Enabled="False"></asp:textbox> </td>
        </tr>
        <tr>
            <td>Project Code</td><td><asp:textbox id="txtProjectCode" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td><td>Acronym</td><td><asp:textbox id="txtAcronym" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td>
        </tr>
        <tr>
            <td style="height: 55px">Start Date</td><td style="height: 55px"><asp:textbox id="txtStartDate" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td><td style="height: 55px">End Date</td><td style="height: 55px"><asp:textbox id="txtEndDate" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td>
        </tr>

        <tr><td colspan="4"><asp:textbox id="txtProjectId" runat="server"  CssClass="form-control" Visible="False" Enabled="False"></asp:textbox> <asp:textbox id="txtCountryId" runat="server"  CssClass="form-control" Visible="False" Enabled="False"></asp:textbox> <asp:textbox id="txtCountry" runat="server"  CssClass="form-control" Enabled="False" Visible="False"></asp:textbox> </td></tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	 </tr> 
        <tr><td></td></tr>
  <tr> 
		<td colspan="4" class="PageTitle"><h4>Geographical Coverage</h4></td> 
	</tr> 
    <tr> <td>&nbsp</td>
		<td colspan="3" style="text-align:center" class="auto-style1"><center>
            <asp:RadioButtonList runat="server" ID="rbLstSaveOption" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true">
                <asp:ListItem Text="Countries" Value="Country">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Provinces" Value="Province">&nbsp;&nbsp;&nbsp;</asp:ListItem>
                <asp:ListItem Text="Districts" Value="District">&nbsp;&nbsp;&nbsp;</asp:ListItem>    
                 <asp:ListItem Text="Wards" Value="Ward">&nbsp;&nbsp;&nbsp;</asp:ListItem>  
                 <asp:ListItem Text="ProjectSites" Value="ProjectSites">&nbsp;&nbsp;&nbsp;</asp:ListItem>                          
            </asp:RadioButtonList></center>
		</td>
	</tr> 
        <tr><td>&nbsp</td>
        <td colspan="3">  <center>   Show Selected Locations Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
            </center>
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>

        <tr><td></td>
            <td colspan="3">
            <telerik:RadGrid ID="radCountries" runat="server" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%" AutoGenerateColumns="False">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "CountryID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Selection?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="CountryID" FilterControlAltText="Filter CountryID column" HeaderText="CountryID" UniqueName="CountryID">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CountryName" FilterControlAltText="Filter CountryName column" HeaderText="CountryName" UniqueName="CountryName">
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
         <tr><td></td>
            <td colspan="3">
            <telerik:RadGrid ID="radProvinces" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ProvinceID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Selection?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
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
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
         <tr><td></td>
            <td colspan="3">
            <telerik:RadGrid ID="radDistricts" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "DistrictID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Selection?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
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
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
         <tr><td></td>
            <td colspan="3">
            <telerik:RadGrid ID="radWards" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                             <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "WardID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Selection?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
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
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
         <tr><td>&nbsp</td><td> 
            		<asp:button id="cmdSaveGeoCoverage" runat="server" Text="Save" CssClass="btn btn-default" Width="75px" Visible="False"></asp:button> </td></tr>
    <tr>
        <td colspan="4">
            <uc1:ProjectSites runat="server" ID="ProjectSites" visible="false"/>
        </td>
    </tr>
        <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Projects Listing"></asp:LinkButton>
        </td>
    </tr>
    </table>
</div>

</asp:Content>
