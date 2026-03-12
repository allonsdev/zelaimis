<%@ Page Title="Leave Applications List" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="LeaveApplicationsList.aspx.vb" Inherits="WebSysME.LeaveApplicationsList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    

      <div style="margin-left:2%">
        <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
     <table>
         <tr>
             <td style="height: 40px">  <h4>Leave Applications List</h4></td>
         </tr>
          <tr><td><div class="CustomHr">.</div></td></tr>
         <tr><td>
                <asp:Button ID="cmdNew" runat="server" CssClass="btn btn-default" Text="AddNew" Width="214px" />
             </td></tr>
        
         <tr><td>&nbsp</td></tr>
         <tr><td>
              <telerik:RadGrid ID="radContacts" runat="server" Height="80%"
                    CellPadding="0" Width="90%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="StaffID" UniqueName="StaffID" HeaderText="StaffID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>                            
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="LastName">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Position" UniqueName="Position" HeaderText="Functional Title">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TypeOfLeave" UniqueName="TypeOfLeave" HeaderText="TypeOfLeave" FilterControlAltText="Filter TypeOfLeave column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FromDate" UniqueName="FromDate" HeaderText="FromDate" FilterControlAltText="Filter FromDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ToDate" UniqueName="ToDate" HeaderText="ToDate" FilterControlAltText="Filter ToDate column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="ContactNumber" UniqueName="ContactNumber" HeaderText="ContactNumber" FilterControlAltText="Filter ContactNumber column"  >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ContactAddress" UniqueName="ContactAddress" HeaderText="ContactAddress" FilterControlAltText="Filter ContactAddress column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="RequestStatus" FilterControlAltText="Filter RequestStatus column" HeaderText="RequestStatus" UniqueName="RequestStatus">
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
