<%@ Page Title="Distribution Plan" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DistributionPlan.aspx.vb" Inherits="WebSysME.DistributionPlan" %>
<%@ Register Src="~/Controls/DistributionBeneficiariesDetailsControl.ascx" TagName="DistributionsBeneficiaryControl" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <uc1:DistributionsBeneficiaryControl ID="ucDistributionsBeneficiaryControl" runat="server"  />
</asp:Content>
