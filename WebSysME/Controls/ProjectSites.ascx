<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectSites.ascx.vb" Inherits="WebSysME.ProjectSites" %>

<div>
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table cellpadding="3" cellspacing="0" border="0" style="width:70%;margin-left:2%"> 
  	<tr> 
		<td colspan="4" class="PageTitle"><h4>Project Sites</h4></td> 
	</tr> 
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>     
    <tr><td><br /></td></tr>
    <tr><td colspan="4" style="align-content:center">
    <telerik:RadMap RenderMode="Lightweight" runat="server" ID="radMapPointObjects" Zoom="7" Width="1200" Height="800">
    <CenterSettings Latitude="-19" Longitude="29" />
    <DataBindings>
        <LayerBinding
            DataTypeField="type"
            DataUrlTemplateField="urlTemplate"
            DataAttributionField="attribution"
            DataSubdomainsField="subdomains"
           
            DataOpacityField="opacity" />
        <MarkerBinding
            DataShapeField="shape"
            DataTitleField="title"
            DataLocationLatitudeField="locationLatitude"
            DataLocationLongitudeField="locationLongitude"
            DataTooltipTemplateField="tooltipTemplate" />
    </DataBindings>
    </telerik:RadMap>
    </td></tr>
    <tr>
        
        <td>..</td>
    </tr>
    <tr><td colspan="4">
        <table>
            
    <tr><td style="text-align:center" colspan="4"><asp:RadioButton ID="radButnNewSite" runat="server" Text="New Site" Visible="False" />  <asp:RadioButton ID="radButtonExistingSite" runat="server" Text="Existing Site" Visible="False" />      </td></tr>

    <tr><td>&nbsp</td></tr>

    <tr><td>Site Type</td><td>Site Name</td><td>Longitude</td><td>Latitude</td><td></td></tr>
    <tr><td class="auto-style2"><asp:dropdownlist id="cboSiteTypes" runat="server" CssClass="form-control" Width="140px">
        <asp:ListItem>N/A</asp:ListItem>
        </asp:dropdownlist> </td><td><asp:textbox id="txtSiteName" runat="server" CssClass="form-control" Width="402px"></asp:textbox><asp:dropdownlist id="cboSitesByType" runat="server" CssClass="form-control" AutoPostBack="true" Width="140px" Visible="False"></asp:dropdownlist> </td><td class="auto-style2"><asp:textbox id="txtLongitude" runat="server" CssClass="form-control"></asp:textbox> </td><td class="auto-style2"><asp:textbox id="txtLatitude" runat="server" CssClass="form-control"></asp:textbox> </td><td class="auto-style2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="85px"></asp:button> 
            </td><td>
        <asp:button id="cmdClear" runat="server" Text="Clear" CssClass="btn btn-default" Width="87px"></asp:button>
                    </td></tr>
        </table>
        </td></tr>
    <tr>
        <td colspan="4">
            <telerik:RadGrid ID="radProjectSites" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="90%" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="SiteID" UniqueName="SiteID" HeaderText="SiteID" Display="false" FilterControlAltText="Filter SiteID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="SiteType" UniqueName="SiteType" HeaderText="SiteType" FilterControlAltText="Filter SiteType column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="SiteName" UniqueName="SiteName" HeaderText="SiteName" FilterControlAltText="Filter SiteName column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Longitude" UniqueName="Longitude" HeaderText="Longitude" FilterControlAltText="Filter Longitude column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Latitude" UniqueName="Latitude" HeaderText="Latitude" FilterControlAltText="Filter Latitude column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>     
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Delete" UniqueName="Delete"
                                CommandName="cmdDelete" FilterControlAltText="Filter Delete column">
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

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
    </table>
</div>

