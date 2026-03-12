<%@ Page Title="Transport Request" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TransportRequest.aspx.vb" Inherits="WebSysME.TransportRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <table cellpadding="4" cellspacing="0" border="0" style="width:100%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Transport Requests</h4></td> 
	</tr> 
      <tr>
           <td>Date of Request</td>
           <td>
                  <telerik:RadDatePicker ID="radDate" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker>
            </td>    
      </tr>
    <tr>
        <td>Requestor</td><td><asp:dropdownlist id="cboRequestor" runat="server" CssClass="form-control"></asp:dropdownlist></td>
         <td>Department</td>
        <td><asp:dropdownlist id="cboDepartment" runat="server" CssClass="form-control"></asp:dropdownlist></td>   
    </tr>
    <tr>
        <td>Project</td><td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control"></asp:dropdownlist></td>
        <td>Function</td><td><asp:dropdownlist id="cboFunction" runat="server" CssClass="form-control"></asp:dropdownlist></td>
    </tr>
      
    <tr>
        <td>Destination</td><td><asp:TextBox runat="server" ID="txtDestination" CssClass="form-control"></asp:TextBox></td>
        <td>Purpose of Trip</td><td><asp:TextBox runat="server" ID="txtPurposeOfTrip" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Date of Departure</td>
        <td><telerik:RadDatePicker ID="RadDatePicker1" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker>
         </td>
        <td>Time of Departure</td>
        <td><asp:TextBox runat="server" ID="txtDepartureTime" CssClass="form-control"></asp:TextBox></td>
    </tr>
       	<tr><td>Anticipated Return Date</td><td><telerik:RadDatePicker ID="RadDatePicker2" runat="server" MinDate="2017-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                   </telerik:RadDatePicker></td>
             <td>Anticipated Return Time</td><td><asp:TextBox runat="server" ID="txtReturnTime" CssClass="form-control"></asp:TextBox></td>
       	</tr>
      <tr>
          <td>&nbsp</td>
      </tr>
      <tr><td><b>Movement Chart</b></td></tr>

     
              <tr><td></td><td>From</td><td>To</td></tr>
              <tr><td></td><td><asp:TextBox runat="server" ID="txtFromPlace" CssClass="form-control"></asp:TextBox></td>
                  <td><asp:TextBox runat="server" ID="txtToPlace" CssClass="form-control"></asp:TextBox></td><td><asp:button id="cmdAdd" runat="server" Text="Add" CssClass="btn btn-default"></asp:button></td></tr>
         
         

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

     
              <tr><td></td><td>Fullname</td><td>Role</td></tr>
              <tr><td></td><td><asp:TextBox runat="server" ID="TextBox1" CssClass="form-control"></asp:TextBox></td>
                  <td><asp:TextBox runat="server" ID="TextBox2" CssClass="form-control"></asp:TextBox></td><td><asp:button id="Button1" runat="server" Text="Add" CssClass="btn btn-default"></asp:button></td></tr>
         
         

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


  
  
  
  </table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
