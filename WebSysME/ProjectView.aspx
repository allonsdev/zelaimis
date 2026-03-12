<%@ Page Title="Project View" Language="vb" AutoEventWireup="false" CodeBehind="ProjectView.aspx.vb" Inherits="WebSysME.ProjectView1" MasterPageFile="~/Site.Master"  MaintainScrollPositionOnPostback="true"%>
<%@ Register Src="~/Controls/ProjectView.ascx" TagName="ProjectView" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <table>
       <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Projects List"></asp:LinkButton>
        </td>
    </tr> 
        <tr>
            <td colspan="2">
                <uc1:ProjectView ID="ucProjectControl" runat="server"  />
            </td>
        </tr>
    </table>
    
    
</asp:Content>
