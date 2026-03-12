<%@ Page Title="Project Summary Dashboard" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectSummaryDashboard.aspx.vb" Inherits="WebSysME.ProjectSummaryDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <style>
    .CustomHr {
    display: block;
    position: relative;
    padding: 0;
    margin: 8px auto;
    height: 0;
    width: 100%;
    max-height: 0;
    font-size: 1px;
    line-height: 0;
    clear: both;
    border: none;
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
}
</style>
    <H1>Project Data Summary</H1>
    <br/>
    <table>
        <tr>
            <td><asp:Label ID="Label1"  runat="server" >Project:</asp:Label></td>
            <td><asp:DropDownList ID="cboProjects" CssClass="form-control" Width="150px" runat="server" AutoPostBack="True"></asp:DropDownList></td>
            
        </tr>
        <tr>
            <td><asp:Label ID="Label2" runat="server" Text="Label">No. Of Objectives</asp:Label></td>
            <td><asp:TextBox ID="txtObjectives" CssClass="form-control" runat="server" Width="150px" Enabled="false"></asp:TextBox></td>
        </tr>
        
        <tr>
            <td><asp:Label ID="Label3" runat="server" Text="Label">No. Of Outcomes</asp:Label></td>
            <td><asp:TextBox ID="txtOutcomes" CssClass="form-control" runat="server" Width="150px" Enabled="false"></asp:TextBox></td>

            <td><asp:Label ID="Label4" runat="server" Text="Label">No. Of Outputs</asp:Label></td>
            <td><asp:TextBox ID="txtOutputs" runat="server"  CssClass="form-control" Width="150px" Enabled="false"></asp:TextBox></td>
        </tr>

        <tr>
            <td><asp:Label ID="Label5" runat="server" Text="No. of Male Adult Participants"></asp:Label></td>
            <td><asp:TextBox ID="txtMaleAdult" runat="server" CssClass="form-control" Width="150px" Enabled="false"></asp:TextBox></td>

            <td><asp:Label ID="Label6" runat="server" Text="No. of Female Adult Participants"></asp:Label></td>
            <td><asp:TextBox ID="txtFemaleAdult" runat="server"  CssClass="form-control" Width="150px" Enabled="false"></asp:TextBox></td>
        </tr>

        <tr>
            <td><asp:Label ID="Label7" runat="server" Text="No. of Male Youth Participants"></asp:Label></td>
            <td><asp:TextBox ID="txtmaleyouth" runat="server" CssClass="form-control" Width="150px" Enabled="false"></asp:TextBox></td>

            <td><asp:Label ID="Label8" runat="server" Text="No. of Female Youth Participants"></asp:Label></td>
            <td><asp:TextBox ID="txtfemaleyouth" runat="server" CssClass="form-control" Width="150px" Enabled="false"></asp:TextBox></td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                <telerik:RadHtmlChart runat="server" ID="DonutChart1" >
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="65">
                            <LabelsAppearance Position="Center" DataFormatString="{0} %" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}%"></TooltipsAppearance>
                            <SeriesItems>

                                 </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>
            </td>
        </tr>
    </table>
</asp:Content>
