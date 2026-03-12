<%@ Page Title="Project Activity Participants Upload" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectActivityParticipantsUpload.aspx.vb" Inherits="WebSysME.ProjectActivityParticipantsUpload" %>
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
     .DottedHr {
  border:none;
  border-top:1px dotted #aaaaaa;
  border-bottom: 1px solid #ffffff;
  height:1px;
  width:100%;
   } 
 </style>
 <table cellpadding="4" cellspacing="0" border="0" style="width:95%;margin-left:2%"> 
	<tr> 
		<td colspan="2"><h4>Activity Participants</h4></td> 
	</tr> 
         <tr><td colspan="4"><div class="CustomHr">.</div><br /></td></tr> 
<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
   
    <tr>
        <td>Project</td><td colspan="3">
        <asp:TextBox ID="txtProject" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr> 
		<td >Activity </td><td colspan="3">
        <asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control"></asp:dropdownlist></td> 
	</tr>
     <tr>
        <td>From Date</td><td>
         <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td> 
        <td>To Date</td><td>
         <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td>
    </tr>
    <tr>
        <td>Activity Site</td><td>
        <asp:TextBox ID="txtActivitySite" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
        <td>Activity Status</td><td>
        <asp:TextBox ID="txtActivityStatus" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    	 
	 <tr><td colspan="4"><div class="DottedHr">.</div><br /></td></tr> 
    <tr>
		<td colspan="4" ><b>Participants</b></td>
    </tr>
    <tr> 
		<td >Attendant Type </td><td> <asp:dropdownlist id="cboBeneficiaryType" runat="server" CssClass="form-control" AutoPostBack="true"  Width="400px"></asp:dropdownlist> </td> 
    </tr>

   </table>
    <br /><br />
    <table style="width: 95%; margin-left: 2%">
        <tr>
            <td>
                <b>Individuals Information Uploads Portal</b>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Panel ID="Panel1" Width="95%" runat="server" EnableViewState="False">
                    <asp:Label ID="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:Label></asp:Panel>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>Upload File:</td>
            <td>
                <asp:FileUpload runat="server" ID="fUpload" />
            </td>
        </tr>
        <tr><td>&nbsp</td>
            <td>
                <asp:Button runat="server" ID="btnUpload" Text="Preview" CssClass="btn btn-default" Width="254px" />
            </td>
        </tr>
    </table>
    <asp:Panel runat="server" ID="pnlRecords" Visible="false">
        <table style="width: 100%; margin-left: 2%">
            <tr>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td>Individuals</td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>
                    Project:
                </td>
                <td>
                    <asp:TextBox runat="server" ID="TextBox1" ReadOnly="True" CssClass="form-control"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <telerik:RadGrid ID="radIndividuals" runat="server" AllowMultiRowSelection="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="0" Height="80%" Width="100%">
                        <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="true" AllowPaging="True" AllowSorting="true" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced" TableLayout="Fixed">
                            <CommandItemSettings ShowAddNewRecordButton="false" ShowExportToExcelButton="true" ShowRefreshButton="false" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="RecordStatus" HeaderText="RecordStatus" UniqueName="RecordStatus">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="District" HeaderText="District" UniqueName="District">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="WardNumber" FilterControlAltText="Filter WardNumber column" HeaderText="WardNumber" UniqueName="WardNumber">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Village" FilterControlAltText="Filter Village column" HeaderText="Village" UniqueName="Village">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" HeaderText="FirstName" UniqueName="FirstName">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Surname" HeaderText="Surname" UniqueName="Surname">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="IDNumber" HeaderText="IDNumber" UniqueName="IDNumber">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Sex" FilterControlAltText="Filter Gender column" HeaderText="Sex" UniqueName="Gender">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="YOB" FilterControlAltText="Filter YOB column" HeaderText="YOB" UniqueName="YOB">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ContactNo" HeaderText="ContactNo" UniqueName="ContactNo">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="MaritalStatus" HeaderText="MaritalStatus" UniqueName="MaritalStatus">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="IsHHH" FilterControlAltText="Filter IsHHH column" HeaderText="IsHHH" UniqueName="IsHHH">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="HouseholdSize" FilterControlAltText="Filter HouseholdSize column" HeaderText="HouseholdSize" UniqueName="HouseholdSize">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LevelOfEducation" FilterControlAltText="Filter LevelOfEducation column" HeaderText="LevelOfEducation" UniqueName="LevelOfEducation">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="RoleInCommunity" FilterControlAltText="Filter RoleInCommunity column" HeaderText="RoleInCommunity" UniqueName="RoleInCommunity">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="GroupName" FilterControlAltText="Filter GroupName column" HeaderText="GroupName" UniqueName="GroupName">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="GroupType" FilterControlAltText="Filter GroupType column" HeaderText="GroupType" UniqueName="GroupType">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="PositionInGroup" FilterControlAltText="Filter PositionInGroup column" HeaderText="PositionInGroup" UniqueName="PositionInGroup">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                            </Columns>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px" />
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px" />
                            </ExpandCollapseColumn>
                            <EditFormSettings>
                                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                </EditColumn>
                            </EditFormSettings>
                            <PagerStyle AlwaysVisible="true" Position="Top" />
                        </MasterTableView>
                        <ExportSettings ExportOnlyData="true" HideStructureColumns="true" IgnorePaging="true" OpenInNewWindow="true">
                        </ExportSettings>
                        <ClientSettings EnablePostBackOnRowClick="true" Selecting-AllowRowSelect="true">
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                        <FilterMenu EnableImageSprites="False">
                        </FilterMenu>
                    </telerik:RadGrid>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:Button runat="server" ID="btnProcess" Text="Start Processing" CssClass="btn btn-default" />
                </td>
            </tr>
            <tr><td><div class="CustomHr">.</div></td></tr> 
           
        </table>
    </asp:Panel>
    <table style="width: 100%; margin-left: 2%">
        <tr><td colspan="4"><div class="DottedHr">.</div>
         <asp:TextBox ID="txtProjectID" runat="server" CssClass="form-control" Enabled="False" Width="100px" Visible="False"></asp:TextBox>
            <br /></td></tr> 
         <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Activities Details" Font-Bold="true"></asp:LinkButton>
        </td>
    </tr>
    </table>

</asp:Content>
