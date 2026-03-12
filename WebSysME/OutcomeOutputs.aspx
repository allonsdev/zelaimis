<%@ Page Title="Outcome Outputs" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="OutcomeOutputs.aspx.vb" Inherits="WebSysME.OutcomeOutputs" %>
<%@ Register Src="~/Controls/OutcomeOutputDetailsControl.ascx" TagName="OutcomeOutputDetailsControl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:OutcomeOutputDetailsControl runat="server" id="ucOutcomeOutputsDetails" />   
</asp:Content>





