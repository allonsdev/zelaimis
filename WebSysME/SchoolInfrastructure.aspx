<%@ Page Title="School Infrastructure" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolInfrastructure.aspx.vb" Inherits="WebSysME.SchoolInfrastructure" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-left:2%">
      <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>School Infrastructure</h4><br /></td> 
	</tr>
    <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr>
        <td><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td>
    </tr>
	<tr>
        <td><h4>Infrastructure Details</h4></td>
    </tr>

    <tr><td>Category</td><td><asp:dropdownlist id="cboCategory" runat="server" CssClass="form-control" AutoPostBack="true" >
        </asp:dropdownlist> <asp:textbox id="txtInfraID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox> </td></tr>
    <tr><td style="height: 42px">Description</td><td colspan="3" style="height: 42px"><asp:textbox id="txtDesc" runat="server" CssClass="form-control" TextMode="MultiLine" ></asp:textbox></td></tr>
    <tr><td>State/Status/Comment</td><td colspan="3"><asp:textbox id="txtStatus" runat="server" CssClass="form-control" Width="229px" TextMode="MultiLine" ></asp:textbox></td></tr>
    <tr><td>Status Date</td><td><telerik:RadDatePicker ID="radStatusDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td></tr>

     <tr>
        <td>&nbsp;</td>
        <td>
            &nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
    </tr>

    <tr><td>&nbsp</td><td>  <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-detault"></asp:button>   &nbsp;&nbsp;&nbsp       		 
        <asp:button id="cmdClear" runat="server" Text="Clear/Cancel" CssClass="btn btn-detault"></asp:button>          		 
     </td></tr>
    <tr> 
		<td colspan="4"><br /> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr><td></td><td colspan="3">

                <telerik:RadGrid ID="radSchoolListing" runat="server" Height="80%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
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
                        <Columns>
                            <telerik:GridButtonColumn CommandName="View" FilterControlAltText="Filter column column" HeaderText="Edit Details" Text="View" UniqueName="column">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="SchoolInfrastructureId" FilterControlAltText="Filter SchoolInfrastructureId column" HeaderText="InfrastructureId" UniqueName="SchoolInfrastructureId">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="category" FilterControlAltText="Filter category column" HeaderText="Category" UniqueName="category">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Description" UniqueName="Description">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Status" FilterControlAltText="Filter Status column" HeaderText="Status" UniqueName="Status">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="statusDate" FilterControlAltText="Filter statusDate column" HeaderText="StatusDate" UniqueName="statusDate">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="LinkedFiles" FilterControlAltText="Filter LinkedFiles column" HeaderText="Linked Files" Text="Linked Files" UniqueName="LinkedFiles">
                            </telerik:GridButtonColumn>
                        </Columns>
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td></tr>
           <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to School Details"></asp:LinkButton>
        </td>
    </tr>
    </table>
    </div>


</asp:Content>
