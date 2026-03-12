<%@ Page Title="Staff Academic And Professional Qualifications" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="StaffAcademicAndProfessionalQualifications.aspx.vb" Inherits="WebSysME.StaffAcademicAndProfessionalQualifications" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
      <link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />
    <div style="padding-left:2%">
<table width="90%" cellpadding="2">
    <tr>
        <td>
            <h3>Staff Member Details</h3>
        </td>
    </tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
       <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td> Name(s) </td><td><asp:TextBox runat="server" ID="txtName" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Surname </td><td><asp:TextBox runat="server" ID="txtSurname" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>
     <tr>
        <td> National ID Number </td><td><asp:TextBox runat="server" ID="txtNationalIDNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
        <td> Contact Number </td><td><asp:TextBox runat="server" ID="txtContactNumber" CssClass="form-control" Width="250px" Enabled="False"></asp:TextBox></td>
    </tr>

     <tr><td colspan="4" style="height: 24px"><div class="DottedHr">.</div></td></tr>

    <tr>
        <td>&nbsp</td>
    </tr>

     <tr>
        <td colspan="4">
            <h3>Academic and Professional Qualifications</h3>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>

    <tr><td>&nbsp</td>
        <td colspan="3">
            <table>
                <tr>
                    <td>Level of Qualification</td>
                    <td>Institution</td>
                    <td>Name of Qualification</td>
                    <td>Year Attained</td>
                    <td></td>
                </tr>
                <tr><td>&nbsp</td></tr>
                 <tr>
                    <td>
                            <asp:DropDownList runat="server" ID="cboQLevel" CssClass="form-control" Width="120px"></asp:DropDownList></td>
                    <td><asp:TextBox runat="server" ID="txtinstitution" CssClass="form-control" Width="350px"></asp:TextBox></td>
                    <td><asp:TextBox runat="server" ID="txtQualification" CssClass="form-control" Width="300px"></asp:TextBox></td>
                    <td>
                        <asp:DropDownList runat="server" ID="cboYearAttained" CssClass="form-control" Width="100px"> </asp:DropDownList></td>
                    <td> <asp:button id="cmdSave" runat="server" Text="Add" CssClass="btn btn-default" Width="83px"></asp:button> </td>
                </tr>
            </table>
        </td>
    </tr>
      <tr>
        <td>
            <h3>Qualifications Listing</h3> 
        </td>
    </tr>
    <tr><td>&nbsp</td>
            <td colspan="3">
                <telerik:RadGrid ID="radQualifications" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
                        <Columns>
                            <telerik:GridBoundColumn DataField="EntryID" UniqueName="EntryID" HeaderText="EntryID"
                                Display="false" FilterControlAltText="Filter EntryID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath" Display="false" >
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="Level" UniqueName="Level" HeaderText="Level" FilterControlAltText="Filter Level column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Institution" UniqueName="Institution" HeaderText="Institution" FilterControlAltText="Filter Institution column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Qualification" UniqueName="Qualification" HeaderText="Qualification" FilterControlAltText="Filter Qualification column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="YearAttained" UniqueName="YearAttained" HeaderText="YearAttained" FilterControlAltText="Filter YearAttained column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="PushButton" Text="Download File" UniqueName="column"
                                CommandName="Download" ButtonCssClass="btn btn-default">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="cmdDelete" FilterControlAltText="Filter column1 column" Text="Delete" UniqueName="column1">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID" Display="False" FilterControlAltText="Filter FileID column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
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
                        <PagerStyle Position="Top" AlwaysVisible="true" />
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
    <tr>
        <td><asp:textbox id="txtStaffID" runat="server" CssClass="form-control" Visible="False"></asp:textbox> </td>
    </tr>
     <tr>
        <td>&nbsp</td>
    </tr>
    </table>
        </div>
</asp:Content>
