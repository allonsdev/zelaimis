<%@ Page Title="School Infrustructure Files" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolInfrustructureFiles.aspx.vb" Inherits="WebSysME.SchoolInfrustructureFiles" %>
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
        .auto-style1 {
            height: 24px;
        }
    </style>
    

     <div style="margin-left:2%">
  <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
	<tr> 
		<td colspan="4" class="PageTitle"><h4>School Details</h4></td> 
	</tr>
    <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
    <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr>
        <td><asp:textbox id="txtSchoolInfrustructureID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td>
        <td><asp:textbox id="txtSchoolId" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td>
    </tr>
	<tr>
        <td colspan="2"><h4>Infrastructure Details</h4></td>
    </tr>

    <tr><td>Category</td><td> <asp:textbox id="txtCategory" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> </td>
    <td style="height: 42px">Description</td><td colspan="3" style="height: 42px"> <asp:textbox id="txtDescription" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> </td></tr>
    <tr><td>State/Status/Comment</td><td > <asp:textbox id="txtComments" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> </td>
    <td>Status Date</td><td> <asp:textbox id="txtStatusDate" runat="server" CssClass="form-control" Enabled="False"></asp:textbox> </td></tr>

    <tr><td></td></tr>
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

  <tr><td>&nbsp</td></tr>
    <tr><td></td>
        <td colspan="3">
            <table width="100%">
                    <tr>
            <td colspan="2"><b>Attach Documents/Files</b></td>
        </tr>
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
    <tr>
            <td>&nbsp;</td>
            <td><br /></td>
        </tr>
        
        <tr>
            <td>File Title</td>
            <td colspan="3"><asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Author/Originator</td>
            <td><asp:TextBox ID="txtAuthor" runat="server" CssClass="form-control"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Description</td>
            <td><asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" Columns="30"></asp:TextBox> </td>
        </tr>
        <tr>
            <td class="auto-style1">File</td>
            <td class="auto-style1">
                <asp:FileUpload runat="server" ID="fuTraining" />
            </td>
        </tr>
        <tr><td></td>
            <td colspan="2">
                <asp:Button runat="server" ID="cmdUpload" Text="Upload" CssClass="btn btn-default"/><br /></td>
        </tr>
        <tr><td></td>
            <td colspan="3">
                 <br />
            </td>
        </tr>
        <tr>
        <td colspan="2">
            <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to School Infrustructure Details"></asp:LinkButton>
        </td>
    </tr>
  </table>
   </td>

    </tr>

     </table>
         </div>


</asp:Content>
