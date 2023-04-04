<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="TestUserControl1.ascx.vb" Inherits="WebSysME.TestUserControl1" %>
<table>
    <tr><td>User Control 1</td><td>
        <asp:TextBox ID="txtFirstname" runat="server">Leslie</asp:TextBox>
        </td></tr>
    <tr><td>Surname</td>
        <asp:Button ID="Button1" runat="server" Text="Button" />
        <td>
        <asp:TextBox ID="txtSurname" runat="server">Nyakudya</asp:TextBox>
        </td>       
    </tr>
</table>
<asp:Button ID="Button2" runat="server" Text="Button" />
