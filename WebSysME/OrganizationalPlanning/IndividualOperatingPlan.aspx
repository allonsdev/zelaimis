<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndividualOperatingPlan.aspx.vb" Inherits="WebSysME.IndividualOperatingPlan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
       <table style="margin-left:2%; width:80%" >
        <tr>
            <td colspan="4">
                <h4>Individual Operating Plan</h4>
            </td>
        </tr>
           <tr>
               <td colspan="4"><div class="CustomHr">.</div></td>
           </tr>
            <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
           <tr><td>&nbsp</td></tr>
         
           <tr><td style="height: 32px">Department</td><td style="height: 32px">
                   <asp:DropDownList ID="cboDepartment" runat="server"  Width="150px" CssClass="form-control" AutoPostBack="True" >
                      
                </asp:DropDownList>
               </td>
               <td>Programme/Project</td><td>
                   <asp:DropDownList ID="cboProgramme" runat="server"  Width="150px" CssClass="form-control" AutoPostBack="True" >
                      
                </asp:DropDownList>
               </td>
           </tr>
           <tr>               
              <td>From Date</td>
               <td><telerik:RadDatePicker ID="radFromDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
               <td>
                   To Date
               </td>
                <td>

                    <telerik:RadDatePicker ID="radToDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>

               </td>
           </tr>
         
           <tr>
               <td style="height: 22px">Description of Task/Process/Activity</td><td style="height: 22px"><asp:textbox id="txtTask" runat="server" CssClass="form-control" Width="250px" Height="63px" TextMode="MultiLine"></asp:textbox></td>
           <td>Activity Status</td><td>
                   <asp:DropDownList ID="cboActivityStatus" runat="server"  Width="150px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td>           
           </tr>          
        
           <tr><td>Comments</td><td><asp:textbox id="txtComments" runat="server" CssClass="form-control" Width="250px" Height="63px" TextMode="MultiLine"></asp:textbox></td></tr>
           <tr><td style="height: 32px">Related Departmental Plan Activity</td><td colspan="3">
                   <asp:DropDownList ID="cboDepartmentalActivity" runat="server"  Width="500px" CssClass="form-control" >
                      
                </asp:DropDownList>
               </td>
           </tr>           
            <tr>
               <td style="height: 32px">Related Programme Plan Activity</td><td colspan="3">
                   <asp:DropDownList ID="cboRelatedAnnualPlanActivity" runat="server"  Width="500px" CssClass="form-control" >                      
                </asp:DropDownList>
               </td>
           </tr>
           <tr>
               <td style="height: 22px">
                   </td>
           </tr>
           <tr><td style="height: 38px"></td><td style="height: 38px">
             <asp:Button ID="cmdSave" runat="server" CssClass="btn btn-primary"    Text  ="Save" Width="208px" /></td></tr>
            <tr><td></td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td><td colspan="3">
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
                            <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department" FilterControlAltText="Filter Department column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Project" UniqueName="Project" HeaderText="Project" FilterControlAltText="Filter Project column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name" FilterControlAltText="Filter Name  column">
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
                            <telerik:GridBoundColumn DataField="descriptionOfTask" FilterControlAltText="Filter descriptionOfTask column" HeaderText="Task" UniqueName="descriptionOfTask">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ActivityStatus" FilterControlAltText="Filter ActivityStatus column" HeaderText="Status" UniqueName="ActivityStatus">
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
                </td></tr>
           <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
            <tr><td>&nbsp</td></tr>
           </table>
</asp:Content>
