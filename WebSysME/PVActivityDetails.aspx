<%@ Page Title="Activity Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVActivityDetails.aspx.vb" Inherits="WebSysME.PVActivityDetails" %>
<%@ Register Src="~/Controls/ProjectviewActivityDetailsControl.ascx" TagPrefix="uc1" TagName="ProjectviewActivityDetailsControl" %>
<%@ Register Src="~/Controls/PVGeneralActivityAttendantsControl.ascx" TagPrefix="uc1" TagName="PVGeneralActivityAttendantsControl" %>
<%@ Register Src="~/Controls/PVActivityFilesControl.ascx" TagPrefix="uc1" TagName="PVActivityFilesControl" %>
<%@ Register Src="~/Controls/PVActivityParticipantsUploadControl.ascx" TagPrefix="uc1" TagName="PVActivityParticipantsUploadControl" %>
<%@ Register src="~/Controls/ActivityParticipantsCapturing.ascx" tagname="ActivityParticipantsCapturing" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <link href="../Controls/Styles/theLineStyleSheet.css" rel="stylesheet" />
<style type="text/css">
    .auto-style1 {
        height: 22px;
    }
</style>
<div>
    <uc1:ProjectviewActivityDetailsControl runat="server" ID="ProjectviewActivityDetailsControl" />  
</div>
<center>
<div>
   <table>
         <tr>
        <td colspan="4"><center>
        <asp:LinkButton ID="lnkAttendants" runat="server" Text="Participants Selection"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
            <asp:LinkButton ID="lnkParticipantsCapturing" runat="server" Text="Participants Capturing"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkParticipantsUpload" runat="server" Text="Participants Upload"></asp:LinkButton>&nbsp;&nbsp;&nbsp |  &nbsp;&nbsp;&nbsp
        <asp:LinkButton ID="lnkFiles" runat="server" Text="File uploads" ></asp:LinkButton> </center></td>       
    </tr>   
     <tr><td colspan="4" class="auto-style1"><div class="CustomHr">.</div></td></tr>
    </table>
</div>
    </center>

<div>
    <uc1:PVGeneralActivityAttendantsControl runat="server" ID="PVGeneralActivityAttendantsControl" Visible="false" />
</div>
<div>
    <uc1:PVActivityFilesControl runat="server" ID="PVActivityFilesControl" Visible="false" />
</div>
<div>
<div>

    <uc1:ActivityParticipantsCapturing ID="ActivityParticipantsCapturing" runat="server" Visible="False" />

</div>
    <uc1:PVActivityParticipantsUploadControl runat="server" ID="PVActivityParticipantsUploadControl"  Visible="false"/>
</div>
<asp:TextBox ID="txtActivityID" runat="server" Visible="false"></asp:TextBox>
</asp:Content>
