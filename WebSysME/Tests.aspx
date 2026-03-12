<%@ Page Title="Tests" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Tests.aspx.vb" Inherits="WebSysME.Tests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">          
                <table>
                    <tr>
                        <td style="vertical-align:top;background-color:aliceblue">

                            <telerik:RadTreeView ID="tvwReportsCategories" CausesValidation="false" runat="server" Width="200px" Enabled="true"></telerik:RadTreeView>
                        </td>
                        <td style="vertical-align:top">
                            <table>
                                <tr>
                                    <td>Year</td><td>Month</td><td>Target</td><td>Achievement</td><td>Comments</td>
                                </tr>
                                <tr>
                                    <td><asp:DropDownList runat="server" ID="cboYear" CssClass="form-control" Width="149px"></asp:DropDownList></td>
                                    <td><asp:DropDownList runat="server" ID="cboMonth" CssClass="form-control" Width="149px"></asp:DropDownList></td>
                                    <td><asp:textbox id="txtTarget" runat="server" Width="200px" CssClass="form-control"></asp:textbox></td>
                                    <td><asp:textbox id="txtAchievement" runat="server" Width="200px" CssClass="form-control"></asp:textbox> </td>
                                    <td><asp:textbox id="txtComments" runat="server" Width="200px" CssClass="form-control"></asp:textbox> </td>
                                </tr>
                            </table><br />
                            <table>
                                <tr>
                                    <td>

                <telerik:RadGrid ID="radLabelValues" runat="server" Height="80%" 
                    CellPadding="0" Width="100%">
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

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>    
</asp:Content>
