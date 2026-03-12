<%@ Page Title="Indicators Count Summary" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndicatorsCountSummary.aspx.vb" Inherits="WebSysME.IndicatorsCountSummary" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
<div style="margin-left:2%">
<table width="95%">
    <tr>
        <td>
            <h3>Indicators Count Summary</h3>
        </td>
    </tr>
        <tr>
            <td>

                    <telerik:RadGrid ID="radIndicatorsCount" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="Project" UniqueName="Project" HeaderText="Project" FilterControlAltText="Filter Project column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="IndicatorType" UniqueName="IndicatorType" HeaderText="IndicatorType" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NumberOfIndicatorsAdded" UniqueName="NumberOfIndicatorsAdded" HeaderText="NumberOfIndicatorsAdded" FilterControlAltText="Filter NumberOfIndicatorsAdded column">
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                        <GroupingSettings CaseSensitive="False" />
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

            </td>
        </tr>
     <tr>
        <td><br />
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Indicator Listing"></asp:LinkButton>
        </td>
    </tr>
    </table>
    </div>
</asp:Content>
