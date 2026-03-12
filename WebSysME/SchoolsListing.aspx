<%@ Page Title="Schools Listing" Language="vb" AutoEventWireup="false" CodeBehind="SchoolsListing.aspx.vb" Inherits="WebSysME.SchoolsListing" MasterPageFile="~/Site.Master"%>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <div style="margin-left:2%">
    <h4>Schools List</h4>
         &nbsp;&nbsp; 
        
        <%--<asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="Images/Excel_ExcelML.png"  AlternateText="ExcelML" />--%>
    <br />

  <table>
      <tr><td>Filter by Project</td><td> <asp:DropDownList ID="cboProjects" runat="server" CssClass="form-control" Width="400px" AutoPostBack="True">
      </asp:DropDownList>
      </td></tr>
      <tr><td>&nbsp</td></tr>
      <tr> <td>&nbsp;</td>
      
      <td><asp:Button ID="cmdNew" runat="server" CssClass="btn btn-default" Text="AddNew" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="cmdExportToExcel" runat="server" CssClass="btn btn-default" Text="Export List to Excel" /></td><td>&nbsp;</td>
         </tr>

  </table>
    <telerik:RadGrid ID="radSchoolListing" runat="server" Height="80%" 
                    CellPadding="0" Width="95%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="SchoolID" UniqueName="SchoolID" HeaderText="SchoolID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="CountryName" FilterControlAltText="Filter CountryName column" HeaderText="CountryName" UniqueName="CountryName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Province" FilterControlAltText="Filter Province column" HeaderText="Province" UniqueName="Province">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="SchoolType" UniqueName="SchoolType" HeaderText="SchoolType">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn> 
                             <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StaffCompliment" UniqueName="StaffCompliment" HeaderText="StaffCompliment">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NoOfMaleStudents" UniqueName="NoOfMaleStudents" HeaderText="NoOfMaleStudents">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NoOfFemaleStudents" UniqueName="NoOfFemaleStudents" HeaderText="NoOfFemaleStudents">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalEnrollment" UniqueName="TotalEnrollment" HeaderText="TotalEnrollment">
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
                </telerik:RadGrid><br />
    </div>
</asp:Content>

