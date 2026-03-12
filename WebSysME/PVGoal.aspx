<%@ Page Title="Project Goal" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVGoal.aspx.vb" Inherits="WebSysME.PVGoal" %>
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
<div style="padding-left:2%">
<table cellpadding="2" cellspacing="2" border="0" style="width:95%">
    <tr> 
		<td colspan="4" class="PageTitle"><h4>Project Goal</h4></td> 
	</tr>
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>

     <tr> 
		<td> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
            <td>&nbsp;</td>
    </tr>
    <tr>
        <td>

            <asp:textbox id="txtFinalGStatement" runat="server" TextMode="MultiLine" Rows="5" Columns="10"  CssClass="form-control" Height="98px" Width="975px"></asp:textbox> 

        </td>
    </tr>
    <tr><td>
        <br />
        <asp:Button ID="btnSave" runat="server" Text="Save"  CssClass="btn btn-default" Width ="193px" />

        </td></tr>
    </table>
 </div>
</asp:Content>
