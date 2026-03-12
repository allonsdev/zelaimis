<%@ Page Title="Map Project FileTypes To Participants FileTypes" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MapProjectFileTypesToBeneficiaryFileTypes.aspx.vb" Inherits="WebSysME.MapProjectFileTypesToBeneficiaryFileTypes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-left:5%">
    <table>
        <tr>
            	<td> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td>
        </tr>
        <tr>
            <td>

            <asp:Button runat="server" ID="cmdMap" Text="Map Selected File Types" CssClass="btn btn-default"/>
            </td>
        </tr>
        <tr><td>

            <telerik:RadGrid ID="gwList" runat="server" AllowMultiRowSelection="True" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" BackColor="White" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" ClientSettings-Selecting-AllowRowSelect="true" DisplayMode="FirstLastPreviousNextNumeric, Text" ForeColor="Black" GroupPanelPosition="Top" PageSize="100" Width="598px">
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
                <AlternatingItemStyle BackColor="#E9E9E9" />
                <MasterTableView>
                    <Columns>
                        <telerik:GridClientSelectColumn DataType="System.Boolean" FilterControlAltText="Filter attendance column" FooterText="attendance" HeaderText="attendance" UniqueName="attendance">
                        </telerik:GridClientSelectColumn>
                        <telerik:GridBoundColumn DataField="FileTypeID" FilterControlAltText="Filter FileTypeID column" FooterText="FileTypeId" HeaderText="FileTypeId" UniqueName="FileTypeID" Display="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="FileType" FilterControlAltText="Filter FileType column" HeaderText="FileType" UniqueName="FileType">
                            <ColumnValidationSettings>
                                <ModelErrorMessage Text="" />
                            </ColumnValidationSettings>
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>

            </td></tr>
    </table>
    </div>
</asp:Content>
