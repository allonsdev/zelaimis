<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GroupsDetailsControl.ascx.vb" Inherits="WebSysME.GroupsDetailsControl" %>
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
        border-top: 1px solid #aaaaaa;
        border-bottom: 1px solid #ffffff;
        left: 0px;
        top: 0px;
        border-left-style: none;
        border-left-color: inherit;
        border-left-width: medium;
        border-right-style: none;
        border-right-color: inherit;
        border-right-width: medium;
    }
     
</style>
<table cellpadding="3" cellspacing="0" border="0" style="width:90%;margin-left:2%"> 
    <tr><td colspan="4"><asp:LinkButton ID="lnkGroupsListing" runat="server" Text="Groups Listing"></asp:LinkButton><br /></td></tr>
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Group Details</h4></td> 
	</tr> 
     <tr><td colspan="4"><div class="auto-style1">.</div></td></tr> 
     <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:dropdownlist id="cboProvince" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
	</tr> <tr> 
		<td >District</td> 
        	<td ><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control" AutoPostBack="true"></asp:dropdownlist> </td> 
		<td >Ward</td> 
        	<td ><asp:dropdownlist id="cboWard" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
	</tr> 
	 <tr> 
        <td >Group Name</td> 
        	<td colspan="3"><asp:textbox id="txtGroupName" runat="server" CssClass="form-control" Width="834px"></asp:textbox> </td> 
         </tr>
     <tr> 
		<td >Group Type</td> 
        	<td ><asp:dropdownlist id="cboGroupType" runat="server" CssClass="form-control"></asp:dropdownlist> </td> 
		<td >Group Size</td> 
        	<td ><asp:textbox id="txtGroupSize" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr>
    <tr>
        <td >Description</td> 
        	<td colspan="3"><asp:textbox id="txtDescription" runat="server" CssClass="form-control" Height="63px" TextMode="MultiLine" Width="844px"></asp:textbox> </td> 		
	</tr>   
	<tr> 
        <td>&nbsp</td>
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> 
                         <asp:button id="cmdDelete" runat="server" Text="Delete" CssClass="btn btn-default"></asp:button>
            <asp:TextBox  id="txtGroupID" runat="server" Visible="false"></asp:TextBox> 
        </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			
		</td> 
	</tr>
     <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
    <tr>
        <td colspan="4">
            <center>
                <asp:LinkButton ID="lnkGroupMembership" runat="server" Text="Manage Group Membership"></asp:LinkButton> &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkInfrustructure" runat="server" Text="Group Assets" Enabled="False"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                <asp:LinkButton ID="lnkStaffList" runat="server" Text="Group Savings" Enabled="False" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp&nbsp;
                <asp:LinkButton ID="lnkSoftware" runat="server" Text="Project Activities" ></asp:LinkButton>  &nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
                 <asp:LinkButton ID="lnkEnrollmentHistory" runat="server" Text="Maturity Index Tracking" Enabled="False" ></asp:LinkButton> 
             </center>
        </td>
    </tr>
     <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
    <tr>
        <td><br />Group Membership</td>
    </tr> 
    <tr><td>&nbsp</td>
        <td colspan="3">
            <telerik:RadGrid ID="radGroupMembership" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="90%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="BeneficiaryID" UniqueName="BeneficiaryID" HeaderText="BeneficiaryID"
                                Display="false">                            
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
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
    <tr>
        <td>
            &nbsp;
        </td>
    </tr>
      <tr>
        <td><br /></td>
    </tr>
    <tr>
        <td><asp:DropDownList ID="cboMonth" runat="server" CssClass="form-control" Visible="False"></asp:DropDownList></td>
        <td><asp:DropDownList ID="cboYear" runat="server" CssClass="form-control" Visible="False"></asp:DropDownList></td>
        <td><asp:DropDownList ID="cboKeyArea" runat="server" CssClass="form-control" Visible="False"></asp:DropDownList></td>
        <td><asp:TextBox ID="txtScore" runat="server" CssClass="form-control" Visible="False"></asp:TextBox>        
        </td>
        <td style="text-align:left;padding:0"><asp:Button ID="cmdPlus" runat="server" Text="+" CssClass="btn btn-default" Visible="False" /></td>
    </tr>
    <tr>
        <td colspan="5">
             <telerik:RadGrid ID="radMaturityIndexListing" runat="server" GridLines="None" Height="80%" 
                    CellPadding="0" Width="90%" Visible="False">
                    <MasterTableView AutoGenerateColumns="False" AllowFilteringByColumn="True" AllowPaging="True" PageSize="5"
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="GroupMaturityIndexID" UniqueName="Year" HeaderText="Year"
                                Display="false">
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"  >
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Year" UniqueName="Year1" HeaderText="Year"  >
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="MaturityArea" UniqueName="MaturityArea" HeaderText="MaturityArea">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Score" UniqueName="Score" HeaderText="Score">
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
                        <PagerStyle Position="Bottom"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="false">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid><br />
        </td>
    </tr>
    <tr><td>&nbsp</td></tr>
    <tr>
        <td colspan="4"><asp:LinkButton ID="lnkBack" runat="server" Text="<< Back to Group Lists" ></asp:LinkButton></td>
    </tr>
    
</table> 
