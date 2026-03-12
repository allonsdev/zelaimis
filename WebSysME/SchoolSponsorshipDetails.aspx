<%@ Page Title="School Sponsorship Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolSponsorshipDetails.aspx.vb" Inherits="WebSysME.SchoolSponsorshipDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


   <h4>School Sponsorship Details</h4>
    <div style="padding-left:2%">

            <table cellpadding="2" cellspacing="2" border="0" style="width:70%">
       <tr>
           <td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
       </tr>
         <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="200px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="200px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="200px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="200px"></asp:textbox> </td> 
	</tr> 
	<tr><td><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td></tr>
	
    <tr><td>&nbsp</td></tr>
   
     <tr>
             <td>Project</td><td><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" Width="300px"></asp:dropdownlist></td>
        
             <td>Sponsorship Level</td><td><asp:dropdownlist id="cboLevel" runat="server" CssClass="form-control" Width="200px">
              <asp:ListItem>School</asp:ListItem>
              <asp:ListItem>School Staff</asp:ListItem>
              <asp:ListItem>School Clubs</asp:ListItem>
              <asp:ListItem>Infrastructure</asp:ListItem>
              <asp:ListItem>Stream</asp:ListItem>
              <asp:ListItem>Class</asp:ListItem>
              <asp:ListItem>Individual</asp:ListItem>
              </asp:dropdownlist></td>
         </tr>
      <tr><td>&nbsp</td></tr>
                <tr><td><b>DETAILS</b></td></tr>
     <tr>
          
              <td>&nbsp</td>
    <td colspan="3">
     <table width="80%">
                 <tr><td>&nbsp</td><td>Date</td><td>Description</td><td>Unit</td><td>Quantity</td><td>Value</td></tr>
                 <tr>
                     <td></td>
                     <td>
                          <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01" Width="150px">
                                <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                                        ViewSelectorText="x">
                                </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
                     </td>
                     <td><asp:textbox id="txtDescription" runat="server" CssClass="form-control"  Width="250px"></asp:textbox></td>
                     <td><asp:textbox id="txtUnit" runat="server" CssClass="form-control"  Width="150px"></asp:textbox></td>
                     <td><asp:textbox id="txtQuantity" runat="server" CssClass="form-control"  Width="150px"></asp:textbox></td>
                     <td><asp:textbox id="txtValue" runat="server" CssClass="form-control"  Width="150px"></asp:textbox></td>
                 </tr>
         <tr><td></td><td colspan="5">
                <telerik:RadGrid ID="radList" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="SchoolStaffID" UniqueName="SchoolStaffID" HeaderText="ID">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn FilterControlAltText="Filter column column" HeaderText="Date" UniqueName="column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="School" UniqueName="School" HeaderText="Project">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>                            
                            <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="Level">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="Description">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" HeaderText="Unit">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DOB" UniqueName="DOB" HeaderText="Quantity">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" UniqueName="Sex" HeaderText="Value">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="Recipients" FilterControlAltText="Filter column1 column" HeaderText="Recipients" Text="Recipients" UniqueName="column1">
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
             </td></tr>
            </table>
            </td>
      </tr>
   </table></div>
</asp:Content>
