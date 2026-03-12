<%@ Page Title="SupplierDetails" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SupplierDetails.aspx.vb" Inherits="WebSysME.SupplierDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
<div style="padding-left:2%">
    <table cellpadding="2" cellspacing="2" border="0" style="width:90%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Suppliers</h4></td> 
	</tr> 
        <tr><td colspan="4" class="CustomHr">.</td></tr>
          <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
	<tr>  
		<td >Name</td> 
        <td colspan="3"><asp:textbox id="txtName" runat="server" Width="400px" CssClass="form-control"></asp:textbox> 
            
        </td> 
	</tr> 
    <tr>  
		<td >Supplier Category</td> 
        	<td colspan="3">
           <telerik:RadGrid ID="gwSupplierCategories" runat="server" AllowMultiRowSelection="True" CellPadding="0" GroupPanelPosition="Top" Height="100%" Width="400px" PageSize="20" AutoGenerateColumns="False">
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
                        <telerik:GridBoundColumn DataField="SupplierCategoryId" FilterControlAltText="Filter SupplierCategoryId column" HeaderText="SupplierCategoryId" UniqueName="SupplierCategoryId">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="SupplierCategory" FilterControlAltText="Filter SupplierCategory column" HeaderText="SupplierCategory" UniqueName="SupplierCategory">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                    </Columns>

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                </MasterTableView>
                <ClientSettings EnablePostBackOnRowClick="true" Selecting-AllowRowSelect="true">
<Selecting AllowRowSelect="True"></Selecting>
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>
        </td> 
	</tr> 
    <tr> 
		<td style="height: 28px" >Contact Person</td> 
        	<td style="height: 28px" ><asp:textbox id="txtContactPerson" runat="server" Width="300px" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
    <tr>
        <td >Email</td> 
        <td colspan="3"><asp:textbox id="txtEmail" runat="server"  TextMode="Email" Width="300px" CssClass="form-control"></asp:textbox> </td>
    </tr>
	<tr> 
		<td >Address</td><td ><asp:textbox id="txtAddress" runat="server" Height="60px" TextMode="MultiLine" Width="300px" CssClass="form-control"></asp:textbox> </td> 
		<td >&nbsp;</td><td >&nbsp;</td> 
	</tr> 
	<tr> 
		<td >Contact No. 1</td><td ><asp:textbox id="txtPhoneNo1" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >Contact No. 2</td><td ><asp:textbox id="txtPhoneNo2" runat="server" CssClass="form-control" Width="220px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Type of Business</td><td ><asp:dropdownlist id="cboTypeOfBusiness" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
		<td >Year Established</td><td ><asp:textbox id="txtYearEstablished" runat="server" CssClass="form-control" Width="220px"></asp:textbox> </td> 
	</tr>
    <tr> 
		<td >No. of Full time Employees</td><td ><asp:textbox id="txtNoOfFulltimeEmployees" runat="server" CssClass="form-control"></asp:textbox>  </td> 
	
	</tr>

          <tr> 
              <td >License/Registration No.</td> 
                <td ><asp:textbox id="txtRegNo" runat="server" CssClass="form-control"></asp:textbox> </td> 
		        <td >VAT No./Tax ID</td> 
        	<td ><asp:textbox id="txtVATNo" runat="server" CssClass="form-control" Width="220px"></asp:textbox>  </td> 		
	</tr>

    <tr> 
		<td >Technical Documents Available in</td> 
        	<td ><asp:dropdownlist id="cboTechDocsLanguages" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
		<td >Working Language</td> 
       <td ><asp:dropdownlist id="cboWorkingLanguage" runat="server" CssClass="form-control" Width="220px"></asp:dropdownlist> </td>  
	</tr>

    <tr><td colspan="4"></td></tr>
    <tr><td colspan="4" class="PageTitle"><h4>Financial Information</h4></td></tr>
    <tr><td colspan="4"></td></tr>
    <tr>
        <td colspan="3">Annual value of balance over the last 3 years</td><td><asp:textbox id="txtAnnualReturns" runat="server" CssClass="form-control" Width="300px" Height="80px" TextMode="MultiLine"></asp:textbox></td>
    </tr>
    <tr>
        <td>Bank Name</td><td><asp:textbox id="txtBankName" runat="server" CssClass="form-control"></asp:textbox>  </td>
        <td>SWIFT</td><td><asp:textbox id="txtSwift" runat="server" CssClass="form-control" Width="220px"></asp:textbox>  </td>
    </tr>
    <tr>
        <td>Account Name</td><td><asp:textbox id="txtAccountName" runat="server" CssClass="form-control"></asp:textbox>  </td>
        <td>Account Number</td><td><asp:textbox id="txtAccountNumber" runat="server" CssClass="form-control" Width="220px"></asp:textbox>  </td>
    </tr>
    <tr>
        <td>Branch Name</td><td><asp:textbox id="txtBranchName" runat="server" CssClass="form-control"></asp:textbox>  </td>
        <td>Branch Address</td><td><asp:textbox id="txtBranchAddress" runat="server" CssClass="form-control" Width="220px"></asp:textbox>  </td>
    </tr>
    <tr>
        <td>Account Currency</td><td><asp:textbox id="txtAccountCurrency" runat="server" CssClass="form-control"></asp:textbox>  </td>
    </tr>

 <tr><td colspan="4"></td></tr>
    <tr><td colspan="4" class="PageTitle"><h4>Experience</h4></td></tr>
    <tr><td colspan="4"></td></tr>
