<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ActivityParticipantsCapturing.ascx.vb" Inherits="WebSysME.ActivityParticipantsCapturing" %>
<style type="text/css">
    .auto-style1 {
        width: 460px;
    }
    .auto-style2 {
        width: 373px;
    }
</style>
<asp:Panel runat="server" ID="pnlRecords">
        <table style="width: 100%; margin-left: 2%">     

            <tr>
                <td><strong>Individual Participants</strong></td>
            </tr>
            <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="90%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>  
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                   <table>
                       <tr>
                           <td>District</td><td class="auto-style2">
                           <asp:DropDownList ID="cboDistrict" runat="server" CssClass="form-control" Width="320px" AutoPostBack="True">
                           </asp:DropDownList>
                           </td><td>Ward</td><td>
                           <asp:DropDownList ID="cboWard" runat="server" CssClass="form-control" Width="320px">
                           </asp:DropDownList>
                           </td>
                       </tr>
                       <tr>
                           <td>Firstname</td><td class="auto-style2">
                           <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                           </td><td>Surname</td><td>
                           <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                           </td>
                       </tr>
                       <tr>
                           <td>Gender</td><td class="auto-style2">
                           <asp:DropDownList ID="cboGender" runat="server" CssClass="form-control" Width="320px">
                               <asp:ListItem>--Select--</asp:ListItem>
                               <asp:ListItem Value="M">Male</asp:ListItem>
                               <asp:ListItem Value="F">Female</asp:ListItem>
                           </asp:DropDownList>
                           </td><td>Year of Birth</td><td>
                           <asp:DropDownList ID="cboYearOfBirth" runat="server" CssClass="form-control" Width="200px">
                           </asp:DropDownList>
                           </td>
                       </tr>
                       <tr>
                           <td>National ID No.</td><td>
                           <asp:TextBox ID="txtNationalIDNo" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                           </td>
                           
                                           <td >Age Category</td> 
        	<td ><asp:DropDownList id="cboAgeCategory" runat="server" CssClass="form-control">
                       <asp:ListItem Text="" Value=""></asp:ListItem>
                       <asp:ListItem Text="Below 18 years" Value="Below 18"></asp:ListItem>
                       <asp:ListItem Text="18 - 35 years" Value="18 - 35"></asp:ListItem>
        	           <asp:ListItem Text="36 - 59 years" Value="36 - 59"></asp:ListItem>
                <asp:ListItem Text="Over 60 years" Value="Over 60"></asp:ListItem>
        	     </asp:DropDownList> </td> 
                           
                       </tr>
                       <tr><td>Contact No.</td><td class="auto-style2"><asp:TextBox ID="txtContactNo" runat="server" CssClass="form-control" Width="300px"></asp:TextBox></td>
                        <td>Household ID</td><td class="auto-style2">
                           <asp:TextBox ID="txtHouseholdID" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                           </td>   
                       </tr>
                      <tr><td>&nbsp</td></tr>
                        <tr>
                           <td>&nbsp;</td><td class="auto-style2">
                           <asp:Button ID="btnProcess" runat="server" CssClass="btn btn-default" Text="Save" Width="223px" />
                           </td><td></td><td></td>
                       </tr>
                       <tr>
                           <td></td><td class="auto-style2"></td><td></td><td></td>
                       </tr>
                      
                   </table></td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                    <telerik:RadGrid ID="radParticipants" runat="server" AutoGenerateColumns="False" CellPadding="0" Height="100%" Width="100%">
                        <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="true" AllowPaging="True" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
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
                                <telerik:GridBoundColumn DataField="AgeCategory" FilterControlAltText="Filter AgeCategory column" HeaderText="Age Category" UniqueName="AgeCategory">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                                <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete">
                                </telerik:GridButtonColumn>
                                <telerik:GridBoundColumn DataField="BeneficiaryID" Display="False" FilterControlAltText="Filter BeneficiaryID column" HeaderText="BeneficiaryID" UniqueName="BeneficiaryID">
                                    <ColumnValidationSettings>
                                        <ModelErrorMessage Text="" />
                                    </ColumnValidationSettings>
                                </telerik:GridBoundColumn>
                            </Columns>
                            <PagerStyle AlwaysVisible="true" />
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
                            <PagerStyle Position="TopAndBottom" />
                        </MasterTableView>
                        <ClientSettings EnablePostBackOnRowClick="true">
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
                    &nbsp;</td>
            </tr>
            <tr><td><div class="CustomHr">.</div></td></tr> 
           
        </table>
    </asp:Panel>
