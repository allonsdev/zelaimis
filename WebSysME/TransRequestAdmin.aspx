<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TransRequestAdmin.aspx.vb" Inherits="WebSysME.TransRequestAdmin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transport Request Details</h4></td> 
	</tr> 
      <tr>
           <td>Date of Request</td>
           <td>
                 <asp:TextBox runat="server" ID="txtDateOfRequest" CssClass="form-control"></asp:TextBox>
            </td>    
      </tr>
    <tr>
        <td>Requestor</td><td><asp:TextBox runat="server" ID="txtRequestor" CssClass="form-control"></asp:TextBox></td>
         <td>Department</td><td><asp:TextBox runat="server" ID="txtDept" CssClass="form-control"></asp:TextBox></td>   
    </tr>
    <tr>
        <td>Project</td><td><asp:TextBox runat="server" ID="txtProject" CssClass="form-control"></asp:TextBox></td>
        <td>Function</td><td><asp:TextBox runat="server" ID="txtFunction" CssClass="form-control"></asp:TextBox></td>
    </tr>
      
    <tr>
        <td>Destination</td><td><asp:TextBox runat="server" ID="txtDestination" CssClass="form-control"></asp:TextBox></td>
        <td>Purpose of Trip</td><td><asp:TextBox runat="server" ID="txtPurposeOfTrip" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Date of Departure</td>
        <td><asp:TextBox runat="server" ID="txtDateOfDepature" CssClass="form-control"></asp:TextBox>
         </td>
        <td>Time of Departure</td>
        <td><asp:TextBox runat="server" ID="txtDepartureTime" CssClass="form-control"></asp:TextBox></td>
    </tr>
       	<tr><td>Anticipated Return Date</td><td><asp:TextBox runat="server" ID="txtReturnDate" CssClass="form-control"></asp:TextBox></td>
             <td>Anticipated Return Time</td><td><asp:TextBox runat="server" ID="txtReturnTime" CssClass="form-control"></asp:TextBox></td>
       	</tr>
      <tr>
          <td>&nbsp</td>
      </tr>
      <tr><td><b>Movement Chart</b></td></tr>

     <tr><td></td></tr>
      <tr><td></td><td colspan="3">

            <telerik:RadGrid ID="radEvaluationListing" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%">
                    <MasterTableView AutoGenerateColumns="False"  PagerStyle-Mode="NextPrevNumericAndAdvanced" >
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
                            <telerik:GridBoundColumn DataField="From" UniqueName="From" HeaderText="From" FilterControlAltText="Filter From column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="To" UniqueName="To" HeaderText="To" FilterControlAltText="Filter To column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>




          </td></tr>
      <tr><td></td></tr>
      <tr><td><b>Required Fuel</b></td></tr>
      <tr><td></td><td>How much fuel do you require?</td><td><asp:TextBox runat="server" ID="txtFuelRqd" CssClass="form-control"></asp:TextBox></td></tr>
    <tr><td></td></tr>


       <tr><td><b>Passengers</b></td></tr>

       

      <tr><td></td></tr>
      <tr><td></td><td colspan="3">


             <telerik:RadGrid ID="RadGrid1" runat="server" Height="100%" 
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
                            <telerik:GridBoundColumn DataField="Fullname" UniqueName="Fullname" HeaderText="Full Name" FilterControlAltText="Filter Fullname column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Role" UniqueName="Role" HeaderText="Role" FilterControlAltText="Filter Role column" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
          </td>
          </tr>

        <tr><td></td></tr>
        <tr><td colspan="4"><b>Admin</b></td></tr>
        <tr><td></td></tr>
        <tr><td></td><td>Allocated Vehicle</td><td><asp:TextBox runat="server" ID="TextBox1" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Designated Driver</td><td><asp:TextBox runat="server" ID="TextBox2" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Actual Date of Departure</td><td><asp:TextBox runat="server" ID="TextBox3" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Actual time of Departure</td><td><asp:TextBox runat="server" ID="TextBox4" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Actual Return Date</td><td><asp:TextBox runat="server" ID="TextBox5" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Actual Return Time</td><td><asp:TextBox runat="server" ID="TextBox6" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Mileage on Departure</td><td><asp:TextBox runat="server" ID="TextBox7" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Mileage on Return</td><td><asp:TextBox runat="server" ID="TextBox8" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td>Smartcard Issued</td><td><asp:TextBox runat="server" ID="TextBox9" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td style="height: 58px"></td><td style="height: 58px">Coupon # Issued</td><td style="height: 58px"><asp:TextBox runat="server" ID="TextBox10" CssClass="form-control"></asp:TextBox></td></tr>
        <tr><td></td><td></td><td><asp:button id="Button1" runat="server" Text="Save" CssClass="btn btn-default"></asp:button></td></tr>
  
  
  
  </table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
