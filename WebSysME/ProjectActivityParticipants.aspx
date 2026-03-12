<%@ Page Title="Project Activity Participants" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectActivityParticipants.aspx.vb" Inherits="WebSysME.ProjectActivityParticipants" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
     <table style="margin-left:2%;width:80%">
          <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Activities Details"></asp:LinkButton>
        </td>
    </tr>
        <tr>
            <td colspan="4">
                <h4>Project Activity Participants List</h4><br />
            </td> 
        </tr>
         <tr><td colspan="4" class="CustomHr">.</td></tr>
        <tr> 
		<td colspan="4">
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr>     
    <tr>
        <td>Organization</td><td >
        <asp:TextBox ID="txtOrganization" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
         <td>Country</td><td> 
        <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>Project</td><td colspan="3">
        <asp:TextBox ID="txtProject" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr> 
		<td >Activity </td><td colspan="3"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Enabled="False"></asp:dropdownlist></td> 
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
    	 
	<tr><td><br /></td></tr>
    <tr>
		<td colspan="4" ><br /><br /><b>Participants</b></td>
    </tr>
         <tr><td>&nbsp</td></tr>
        <tr><td>&nbsp</td><td colspan="3">
                <telerik:RadGrid ID="radParticipants" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="Firstname" FilterControlAltText="Filter Firstname column" HeaderText="Firstname" UniqueName="Firstname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" FilterControlAltText="Filter Surname column" HeaderText="Surname" UniqueName="Surname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" FilterControlAltText="Filter Sex column" HeaderText="Sex" UniqueName="Sex">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ContactNo" FilterControlAltText="Filter ContactNo column" HeaderText="ContactNo" UniqueName="ContactNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" FilterControlAltText="Filter NationalIDNo column" HeaderText="NationalIDNo" UniqueName="NationalIDNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <PagerStyle AlwaysVisible="true" />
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
                        <PagerStyle Position="TopAndBottom" />
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td></tr>
         <tr><td></td><td>
             <asp:Button ID="cmdExportToExcel" runat="server" CssClass="btn btn-default" Text="Export to Excel" />
             </td></tr>
    </table>
</asp:Content>
