<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVIndicatorDetails.aspx.vb" Inherits="WebSysME.PVIndicatorDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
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

<div style="padding-left:2%">
<table cellpadding="4" cellspacing="0" border="0" style="width:90%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>Indicator Details</h4>
            <asp:LinkButton ID="lnkBack" runat="server">&lt;&lt;&lt; Indicator List</asp:LinkButton>
            <br /></td> 
	</tr> 
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
    <tr>
        <td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False">
                        <asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label><br />
            		</asp:Panel></td>
    </tr>
    <tr><td>Indicator Category</td><td><asp:DropDownList id="cboCategory" runat="server" AutoPostBack="true" CssClass="form-control" Width="300px">
        </asp:DropDownList></td></tr>
	<tr> 
		<td class="auto-style2" >Indicator Type</td> 
        	<td class="auto-style3" ><asp:DropDownList id="cboIndicatorType" runat="server" AutoPostBack="true" CssClass="form-control" Width="300px"></asp:DropDownList> </td> 
        <td>Is a Boolean Indicator</td><td><asp:CheckBox ID="chkIsBoolean" runat="server" Enabled="False" /></td>
	</tr>
    <tr>
        <td>Project</td><td colspan="3"><asp:dropdownlist id="cboProject" runat="server" AutoPostBack="true" CssClass="form-control" Width="800px"></asp:dropdownlist></td>
    </tr>
    <tr>
        <td class="auto-style2" >Objective</td> 
        	<td colspan="3" ><asp:dropdownlist id="cboObjective" runat="server" AutoPostBack="true" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 
    </tr>
    <tr>
        	<td class="auto-style7" >Outcome</td> 
        	<td class="auto-style8" colspan="3"><asp:dropdownlist id="cboOutcome" runat="server" AutoPostBack="true" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 

    </tr>
	<tr>
		<td class="auto-style5" >Output</td> 
        	<td class="auto-style6" colspan="3" ><asp:dropdownlist id="cboOutput" runat="server" AutoPostBack="true" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 
		</tr> 
	<tr> 
		<td class="auto-style2" >Activity</td> 
        	<td class="auto-style3" colspan="3"><asp:dropdownlist id="cboActivity" runat="server" CssClass="form-control" Width="800px"></asp:dropdownlist> </td> 
	</tr> 
    <tr>
      
		<td class="auto-style2" >Name of Indicator</td> 
        	<td class="auto-style3" colspan="3"><asp:textbox id="txtName" runat="server" CssClass="form-control" Width="800px"></asp:textbox> </td> 
		 
	</tr> 
    <tr>
        <td class="auto-style2" >Indicator Description</td> 
        	<td class="auto-style3" ><asp:textbox id="txtDescription" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="4" Columns="20" Width="300px"></asp:textbox> </td> 
	    <td class="auto-style4" >Indicator Definition</td> 
        	<td ><asp:textbox id="txtDefinition" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="4" Columns="20" Width="300px"></asp:textbox> </td>
    </tr>
   
    <tr>
        <td class="auto-style7" >Unit Of Measurement</td> 
        	<td class="auto-style8" ><asp:DropDownList id="cboUnitOfMeasurement" runat="server" CssClass="form-control" Width="300px"></asp:DropDownList> </td> 
        <td class="auto-style7" >Data Source</td> 
        	<td class="auto-style8" ><asp:DropDownList id="cboDataSource" runat="server" CssClass="form-control" Width="300px"></asp:DropDownList> </td>
    </tr>
	<tr> 
		<td class="auto-style5" >Baseline Value</td> 
        	<td class="auto-style6" ><asp:textbox id="txtBaselineValue" runat="server" CssClass="form-control"></asp:textbox> </td> 
		 <td class="auto-style4" >Program Target Value</td> 
        	<td ><asp:textbox id="txtProgramTargetValue" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
	<tr> 
        <td class="auto-style4" >Data Collection Frequency</td> 
        	<td ><asp:DropDownList id="cboDataCollectionFrequency" runat="server" CssClass="form-control" Width="300px"></asp:DropDownList> </td> 
		<td class="auto-style2">Tool</td> 
        	<td class="auto-style3" ><asp:DropDownList id="cboTool" runat="server" CssClass="form-control" Width="300px"></asp:DropDownList> </td> 
		
	</tr> 
	
	<tr> 
			<td class="auto-style4" >Data Collection Method</td> 
        	<td ><asp:textbox id="txtDataCollectionMethod" runat="server" CssClass="form-control"></asp:textbox> </td> 
        <td class="auto-style2" >Responsible Party</td> 
        	<td class="auto-style3" ><asp:textbox id="txtResponsibleParty" runat="server" CssClass="form-control"></asp:textbox> </td> 
	</tr> 
    <tr>
        <td>&nbsp</td>
    </tr>
		
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" class="btn btn-default" /> &nbsp;&nbsp;&nbsp;&nbsp
                    <asp:button id="cmdClear" runat="server" Text="New" class="btn btn-default" /> &nbsp;&nbsp;&nbsp;&nbsp
            <asp:button id="cmdSegregation" runat="server" Text="Disaggregation" class="btn btn-default" />
     </td> 
	</tr> 
	<tr> 
		<td colspan="4"> 
            <asp:TextBox id="txtIndicatorID" runat="server" CssClass="HiddenControl"></asp:TextBox>
		    <asp:DropDownList runat="server" ID="cboCountry" CssClass="form-control" Height="34px" Visible="False"></asp:DropDownList>
		</td> 
	</tr> 
     <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
     <tr>
        <td colspan="4">
            <h4 style="width: 776px">Indicator Tracking</h4>
        </td>
    </tr>
