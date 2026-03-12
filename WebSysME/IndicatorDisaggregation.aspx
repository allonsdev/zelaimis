<%@ Page Title="Indicator Disaggregation" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndicatorDisaggregation.aspx.vb" Inherits="WebSysME.IndicatorDisaggregation" %>
<%@ Register Src="~/Controls/ComplementaryListboxesOrderable.ascx" TagName="ComplementaryListboxesOrderable"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div style="margin-left:2%">
            <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
                <tr> 
		<td colspan="4" class="PageTitle"><h4>Indicator Disaggregation</h4></td> 
	</tr>
    <tr>
        <td colspan="2">
 
        </td>
    </tr>
        <tr>
            <td>IIndicator</td><td> 
			<asp:dropdownlist id="cboIndicator" runat="server" CssClass="form-control"  AutoPostBack="True"></asp:dropdownlist> 
			</td>
        </tr>
           <tr>
        <td colspan="2">
 
        </td>
    </tr>      
        <tr><td></td>
            <td colspan="2"> <uc2:ComplementaryListboxesOrderable ID="ucComplementaryListboxesOrderable" runat="server" CssClass="form-control"></uc2:ComplementaryListboxesOrderable></td></tr>
  <tr>
      <td></td><td><asp:button id="cmdSave" runat="server" Text="Save" class="btn btn-default" Width="75px"></asp:button></td>
  </tr>
                <tr><td>&nbsp</td></tr>

<tr>
    <td>Indicator Label</td>
    <td> 
			<asp:dropdownlist id="cboIndicatorLabel" runat="server" CssClass="form-control"  AutoPostBack="True"></asp:dropdownlist> 
			</td>
</tr>
                <tr>
    <td>Indicator Label Values</td>
    <td>
        <telerik:RadGrid ID="radLabelValues" runat="server" AllowFilteringByColumn="True" AllowMultiRowSelection="True" CellPadding="0" Height="100%" AutoGenerateColumns="False">
            <MasterTableView AllowPaging="True" AlternatingItemStyle-BackColor="#66ccff" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                <AlternatingItemStyle BackColor="#66CCFF" />
                <PagerStyle AlwaysVisible="True" Position="Top" />
                <CommandItemSettings ExportToPdfText="Export to Pdf" />
                <Columns>
                    <telerik:GridBoundColumn DataField="ObjectID" Display="false" HeaderText="ObjectID" UniqueName="ObjectID">
                        <ColumnValidationSettings>
                            <ModelErrorMessage Text="" />
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn UniqueName="Delete">
                        <ItemTemplate>
                            <asp:ImageButton ID="imgEdit" runat="server" AlternateText="Cancel" CausesValidation="False" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ObjectID")%>' CommandName="Delete" ImageUrl="~/images/Delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove from the Indicator Label Values?')" ToolTip="Click to remove " Visible="false" />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column" UniqueName="chkRowSelect">
                    </telerik:GridClientSelectColumn>
                    <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Description" UniqueName="Description">
                        <ColumnValidationSettings>
                            <ModelErrorMessage Text="" />
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>
                </Columns>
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
            </MasterTableView>
            <ClientSettings EnablePostBackOnRowClick="true">
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <FilterMenu EnableImageSprites="False">
            </FilterMenu>
        </telerik:RadGrid>
                    </td>
</tr>
                <tr>
      <td></td><td><asp:button id="cmdSaveIndicatorLabelValues" runat="server" Text="Save" class="btn btn-default" Width="75px"></asp:button></td>
  </tr>




                  </table>
       </div>
</asp:Content>
