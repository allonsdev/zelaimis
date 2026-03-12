<%@ Page Title="Beneficiary Reach Pivot Grid" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="BeneficiaryReachPivotGrid.aspx.vb" Inherits="WebSysME.BeneficiaryReachPivotGrid" %>
<%@ Register Src="~/Controls/ReachByStrategyAreas.ascx" TagPrefix="uc1" TagName="ReachByStrategyAreas" %>
<%@ Register Src="~/Controls/ReachByProgrammeArea.ascx" TagPrefix="uc2" TagName="ReachByProgrammeArea" %>
<%@ Register Src="~/Controls/ReachByAreaOfGlobalDistinctiveness.ascx" TagPrefix="uc3" TagName="ReachByAreaOfGlobalDistinctiveness" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">   

    <table>
        <tr>
            <td>Select Dashboard</td><td><asp:dropdownlist id="cboDashboard" runat="server" CssClass="form-control" Width="365px" AutoPostBack="True">
            <asp:ListItem>--Select--</asp:ListItem>
            <asp:ListItem>Reach by Strategy Areas</asp:ListItem>
            <asp:ListItem>Reach by Programme Areas</asp:ListItem>
            <asp:ListItem>Reach by Areas of Global Distinctiveness</asp:ListItem>
            </asp:dropdownlist> </td>
        </tr>
    </table>


      <uc1:ReachByStrategyAreas runat="server" id="ReachByStrategyAreas" visible="false"/>
      <uc2:ReachByProgrammeArea runat="server" ID="ReachByProgrammeArea" visible="false"/>
      <uc3:ReachByAreaOfGlobalDistinctiveness runat="server" ID="ReachByAreaOfGlobalDistinctiveness" visible="false"/>
</asp:Content>