<tr><td></td>
    <td colspan="3">
        <asp:Panel ID="pnlIndicatorTracking" runat="server" Visible="false" >
    <table cellpadding="4" cellspacing="0" border="0" style="width:90%"> 
    <tr>
        
         <td colspan="4">
             <table>
                   <tr>
           <td colspan="7">
               <table>
                    <tr>
            <td>Organization:</td><td>District</td> <td>Financial Year:</td><td>Quarter</td><td>Month</td>  <td>Target:</td> <td>
            &nbsp;</td> <td></td>
        </tr>
         <tr>
            <td><asp:DropDownList runat="server" ID="cboOrganization" CssClass="form-control" Height="34px" Width="209px"></asp:DropDownList></td> 
              <td>
                  <asp:DropDownList ID="cboDistrict" runat="server" CssClass="form-control" Height="34px" Width="209px">
                  </asp:DropDownList>
             </td> 
             <td>
                 <asp:DropDownList ID="cboYear" runat="server" CssClass="form-control" Width="149px">
                 </asp:DropDownList>
             </td> 
             <td>
                 <asp:DropDownList ID="cboQuarter" runat="server" CssClass="form-control" Width="149px">
                     <asp:ListItem>Q1</asp:ListItem>
                     <asp:ListItem>Q2</asp:ListItem>
                     <asp:ListItem>Q3</asp:ListItem>
                     <asp:ListItem>Q4</asp:ListItem>
                 </asp:DropDownList>
             </td>
              <td><asp:DropDownList runat="server" ID="cboMonth" CssClass="form-control" Width="149px"></asp:DropDownList></td> 
             <td><asp:TextBox runat="server" ID="txtTarget" CssClass="form-control" Width="150px"></asp:TextBox></td> 
             <td><asp:Button runat="server" ID="cmdSaveTracking" Text="+" class="btn btn-default" Width="50px" style="height: 26px" Height="60px"/></td> 
        </tr>   
               </table>
           </td>
       </tr>
   
    <tr>
        <td colspan="7">
             <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxPanel runat="server" ID="RadAjaxPanel1" CssClass="div-container no-bg" LoadingPanelID="RadAjaxLoadingPanel1">
 
        <telerik:RadGrid ID="radIndicatorTargets" runat="server" AutoGenerateColumns="False"  AllowSorting="True" Width="80%">
            <ItemStyle HorizontalAlign="Left"></ItemStyle>
            <AlternatingItemStyle HorizontalAlign="Left"></AlternatingItemStyle>
            <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
            <MasterTableView EditMode="InPlace" DataKeyNames="IndicatorTrackingID">
                <Columns>
                     <telerik:GridBoundColumn DataField="IndicatorTrackingID" UniqueName="IndicatorTrackingID" HeaderText="IndicatorTrackingID"
                                Display="false">
                            <ColumnValidationSettings>
                                <ModelErrorMessage Text="" />
                            </ColumnValidationSettings>
                            </telerik:GridBoundColumn>   
                             <telerik:GridButtonColumn ButtonType="LinkButton" Text="Segregation" UniqueName="Segregation"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                    <telerik:GridTemplateColumn HeaderText="Organization" SortExpression="Organization" ReadOnly="True">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "Organisation")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="OrganizationTextBox" runat="server" Width="100px" Text='<%# Bind("Organisation")%>'>
                            </telerik:RadTextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                     <telerik:GridBoundColumn DataField="District" FilterControlAltText="Filter District column" HeaderText="District" UniqueName="District" ReadOnly="True">
                         <ColumnValidationSettings>
                             <ModelErrorMessage Text="" />
                         </ColumnValidationSettings>
                     </telerik:GridBoundColumn>
                     <telerik:GridTemplateColumn HeaderText="Year" SortExpression="Year" ReadOnly="True">
                         <ItemTemplate>
                             <%# DataBinder.Eval(Container.DataItem, "Year")%>
                         </ItemTemplate>
                         <EditItemTemplate>
                             <telerik:RadTextBox ID="yearTextBox" runat="server" Text='<%# Bind("Year")%>' Width="100px">
                             </telerik:RadTextBox>
                         </EditItemTemplate>
                     </telerik:GridTemplateColumn>
                     <telerik:GridBoundColumn DataField="Quarter" FilterControlAltText="Filter Quarter column" HeaderText="Quarter" UniqueName="Quarter" ReadOnly="True">
                         <ColumnValidationSettings>
                             <ModelErrorMessage Text="" />
                         </ColumnValidationSettings>
                     </telerik:GridBoundColumn>
                     <telerik:GridTemplateColumn HeaderText="Month" SortExpression="Month" ReadOnly="True">
                         <ItemTemplate>
                             <%# DataBinder.Eval(Container.DataItem, "Month")%>
                         </ItemTemplate>
                         <EditItemTemplate>
                             <telerik:RadTextBox ID="monthTextBox" runat="server" Text='<%# Bind("Month")%>' Width="100px">
                             </telerik:RadTextBox>
                         </EditItemTemplate>
                     </telerik:GridTemplateColumn>
                     <telerik:GridTemplateColumn HeaderText="Target" SortExpression="Target" ReadOnly="True">
    <ItemTemplate>
        <asp:Label ID="targetLabel" runat="server" Text='<%# Eval("Target") %>'></asp:Label>
    </ItemTemplate>
    <EditItemTemplate>
        <telerik:RadNumericTextBox ID="targetTextBox" runat="server" DbValue='<%# Bind("Target")%>' MinValue="0" Type="Number" Width="60px">
        </telerik:RadNumericTextBox>
    </EditItemTemplate>
    <FooterTemplate>
        <asp:Label ID="footerTargetLabel" runat="server"></asp:Label>
    </FooterTemplate>
