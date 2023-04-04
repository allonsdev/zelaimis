<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectviewActivityDetailsControl.ascx.vb" Inherits="WebSysME.ProjectviewActivityDetailsControl" %>
<%@ Register Src="~/Controls/PVGeneralActivityAttendantsControl.ascx" TagPrefix="uc1" TagName="PVGeneralActivityAttendantsControl" %>

<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />

<div>
<table cellpadding="3" cellspacing="0" border="0" style="width:70%;margin-left:2%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Activity Details</h4></td> 
	</tr> 
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>       
   <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
   <tr><td>&nbsp</td></tr>
     <tr> 
		<td >Organization</td> 
        	<td colspan="3"><asp:dropdownlist id="cboOrganization" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist> </td> 
	</tr> 
     <tr> 
		<td >Project</td> 
        	<td colspan="3"><asp:dropdownlist id="cboProject" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True"></asp:dropdownlist> </td> 
	</tr> 
    <tr> 
		<td class="auto-style1" >District</td> 
        	<td colspan="3" class="auto-style1"><asp:dropdownlist id="cboDistrict" runat="server" CssClass="form-control" Width="600px"></asp:dropdownlist> </td> 
	</tr>     
	<tr> 
		<td class="auto-style1" >Activity</td> 
        	<td colspan="3" class="auto-style1"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Width="600px"></asp:dropdownlist> </td> 
	</tr> 
    <tr>
        <td >Leading Staff Member</td> 
        	<td ><asp:dropdownlist id="cboStaff" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
    </tr>
	<tr> 
		<td >Subject</td> 
        	<td ><asp:textbox id="txtSubject" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
    <tr>
        <td >Description</td> 
        	<td colspan="3"><asp:textbox id="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Width="600px"></asp:textbox> </td> 
    </tr>
    <tr>
        <td class="auto-style1">Place/Site</td>
        <td class="auto-style1"> <asp:textbox id="txtActivitySite" runat="server" CssClass="form-control"></asp:textbox>  </td>
    </tr>
    <tr>
        <td>Start Date</td>
        <td>
            <telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>
        
    </tr> 
    <tr>
         <td>End Date</td>
        <td>
            <telerik:RadDatePicker ID="radEnd" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput2" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker>
        </td>

    </tr>
    <tr>
        <td class="auto-style2">Activity Status</td>
        <td class="auto-style2"><asp:dropdownlist id="cboActivityStatus" runat="server" CssClass="form-control"></asp:dropdownlist> </td>
    </tr>
	
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default"></asp:button> &nbsp
                    <asp:button id="cmdClear" runat="server" Text="Clear" CssClass="btn btn-default"></asp:button>
     </td> 
	</tr> 
	<tr> 
		<td colspan="4" class="auto-style2"> 
			<asp:TextBox id="txtGeneralActivityID" runat="server" CssClass="HiddenControl"></asp:TextBox> <asp:dropdownlist id="cboCountry" runat="server" CssClass="form-control" Width="600px" AutoPostBack="True" Visible="False"></asp:dropdownlist> <br />
		</td> 
	</tr> 
     
</table> 
</div>

