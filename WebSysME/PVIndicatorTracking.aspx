<%@ Page Title="Indicator Tracking" Language="vb" AutoEventWireup="false" MasterPageFile="~/ProjectView.master" CodeBehind="PVIndicatorTracking.aspx.vb" Inherits="WebSysME.PVIndicatorTracking" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div style="margin-left:2%">
    <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
     <table width="95%">
            <tr>
                <td><h4>Indicator Tracking</h4></td>
            </tr>
         <tr><td>
             <div class="CustomHr">.</div>
             </td></tr>
            <tr><td>
                   <br />
                </td></tr>
         <tr><td>

                <telerik:RadGrid RenderMode="Lightweight" ID="RadGrid1" runat="server" ShowStatusBar="true" AutoGenerateColumns="False"
            PageSize="7" AllowSorting="True" AllowMultiRowSelection="False" AllowPaging="True"
            OnDetailTableDataBind="RadGrid1_DetailTableDataBind" OnNeedDataSource="RadGrid1_NeedDataSource"
            OnPreRender="RadGrid1_PreRender" ShowFooter ="true">
            <PagerStyle Mode="NumericPages"></PagerStyle>
            <MasterTableView DataKeyNames="IndicatorID" AllowMultiColumnSorting="True">
                <DetailTables>
                    <telerik:GridTableView DataKeyNames="IndicatorTrackingID" Name="IndicatorTracking" Width="100%">
                        <Columns>
                            <telerik:GridBoundColumn DataField="IndicatorTrackingID" HeaderText="IndicatorTrackingID" SortExpression="IndicatorTrackingID" UniqueName="IndicatorTrackingID"></telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="District" HeaderText="District" SortExpression="District" UniqueName="District"></telerik:GridBoundColumn>
            
                            <telerik:GridBoundColumn DataField="Year" HeaderText="Year" SortExpression="Year" UniqueName="Year"></telerik:GridBoundColumn>
            
                            <telerik:GridBoundColumn DataField="Quarter" HeaderText="Quarter" SortExpression="Quarter" UniqueName="Quarter"></telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Month" HeaderText="Month" SortExpression="Month" UniqueName="Month"></telerik:GridBoundColumn>
            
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
            
                            <telerik:GridBoundColumn DataField="Comments" HeaderText="Comments" SortExpression="Comments" UniqueName="Comments"></telerik:GridBoundColumn>
                        </Columns>
                    </telerik:GridTableView>
                </DetailTables>
                <Columns>
                    <telerik:GridBoundColumn DataField="IndicatorID" HeaderText="IndicatorID" SortExpression="IndicatorID" UniqueName="IndicatorID"></telerik:GridBoundColumn>
            
            <telerik:GridTemplateColumn HeaderText="Indicator Type" SortExpression="IndicatorType" UniqueName="IndicatorType">
                <ItemTemplate>
                    <%# Eval("IndicatorType") %>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            
            <telerik:GridBoundColumn DataField="Name" HeaderText="Name" SortExpression="Name" UniqueName="Name"></telerik:GridBoundColumn>
            
            <telerik:GridBoundColumn DataField="Definition" HeaderText="Definition" SortExpression="Definition" UniqueName="Definition"></telerik:GridBoundColumn>
            
            <telerik:GridBoundColumn DataField="UnitOfMeasurement" HeaderText="UnitOfMeasurement" SortExpression="UnitOfMeasurement" UniqueName="UnitOfMeasurement"></telerik:GridBoundColumn>
            
            <telerik:GridBoundColumn DataField="ProgramTargetValue" HeaderText="ProgramTargetValue" SortExpression="ProgramTargetValue" UniqueName="ProgramTargetValue"></telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>


                </td></tr>
         <tr><td>
                   <br />
                </td></tr>
        </table>
    </div>
</asp:Content>
