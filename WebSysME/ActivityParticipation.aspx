<%@ Page Title="Activity Participation" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ActivityParticipation.aspx.vb" Inherits="WebSysME.ActivityParticipation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:60%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Activity Participation</h4></td> 
	</tr>
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
     <tr> 
		<td >&nbsp;</td> 
        	<td colspan="3">&nbsp;</td> 
	</tr> 
    <tr> 
		<td >From Date</td> 
        	<td ><telerik:RadDatePicker ID="radFromDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 
		<td >To Date</td> 
        	<td ><telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp
                <asp:Button ID="btnLoadActivities" runat="server" CssClass="btn btn-primary" Text ="Load the Project Activities" />
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>
    <tr><td></td>
        <td colspan="3">
            <telerik:RadGrid ID="radActivities" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="95%" AllowMultiRowSelection="True" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

                        <PagerStyle AlwaysVisible ="True" Position="Top"/>
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ObjectID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from the Distribution?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                           <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                                                    
                            <telerik:GridBoundColumn DataField="ObjectID" UniqueName="ObjectID" HeaderText="ObjectID" Display="false" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityID" FilterControlAltText="Filter ActivityID column" HeaderText="ActivityID" UniqueName="ActivityID">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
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
                            <telerik:GridBoundColumn DataField="Location" FilterControlAltText="Filter Location column" HeaderText="Location" UniqueName="Location">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Subject" FilterControlAltText="Filter Subject column" HeaderText="Purpose" UniqueName="Subject">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StartDate" FilterControlAltText="Filter StartDate column" HeaderText="StartDate" UniqueName="StartDate">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EndDate" FilterControlAltText="Filter EndDate column" HeaderText="EndDate" UniqueName="EndDate">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityStatus" FilterControlAltText="Filter ActivityStatus column" HeaderText="ActivityStatus" UniqueName="ActivityStatus">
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
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                        <Selecting AllowRowSelect="True" />
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>
      <tr><td>Participant Type</td><td><asp:DropDownList id="cboBeneficiaryType" runat="server" AutoPostBack="true" CssClass="form-control"></asp:DropDownList> </td></tr>
  <tr><td>&nbsp</td></tr>
    <tr>
        <td></td><td colspan="3">
             <asp:Button ID="btnShowTheNumbers" runat="server" CssClass="btn btn-primary"    Text  ="Show the Participant Numbers" />&nbsp;&nbsp;
             <asp:Button ID="btnShowTheLists" runat="server" CssClass="btn btn-primary"     Text="Show the Participant Lists" />
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>
    <tr>
        <td colspan="4" style="height: 24px"><b>Participation Numbers</b></td>
    </tr>
   <tr><td></td>
       <td colspan="3">
           <table>
                <tr><td>Total<td><asp:textbox id="txtTotal" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td></tr>
                    <tr><td></td></tr>
                    <tr><td>Male<td><asp:textbox id="txtMen" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                        <td>Female</td><td><asp:textbox id="txtWomen" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                        <td>Unspecified</td><td><asp:textbox id="txtUnSpecifiedSex" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                        <td>Total</td><td><asp:textbox id="txtTotalAdults" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td></tr>
               <tr><td></td></tr>
                    <tr><td>Boys</td><td><asp:textbox id="Textbox4" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                        <td>Girls</td><td><asp:textbox id="Textbox5" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                        <td>Unspecified</td><td><asp:textbox id="Textbox6" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>
                          <td>Total</td><td><asp:textbox id="Textbox7" runat="server" CssClass="form-control" Width="250px" Enabled="False"></asp:textbox></td>         
                    </tr>
           </table>
       </td>
   </tr>
    </table>
      </div>
</asp:Content>
