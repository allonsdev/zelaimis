<%@ Page Title="Schools To Project Mapping" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolsToProjectMapping.aspx.vb" Inherits="WebSysME.SchoolsToProjectMapping" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <table cellpadding="3" cellspacing="0" border="0" style="width:90%;margin-left:2%"> 
       
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Schools Project Mapping</h4></td> </tr>
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>
            <tr> 
		<td >Project</td> 
        	<td> <asp:dropdownlist id="cboProjects" runat="server" CssClass="form-control" ></asp:dropdownlist></td> 
	</tr> 
         <tr>
     <td style="vertical-align:top">Schools</td>   <td colspan="3"><br />
            <telerik:RadGrid ID="radObjects" runat="server" GridLines="None" Height="100%" 
                    AllowFilteringByColumn="True" CellPadding="0" Width="80%" AllowMultiRowSelection="True">
                    <MasterTableView AutoGenerateColumns="True" AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ObjectID" UniqueName="ObjectID" HeaderText="ObjectID" Display="false" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                           <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect" >
                        </telerik:GridClientSelectColumn>                        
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

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                        <Selecting AllowRowSelect="True" />
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td>
    </tr>
       <tr><td>

           </td><td>
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="150px"></asp:button> </td></tr>
	<tr> 
		<td colspan="2"> 
			<asp:TextBox  id="txtProjectObjectID" runat="server" Visible="false" ></asp:TextBox> 
		</td> 
	</tr> 
    </table>

</asp:Content>
