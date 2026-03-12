<%@ Page Title="Distributions List" Language="vb" AutoEventWireup="false" CodeBehind="DistributionsList.aspx.vb" Inherits="WebSysME.DistributionsList" MasterPageFile="~/Site.Master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
     <div style="margin-left:2%">
    <h4>Distributions</h4>
    <br />
        <asp:Button ID="cmdNew" runat="server" Text="Add New" CssClass="btn btn-default"/>
   <table width="90%">
       <tr>
           <td>
                <telerik:RadGrid ID="radDistributions" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                             <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter View column" Text="View" UniqueName="View">
                             </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="DistributionID" Display="False" FilterControlAltText="Filter DistributionID column" HeaderText="DistributionID" UniqueName="DistributionID">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Organization" UniqueName="Organization" HeaderText="Organization" FilterControlAltText="Filter Organization column"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Activity" FilterControlAltText="Filter Activity column" HeaderText="Activity" UniqueName="Activity">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                             </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="DistributionType" UniqueName="DistributionType" HeaderText="DistributionType"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DistributionDate" UniqueName="DistributionDate" HeaderText="DistributionDate" FilterControlAltText="Filter DistributionDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Location" UniqueName="Location" HeaderText="Location" FilterControlAltText="Filter Location column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>                            
                             <telerik:GridBoundColumn FilterControlAltText="Filter Commodity column" HeaderText="Commodity" UniqueName="Commodity" DataField="Commodity">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn FilterControlAltText="Filter QuantityDistributed column" UniqueName="QuantityDistributed" DataField="QuantityDistributed" HeaderText="QuantityDistributed">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn FilterControlAltText="Filter Comments/Notes column" UniqueName="Comments/Notes" DataField="Comments/Notes" HeaderText="Comments/Notes">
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



