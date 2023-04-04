<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectDashboard.ascx.vb" Inherits="WebSysME.ProjectDashboard" %>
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
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
        top: 0px;
        left: 0px;
        border-left-style: none;
        border-left-color: inherit;
        border-left-width: medium;
        border-right-style: none;
        border-right-color: inherit;
        border-right-width: medium;
    }
 </style>
    <table>
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Project Dashboard</h4></td> 
	</tr> 
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
        <tr><td>&nbsp</td></tr>
        <tr>
            <td>
               <telerik:RadHtmlChart runat="server" ID="DonutChart1" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Beneficiary Reach by District">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="10">
                            <LabelsAppearance Position="Center" DataFormatString="{0} %" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}%"></TooltipsAppearance>
                            <SeriesItems>
                                                     
                            </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>
           </td>
            <td>
                <telerik:RadHtmlChart runat="server" ID="DonutChart2" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Beneficiary Reach by Gender">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="10">
                            <LabelsAppearance Position="Center" DataFormatString="{0} %" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}%"></TooltipsAppearance>
                            <SeriesItems>
                                                     
                            </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>
            </td>
            <td>
                <telerik:RadHtmlChart runat="server" ID="DonutChart3" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Beneficiary Reach by Age Category">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="10">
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
