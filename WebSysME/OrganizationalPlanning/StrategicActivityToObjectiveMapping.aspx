<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StrategicActivityToObjectiveMapping.aspx.vb" Inherits="WebSysME.StrategicActivityToObjectiveMapping" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
     <div>
      <table style="margin-left:2%">
        <tr>
            <td colspan="6">
                <h4>Strategic Activity to Objective Mapping</h4>
            </td>
        </tr>
           <tr>
               <td colspan="6"><div class="CustomHr">.</div></td>
           </tr>
            <tr> 
		<td colspan="6"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 

           	<tr>
		<td >Strategic Objective</td> 
        	<td><asp:dropdownlist id="cboStrategicObjectives" runat="server" CssClass="form-control" AutoPostBack="True"></asp:dropdownlist><br /> </td> 
	</tr> 
    <tr><td>&nbsp</td></tr>
     <tr>
        <td colspan="2">Show Strategic Activities mapped to the selected Strategic Objective Only? 
            <asp:CheckBox ID="chkShowSelectedOnly" runat="server" AutoPostBack="True" />
        </td>
    </tr>  
     <tr><td>&nbsp</td></tr>
	<tr><td style="vertical-align:top">Strategic Activities</td>
        <td><telerik:RadGrid ID="radStrategicActivities" runat="server" GridLines="None" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="100%">
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="StrategicActivityID" UniqueName="StrategicActivityID" HeaderText="StrategicActivityID"
                                Display="false">                            
                            </telerik:GridBoundColumn>
                            <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter chkRowSelect column"
                            UniqueName="chkRowSelect">
                        </telerik:GridClientSelectColumn>
                             <telerik:GridBoundColumn DataField="StrategicActivity" UniqueName="StrategicActivity" HeaderText="StrategicActivity"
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
	
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:TextBox id="txtObjectiveOutcomeID" runat="server" CssClass="HiddenControl"></asp:TextBox> 
		</td> 
	</tr> 
</table> 
</div>       
</asp:Content>
