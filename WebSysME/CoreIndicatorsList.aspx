<%@ Page Title="Core Indicators List" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CoreIndicatorsList.aspx.vb" Inherits="WebSysME.CoreIndicatorsList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-left:2%">
<table width="95%">
    <tr>
        <td>
            <h3>Core Indicators Listing</h3>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td>
        <asp:Button runat="server" ID="cmdNew" Text="Add New" CssClass="btn btn-default"/></td>
    </tr>
    <tr>
        <td>
             <telerik:RadGrid ID="radIndicatorListing" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False" PageSize="20">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="View" UniqueName="ProjectID"
                                    CommandName="ViewIndicatorDetails">
                               </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="IndicatorID" UniqueName="IndicatorID" HeaderText="IndicatorID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="IndicatorType" FilterControlAltText="Filter IndicatorType column" HeaderText="Indicator Type" UniqueName="IndicatorType">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter column column" HeaderText="Description" UniqueName="column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="BaselineValue" UniqueName="BaselineValue" HeaderText="BaselineValue">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProgramTargetValue" UniqueName="ProgramTargetValue" HeaderText="TargetValue">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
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
                    <ClientSettings>
                         <ClientEvents OnRowContextMenu="RowContextMenu"></ClientEvents>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
</table>
</div>
</asp:Content>
