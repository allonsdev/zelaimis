<%@ Page Title="School Based Activity Participants" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolBasedActivityParticipants.aspx.vb" Inherits="WebSysME.SchoolBasedActivityParticipants"  MaintainScrollPositionOnPostback="true"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <table cellpadding="4" cellspacing="0" border="0" style="width:90%;margin-left:2%"> 
	<tr> 
		<td colspan="2" class="PageTitle" style="height: 47px"><h4>School Based Activity Attendants/Recipients</h4></td> 
	</tr> 
        <tr>
           <td colspan="4"> 
            		<asp:Panel id="Panel1" width="95%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
        <tr>
            	<td >Name of School</td> 
        	<td style="width: 330px" ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td style="width: 330px" ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr><td><asp:textbox id="txtSchoolActivityId" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td><td><asp:textbox id="txtSchoolId" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td></tr>
	
    <tr><td>&nbsp</td></tr>
      
        
    <tr>
        <td>Project</td><td colspan="3"><asp:textbox id="txtProject" runat="server" CssClass="form-control" Enabled="False" Width="600px"></asp:textbox></td>
    </tr>  
        <tr>
        <td>Activity</td><td colspan="3"><asp:textbox id="txtActivity" runat="server" CssClass="form-control" Enabled="False" Width="600px"></asp:textbox></td>
    </tr>   
    <tr>
        <td>Date</td><td><asp:textbox id="txtDate" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox></td>
    </tr>  
               
	
	<tr> 
		<td >Attendant Type  </td><td > <asp:dropdownlist id="cboBeneficiaryType" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px"></asp:dropdownlist> </td> 
    <td>&nbsp;</td><td> </td>
    </tr>
        <tr><td>&nbsp</td></tr>  
    <tr><td colspan="3"><b>Commodities/Materials Received</b></td></tr>
    <tr>
                <td>Commdity</td><td><asp:dropdownlist id="cboCommodity" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px"></asp:dropdownlist></td>
            </tr>
             <tr>
                <td>Unity</td><td><asp:dropdownlist id="cboUnit" runat="server" CssClass="form-control" AutoPostBack="true" Width="300px"></asp:dropdownlist></td>
            </tr>
             <tr>
                <td>Quantity</td><td><asp:textbox id="txtQuantity" runat="server" CssClass="form-control" Width="300px"></asp:textbox></td>
            </tr>




    <tr>
		<td style="vertical-align:top">Attendants/Recipients</td>
         <td colspan="4">
            <telerik:RadGrid ID="radBeneficiaries" runat="server" Height="100%" 
                    AllowFilteringByColumn="True" AllowMultiRowSelection="True" CellPadding="0" Width="70%">
                    <MasterTableView AllowPaging="True"  PagerStyle-Mode="NextPrevNumericAndAdvanced"
                        AlternatingItemStyle-BackColor="#66ccff">

<AlternatingItemStyle BackColor="#66CCFF"></AlternatingItemStyle>

                        <PagerStyle AlwaysVisible ="true" Position="Top"/>
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="ObjectID" UniqueName="ObjectID" HeaderText="ObjectID" Display="false" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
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
<Selecting AllowRowSelect="True"></Selecting>
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
        </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="90%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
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
		</td> 
	</tr> 
    <tr>
        <td colspan="3">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Activities Details" Font-Bold="true"></asp:LinkButton>
        </td>
    </tr>
</table> 
</asp:Content>
