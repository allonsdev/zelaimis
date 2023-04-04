<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ComplementaryListboxesOrderable.ascx.vb" Inherits="WebSysME.ComplementaryListboxesOrderable" %>
<%@ Register TagPrefix="dw" Assembly="WebSysME" Namespace="WebSysME" %>
<table id="Table4" bordercolor="#000000" cellspacing="1" cellpadding="1" width="100%" border="0">
    <tr>
        <td width="40%">
                <asp:Label ID="lblAvailableOptions" runat="server" Font-Bold="True"></asp:Label>
        </td>
        <td align="center" width="10%"></td>
        <td width="40%">
            <asp:Label ID="lblSelectedOptions" runat="server" Font-Bold="True"></asp:Label>
        </td>
        <td align="center" width="10%"></td>
    </tr>
    <tr>
        <td width="40%" style="vertical-align:top">
            <dw:ListboxWithViewState ID="lstAvailableOptions" SelectionMode="Multiple" DataValueField="GroupID" DataTextField="Name"
                Rows="7" Width="100%" runat="server" CssClass="form-control">
            </dw:ListboxWithViewState></td>
        <td width="10%" style="vertical-align: middle; text-align: center">
            <asp:Button ID="cmdMoveSelected" Width="40px" runat="server" Text=">" CssClass="btn btn-default"></asp:Button><br />
            <asp:Button ID="cmdMoveAll" Width="40px" runat="server" Text=">>" CssClass="btn btn-default"></asp:Button><br />
            <asp:Button ID="cmdRemoveSelected" Width="40px" runat="server" Text="<" CssClass="btn btn-default"></asp:Button><br />
            <asp:Button ID="cmdRemoveAll" Width="40px" runat="server" Text="<<" CssClass="btn btn-default"></asp:Button><br />
        </td>
        <td width="40%" style="vertical-align:top">
            <dw:ListboxWithViewState ID="lstSelectedOptions" SelectionMode="Multiple" DataValueField="GroupID" DataTextField="Name"
                Rows="7" Width="100%" runat="server"  CssClass="form-control">
                <asp:ListItem></asp:ListItem>
            </dw:ListboxWithViewState></td>
        <td width="10%" style="vertical-align: middle; text-align: center">
            <asp:Button ID="cmdMoveUp" Width="40px" runat="server" Text="/\" CssClass="btn btn-default"></asp:Button><br />
            <asp:Button ID="cmdMoveDown" Width="40px" runat="server" Text="\/" CssClass="btn btn-default"></asp:Button><br />
            
        </td>
    </tr>
</table>
