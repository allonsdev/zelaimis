<%@ Page Title="Dashboard Ben Profile" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DashboardBenProfile.aspx.vb" Inherits="WebSysME.DashboardBenProfile" %>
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

    <h3>Dashboard</h3>

    <table>
        <tr>
            <td>
               <telerik:RadHtmlChart runat="server" ID="DonutChart1" Width="520" Height="500" Transitions="true" >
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
                        <telerik:DonutSeries StartAngle="90"  HoleSize="65">
                            <LabelsAppearance Position="Center" DataFormatString="{0} %" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}%"></TooltipsAppearance>
                            <SeriesItems>
                                <telerik:PieSeriesItem BackgroundColor="#00adcc" Exploded="false" Name="Chipinge" Y="55.6"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#999999" Exploded="false" Name="Makoni" Y="2.8"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#777777" Exploded="false" Name="Chiredzi" Y="21.1"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#666666" Exploded="false" Name="Mwenezi" Y="4.7"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#555555" Exploded="false" Name="Buhera" Y="8.7"></telerik:PieSeriesItem>                               
                            </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>

            </td>

              <td>
                  <telerik:RadHtmlChart runat="server" ID="RadHtmlChart5" Width="400px" Height="400px" Transitions="true" >
                <ChartTitle Text="Beneficiaries By Sex">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="65">
                            <LabelsAppearance Position="Center" DataFormatString="{0}" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}"></TooltipsAppearance>
                            <SeriesItems>
                                <telerik:PieSeriesItem BackgroundColor="#00adcc" Exploded="false" Name="Female" Y="71577"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#cccccc" Exploded="false" Name="Male" Y="30702"></telerik:PieSeriesItem>
                                
                            </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>
              </td>
            <td>
               
               <telerik:RadHtmlChart runat="server" ID="RadHtmlChart6" Width="400px" Height="400px" Transitions="true" >
                <ChartTitle Text="Beneficiaries By Age Category">
                    <Appearance Align="Center" Position="Top">
                    </Appearance>
                </ChartTitle>
                <Legend>
                    <Appearance Position="Bottom" Visible="true">
                    </Appearance>
                </Legend>
                <PlotArea>
                    <Series>
                        <telerik:DonutSeries StartAngle="90"  HoleSize="65">
                            <LabelsAppearance Position="Center" DataFormatString="{0}" Visible="true"></LabelsAppearance>
                            <TooltipsAppearance Color="White" DataFormatString="{0}"></TooltipsAppearance>
                            <SeriesItems>
                                <telerik:PieSeriesItem BackgroundColor="#cccccc" Exploded="false" Name="<= 4" Y="76326"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#00adcc" Exploded="false" Name="5 - 7" Y="2867"></telerik:PieSeriesItem>
                                <telerik:PieSeriesItem BackgroundColor="#999999" Exploded="false" Name="8 - 12" Y="21677"></telerik:PieSeriesItem>                                
                                <telerik:PieSeriesItem BackgroundColor="#888888" Exploded="false" Name="13 - 17" Y="1732"></telerik:PieSeriesItem>
                            </SeriesItems>
                        </telerik:DonutSeries>
                    </Series>
                </PlotArea>
            </telerik:RadHtmlChart>
           </td>

        </tr>
        <tr><td colspan="3"><div class="CustomHr">.</div></td></tr> 
        <tr>
            <td colspan="3">
                <br /><br />
                  <div class="demo-container size-wide">
        <telerik:RadHtmlChart runat="server" ID="RadHtmlChart1" Height="400px" Width="800px">
             
            <PlotArea>

                <Series>
                    <telerik:ColumnSeries DataFieldY="Male">
                        <LabelsAppearance RotationAngle="-90" />
                        <TooltipsAppearance Color="White" />
                    </telerik:ColumnSeries>
                </Series>
                 <Series>
                    <telerik:ColumnSeries DataFieldY="Female">
                        <LabelsAppearance RotationAngle="-90" />
                        <TooltipsAppearance Color="White" />
                    </telerik:ColumnSeries>
                </Series>
               <XAxis DataLabelsField="Country">
                    <TitleAppearance Text="District">
                        <TextStyle Margin="20" />
                    </TitleAppearance>
                    <LabelsAppearance RotationAngle="-90" />
                    <MajorGridLines Visible="false" />
                    <MinorGridLines Visible="false" />
                </XAxis>
                <YAxis>
                    <TitleAppearance Text="No. of Clients">
                        <TextStyle Margin="20" />
                    </TitleAppearance>
                    <MinorGridLines Visible="false" />
                </YAxis>
            </PlotArea>
            <ChartTitle Text="Number of Clients by Country by Sex">
            </ChartTitle>
             <Legend>
                <Appearance BackgroundColor="Transparent" Position="Bottom" Visible="True">
                </Appearance>
            </Legend>
        </telerik:RadHtmlChart>
       </div>
            </td>
        </tr>
    </table>

    
</asp:Content>
