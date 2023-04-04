<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="PVActivityParticipantsUploadControl.ascx.vb" Inherits="WebSysME.PVActivityParticipantsUploadControl" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<div>
 <table cellpadding="4" cellspacing="0" border="0" style="width:95%;margin-left:2%"> 
	<tr> 
		<td colspan="2"><h4>Activity Participants</h4></td> 
	</tr> 
         <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
    <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 	
    <tr> 
		<td >Object/Attendant/Participant Type </td><td> <asp:dropdownlist id="cboBeneficiaryType" runat="server" CssClass="form-control" AutoPostBack="true"  Width="400px"></asp:dropdownlist> </td> 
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
                <asp:Button runat="server" ID="btnUpload" Text="Upload" CssClass="btn btn-default" />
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
                <td colspan="2">
                    <telerik:RadGrid ID="radIndividuals" runat="server" Height="80%"
                        CellPadding="0" Width="100%" AllowMultiRowSelection="True" AllowSorting="True" AutoGenerateColumns="False" >
                        <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                            AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" CommandItemDisplay="Top">
                            <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
                            <Columns>
                                <telerik:GridBoundColumn DataField="District" UniqueName="District" HeaderText="District">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="WardNumber" UniqueName="WardNumber" HeaderText="WardNumber" FilterControlAltText="Filter WardNumber column">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Village" UniqueName="Village" HeaderText="Village" FilterControlAltText="Filter Village column">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="Surname">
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
                                <telerik:GridBoundColumn DataField="Gender" HeaderText="Gender" UniqueName="Gender" FilterControlAltText="Filter Gender column">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="DateOfBirth" UniqueName="DOB" HeaderText="DateOfBirth">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ContactNo" UniqueName="ContactNo" HeaderText="ContactNo">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="MaritalStatus" UniqueName="MaritalStatus" HeaderText="MaritalStatus">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="RecordStatus" UniqueName="RecordStatus" HeaderText="RecordStatus">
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
                            <PagerStyle Position="Top" AlwaysVisible="true" />

                        </MasterTableView>
                        <ExportSettings
                            HideStructureColumns="true"
                            ExportOnlyData="true"
                            IgnorePaging="true"
                            OpenInNewWindow="true">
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
           <tr><td>&nbsp</td></tr>
        </table>
    </asp:Panel>
  </div>