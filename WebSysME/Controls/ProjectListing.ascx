<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectListing.ascx.vb" Inherits="WebSysME.ProjectListing" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<script type="text/javascript">
    function RowContextMenu(sender, eventArgs) {
        var menu = $find("<%=radMContextMenu.ClientID %>");
                    var evt = eventArgs.get_domEvent();

                    var index = eventArgs.get_itemIndexHierarchical();
                    document.getElementById("radGridClickedRowIndex").value = index;

                    sender.get_masterTableView().selectItem(sender.get_masterTableView().get_dataItems()[index].get_element(), true);

                    menu.show(evt);

                    evt.cancelBubble = true;
                    evt.returnValue = false;

                    if (evt.stopPropagation) {
                        evt.stopPropagation();
                        evt.preventDefault();
                    }
                }
            </script>
<div style="padding-left:2%">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
<table cellpadding="0" cellspacing="0" border="0" style="width:95%">
    <tr>
        <td>
            <h4>Project Listing</h4><br />
        </td>
    </tr>
    <tr><td><div class="CustomHr">.</div></td></tr>
    <tr> 
		<td> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td> 
            		<asp:button id="cmdAddNew" runat="server" Text="Add New Project" CssClass="btn btn-default" Width="150px"></asp:button><br /> </td>
    </tr>
    <tr>
        <td>
            <br /><br />
        </td>
    </tr>
    <tr>
        <td>Projects Status &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp<asp:DropDownList ID="cboActiveStatus" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList></td>
    </tr>
    <tr><td>&nbsp</td></tr>
    <tr>
            <td colspan="4">
                <input type="text" id="radGridClickedRowIndex" name="radGridClickedRowIndex" class="HiddenControl"/>
            <asp:TextBox ID="txtContext" runat="server" CssClass="HiddenControl" Visible="false">0</asp:TextBox>
            <asp:TextBox ID="txtMenuID" runat="server" Visible="false" >0</asp:TextBox>
                <telerik:RadGrid ID="radProjectListing" runat="server" Height="100%" 
                    AllowPaging="True" AllowFilteringByColumn="True" CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView  PagerStyle-Mode="NextPrevNumericAndAdvanced" DataKeyNames="Project">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridButtonColumn CommandName="ViewEdit" FilterControlAltText="Filter ViewEdit column" Text="Edit Project Brief" UniqueName="ViewEdit">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="OpenProject" FilterControlAltText="Filter column column" Text="Open" UniqueName="column">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID"
                                Display="false">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
<%--                            <telerik:GridBoundColumn DataField="CountryName" FilterControlAltText="Filter CountryName column" HeaderText="Country" UniqueName="CountryName">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridBoundColumn DataField="Project" Display="False" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ProjectCode" UniqueName="ProjectCode" HeaderText="ProjectCode">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Acronym" UniqueName="Acronym" HeaderText="Acronym">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StartDate" UniqueName="StartDate" HeaderText="StartDate">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FinalEvlDate" UniqueName="FinalEvlDate" HeaderText="FinalEvaluationDate">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EndDate" UniqueName="EndDate" HeaderText="EndDate">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TargetedNoOfBeneficiaries" UniqueName="TargetedNoOfBeneficiaries" HeaderText="Targeted No Of Beneficiaries">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="BenDescription" UniqueName="BenDescription" HeaderText="Participant Description">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn CommandName="GeoCoverage" FilterControlAltText="Filter GeoCoverage column" Text="Geo Coverage" UniqueName="GeoCoverage">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="PrjFiles" FilterControlAltText="Filter PrjFiles column" Text="Project Files" UniqueName="PrjFiles">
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

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings>
                         <ClientEvents OnRowContextMenu="RowContextMenu"></ClientEvents>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>                
            <telerik:RadContextMenu ID="radMContextMenu" runat="server" >
            </telerik:RadContextMenu>
                <script type="text/javascript">
                    function OnClientItemClickedHandler(sender, eventArgs) {
                        document.getElementById('<% Response.Write(txtContext.ClientID) %>').value = document.getElementById("radGridClickedRowIndex").value;
                        document.getElementById('<% Response.Write(txtMenuID.ClientID) %>').value = eventArgs.get_item().get_value()
                        alert(eventArgs.Item.Value);
                    }
            </script>
            </td>
        </tr>
    <tr><td>&nbsp</td></tr>
     <tr><td>
            <asp:Label ID="lblStatus" runat="server" Font-Bold="True" Font-Names="Sagoe UI" BackColor="Yellow" Visible="False"></asp:Label></td></tr>
     <tr><td>&nbsp</td></tr>
</table>
 </div>