<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVIndicatorInventory.aspx.vb" Inherits="WebSysME.PVIndicatorInventory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div style="margin-left:2%">
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table width="95%">
    <tr>
        <td>
            <h3>Indicator Listing</h3>
        </td>
    </tr>
    <tr>
        <td><div class="CustomHr"></div></td>
    </tr>
    <tr>
        <td>
            &nbsp
            		 
            </td>
    </tr>
    <tr>
        <td>            
                    <telerik:RadGrid ID="radIndicatorListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                     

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
                            <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="IndicatorType" FilterControlAltText="Filter column column" HeaderText="Test" UniqueName="column">
                                                            <ColumnValidationSettings>
                                                                <ModelErrorMessage Text="" />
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
                            <telerik:GridBoundColumn DataField="BaselineValue" UniqueName="BaselineValue" HeaderText="BaselineValue">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProgramTargetValue" UniqueName="ProgramTargetValue" HeaderText="ProgramTargetValue">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ResponsibleParty" UniqueName="ResponsibleParty" HeaderText="ResponsibleParty">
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
</table>
</div>
</asp:Content>
