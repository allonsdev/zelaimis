<%@ Page Title="Staff Members List" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffMembersList.aspx.vb" Inherits="WebSysME.StaffMembersList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


      <div style="margin-left:2%">
        <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
     <table>
         <tr>
             <td>  <h4>Individual Contacts</h4></td>
         </tr>
          <tr><td><div class="CustomHr">.</div></td></tr>
         <tr><td>
                <asp:Button ID="cmdNew" runat="server" CssClass="btn btn-default" Text="AddNew" Width="214px" />
             </td></tr>
        
         <tr><td>&nbsp</td></tr>
         <tr><td>
              <telerik:RadGrid ID="radContacts" runat="server" GridLines="None" Height="80%"
                    CellPadding="0" Width="90%">
                    <MasterTableView AutoGenerateColumns="False" AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="StaffID" UniqueName="StaffID" HeaderText="StaffID"
                                Display="false">
                            </telerik:GridBoundColumn>                            
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="Organization" UniqueName="Organization" HeaderText="Organization"  >
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName"  >
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="LastName">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" UniqueName="Sex" HeaderText="Sex">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Position" UniqueName="Position" HeaderText="Functional Title">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ContactNo" UniqueName="Address" HeaderText="Phone">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EmailAddress" UniqueName="Email" HeaderText="Email">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Address" UniqueName="Office" HeaderText="Office">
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
             </td></tr>
         <tr><td>&nbsp</td></tr>
           <tr><td>&nbsp</td></tr>
     </table>      
    </div>

</asp:Content>
