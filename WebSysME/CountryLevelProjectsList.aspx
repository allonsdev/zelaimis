<%@ Page Title="Country Level Projects List" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CountryLevelProjectsList.aspx.vb" Inherits="WebSysME.CountryLevelProjectsList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="padding-left:2%">
        <table cellpadding="0" cellspacing="0" border="0" style="width:90%">
            <tr>
        <td>
            <h4>Country Project Listing</h4>
        <asp:Button runat="server" ID="cmdNew" Text="Add New" CssClass="btn btn-default"/><br />
        </td>
    </tr>
        <tr>
            <td>
             <telerik:RadGrid ID="radIndicatorListing" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False" PageSize="20">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="View" UniqueName="ProjectID"
                                    CommandName="ViewCPrjDetails">
                               </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="countryProjectId" UniqueName="countryProjectId" HeaderText="countryProjectId"
                                Display="false" FilterControlAltText="Filter countryProjectId column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CountryName" FilterControlAltText="Filter CountryName column" HeaderText="CountryName" UniqueName="CountryName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CountryProjectName" FilterControlAltText="Filter CountryProjectName column" HeaderText="CountryProjectName" UniqueName="CountryProjectName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProjectManager" FilterControlAltText="Filter ProjectManager column" HeaderText="ProjectManager" UniqueName="ProjectManager">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StartDate" UniqueName="StartDate" HeaderText="StartDate" FilterControlAltText="Filter StartDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EndDate" UniqueName="EndDate" HeaderText="EndDate" FilterControlAltText="Filter EndDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalDirectBeneficiaries" UniqueName="TotalDirectBeneficiaries" HeaderText="TotalDirectBeneficiaries" FilterControlAltText="Filter TotalDirectBeneficiaries column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalMales" UniqueName="TotalMales" HeaderText="TotalMales" FilterControlAltText="Filter TotalMales column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalFemales" FilterControlAltText="Filter TotalFemales column" HeaderText="TotalFemales" UniqueName="TotalFemales">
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
