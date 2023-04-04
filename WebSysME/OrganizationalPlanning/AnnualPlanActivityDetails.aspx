<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="AnnualPlanActivityDetails.aspx.vb" Inherits="WebSysME.AnnualPlanActivityDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
       <table style="margin-left:2%">
        <tr>
            <td colspan="6">
                <h4>Annual Plan Activity Details</h4>
            </td>
        </tr>
           <tr>
               <td colspan="6"><div class="CustomHr">.</div></td>
           </tr>
            <tr> 
		<td colspan="6"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
            <tr>
               <td>Year</td>
               
                <td>
                    Activity
                </td>
                <td>
                    From Month
                </td>
                <td>
                    To Month
                </td>
                <td>
                    Activity Status
                </td>
                <td>
                    Comments
                </td>
           </tr>
           <tr>
               <td style="vertical-align:top; height: 79px;">
                   <asp:DropDownList ID="cboYear" runat="server" Width="100px"  CssClass="form-control">
                </asp:DropDownList>
               </td>
                 <td  style="vertical-align:top; height: 79px;">
                   <asp:DropDownList ID="cboActivity" runat="server" Width="350px" CssClass="form-control" >
                </asp:DropDownList>
               </td>
                 <td  style="vertical-align:top; height: 79px;">
                   <asp:DropDownList ID="cboFromMonth" runat="server"  Width="150px" CssClass="form-control" >
                       <asp:ListItem Value="1">January</asp:ListItem>
                       <asp:ListItem Value="2">February</asp:ListItem>
                       <asp:ListItem Value="3">March</asp:ListItem>
                       <asp:ListItem Value="4">April</asp:ListItem>
                       <asp:ListItem Value="5">March</asp:ListItem>
                       <asp:ListItem Value="6">June</asp:ListItem>
                       <asp:ListItem Value="7">July</asp:ListItem>
                       <asp:ListItem Value="8">August</asp:ListItem>
                       <asp:ListItem Value="9">September</asp:ListItem>
                       <asp:ListItem Value="10">October</asp:ListItem>
                       <asp:ListItem Value="11">November</asp:ListItem>
                       <asp:ListItem Value="12">December</asp:ListItem>
                </asp:DropDownList>
               </td>
                 <td  style="vertical-align:top; height: 79px;">
                   <asp:DropDownList ID="cboToMonth" runat="server" Width="150px" CssClass="form-control" >
                         <asp:ListItem Value="1">January</asp:ListItem>
                       <asp:ListItem Value="2">February</asp:ListItem>
                       <asp:ListItem Value="3">March</asp:ListItem>
                       <asp:ListItem Value="4">April</asp:ListItem>
                       <asp:ListItem Value="5">March</asp:ListItem>
                       <asp:ListItem Value="6">June</asp:ListItem>
                       <asp:ListItem Value="7">July</asp:ListItem>
                       <asp:ListItem Value="8">August</asp:ListItem>
                       <asp:ListItem Value="9">September</asp:ListItem>
                       <asp:ListItem Value="10">October</asp:ListItem>
                       <asp:ListItem Value="11">November</asp:ListItem>
                       <asp:ListItem Value="12">December</asp:ListItem>
                </asp:DropDownList>
               </td>
                 <td  style="vertical-align:top; height: 79px;">
                   <asp:DropDownList ID="cboActivityStatus" runat="server" Width="250px" CssClass="form-control" >
                </asp:DropDownList>
               </td>
               <td style="height: 79px; vertical-align:top"><asp:textbox id="txtComments" runat="server" CssClass="form-control" Width="250px" Height="63px" TextMode="MultiLine"></asp:textbox></td>
           </tr>
        
           <tr><td colspan="6">
             <asp:Button ID="cmdSave" runat="server" CssClass="btn btn-primary"    Text  ="Save" Width="208px" /></td></tr>
          <tr><td>&nbsp</td></tr>
            <tr>
               <td colspan="6">
                <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
                        <Columns>
                            <telerik:GridBoundColumn DataField="EntryID" UniqueName="EntryID" HeaderText="EntryID"
                                Display="false" FilterControlAltText="Filter EntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year" FilterControlAltText="Filter Year column">
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Activity" UniqueName="Activity" HeaderText="Activity" FilterControlAltText="Filter Activity column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FromMonth" UniqueName="FromMonth" HeaderText="FromMonth" FilterControlAltText="Filter FromMonth column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ToMonth" UniqueName="ToMonth" HeaderText="ToMonth" FilterControlAltText="Filter ToMonth column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityStatus" UniqueName="ActivityStatus" HeaderText="ActivityStatus" FilterControlAltText="Filter ActivityStatus column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Comments" UniqueName="Comments" HeaderText="Comments" FilterControlAltText="Filter Comments column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Delete" UniqueName="Delete"
                                CommandName="cmdDelete" FilterControlAltText="Filter Delete column">
                            </telerik:GridButtonColumn>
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
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                </td>
           </tr>
           <tr><td>&nbsp</td></tr>
      </table>

</asp:Content>
