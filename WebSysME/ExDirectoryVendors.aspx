<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ExDirectoryVendors.aspx.vb" Inherits="WebSysME.ExDirectoryVendors" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />


  <table cellpadding="4" cellspacing="0" border="0" style="width:90%;margin-left:2%"> 
       <tr> 
		<td colspan="4" class="PageTitle"><h4>Ex-Directory Companies</h4></td> 
	</tr>
      <tr><td colspan="4"><div class="CustomHr">.</div></td></tr> 
          <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>        
    <tr>
        <td>Supplier Name</td><td>
            <asp:TextBox ID="txtSupplierName" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
        </td>
         <td>Supplier ID</td><td>
            <asp:TextBox ID="txtSupplierID" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
    </tr>       
       <tr>
           <td>Physical Address</td><td>
            <asp:TextBox ID="txtSupplierAddress" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
            <td>Email Address</td><td>
            <asp:TextBox ID="txtEmailAddress" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
       </tr>
       <tr>
           <td>Contact Number</td><td>
            <asp:TextBox ID="txtContactNumber" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
           <td>Contact Person</td><td>
            <asp:TextBox ID="txtContactPerson" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
       </tr>
        <tr>
           <td>Co. Registration Number</td><td>
            <asp:TextBox ID="txtLicenseRegNo" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
           <td>VAT Number</td><td>
            <asp:TextBox ID="txtVATNum" runat="server" Purpose="mDate" CssClass="form-control" Width="200px"></asp:TextBox>
           </td>
       </tr>
       <tr>
           <td>&nbsp</td><td>
               <asp:Button ID="cmdSaveFile" runat="server" Text="Save" class="btn btn-default" Width="157px"></asp:Button>
           </td>
       </tr>
       <tr>
           <td>&nbsp</td>
       </tr>
    <tr><td colspan="4">

                <telerik:RadGrid ID="radSuppliersListing" runat="server" Height="80%" 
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
                            <telerik:GridButtonColumn CommandName="ReviewRegStatus" FilterControlAltText="Filter ReviewRegStatus column" Text="Review RegStatus" UniqueName="ReviewRegStatus">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="SupplierId" FilterControlAltText="Filter SupplierId column" HeaderText="SupplierId" UniqueName="SupplierId" Display="False">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Supplier" FilterControlAltText="Filter Supplier column" HeaderText="Supplier" UniqueName="Supplier">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="RegistrationStatus" FilterControlAltText="Filter RegistrationStatus column" HeaderText="RegistrationStatus" UniqueName="RegistrationStatus">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contactPerson" FilterControlAltText="Filter contactPerson column" HeaderText="Contact Person" UniqueName="contactPerson">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contactNo1" FilterControlAltText="Filter contactNo1 column" HeaderText="ContactNo1" UniqueName="contactNo1">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contactNo2" FilterControlAltText="Filter contactNo2 column" HeaderText="ContactNo2" UniqueName="contactNo2">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="emailAddress" FilterControlAltText="Filter emailAddress column" HeaderText="emailAddress" UniqueName="emailAddress">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="physicalAddress" FilterControlAltText="Filter physicalAddress column" HeaderText="Address" UniqueName="physicalAddress">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TypeOfBusiness" FilterControlAltText="Filter TypeOfBusiness column" HeaderText="Type of Business" UniqueName="TypeOfBusiness">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="VATNum" FilterControlAltText="Filter VATNum column" HeaderText="VAT/TAX No" UniqueName="VATNum">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

        </td></tr>

       </table>
</asp:Content>
