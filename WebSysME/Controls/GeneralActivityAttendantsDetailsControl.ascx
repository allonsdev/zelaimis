<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeneralActivityAttendantsDetailsControl.ascx.vb" Inherits="WebSysME.GeneralActivityAttendantsDetailsControl" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table cellpadding="4" cellspacing="0" border="0" style="width:95%;margin-left:2%"> 
	<tr> 
		<td colspan="2" class="PageTitle"><h4>Project Activity Participants Selection</h4></td> 
	</tr> 
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
     <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="90%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>    
    <tr>
        <td>Organization</td><td colspan="3">
        <asp:TextBox ID="txtOrganization" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>Project</td><td colspan="3">
        <asp:TextBox ID="txtProject" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr> 
		<td >Activity </td><td colspan="3">
         <asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control"></asp:dropdownlist>
         </td> 
	</tr>
     <tr>
        <td>From Date</td><td>
         <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td> 
        <td>To Date</td><td>
         <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td>
    </tr>
    <tr>
        <td>Activity Site</td><td>
        <asp:TextBox ID="txtActivitySite" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
        <td>Activity Status</td><td>
        <asp:TextBox ID="txtActivityStatus" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>    	 
	<tr>
		<td colspan="4" ><br /></td>
    </tr>
   
    <tr>
		<td colspan="4" ><br /><b>Participants</b></td>
    </tr>
    <tr> 
		<td >Attendant Type </td><td> <asp:dropdownlist id="cboBeneficiaryType" runat="server" CssClass="form-control" AutoPostBack="true"  Width="400px"></asp:dropdownlist> </td> 
    </tr>
    <tr><td>&nbsp</td></tr>
    <tr>
        <td colspan="2">Show Participants Only 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
        </td>
    </tr>  
    <tr><td>&nbsp</td></tr>
    <tr><td>&nbsp</td>
        <td colspan="3">
            <telerik:RadGrid ID="radBeneficiaries" runat="server" GridLines="None" Height="100%" 
                    AllowFilteringByColumn="True" AllowMultiRowSelection="true" CellPadding="0" Width="70%">
                    <MasterTableView AutoGenerateColumns="True" AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">
                        <PagerStyle AlwaysVisible ="true" Position="Top"/>
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ObjectID" UniqueName="ObjectID" HeaderText="ObjectID" Display="false" >
                            </telerik:GridBoundColumn>                            
                           <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                            <telerik:GridTemplateColumn UniqueName="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" Visible="false"
                                    CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ObjectID")%>'
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from Training?')"
                                    ToolTip="Click to remove " />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>                                                    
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
                    <ClientSettings Selecting-AllowRowSelect ="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td> 
	</tr> 
	
	<tr> <td>&nbsp</td>
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> 
     </td> 
	</tr> 
	<tr> 
		<td colspan="2"> 
			<asp:TextBox  id="txtGeneralActivityAttendantID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
			<asp:TextBox  id="txtProjectID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
    <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Activities Details"></asp:LinkButton>
        </td>
    </tr>
</table> 
