<%@ Page Title="Countries & Projects Data Access Permissions" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CountriesAndProjectsDataAccessPermissions.aspx.vb" Inherits="WebSysME.CountriesAndProjectsDataAccessPermissions" MaintainScrollPositionOnPostback="true" %>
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
         </style>
    <div style="margin-left:2%">
     <table cellpadding="2" cellspacing="2" border="0" >
        <tr> 
		<td colspan="4" class="PageTitle"><h4>User Access to Data for Countries and Projects</h4></td> 
	   </tr>
          <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
        <tr><td>&nbsp</td>
            <td colspan="2"><asp:label id="lblSelectedUser" Width="100%" runat="server" CssClass="Error" EnableViewState="False" Font-Bold="True" Font-Size="Larger"></asp:label><td>
        </tr> 
         <tr>
             <td><b>Users</b></td>
             <td><b></b></td>
             <td><b>Projects</b></td>
             <td><b>Organizations</b></td>
         </tr>
        <tr>
          <td style="vertical-align:top">            
              <%--<dw:ListboxWithViewState ID="lstAvailableOptions" SelectionMode="Multiple" DataValueField="GroupID" DataTextField="Name"
                Rows="7" Width="100%" runat="server" CssClass="form-control">
            </dw:ListboxWithViewState>--%>
              <asp:ListBox ID="lstUsers" runat="server" SelectionMode="Single" DataValueField="UserID" DataTextField="UserName" Width="290px" Height="300px" AutoPostBack="True">
              </asp:ListBox>
          </td><td style="vertical-align:top">
           <telerik:RadGrid ID="gwCountries" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="290px" PageSize="20" AutoGenerateColumns="False" Visible ="false" >
                <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <CommandItemSettings ExportToPdfText="Export to Pdf" />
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

                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter Select column" HeaderText="Select" UniqueName="Select">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="CountryID" FilterControlAltText="Filter CountryID column" HeaderText="CountryID" UniqueName="CountryID">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Country" FilterControlAltText="Filter Country column" HeaderText="Country" UniqueName="Country">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <ClientSettings Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
                        </td>
            <td style="vertical-align:top">
            <telerik:RadGrid ID="gwProjects" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="450px" PageSize="20" AutoGenerateColumns="False">
                <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <CommandItemSettings ExportToPdfText="Export to Pdf" />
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

                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter Select column" HeaderText="Select" UniqueName="Select">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="ID" FilterControlAltText="Filter ID column" HeaderText="ID" UniqueName="ID">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
                        </td>

            <td style="vertical-align:top">
            <telerik:RadGrid ID="gwOrganizations" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="450px" PageSize="20" AutoGenerateColumns="False">
                <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <CommandItemSettings ExportToPdfText="Export to Pdf" />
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

                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter Select column" HeaderText="Select" UniqueName="Select">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="ID" FilterControlAltText="Filter ID column" HeaderText="ID" UniqueName="ID">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Organization" FilterControlAltText="Filter Organization column" HeaderText="Organization" UniqueName="Organization">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <ClientSettings Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
            </td>
        </tr>

        <tr><td></td>
            <td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> </td>
        </tr>
          <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
    </table>
        </div>
</asp:Content>
