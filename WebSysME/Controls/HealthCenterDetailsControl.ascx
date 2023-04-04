<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="HealthCenterDetailsControl.ascx.vb" Inherits="WebSysME.HealthCenterDetailsControl" %>

<div style="margin-left:2%">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table cellpadding="4" cellspacing="0" border="0" style="width:100%"> 
    <tr><td colspan="4"><asp:LinkButton ID="lnkHealthCentresList" runat="server">HealthCentres List</asp:LinkButton><br /></td></tr>    
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Health Centre Details</h4></td> 
	</tr> 
    <tr><td class="CustomHr" colspan="4"><div>.</div></td></tr>
    	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" AutoPostBack="true" CssClass="form-control"></asp:dropdownlist> </td> 
			<td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" AutoPostBack="true" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr>
	<tr> 
		<td >Ward</td> 
        	<td ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr>
    <tr>
        <td >Name of Health Centre</td> 
        	<td ><asp:textbox id="txtName" runat="server" CssClass="form-control"></asp:textbox> </td> 
    
		<td >Health Centre Type</td> 
        	<td ><asp:dropdownlist id="cboHealthCenterType" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
        </tr>
    <tr>
        <td>Sister in Charge Name </td><td><asp:textbox id="txtSiterInChargeName" runat="server" CssClass="form-control" ></asp:textbox> </td>
        <td>Contact Details</td><td><asp:textbox id="txtContactDetails" runat="server" CssClass="form-control" ></asp:textbox> </td>
    </tr>
    <tr>
        		<td >No Of Doctors</td> 
        	<td ><asp:textbox id="txtNoOfDoctors" runat="server" CssClass="form-control" ></asp:textbox> </td> 
	 
		<td >No Of Nurses</td> 
        	<td ><asp:textbox id="txtNoOfNurses" runat="server" CssClass="form-control"></asp:textbox> </td> 
        </tr>
    <tr>
		<td >No Of Beds</td> 
        	<td ><asp:textbox id="txtNoOfBeds" runat="server" CssClass="form-control"></asp:textbox> </td> 
			<td >Has Ambulance</td> 
        	<td ><asp:checkbox id="chkHasAmbulance" runat="server" ></asp:checkbox> </td> 
    </tr>
    <tr>
		<td >Longitude</td> 
        	<td ><asp:textbox id="txtLongitude" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >Latitude</td> 
        	<td ><asp:textbox id="txtLatitude" runat="server" CssClass="form-control"></asp:textbox> </td>
	</tr> 
	<tr> 
		<td >Description</td> 
        	<td colspan="3"><asp:textbox id="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Columns="40" CssClass="form-control"></asp:textbox><br /> </td>
     </tr> 
     <tr>
        <td colspan="4"><asp:PlaceHolder ID="phCustomFields" runat="server"></asp:PlaceHolder></td>
    </tr>

	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtHealthCenterID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
    <tr><td class="CustomHr" colspan="4"><div>.</div></td></tr>
    <tr>
        <td colspan="4">
            <center>
                <asp:LinkButton runat="server" ID="lnkStaff" Text="StaffMembers"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkMappedBeneficiaries" Text="Mapped Beneficiaries"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkInfrustructure" Text="Infrastructure"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkPrimaryHealthCareServices" Text="Primary HealthCare Services"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkWareHouse" Text="WareHouse"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkSponsorship" Text="Sponsorship"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton runat="server" ID="lnkSoftware" Text="Software"></asp:LinkButton>
            </center>
        </td>
    </tr>
    <tr>
        <td>&nbsp</td>
    </tr>
    <tr><td>Mapped Beneficiaries</td>
        <td colspan="3">
            <asp:Panel ID="pnlMappedBeneficiaries" runat="server" Visible="false">
                <telerik:RadGrid ID="radBenListing" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf">
                        </CommandItemSettings>
                        <Columns>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>                           
                            <telerik:GridBoundColumn DataField="Ward" FilterControlAltText="Filter Ward column" HeaderText="Ward" UniqueName="Ward">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>                              
                            <telerik:GridBoundColumn DataField="BeneficiaryID" UniqueName="BeneficiaryID" HeaderText="BeneficiaryID"
                                Display="false">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>                           
                            <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName" HeaderText="FirstName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Surname" UniqueName="Surname" HeaderText="Surname">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Sex" UniqueName="Sex" HeaderText="Sex">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="DateOfBirth" UniqueName="DateOfBirth" HeaderText="DateOfBirth">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="NationlIDNo" UniqueName="NationalIDNo" HeaderText="NationalIDNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="">
                                    </ModelErrorMessage>
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>                           
                            <telerik:GridBoundColumn DataField="ContactNo" FilterControlAltText="Filter ContactNo column" HeaderText="ContactNo" UniqueName="ContactNo">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>    
                             <telerik:GridBoundColumn DataField="GroupType" FilterControlAltText="Filter GroupType column" HeaderText="GroupType" UniqueName="GroupType">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>   
                            <telerik:GridBoundColumn DataField="GroupName" FilterControlAltText="Filter GroupName column" HeaderText="GroupName" UniqueName="GroupName">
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
                        <PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                <br />
                <asp:button id="btnHideMappedBens" runat="server" Text="Hide Mapped Beneficiaries" CssClass="btn btn-default"></asp:button>      
            </asp:Panel>
        </td>        
    </tr>
</table> 
    </div>