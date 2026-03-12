<%@ Page Title="Trans Requests Authourization" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TransRequestsAuthourization.aspx.vb" Inherits="WebSysME.TransRequestsAuthourization" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transport Request Authourization</h4></td> 
        <tr><td></td></tr> 
     <tr><td> <telerik:RadGrid ID="RadGrid1" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="requestID" UniqueName="requestID" HeaderText="requestID"
                                Display="false" FilterControlAltText="Filter requestID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn Display="True" HeaderText="" Text="Delete" UniqueName="Delete"
                                    CommandName="Delete" FilterControlAltText="Filter Delete column">
                               </telerik:GridButtonColumn> 
                            <telerik:GridBoundColumn DataField="RequestDate" UniqueName="RequestDate" HeaderText="Date of Request" FilterControlAltText="Filter RequestDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Requestor" UniqueName="Requestor" HeaderText="Requestor" FilterControlAltText="Filter Requestor column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Function" FilterControlAltText="Filter Function column" HeaderText="Function" UniqueName="Function">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Destination" FilterControlAltText="Filter Destination column" HeaderText="Destination" UniqueName="Destination">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Purpose" FilterControlAltText="Filter purpose column" HeaderText="Purpose of Trip" UniqueName="purpose">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DepartureDate" FilterControlAltText="Filter DepartureDate column" HeaderText="Date of Departure" UniqueName="DepartureDate">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridDropDownColumn FilterControlAltText="Filter column column" HeaderText="Approval Status" UniqueName="column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridDropDownColumn>
                            <telerik:GridDropDownColumn FilterControlAltText="Filter column2 column" HeaderText="Authourization Status" UniqueName="column2">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridDropDownColumn>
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
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid></td></tr>
</table>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
