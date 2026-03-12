<%@ Page Title="My Dashboard" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MyDashboard.aspx.vb" Inherits="WebSysME.MyDashboard" MaintainScrollPositionOnPostback="true" %>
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
     <h3>Dashboard</h3>
    
    <table cellpadding="2" cellspacing="2" border="0" style="width:90%;margin-left:2%">
        <tr>
            <td style="vertical-align:top">
                <table>
                      <tr>
                          <td style="vertical-align:top">Year</td>
                          <td style="vertical-align:top">           
                               <asp:DropDownList id="cboYear" runat="server" CssClass="form-control" Width="200px" AutoPostBack="True"></asp:DropDownList>
                         <br />
                          </td>
                         
                      </tr>
                    <tr>
                        <td colspan="2">
                            
            <telerik:RadGrid ID="radIndicatorListing" runat="server" Height="100%" AllowMultiRowSelection="True"
                      CellPadding="0" Width="80%" AutoGenerateColumns="False">
                        <GroupingSettings CaseSensitive="False" />
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                    <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="True" AllowPaging="True"
                    AllowSorting="True" CommandItemDisplay="Top" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <EditFormSettings>
                            <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                            </EditColumn>
                        </EditFormSettings>
                        <Columns>
                              <telerik:GridClientSelectColumn FilterControlAltText="Filter column column" HeaderText="Select" UniqueName="column">
                              </telerik:GridClientSelectColumn>
                              <telerik:GridBoundColumn DataField="IndicatorID" Display="false" HeaderText="IndicatorID" UniqueName="IndicatorID">
                                  <ColumnValidationSettings>
                                      <ModelErrorMessage Text="" />
                                  </ColumnValidationSettings>
                              </telerik:GridBoundColumn>
                              <telerik:GridBoundColumn DataField="Project" FilterControlAltText="Filter Project column" HeaderText="Project" UniqueName="Project">
                                  <ColumnValidationSettings>
                                      <ModelErrorMessage Text="" />
                                  </ColumnValidationSettings>
                              </telerik:GridBoundColumn>
                              <telerik:GridBoundColumn DataField="IndicatorType" FilterControlAltText="Filter IndicatorType column" HeaderText="Indicator Type" UniqueName="IndicatorType">
                                  <ColumnValidationSettings>
                                      <ModelErrorMessage Text="" />
                                  </ColumnValidationSettings>
                              </telerik:GridBoundColumn>
                              <telerik:GridBoundColumn DataField="Name" HeaderText="Name" UniqueName="Name">
                                  <ColumnValidationSettings>
                                      <ModelErrorMessage Text="" />
                                  </ColumnValidationSettings>
                              </telerik:GridBoundColumn>
                          </Columns>

