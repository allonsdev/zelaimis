<%@ Page Title="Household List" Language="vb" AutoEventWireup="false" CodeBehind="HouseholdList.aspx.vb" Inherits="WebSysME.HouseholdList" MasterPageFile="~/Site.Master"%>
<asp:Content ID="Content" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
    <table style="margin-left:2%;width:80%">
           <tr> 
		   <td colspan="4" class="PageTitle"><h4>Participants List</h4></td> 
	</tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       <tr>
           <td colspan="4">
               <table>
                    <tr>
            <td colspan="4">
                <asp:Label Text="FilterBy:" Font-Bold="true" ForeColor="#000066" ID="lblFilter" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td >
                District: 
            </td>
            <td >
                <asp:DropDownList ID="cboDistrict" runat="server" AutoPostBack="true" CssClass="form-control" Width="250px"></asp:DropDownList>
            </td>
            <td>&nbsp;&nbsp;&nbsp;&nbsp
                 Ward: 
            </td>
            <td>
               <asp:DropDownList ID="cboWard" runat="server" CssClass="form-control" Width="250px"></asp:DropDownList>
            </td>
            <td>
                <asp:Button runat="server" ID="cmdSearch" Text="Search" CssClass="btn btn-default"/>
            </td>
        </tr>
        <tr><td>&nbsp</td></tr>
        <tr><td>&nbsp</td>
            <td ><asp:Button runat="server" ID="cmdNew" Text="Add New" CssClass="btn btn-default"/>
            &nbsp;&nbsp;&nbsp <asp:Button runat="server" ID="cmdUpload" Text="Upload Participants" CssClass="btn btn-default"/></td>
        </tr>
               </table>
           </td>
       </tr>
        <tr><td>&nbsp<br /></td></tr>        
        <tr><td>&nbsp</td>
            <td colspan="3">
        <telerik:RadGrid ID="radBenListing" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District">
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Ward" FilterControlAltText="Filter Ward column" HeaderText="Ward" UniqueName="Ward">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
<%--                            <telerik:GridBoundColumn DataField="TertiaryInstitute" FilterControlAltText="Filter TertiaryInstitute column" HeaderText="TertiaryInstitute" UniqueName="TertiaryInstitute">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="School" FilterControlAltText="Filter School column" HeaderText="School" UniqueName="School">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridBoundColumn DataField="BeneficiaryID" UniqueName="BeneficiaryID" HeaderText="BeneficiaryID"
                                Display="false">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="MemberNo" UniqueName="MemberNo" HeaderText="MemberNo">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Suffix" UniqueName="Suffix" HeaderText="Suffix">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="Surname">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" UniqueName="Sex" HeaderText="Sex">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DateOfBirth" UniqueName="DateOfBirth" HeaderText="DateOfBirth">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" UniqueName="NationalIDNo" HeaderText="NationalIDNo">
                                <ColumnValidationSettings>
                                <ModelErrorMessage Text=""></ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DisabilityStatus" FilterControlAltText="Filter DisabilityStatus column" HeaderText="Disabled?" UniqueName="DisabilityStatus">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Disability" FilterControlAltText="Filter Disability column" HeaderText="Disability" UniqueName="Disability">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="MaritalStatus" UniqueName="MaritalStatus" HeaderText="MaritalStatus" Visible="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ContactNo" FilterControlAltText="Filter ContactNo column" HeaderText="Phone Number" UniqueName="ContactNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EmailAddress" FilterControlAltText="Filter EmailAddress column" HeaderText="Email Address" UniqueName="EmailAddress">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="Files" FilterControlAltText="Filter column1 column" HeaderText="Beneficiary Files" Text="Files" UniqueName="column1">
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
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

</asp:Content>