<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectActiviesParticipationMatrixControl.ascx.vb" Inherits="WebSysME.ProjectActiviesParticipationMatrixControl" %>
<%@ Register Src="~/Controls/IndvBensProjectActivityParticipationMatrix.ascx" TagPrefix="uc1" TagName="IndvBensProjectActivityParticipationMatrix" %>
<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div>
<table style="margin-left:2%" width="90%">
        <tr>
            <td colspan="2">
                <h4>Beneficiary Participation in Project Activities</h4>
            </td>
        </tr>
        <tr><td colspan="2"><div class="CustomHr">.</div></td></tr>
        <tr> 
		<td colspan="2"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
         <tr><td>Participant Type</td>
             <td><asp:DropDownList ID="cboParticipantType" runat="server" AutoPostBack="true" CssClass="form-control">
            </asp:DropDownList></td></tr>
    </table>
        </div>
<div>
    <uc1:IndvBensProjectActivityParticipationMatrix runat="server" ID="IndvBensProjectActivityParticipationMatrix" Visible="false" />
</div>