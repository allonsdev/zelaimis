<%@ Page Title="Staff Next Of KinDetails" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffNextOfKinDetails.aspx.vb" Inherits="WebSysME.StaffNextOfKinDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
      <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="padding-left:2%">
    <table width="90%" cellpadding="2">
    <tr>
        <td>
            <h3>Staff Member Details</h3>
        </td>
    </tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td> Name(s) </td><td><asp:TextBox runat="server" ID="txtName" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Surname </td><td><asp:TextBox runat="server" ID="txtSurname" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>
     <tr>
        <td> National ID Number </td><td><asp:TextBox runat="server" ID="txtNationalIDNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Contact Number </td><td><asp:TextBox runat="server" ID="txtContactNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>
   
     <tr>
        <td colspan="3">
            <h4>Next of Kin Details</h4>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
     <tr>
        <td> Firstname </td><td>
                            <asp:TextBox runat="server" ID="txtSalaray0" CssClass="form-control" Width="250px"></asp:TextBox></td>    
        <td> Surname </td><td><asp:TextBox runat="server" ID="txtSalaray" CssClass="form-control" Width="250px"></asp:TextBox></td>      
    </tr>
    
     <tr>
        <td> Relationship to Staff member </td><td>
                            <asp:DropDownList runat="server" ID="cboRelationship" CssClass="form-control" Width="120px">
                                <asp:ListItem>Spouse</asp:ListItem>
                                <asp:ListItem>Parent</asp:ListItem>
                                <asp:ListItem>Sibling</asp:ListItem>
                                <asp:ListItem>Child</asp:ListItem>
                                <asp:ListItem>Aunt/Uncle</asp:ListItem>
                                <asp:ListItem>Nephew/Niece</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                            </asp:DropDownList></td>
        <td> Contact Number </td><td>
                            <asp:TextBox runat="server" ID="txtSalaray1" CssClass="form-control" Width="250px"></asp:TextBox></td>
    </tr>
    <tr>
         <td> Physical Address </td><td><asp:TextBox runat="server" ID="txtWorkStation" CssClass="form-control" Width="250px" Height="70px" TextMode="MultiLine"></asp:TextBox></td>   
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>

    <tr>
        <td><asp:textbox id="txtStaffID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td><td> <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-default" Width="275px"></asp:button> </td>
    </tr>
    <tr>
    <td></td>
    </tr>
    </table>
    </div>
</asp:Content>