<tr>
        <td colspan="3">Recent contracts with International NGOs and/or UN Agencies</td><td><asp:textbox id="txtExperience" runat="server" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="300px"></asp:textbox>  </td>
        
    </tr>
         <tr><td colspan="4"></td></tr>
    <tr><td colspan="4" class="PageTitle"><h4>Other</h4></td></tr>
    <tr><td colspan="4"></td></tr>
    <tr>
        <td colspan="3">Disputes with International NGOs and/or UN Agencies in last 3 years</td><td><asp:textbox id="txtDisputes" runat="server" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="300px"></asp:textbox>  </td>
    </tr>
    <tr>
        <td colspan="3">National or International or Professional Organizations which your company is a member</td><td><asp:textbox id="txtMembership" runat="server" CssClass="form-control" Height="60px" Width="300px"></asp:textbox>  </td>
    </tr>

  
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-primary" Width="120px"></asp:button> &nbsp;&nbsp
                    <asp:button id="cmdClear" runat="server" Text="Clear" CssClass="btn btn-default" Width="120px"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtSupplierID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
                 <telerik:RadGrid ID="radFileListing0" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID"
                                Display="false">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath" Display="false" >
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" HeaderText="Title">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Author" UniqueName="Author" HeaderText="Uploaded By">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CreatedDate" UniqueName="CreatedDate" HeaderText="DateUploaded" FilterControlAltText="Filter CreatedDate column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="PushButton" Text="Download File" UniqueName="column"
                                CommandName="Download" ButtonCssClass="btn btn-info">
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
		</td> 
	</tr> 
        <tr><td>&nbsp</td></tr>
        <tr>
            <td>
                Attach Files:
            </td>
            <td>
                <asp:FileUpload runat="server" ID="fuUpload" />
            </td>
        </tr>
         <tr>
            <td>Title:</td>
            <td><asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Description:</td>
            <td><asp:TextBox ID="txtFileDescription" runat="server" CssClass="form-control"></asp:TextBox></td>
        </tr>
        <tr><td>&nbsp</td>
            <td>
                <asp:Button ID="cmdAttach" runat="server" Text="Attach" CssClass="btn btn-success" Width="120px" />
            </td>
        </tr>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td colspan="4">
                 <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" TableLayout="Fixed"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID"
                                Display="false">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath" Display="false" >
                                 <ColumnValidationSettings>
                                     <ModelErrorMessage Text="" />
                                 </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" HeaderText="Title">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Author" UniqueName="Author" HeaderText="Uploaded By">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CreatedDate" UniqueName="CreatedDate" HeaderText="DateUploaded" FilterControlAltText="Filter CreatedDate column">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="PushButton" Text="Download File" UniqueName="column"
                                CommandName="Download" ButtonCssClass="btn btn-info">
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
            </td>
        </tr>
    </table>
    </div>
</asp:Content>
