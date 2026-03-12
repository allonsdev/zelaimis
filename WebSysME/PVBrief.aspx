<%@ Page Title="Project Brief" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVBrief.aspx.vb" Inherits="WebSysME.PVBrief" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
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
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
        top: 0px;
        left: 0px;
        border-left-style: none;
        border-left-color: inherit;
        border-left-width: medium;
        border-right-style: none;
        border-right-color: inherit;
        border-right-width: medium;
    }
 </style>
<asp:Panel ID="pnlProjects" runat="server" Width="100%">
<div style="margin-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
    
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Project Brief</h4></td> 
	</tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>   
	<tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>           
	<tr> 
        <td  >Project Name</td> 
        	<td colspan="3"><asp:textbox id="txtName" runat="server"  CssClass="form-control" Width="836px"></asp:textbox> </td> 		
	</tr>
    <tr> 
        <td  >Project Code</td> 
        	<td ><asp:textbox id="txtProjectCode" runat="server"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
		
        <td  >&nbsp;</td> 
        	<td >&nbsp;</td> 
	</tr> 
    <tr>
        <td>Active Status</td><td><asp:DropDownList ID="cboActiveStatus" runat="server" CssClass="form-control"></asp:DropDownList></td>
    </tr>
     <tr> 
		<td class="auto-style1" >Project Goal </td> 
        	<td colspan="3"><asp:textbox id="txtFinalGStatement" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control" Height="73px" Width="528px"></asp:textbox> </td> 
    </tr>
	<tr> 
		<td  >Project Manager</td> 
        	<td >
                <asp:DropDownList ID="cboProjectManager" runat="server" CssClass="form-control" Width="350px">
                </asp:DropDownList>
        </td> 
		<td >&nbsp;</td> 
        	<td >
                &nbsp;</td> 
	</tr> 
	
	<tr> 
		<td >Start Date</td> 
        	<td > <telerik:RadDatePicker ID="radStartDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 


        <td >End Date</td> 
        	<td > <telerik:RadDatePicker ID="RadEndDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar3" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput3" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td> 		
	</tr>    
    <tr>
        <td>Total Project Budget (USD)</td><td><asp:textbox id="txtProjectBudget" runat="server"  CssClass="form-control"></asp:textbox> </td>
        <td>&nbsp;</td><td>&nbsp;</td>
    </tr>     
    <tr> 
		<td  >Participants Description</td> 
        	<td><asp:textbox id="txtBenDescription" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
            <td class="auto-style1" >Stakeholder Description</td> 
        	<td><asp:textbox id="txtStakeholderDescription" runat="server" TextMode="MultiLine" Rows="5" Columns="40"  CssClass="form-control" Width="350px"></asp:textbox> </td> 
         </tr>
    
    <tr> 
		<td  >Targeted No Of Direct Participants</td> 
        	<td ><asp:textbox id="txtTargetedNoOfBeneficiaries" runat="server" CssClass="form-control"></asp:textbox> </td> 
		<td >&nbsp;</td> 
        	<td ><asp:textbox id="txtActualBeneficiaries" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td> 
	</tr> 
     <tr>
        <td>Men</td><td>
        <asp:TextBox ID="txtMen" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td>Women</td><td>
        <asp:TextBox ID="txtWomen" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>Boys</td><td>
        <asp:TextBox ID="txtBoys" runat="server" CssClass="form-control"></asp:TextBox>
        </td><td>Girls</td><td>
        <asp:TextBox ID="txtGirls" runat="server" CssClass="form-control"></asp:TextBox>
        </td>
    </tr>     
         
   
    <tr> 
		<td class="auto-style1" ></td> 
        	<td colspan="3" class="auto-style1"></td> 
    </tr>
    <tr>
        <td colspan="4"><asp:PlaceHolder ID="phCustomFields" runat="server"></asp:PlaceHolder></td>
    </tr>
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>   
	<tr> <td></td>
		<td colspan="2"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="75px"></asp:button> &nbsp;&nbsp
            <asp:button id="cmdClear" runat="server" Text="New" CssClass="btn btn-default" Width="75px" Visible="False"></asp:button>  &nbsp;&nbsp
            <asp:button id="cmdDelete" runat="server" Text="Delete" CssClass="btn btn-default" Width="75px" 
                OnClientClick="javascript:return confirm('Are you sure you want to delete this project?')"></asp:button> 
        </td>
	</tr> 
	<tr> 
		<td colspan="4"> 
			<asp:textbox id="txtProject" runat="server" Visible="false"></asp:textbox> 
		    <asp:TextBox ID="txtTotalReceived" runat="server" CssClass="form-control" Visible="False"></asp:TextBox>
            <asp:TextBox ID="txtTotalSpent" runat="server" CssClass="form-control" Visible="False"></asp:TextBox>
            <asp:TextBox ID="txtBalance" runat="server" CssClass="form-control" Enabled="False" Visible="False"></asp:TextBox>
		    <telerik:RadDatePicker ID="radFinalEvlDate" runat="server" MinDate="1900-01-01" Visible="False" Width="150px">
                <Calendar ID="Calendar4" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False" ViewSelectorText="x">
                </Calendar>
                <DateInput ID="Dateinput4" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                </DateInput>
            </telerik:RadDatePicker>
		</td> 
	</tr>   
    <tr><td>
        <asp:TextBox ID="txtAcronym" runat="server" CssClass="form-control" Visible="False"></asp:TextBox>
        </td><td colspan="3">
        <asp:DropDownList ID="cboStrategicObjective" runat="server" CssClass="form-control" Visible="False">
        </asp:DropDownList>
        <asp:DropDownList ID="cboKeyChangePromise" runat="server" CssClass="form-control" Visible="False">
        </asp:DropDownList>
        <asp:DropDownList ID="cboCountry" runat="server" CssClass="form-control" Visible="False" Width="350px">
        </asp:DropDownList>
        <br />
        <asp:DropDownList ID="cboGlobalProject" runat="server" CssClass="form-control" Visible="False" Width="821px" Height="16px">
        </asp:DropDownList>
        </td></tr>
</table>
</div>
</asp:Panel>
</asp:Content>
