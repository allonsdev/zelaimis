<%@ Page Title="Indicator Segregated Tracking" Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndicatorSegregatedTracking.aspx.vb" Inherits="WebSysME.IndicatorSegregatedTracking" MaintainScrollPositionOnPostback="true" %>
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
    <div style="margin-left:2%" >
    <h4>Indicator Segregated Tracking</h4>
    <br />
    <table width="60%">
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td></tr>
        <tr>
            <td>Project</td> <td colspan="3"><asp:textbox id="txtProject" runat="server" CssClass="form-control" Width="700px" enabled="False"></asp:textbox> </td>          
        </tr>
        <tr>
            <td>Indictor</td> <td colspan="3"><asp:textbox id="txtIndicator" runat="server" CssClass="form-control" Width="700px" enabled="False"></asp:textbox> </td>          
        </tr>
        <tr>
            <td>Indicator Type</td> <td colspan="3"><asp:textbox id="txtIndicatorType" runat="server" CssClass="form-control" Width="250px" enabled="False"></asp:textbox> </td>          
        </tr>
        <tr>
            <td>Baseline Value</td> <td><asp:textbox id="txtBaselineValue" runat="server" CssClass="form-control" Width="250px" enabled="False"></asp:textbox> </td> 
          <td>Programme Target Value</td> <td><asp:textbox id="txtProgrammeTargetVal" runat="server" CssClass="form-control" Width="250px" enabled="False"></asp:textbox> </td>   
        </tr>
       
       <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
        <tr><td><h4>Parent Target</h4></td>
            <td colspan="3">
                <table>
                    <tr><td>Organization</td><td>Year</td><td>Month</td><td>Target</td><td>Achievement</td></tr>
                    <tr><td><asp:textbox id="txtOrganization" runat="server" CssClass="form-control" Width="400px" Enabled="False"></asp:textbox> </td><td><asp:textbox id="txtYear" runat="server" CssClass="form-control" Enabled="False" Width="100px"></asp:textbox> </td><td><asp:textbox id="txtMonth" runat="server" CssClass="form-control" Enabled="False" Width="100px"></asp:textbox> </td><td><asp:textbox id="txtTarget" runat="server" CssClass="form-control" Enabled="False" Width="100px"></asp:textbox> </td><td><asp:textbox id="txtAchievement" runat="server" CssClass="form-control" Enabled="False" Width="100px"></asp:textbox> </td></tr>
                </table>
            </td>
        </tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
        <tr><td><br /></td></tr>
        <tr><td><asp:textbox id="txtIndicatorId" runat="server" Width="200px" CssClass="form-control" Visible="False"></asp:textbox></td>
            <td><asp:textbox id="txtParentValue" runat="server" Width="200px" CssClass="form-control" Visible="False"></asp:textbox></td>
             <td><asp:textbox id="txtChildValue" runat="server" Width="200px" CssClass="form-control" Visible="False"></asp:textbox></td>
        </tr>
        <tr>
            <td style="vertical-align:top"><b>Segregated Tracking</b></td>
            <td colspan="3">
                     <table>
                    <tr>
                        <td style="vertical-align:top;background-color:aliceblue;border:dashed;border-width:thin;border-color:lightgray">

                            <telerik:RadTreeView ID="tvwReportsCategories" CausesValidation="false" runat="server" Width="200px" Enabled="true"></telerik:RadTreeView>
                        </td>
                        <td style="vertical-align:top">
                            <table>
                                <tr><td><b>Selected Label Value :</b></td><td colspan="2">
                                    <asp:Label ID="lblSelected" runat="server" BackColor="#006699" Width="100%" BorderStyle="Solid" BorderWidth="1px" Font-Bold="True" Font-Size="Medium" ForeColor="White">.</asp:Label>
                                    </td></tr>
                                <tr>
                                    <td>Target</td><td>Achievement</td><td>Comments</td>
                                </tr>
                                <tr>                                    
                                    <td><asp:textbox id="txtSegregatedTarget" runat="server" Width="100px" CssClass="form-control"></asp:textbox></td>
                                    <td><asp:textbox id="txtSegregatedAchievement" runat="server" Width="100px" CssClass="form-control"></asp:textbox> </td>
                                    <td><asp:textbox id="txtComments" runat="server" Width="200px" CssClass="form-control"></asp:textbox>
                                        
                                    </td><td><asp:button id="cmdSave" runat="server" Text="Save" class="btn btn-default" Width="75px"></asp:button></td>
                                </tr>
                            </table><br />
                            <table>
                                <tr>
                                    <td>

                 <telerik:RadGrid ID="radTrackin" runat="server" CellPadding="0" Height="80%" PageSize="100" Width="100%">
                <MasterTableView AllowFilteringByColumn="True" AllowMultiColumnSorting="true" AllowPaging="True" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <EditFormSettings>
                        <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                        </EditColumn>
                    </EditFormSettings>
                    <PagerStyle AlwaysVisible="true" Position="Top" />
                </MasterTableView>
                <ClientSettings EnablePostBackOnRowClick="true">
                </ClientSettings>
                <FilterMenu EnableImageSprites="False">
                </FilterMenu>
            </telerik:RadGrid>

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table> 

            </td>
        </tr>
        <tr><td></td><td>
           
            <telerik:RadGrid ID="radTrackingX" runat="server" Height="80%"  Visible="false"
                    CellPadding="0" Width="100%" PageSize="100">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>



            </td></tr>
    </table>
</div>
</asp:Content>

