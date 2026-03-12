<%@ Page Title="Tertiary Institutions" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TertiaryInstitutions.aspx.vb" Inherits="WebSysME.TertiaryInstitutions" %>

<%@ Register Src="~/Controls/tertiaryInstitutionsControl.ascx" TagName="SchoolsControl" TagPrefix="uc1" %>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
     <uc1:SchoolsControl ID="ucSchoolsControl" runat="server"  />
</asp:Content>