<PagerStyle Mode="NextPrevNumericAndAdvanced"></PagerStyle>
                    </MasterTableView>                   
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                             <br />
                        </td>
                    </tr>
                  </table>
            </td> 
            
            <td style="vertical-align:top">
                <table>

                    <tr><td>
                               <asp:Button ID="cmdViewIndicatorTracking" runat="server" Text="View Tracking for Selected Indicators and Year" Width="800px" class="btn btn-default" />

                        </td></tr>
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>
                    <tr style="background-color:skyblue;align-content:center"><td style="text-align:center">RESULTS

                        </td></tr>
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>
                     <tr>
                         <td>
                                   <telerik:RadHtmlChart runat="server" ID="LineChart" Width="800px" Height="500px">
            <Appearance>
                <FillStyle BackgroundColor="Transparent"></FillStyle>
            </Appearance>
            <ChartTitle Text="Indicator Tracking by Month">
                <Appearance Align="Center" BackgroundColor="Transparent" Position="Top">
                </Appearance>
            </ChartTitle>
            <Legend>
                <Appearance BackgroundColor="Transparent" Position="Bottom">
                </Appearance>
            </Legend>
            <PlotArea>
                <Appearance>
                    <FillStyle BackgroundColor="Transparent"></FillStyle>
                </Appearance>
                <XAxis AxisCrossingValue="0" Color="black" MajorTickType="Outside" MinorTickType="Outside"
                    Reversed="false">
                    <Items>
                        <telerik:AxisItem LabelText="January"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="February"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="March"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="April"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="May"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="June"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="July"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="August"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="September"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="October"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="November"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="December"></telerik:AxisItem>
                    </Items>
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Months">
                    </TitleAppearance>
                </XAxis>
                <YAxis AxisCrossingValue="0" Color="black" MajorTickSize="1" MajorTickType="Outside"
                     MinorTickSize="1" MinorTickType="Outside" MinValue="0" Reversed="false" MaxValue="400"
                    Step="50">
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Achievement">
                    </TitleAppearance>
                </YAxis>
                <Series>
                   
                </Series>
            </PlotArea>
        </telerik:RadHtmlChart>
                             <br /><br /><br />
                         </td>
                     </tr> 
                    
                    
                    <tr><td>
                        <br />
                        Cumulative Achievements<br />

                        <telerik:RadHtmlChart runat="server" ID="RadHtmlChart5" Width="800px" Height="500px">
            <Appearance>
                <FillStyle BackgroundColor="Transparent"></FillStyle>
            </Appearance>
            <ChartTitle Text="Cumulative Indicator Tracking by Month">
                <Appearance Align="Center" BackgroundColor="Transparent" Position="Top">
                </Appearance>
            </ChartTitle>
            <Legend>
                <Appearance BackgroundColor="Transparent" Position="Bottom">
                </Appearance>
            </Legend>
            <PlotArea>
                <Appearance>
                    <FillStyle BackgroundColor="Transparent"></FillStyle>
                </Appearance>
                <XAxis AxisCrossingValue="0" Color="black" MajorTickType="Outside" MinorTickType="Outside"
                    Reversed="false">
                    <Items>
                        <telerik:AxisItem LabelText="January"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="February"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="March"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="April"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="May"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="June"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="July"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="August"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="September"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="October"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="November"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="December"></telerik:AxisItem>
                    </Items>
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Months">
                    </TitleAppearance>
                </XAxis>
                <YAxis AxisCrossingValue="0" Color="black" MajorTickSize="1" MajorTickType="Outside"
                     MinorTickSize="1" MinorTickType="Outside" MinValue="0" Reversed="false" MaxValue="400"
                    Step="50">
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Achievement">
                    </TitleAppearance>
                </YAxis>
                <Series>
                   
                </Series>
            </PlotArea>
        </telerik:RadHtmlChart>




                        </td></tr>
                     
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>
                     <tr>
                         <td>
                                   <telerik:RadHtmlChart runat="server" ID="RadHtmlChart4" Width="800px" Height="500px">
            <Appearance>
                <FillStyle BackgroundColor="Transparent"></FillStyle>
            </Appearance>
            <ChartTitle Text="Indicator Tracking by Quarter">
                <Appearance Align="Center" BackgroundColor="Transparent" Position="Top">
                </Appearance>
            </ChartTitle>
            <Legend>
                <Appearance BackgroundColor="Transparent" Position="Bottom">
                </Appearance>
            </Legend>
            <PlotArea>
                <Appearance>
                    <FillStyle BackgroundColor="Transparent"></FillStyle>
                </Appearance>
                <XAxis AxisCrossingValue="0" Color="black" MajorTickType="Outside" MinorTickType="Outside"
                    Reversed="false">
                    <Items>
                        <telerik:AxisItem LabelText="Q1"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="Q2"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="Q3"></telerik:AxisItem>
                        <telerik:AxisItem LabelText="Q4"></telerik:AxisItem>                 
                    </Items>
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Quarter">
                    </TitleAppearance>
                </XAxis>
                <YAxis AxisCrossingValue="0" Color="black" MajorTickSize="1" MajorTickType="Outside"
                     MinorTickSize="1" MinorTickType="Outside" MinValue="0" Reversed="false" MaxValue="400"
                    Step="50">
                    <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                    </LabelsAppearance>
                    <TitleAppearance Position="Center" RotationAngle="0" Text="Achievement">
                    </TitleAppearance>
                </YAxis>
                <Series>
                   
                </Series>
            </PlotArea>
        </telerik:RadHtmlChart>
                             <br /><br /><br />
                         </td>
                     </tr>  
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>    
                     <tr>
                         <td>
                                <table>
                                    <tr><td>Specify Indicator: </td>
                                            <td><asp:DropDownList id="cboIndicatorsList" runat="server" CssClass="form-control" Width="400px" AutoPostBack="True"></asp:DropDownList></td>
                                    </tr>
                                </table>     
                        </td>
                    </tr>  
                     <tr>
                                    <td style="vertical-align:top">Selected Indicator:  <asp:Label ID="lblIndicator" runat="server" Font-Bold="true"></asp:Label><br /><br /><br /></td>
                                    
                               </tr>
                    <tr>
                        <td>
                                  <telerik:RadHtmlChart ID="RadHtmlChart1" runat="server" Width="800px">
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
                        <XAxis DataLabelsField="Month">                        
                        </XAxis>
                        <YAxis >
                            <%--<LabelsAppearance DataFormatString="{0}" />--%>
                        </YAxis>
                    </PlotArea>
                    <Legend>
                        <Appearance Position="Bottom" />
                    </Legend>
                    <ChartTitle Text="Indicator Tracking - Achievements vs Targets">
                    </ChartTitle>
                </telerik:RadHtmlChart>
                        </td>
                    </tr>
                   
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>  
                    <tr><td>&nbsp</td></tr>    
                    <tr>
                        <td>
                            <table>
                                <tr><td>Specify Month: </td>
                                    <td><asp:DropDownList id="cboMonths" runat="server" CssClass="form-control" Width="400px" AutoPostBack="True"></asp:DropDownList></td>
                                </tr>
                            </table>     
                        </td>
                    </tr>  
                    <tr>
                          <td>
                            <table>
                                <tr>
                                    <td>Selected Month: </td>
                                    <td><asp:Label ID="lblMonth" runat="server" Font-Bold="True"></asp:Label></td>
                               </tr>
                            </table>
                        </td>
                    </tr> 
                    <tr>
                        <td>
                            <telerik:RadHtmlChart ID="RadHtmlChart2" runat="server" Width="800px">
                                <PlotArea>
                                <%-- <Series>
                                    <telerik:ColumnSeries DataFieldY="Target" Name="Target">
                                        <LabelsAppearance RotationAngle="-90" />
                                        <TooltipsAppearance DataFormatString="{0}" />
                                        <LabelsAppearance Visible="false" />
                                    </telerik:ColumnSeries>                            
                                </Series>--%>
                        <Series>
                    <telerik:ColumnSeries DataFieldY="Achievement" Name="Achievement">
                        <LabelsAppearance RotationAngle="-90" />
                        <TooltipsAppearance Color="White" />
                         <LabelsAppearance Visible="false" />
                    </telerik:ColumnSeries>
                </Series>                
                        <XAxis DataLabelsField="Indicator">                        
                        </XAxis>
                        <YAxis >
                            <%--<LabelsAppearance DataFormatString="{0}" />--%>
                        </YAxis>
                    </PlotArea>
                    <Legend>
                        <Appearance Position="Bottom" />
                    </Legend>
                    <ChartTitle Text="Indicator Achievements for Selected Month ">
                    </ChartTitle>
                </telerik:RadHtmlChart>

                         </td>
                    </tr>
                    
                    <tr><td>
                         <div class="CustomHr">.</div>
                        </td></tr>
                    <tr>
                        <td>

                            <table>
                                 <tr>
                         <td><br /><br />
                                <table>
                                    <tr><td>Specify Indicator: </td>
                                            <td><asp:DropDownList id="cboSpecifyIndicator" runat="server" CssClass="form-control" Width="400px" AutoPostBack="True"></asp:DropDownList></td>
                                    </tr>
                                </table>     
                        </td>
                    </tr>  
                                <tr>
                                    <td>

                     <telerik:RadHtmlChart ID="RadHtmlChart3" runat="server" Width="800px">
                         <Appearance>
                             <FillStyle BackgroundColor="Transparent" />
                         </Appearance>
                         <ChartTitle Text="Indicator Tracking by District By Month">
                             <Appearance Align="Center" BackgroundColor="Transparent" Position="Top">
                             </Appearance>
                         </ChartTitle>
                         <Legend>
                             <Appearance BackgroundColor="Transparent" Position="Bottom">
                             </Appearance>
                         </Legend>
                         <PlotArea>
                             <Appearance>
                                 <FillStyle BackgroundColor="Transparent" />
                             </Appearance>
                             <XAxis AxisCrossingValue="0" Color="black" MajorTickType="Outside" MinorTickType="Outside" Reversed="false">
                                 <Items>
                                     <telerik:AxisItem LabelText="January" />
                                     <telerik:AxisItem LabelText="February" />
                                     <telerik:AxisItem LabelText="March" />
                                     <telerik:AxisItem LabelText="April" />
                                     <telerik:AxisItem LabelText="May" />
                                     <telerik:AxisItem LabelText="June" />
                                     <telerik:AxisItem LabelText="July" />
                                     <telerik:AxisItem LabelText="August" />
                                     <telerik:AxisItem LabelText="September" />
                                     <telerik:AxisItem LabelText="October" />
                                     <telerik:AxisItem LabelText="November" />
                                     <telerik:AxisItem LabelText="December" />
                                 </Items>
                                 <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                                 </LabelsAppearance>
                                 <TitleAppearance Position="Center" RotationAngle="0" Text="Months">
                                 </TitleAppearance>
                             </XAxis>
                             <YAxis AxisCrossingValue="0" Color="black" MajorTickSize="1" MajorTickType="Outside" MaxValue="400" MinorTickSize="1" MinorTickType="Outside" MinValue="0" Reversed="false" Step="50">
                                 <LabelsAppearance DataFormatString="{0}" RotationAngle="0" Skip="0" Step="1">
                                 </LabelsAppearance>
                                 <TitleAppearance Position="Center" RotationAngle="0" Text="Achievement">
                                 </TitleAppearance>
                             </YAxis>
                             <Series>
                             </Series>
                         </PlotArea>
                     </telerik:RadHtmlChart>


                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        &nbsp;</td>
                                </tr>
                            </table>


                        </td>
                    </tr>
                    
                    
                    
                     
                </table>
            </td>
        </tr>

    </table>

      
</asp:Content>
