<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GroupMembers.ascx.vb" Inherits="WebSysME.GroupMembers" %>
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
     
</style>
<table cellpadding="4" cellspacing="0" border="0" style="width:90%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Group Members</h4></td> 
	</tr>
    <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
    <tr> 
		<td colspan="4"> <br />
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr>  
	<tr> 
		<td >Group Name</td> 
        	<td colspan="3"><asp:dropdownlist id="cboGroup" runat="server" CssClass="form-control" Enabled="False" Width="800px"></asp:dropdownlist> </td> 
	</tr>

    <tr>
        <td>Group Type</td><td><asp:textbox id="txtGroupType" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> </td><td></td><td></td>
    </tr>

    <tr>
        <td>District</td><td><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> <asp:textbox id="txtDistrictID" runat="server" CssClass="form-control" Enabled="False" Visible="False"></asp:textbox> </td><td></td><td></td>
    </tr>

    <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
    <tr><td>&nbsp</td></tr>
    <tr ><td style="vertical-align:top">Group Members Selection</td>
        <td colspan="3">
            <telerik:RadGrid ID="radBeneficiaries" runat="server" GridLines="None" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="90%" AllowMultiRowSelection="true">
                    <MasterTableView AutoGenerateColumns="True" AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff" >
                        <PagerStyle AlwaysVisible ="True" Position="Top"/>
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
                                    CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove?')"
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
                    <ClientSettings EnablePostBackOnRowClick="true" Selecting-AllowRowSelect ="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td> 
    </tr>
	<tr> <td>&nbsp</td>
		<td colspan="3">
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> <br /><br />
     </td> 
	</tr>
    <tr><td colspan="4"><div class="DottedHr">.</div></td></tr> 
    <tr>
        <td colspan="4"><asp:LinkButton ID="lnkBack" runat="server" Text="<< Back to Group Details" ></asp:LinkButton></td>
    </tr>
</table> 