</telerik:GridTemplateColumn>

                     <telerik:GridTemplateColumn HeaderText="Achievement" SortExpression="Achievement">
                         <ItemTemplate>
                             <asp:Label ID="achievementLabel" runat="server" Text='<%# Eval("Achievement") %>'></asp:Label>
                         </ItemTemplate>
                         <EditItemTemplate>
                             <telerik:RadNumericTextBox ID="achievementTextBox" runat="server" DbValue='<%# Bind("Achievement")%>' MinValue="0" Type="Number" Width="60px">
                             </telerik:RadNumericTextBox>
                         </EditItemTemplate>
                             <FooterTemplate>
        <asp:Label ID="footerAchievementLabel" runat="server"></asp:Label>
    </FooterTemplate>
                     </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="%Achievement" SortExpression="%Achievement">
                <ItemTemplate>
                    <%# CalculatePercentage(Eval("Target"), Eval("Achievement")) %>               
                </ItemTemplate>
                                                     <FooterTemplate>
        <asp:Label ID="footerPercentAchievementLabel" runat="server"></asp:Label>
    </FooterTemplate>
            </telerik:GridTemplateColumn>
                     <telerik:GridTemplateColumn HeaderText="Comment" SortExpression="Comment">
                         <ItemTemplate>
                             <%# DataBinder.Eval(Container.DataItem, "Comments")%>
                         </ItemTemplate>
                         <EditItemTemplate>
                             <telerik:RadTextBox ID="commentsTextBox" runat="server" Columns="40" Rows="3" Text='<%# Bind("Comments")%>' TextMode="MultiLine" Width="100px">
                             </telerik:RadTextBox>
                         </EditItemTemplate>
                     </telerik:GridTemplateColumn>

                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UpdateText="Update" CancelText="Cancel"
                        EditText="Edit">
                    </telerik:GridEditCommandColumn>
                     <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete">
                     </telerik:GridButtonColumn>
                </Columns>
                <EditFormSettings>
                    <EditColumn FilterControlAltText="Filter EditCommandColumn1 column" UniqueName="EditCommandColumn1">
                    </EditColumn>
                </EditFormSettings>
            </MasterTableView>
        </telerik:RadGrid>
    </telerik:RadAjaxPanel>
        </td>
    </tr>
                 <tr><td>&nbsp<br /><br /><br /></td></tr>
                 <tr><td colspan="3"><div class="CustomHr">.</div></td></tr>
                 <tr><td colspan="3">Year &nbsp;&nbsp <asp:DropDownList ID="cboYearTwo" runat="server" CssClass="form-control" Width="149px" AutoPostBack="True">
                 </asp:DropDownList> </td></tr>

                   <tr><td>&nbsp</td></tr>
                 <tr><td>&nbsp</td></tr>
                  <tr><td>
                     <telerik:RadHtmlChart ID="RadHtmlChart3" runat="server" Width="800px" Visible ="false">
                         <Appearance>
                             <FillStyle BackgroundColor="Transparent" />
                         </Appearance>
                         <ChartTitle Text="Indicator Tracking by Organization By Month">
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

                 <tr><td>&nbsp</td></tr>
                 <tr><td>&nbsp</td></tr>
                 <tr><td>
                     <telerik:RadHtmlChart ID="LineChart" runat="server" Width="800px" Visible ="false">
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


                 <tr><td>&nbsp</td></tr>
                 <tr><td>&nbsp</td></tr>
                   <tr>
                     <td colspan="7">

                         <telerik:RadHtmlChart ID="RadHtmlChart1" runat="server" Width="800px" Visible ="true">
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
                                 <YAxis>
                                     <%--<LabelsAppearance DataFormatString="{0}" />--%>
                                 </YAxis>
                             </PlotArea>
                             <Legend>
                                 <Appearance Position="Bottom" />
                             </Legend>
                             <ChartTitle Text="Indicator Tracking by Month - Achievements vs Targets">
                             </ChartTitle>
                         </telerik:RadHtmlChart>

                     </td>
                 </tr>
                  <tr>
                     <td>&nbsp</td>
                 </tr>
                 <tr>
                     <td>&nbsp</td>
                 </tr>
                 <tr>
                     <td colspan="7">

                         <telerik:RadHtmlChart ID="RadHtmlChart2" runat="server" Width="800px">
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
                                 <XAxis DataLabelsField="Quarter">
                                 </XAxis>
                                 <YAxis>
                                     <%--<LabelsAppearance DataFormatString="{0}" />--%>
                                 </YAxis>
                             </PlotArea>
                             <Legend>
                                 <Appearance Position="Bottom" />
                             </Legend>
                             <ChartTitle Text="Indicator Tracking by Quarter - Achievements vs Targets">
                             </ChartTitle>
                         </telerik:RadHtmlChart>

                     </td>
                 </tr>
                
                <tr><td>&nbsp</td></tr>

                   <tr>
                     <td colspan="7">

                         <telerik:RadHtmlChart ID="RadHtmlChartTrackingByYear" runat="server" Width="800px" Visible ="false" >
    <PlotArea>
        <Series>
            <telerik:ColumnSeries DataFieldY="Target" Name="Target">
                <LabelsAppearance RotationAngle="-90" />
                <TooltipsAppearance DataFormatString="{0}" />
                <LabelsAppearance Visible="false" />
            </telerik:ColumnSeries>
            <telerik:ColumnSeries DataFieldY="Achievement" Name="Achievement">
                <LabelsAppearance RotationAngle="-90" />
                <TooltipsAppearance Color="White" />
                <LabelsAppearance Visible="false" />
            </telerik:ColumnSeries>
        </Series>
        <XAxis DataLabelsField="Year">
        </XAxis>
        <YAxis>
            <%--<LabelsAppearance DataFormatString="{0}" />--%>
        </YAxis>
    </PlotArea>
    <Legend>
        <Appearance Position="Bottom" />
    </Legend>
    <ChartTitle Text="Indicator Tracking by Year - Achievements vs Targets">
    </ChartTitle>
