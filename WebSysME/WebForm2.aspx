<%@ Page Title="WebForm2" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="WebForm2.aspx.vb" Inherits="WebSysME.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadTreeView ID="tvwReportsCategories" CausesValidation="false" runat="server" Width="200px" Enabled="true">
    </telerik:RadTreeView>
    <asp:TextBox ID="txtCompositeValue" runat="server" ></asp:TextBox>
</asp:Content>
