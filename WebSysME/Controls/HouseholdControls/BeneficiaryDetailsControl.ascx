<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="BeneficiaryDetailsControl.ascx.vb" Inherits="WebSysME.BeneficiaryDetailsControl" %>
<style>
    .CustomHr {
    display: block;
    position: relative;
    padding: 0;
    margin: 8px auto;
    height: 0;
    width: 100%;
    max-height: 0;
    font-size: 1px;
    line-height: 0;
    clear: both;
    border: none;
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
}   

  .DottedHr {
  border:none;
  border-top:1px dotted #aaaaaa;
  border-bottom: 1px solid #ffffff;
  height:1px;
  width:100%;
   } 
     
    .auto-style1 {
        height: 29px;
    }
     
    .auto-style2 {
        height: 33px;
    }
     
</style>
<div style="padding-left:2%">
<fieldset>
    <legend>Participant Details</legend><br />
     <table cellpadding="4" cellspacing="0" border="0" style="width:90%"> 
    <tr> 
		<td colspan="4" class="PageTitle"></td> 
	</tr> 
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
       <td>
            <asp:CheckBox ID="chkAddDependant" runat="server" Text="Dependant" Enabled="false" ForeColor="Red" BackColor="#00cc00"/>
       </td>
        <td>
            <asp:Button runat="server" ID="cmdAddDependant" Text="Add Dependant" CssClass="btn btn-default"/><br />
        </td>
    </tr>



         <tr>
                           <td style="text-align:center" colspan="4"><asp:Image runat="server" ID="imgBeneficiary"/>
                           </td>
                        </tr>

                  <tr>
        <td>Upload Consent File</td>
        <td>
            <asp:FileUpload runat="server" ID="fuFileUpload" />
        </td>
                      <td>&nbsp</td><td>
            <asp:Button runat="server" ID="cmdAddDependant0" Text="View Consent Form" CssClass="btn btn-default"/></td>
    </tr>

        <td class="auto-style2" >&nbsp;</td> 
        	<td class="auto-style2" >&nbsp;</td> 
      </tr>
      <tr> 
          <td>District</td>
        <td>
            <asp:DropDownList id="cboDistrict" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList>
        </td>
        <td>
            Ward 
        </td>
        <td>
            <asp:DropDownList id="cboWard" runat="server" CssClass="form-control"></asp:DropDownList>
        </td>
   </tr>
   <tr>
       <td>Section/Village</td><td><asp:textbox id="txtSection" runat="server"  CssClass="form-control"></asp:textbox> </td>
   </tr>
<tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
         <tr><td>&nbsp</td></tr>
	<tr> 
		<td>Household No</td> 
        	<td style="width: 35%"><asp:TextBox id="txtMemberNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox> </td> 
		<td >Suffix</td> 
        	<td ><asp:textbox id="txtSuffix" runat="server" Enabled="false" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
     <tr>
        <td>Relationship To HouseHold</td>
        <td><asp:DropDownList runat="server" ID="cboRelationships" CssClass="form-control"></asp:DropDownList></td>
          <td>Client Code</td>
        <td><asp:textbox id="txtClientCode" runat="server" CssClass="form-control"></asp:textbox></td>
     </tr>
     <tr> 
		<td >First Name</td> 
        	<td ><asp:textbox id="txtFirstName" runat="server"  CssClass="form-control"></asp:textbox> </td> 
		<td >Surname</td> 
        	<td ><asp:textbox id="txtSurname" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
    <tr> 
		
		<td >Year Of Birth</td> 
        	<td > <telerik:RadDatePicker ID="radDateofBirth" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="yyyy" DisplayDateFormat="yyyy">
                    </DateInput>
                </telerik:RadDatePicker> </td> 
                <td >Age Category</td> 
        	<td ><asp:DropDownList id="cboAgeCategory" runat="server" CssClass="form-control">
                       <asp:ListItem Text="" Value=""></asp:ListItem>
                       <asp:ListItem Text="Below 18 years" Value="Below 18"></asp:ListItem>
                       <asp:ListItem Text="18 - 35 years" Value="18 - 35"></asp:ListItem>
        	           <asp:ListItem Text="36 - 59 years" Value="36 - 59"></asp:ListItem>
                <asp:ListItem Text="Over 60 years" Value="Over 60"></asp:ListItem>
        	     </asp:DropDownList> </td> 
	</tr> 	
	<tr> 
         <td >Sex</td> 
        	<td ><asp:DropDownList id="cboSex" runat="server" CssClass="form-control">
                       <asp:ListItem Text="" Value=""></asp:ListItem>
                       <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                       <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
        	           <asp:ListItem Value="T">Transgender </asp:ListItem>
        	     </asp:DropDownList> </td> 
			<td >National ID No</td> 
        	<td ><asp:textbox id="txtNationlIDNo" runat="server" CssClass="form-control"></asp:textbox> </td> 
        
	</tr> 
         <tr><td >Email Address</td> 
              <td>
                <asp:TextBox ID="txtEmailAddress" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmailAddress"
                    ErrorMessage="Invalid Email Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </td>
              <td >Phone Number</td> 
        	<td ><asp:textbox id="txtContactNo" runat="server" CssClass="form-control"></asp:textbox> </td> 
         </tr>
    <tr> 
        <td >Marital Status</td> 
        	<td ><asp:DropDownList id="cboMaritalStatus" runat="server" CssClass="form-control"></asp:DropDownList> </td>
        <td >Opharn Status</td> 
        	<td ><asp:DropDownList id="cboOpharnhood" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
	</tr>
    <tr> 
		<td class="auto-style1" >Level Of Education</td> 
        	<td class="auto-style1" ><asp:DropDownList id="cboLevelOfEducation" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
		<td class="auto-style1" >Attendance</td> 
        	<td class="auto-style1" ><asp:DropDownList id="cboAttendance" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
	</tr> 
 	<tr> 
		<td >Health Status</td> 
        	<td ><asp:DropDownList id="cboHealthStatus" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
        <td >Condition</td> 
        	<td ><asp:DropDownList id="cboCondition" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
	</tr> 
	<tr> 
		<td >Disability Status (Disabled?)</td> 
        	<td ><asp:DropDownList id="cboDisabilityStatus" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
        <td >Disability</td> 
        	<td ><asp:DropDownList id="cboDisability" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
    </tr> 
	
	<tr> 
		<td >Major Source Income</td> 
        	<td ><asp:DropDownList id="cboMajorSourceIncome" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
		<td >Regularity</td> 
        	<td ><asp:DropDownList id="cboRegularity" runat="server" CssClass="form-control"></asp:DropDownList> </td> 
	</tr> 
	<tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
          <tr>
             <td>Influential Role in Community</td><td><asp:DropDownList runat="server" ID="cboInfluentialRole" CssClass="form-control"></asp:DropDownList></td>
             <td>&nbsp;</td><td></td>             
         </tr>
<tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
         <tr>
             <td>Is a Sponsorship Beneficiary</td><td><asp:DropDownList id="cboSponsorship" runat="server" CssClass="form-control">
                       <asp:ListItem Text="" Value=""></asp:ListItem>
                       <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                       <asp:ListItem Text="No" Value="0"></asp:ListItem>        	           
        	     </asp:DropDownList></td>
         </tr>
     <tr><td>Map Beneficiary To</td>
        <td><asp:DropDownList id="cboMapBeneficiaryTo" runat="server" CssClass="form-control" AutoPostBack="True">
        <asp:ListItem>N/A</asp:ListItem>
            <asp:ListItem>HealthCenter</asp:ListItem>
        <asp:ListItem>Tertiary Institution</asp:ListItem>
        <asp:ListItem>School</asp:ListItem>
        </asp:DropDownList></td>
        
         <td><asp:label runat="server"  ID="lblTest"></asp:label></td>
        <td><asp:DropDownList runat="server" ID="cboInstitutionOrSchoolName" CssClass="form-control" Visible="False"></asp:DropDownList></td>
    </tr>
    <tr>
        <td>&nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
      <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
        
         

          <tr>
              <td style="vertical-align:top"><b>Group Participation</b></td><td colspan="3">
                            <table>
                                <tr>
                                      <td>

                <telerik:RadGrid ID="radGroups1" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False" AllowPaging="True" AllowMultiRowSelection="True">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="GroupID" UniqueName="GroupID" HeaderText="GroupID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                                 UniqueName="chkRowSelect" FilterCheckListEnableLoadOnDemand="True">
                            </telerik:GridClientSelectColumn>
                             <telerik:GridBoundColumn DataField="GroupName" UniqueName="GroupName" HeaderText="GroupName">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="GroupType" UniqueName="GroupType" HeaderText="GroupType" FilterControlAltText="Filter GroupType column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Group Description" UniqueName="Description">
                            </telerik:GridBoundColumn>
                             <telerik:GridTemplateColumn HeaderText="MemberPositionInGroup"  UniqueName="Position" DataField="Position" FilterControlAltText="Filter Position column">
                               <ItemTemplate>
                                 <asp:DropDownList ID="cbPosition" runat="server" DataTextField="Position" DataValueField="Position" FooterText="Position" HeaderText="Position">
                                 </asp:DropDownList>
                        </ItemTemplate>
                </telerik:GridTemplateColumn>
                        </Columns>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings Selecting-AllowRowSelect ="true">
<Selecting AllowRowSelect="True"></Selecting>
                        </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>

              </td>
                                </tr>

                                </table>
                  </td>
          </tr>
	 <tr>
        <td colspan="4"><hr /></td>
    </tr>
      <tr>
        <td colspan="4" class="auto-style1"><asp:PlaceHolder ID="phCustomFields" runat="server"></asp:PlaceHolder></td>
    </tr>
	<tr> 
        <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> &nbsp;
                    <asp:button id="cmdClear" runat="server" Text="New" CssClass="btn btn-default"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtBeneficiaryID1" runat="server" CssClass="HiddenControl"></asp:TextBox> 
            <asp:TextBox id="txtParentID" runat="server" CssClass="HiddenControl"></asp:TextBox>
             <asp:TextBox id="txtFileID" runat="server" CssClass="HiddenControl"></asp:TextBox>
		    <asp:dropdownlist id="cboCountry" runat="server" AutoPostBack="true" CssClass="form-control" Visible="False"></asp:dropdownlist> 
		</td> 
	</tr> 
</table>
</fieldset> 
<br />
<fieldset><legend>Household Members Listing</legend>
<table cellpadding="0" cellspacing="0" border="0" style="width:600px">
    <tr>
        <td>
            <h3></h3> 
        </td>
    </tr>
    <tr>
            <td>
                <telerik:RadGrid ID="radBenListing" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="BeneficiaryID" UniqueName="BeneficiaryID" HeaderText="BeneficiaryID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                             <telerik:GridButtonColumn CommandName="Files" FilterControlAltText="Filter Files column" HeaderText="Beneficiary Files" Text="Files" UniqueName="Files">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="CaseMgt" FilterControlAltText="Filter CaseMgt column" HeaderText="Case Mgt" Text="Case Mgt" UniqueName="CaseMgt">
                            </telerik:GridButtonColumn>
                             <telerik:GridBoundColumn DataField="MemberNo" UniqueName="MemberNo" HeaderText="MemberNo">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Suffix" UniqueName="Suffix" HeaderText="Suffix">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="Surname">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" UniqueName="Sex" HeaderText="Sex">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DateOfBirth" UniqueName="DateOfBirth" HeaderText="DateOfBirth">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" UniqueName="NationalIDNo" HeaderText="NationalIDNo">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="MaritalStatus" UniqueName="MaritalStatus" HeaderText="MaritalStatus">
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
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
</table>
</fieldset>
    </div>