</telerik:RadHtmlChart>


                     </td>
                 </tr>
                 <tr>
                     <td colspan="7">

                         <telerik:RadHtmlChart ID="RadHtmlChart4" runat="server" Width="800px">
    <PlotArea>
        <Series>
            <telerik:ColumnSeries DataFieldY="Target" Name="Target">
                <LabelsAppearance RotationAngle="-90" />
                <TooltipsAppearance DataFormatString="{0}" />
                <LabelsAppearance Visible="false" />
            </telerik:ColumnSeries>
            <telerik:ColumnSeries DataFieldY="Achievement" Name="Achievement">
                <LabelsAppearance RotationAngle="-90" />
                <TooltipsAppearance Color="White" />
                <LabelsAppearance Visible="false" />
            </telerik:ColumnSeries>
        </Series>
        <XAxis DataLabelsField="Year">
        </XAxis>
        <YAxis>
            <%--<LabelsAppearance DataFormatString="{0}" />--%>
        </YAxis>
    </PlotArea>
    <Legend>
        <Appearance Position="Bottom" />
    </Legend>
    <ChartTitle Text="Indicator Tracking by Year - Achievements vs Targets">
    </ChartTitle>
</telerik:RadHtmlChart>


                     </td>
                 </tr>
             </table>
         </td>
     </tr>
</table>           

</asp:Panel>
    </td>
    </tr>
    </table>
</div>
</asp:Content>
