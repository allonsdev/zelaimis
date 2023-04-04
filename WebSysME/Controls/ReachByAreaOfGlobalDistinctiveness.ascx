<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ReachByAreaOfGlobalDistinctiveness.ascx.vb" Inherits="WebSysME.ReachByAreaOfGlobalDistinctiveness" %>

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
    <table style="margin-left:2%;width:80%">
        <tr>
            <td colspan="4">
                <h4>Reach by Area of Global Distinctiveness</h4><br />
            </td> 
        </tr>
         <tr><td><div class="CustomHr">.</div></td></tr>
        <tr> 
		<td colspan="4">
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr>     
    <tr><td>&nbsp;&nbsp; </td></tr>
    <tr><td>  
    <telerik:RadHtmlChart ID="RadHtmlChartForRadGridGlobalAreas" runat="server" Visible="true" Legend-Appearance-Position="Top"
        PlotArea-YAxis-LabelsAppearance-DataFormatString="C" PlotArea-XAxis-LabelsAppearance-RotationAngle="45">
    </telerik:RadHtmlChart><br /><br />

                       </td></tr>
                 <tr><td>&nbsp</td></tr>
                  <tr><td>
                      &nbsp;</td>
                 </tr>


      
        <tr><td>
            <telerik:RadPivotGrid ID="RadPivotGridGlobalAreas" runat="server" AllowPaging="True" ColumnHeaderZoneText="ColumnHeaderZone" Height="500px" RenderMode="Lightweight">
                <ClientSettings EnableFieldsDragDrop="true">
                    <Scrolling AllowVerticalScroll="true" />
                </ClientSettings>
                <Fields>
                    <telerik:PivotGridRowField DataField="AreaOfGlobalDistintiveness" ZoneIndex="0">
                    </telerik:PivotGridRowField>
                    <telerik:PivotGridRowField DataField="Project" ZoneIndex="1">
                    </telerik:PivotGridRowField>
                    <telerik:PivotGridRowField DataField="District" ZoneIndex="2">
                    </telerik:PivotGridRowField>
                    <telerik:PivotGridColumnField DataField="Sex">
                    </telerik:PivotGridColumnField>
                    <telerik:PivotGridAggregateField Aggregate="Sum" DataField="Count">
                    </telerik:PivotGridAggregateField>
                   
                </Fields>
            </telerik:RadPivotGrid>
            </td></tr>
    </table>