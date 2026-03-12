<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="WebSysME._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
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

        .auto-style1 {
            height: 22px;
        }
    </style>
    <table cellpadding="4" style="width: 100%">
        <tr>
            <td style="width: 60%">
                <center>
                    <table>
                        <tr>
                           <td>&nbsp</td><td>
                               &nbsp;</td>
                        </tr>
                        <tr>
                           <td style="text-align:center" colspan="4"><h4 style="font-family:'Segoe UI';font-size:2em;font-weight:bold;color:#1B335D"> Electronic Data and Information Management System </h4></td>
                        </tr>
                        
                         <tr>
                           <td style="text-align:center" colspan="4">Licensed to:</td>
                        </tr>
                         <tr>
                           <td>
                               &nbsp;</td>
                        </tr>
                         <tr>
                           <td style="text-align:center" colspan="4">
                               <asp:Image runat="server" ID="imgCompanyLogo"/>
                           </td>
                        </tr>
                        <tr>                 
                          <td style="text-align:center" class="auto-style1" colspan="4">&nbsp;</td>                       
                        </tr>
                         <tr>                 
                          <td style="text-align:center" colspan="4">


                               <center>
                       <table>
                           <tr>
                                <td style="font-size:13px">&nbsp;<br />
                                     Welcome, <asp:Label ID=lblUser runat="server" Font-Bold="true" ForeColor="OliveDrab"></asp:Label><br />
                                            Today is <asp:Label runat="server" ID="lblDayDesc" Font-Bold="true"></asp:Label>, <asp:Label runat="server" ID="lblDay" Font-Bold="true"></asp:Label>
                                            <asp:Label runat="server" ID="lblMonth" Font-Bold="true"></asp:Label> <asp:Label runat="server" ID="lblYear" Font-Bold="true"></asp:Label>.
                                    <fieldset>
                                        <legend>
                                        </legend>
                                            <asp:Panel ID="pnlNotifications" runat="server" Width="400px" Height="150px">
                                                            &nbsp;
                                                You have <asp:Label runat="server" ID="lblNotifications" Text="0" ForeColor="Red"></asp:Label> notifications.
                                            </asp:Panel>
                                    </fieldset>
                                </td>
                           </tr>
                       </table>
                </center>



                          </td>                       
                        </tr>
                        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
                  <tr>  <td style="text-align:center" colspan="4"><H3>
                      Organisational Reach</td> </tr>
                        <tr>
                            <td colspan="4" style="text-align:center">
                                <asp:Label ID="lblTotalReach" runat="server" Text="" style="font-size: medium; font-weight: 700"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                               
                            </td>
                        </tr>
                        <tr>   
                                                         <td>
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart1" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Objectives">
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
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart2" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Goal Areas">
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
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart3" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Key Expected Results">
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
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart4" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Outputs">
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
                        
                                                 <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
                        <tr><td>
                        
                        <tr>
                            <td>
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart5" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Outcomes">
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
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart6" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Strategic Key Interventions">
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
               <telerik:RadHtmlChart runat="server" ID="DonutChart4" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Project">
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
                <ChartTitle Text="Reach by Age Category">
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

        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
                        <tr>
                            <td>
                            <telerik:RadHtmlChart runat="server" ID="DonutChart2" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Gender">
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

                               <telerik:RadHtmlChart runat="server" ID="RadHtmlChartReachByGroupTypes" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Group Type">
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
                <telerik:RadHtmlChart runat="server" ID="RadHtmlChartDisabilityStatus" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Disability Status">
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
                <telerik:RadHtmlChart runat="server" ID="RadHtmlChartDisabilities" Width="300" Height="300" Transitions="true" >
                <ChartTitle Text="Reach by Disabilities">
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
            <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
                                <tr>

                                     <td colspan ="2">
               <telerik:RadHtmlChart runat="server" ID="DonutChart1" Width="700" Height="700" Transitions="true" >
                <ChartTitle Text="Reach by District">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="20">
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
                   </center>
            </td>
    </table>
</asp:Content>
