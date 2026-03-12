<%@ Page Title="Indicator Achievements By Country" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndicatorAchievementsByCountry.aspx.vb" Inherits="WebSysME.IndicatorAchievementsByCountry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <table>
        <tr><td>Project </td><td>
            <asp:DropDownList ID="cboProject" runat="server" AutoPostBack="true" CssClass="form-control">
            </asp:DropDownList>
            </td></tr>
        <tr><td>Year</td><td>           
                               <asp:DropDownList id="cboYear" runat="server" CssClass="form-control" Width="200px" AutoPostBack="True"></asp:DropDownList>
                         </td></tr>
        <tr>
            <td>Indicator</td><td>
            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"></asp:TextBox>
            </td>
        </tr>
        <tr> 
		<td colspan="2"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
        <tr><td colspan ="2">
             <telerik:RadHtmlChart ID="RadHtmlChart4" runat="server" Width="800px">
                 <PlotArea>
                <Series>
                <telerik:ColumnSeries DataFieldY="Target" Name="Target">
                    <LabelsAppearance RotationAngle="-90" />
                    <TooltipsAppearance DataFormatString="{0}" />
                    <LabelsAppearance Visible="false" />
                </telerik:ColumnSeries>
            </Series>
            <Series>
                <telerik:ColumnSeries DataFieldY="Achievement" Name="Achievement">
                    <LabelsAppearance RotationAngle="-90" />
                    <TooltipsAppearance Color="White" />
                    <LabelsAppearance Visible="false" />
                </telerik:ColumnSeries>
            </Series>
            <XAxis DataLabelsField="Country">
            </XAxis>
            <YAxis >
                <%--<LabelsAppearance DataFormatString="{0}" />--%>
            </YAxis>
        </PlotArea>
        <Legend>
            <Appearance Position="Bottom" />
        </Legend>
        <ChartTitle Text="Indicator Tracking by Country - Achievements vs Target">
        </ChartTitle>
    </telerik:RadHtmlChart>
            </td></tr>
    </table>


   




</asp:Content>
