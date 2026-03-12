<%@ Page Title="Indicator Tracking Listing" Language="vb" AutoEventWireup="false" CodeBehind="IndicatorTrackingListing.aspx.vb" Inherits="WebSysME.IndicatorTrackingListing" MasterPageFile="~/Site.Master"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="margin-left:2%">
       <table width="95%">
            <tr>
                <td><h4>Indicator Tracking</h4></td>
            </tr>
           <tr><td><div class="CustomHr">.</div></td></tr>
            <tr><td><asp:Button ID="cmdNew" runat="server" CssClass="btn btn-default" Text="AddNew" Width="180px" /> <br /><br />
                </td></tr>
            <tr>
                <td>
                    <telerik:RadGrid ID="radFileListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="IndicatorTrackingID" UniqueName="IndicatorTrackingID" HeaderText="IndicatorTrackingID"
                                Display="false">
                    <ColumnValidationSettings>
                    <ModelErrorMessage Text=""></ModelErrorMessage>
                    </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="IndicatorType" UniqueName="IndicatorType2" HeaderText="IndicatorType2" FilterControlAltText="Filter IndicatorType2 column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="IndicatorType" FilterControlAltText="Filter IndicatorType column" HeaderText="Test" UniqueName="IndicatorType">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Definition" UniqueName="Definition" HeaderText="Definition">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Target" UniqueName="Target" HeaderText="Target">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Achievement" UniqueName="Achievement" HeaderText="Achievement">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="%Achievement" FilterControlAltText="Filter column column" HeaderText="%Achievement" UniqueName="column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Comments" UniqueName="Comments" HeaderText="Comments">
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



