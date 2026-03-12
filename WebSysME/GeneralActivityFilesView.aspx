<%@ Page Title="General Activity Files View" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="GeneralActivityFilesView.aspx.vb" Inherits="WebSysME.GeneralActivityFilesView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Styles/theLineStyleSheet.css" rel="stylesheet" />
    <table cellpadding="4" cellspacing="0" border="0" style="width:95%;margin-left:2%"> 
        <tr>
        <td colspan="4">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Activities Details"></asp:LinkButton>
        </td>
    </tr>
	<tr> 
		<td colspan="2" class="PageTitle"><h4>Activity Files</h4></td> 
	</tr> 
        <tr>
            <td colspan="4" class="CustomHr">.</td>
        </tr>
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
    <tr>
        <td>Country</td><td colspan="3"> 
        <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>       
    </tr>
    <tr>
        <td>Organization</td><td colspan="3">
        <asp:TextBox ID="txtOrganization" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>Project</td><td colspan="3">
        <asp:TextBox ID="txtProject" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    <tr> 
		<td >Activity </td><td colspan="3">
         <asp:TextBox ID="txtActivityName" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td> 
	</tr>
     <tr>
        <td>From Date</td><td>
         <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td> 
        <td>To Date</td><td>
         <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
         </td>
    </tr>
    <tr>
        <td>Activity Site</td><td>
        <asp:TextBox ID="txtActivitySite" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
        <td>Activity Status</td><td>
        <asp:TextBox ID="txtActivityStatus" runat="server" CssClass="form-control" Enabled="False" Width="400px"></asp:TextBox>
        </td>
    </tr>
    	 
	<tr><td style="height: 28px"><br /></td></tr>
    <tr>
		<td ><br /><br /><b>Files List</b></td>
    </tr>
        <tr><td></td><td colspan="3">
                 <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="900px" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID"
                                Display="false">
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
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" HeaderText="Title">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FileType" UniqueName="FileType" HeaderText="FileType" Display="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Author" UniqueName="Author" HeaderText="Author">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AuthorOrganization" UniqueName="AuthorOrganization" HeaderText="AuthorOrganization">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Date" UniqueName="DateUploaded" HeaderText="DateUploaded">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="PushButton" Text="Download File" UniqueName="column"
                                CommandName="Download" ButtonCssClass="btn btn-default">
                            </telerik:GridButtonColumn>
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
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid></td></tr>
   
        <tr><td>&nbsp<br /><br /></td></tr>

         <tr>
            <td colspan="2"><b>Attach Documents/Files</b></td>
        </tr>
        <tr> 
		<td colspan="2"> 
            		<asp:Panel id="Panel1" width="95%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
        <tr>
            <td>File</td>
            <td>
                <asp:FileUpload runat="server" ID="fuTraining" />
            </td>
        </tr>
        <tr>
            <td>Title</td>
            <td><asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" Width="400px"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Author</td>
            <td><asp:TextBox ID="txtAuthor" runat="server" CssClass="form-control" Width="400px"></asp:TextBox></td>
        </tr>        
        <tr>
            <td>Organization</td>
            <td><asp:DropDownList ID="cboOrganization" runat="server" CssClass="form-control" Width="400px"></asp:DropDownList><br /></td>
        </tr>
        <tr>
            <td>File Description</td>
            <td><asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" Columns="30" Width="400px"></asp:TextBox> </td>
        </tr>
        <tr><td>&nbsp</td>
            <td colspan="2">
                <asp:Button runat="server" ID="cmdUpload" Text="Upload" CssClass="btn btn-default"/><br /></td>
        </tr>
    </table>
</asp:Content>
