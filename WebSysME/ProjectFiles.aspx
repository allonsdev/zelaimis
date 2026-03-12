<%@ Page Title="Project Files" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProjectFiles.aspx.vb" Inherits="WebSysME.ProjectFiles" %>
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
    <div style="margin-left:2%">
    <table cellpadding="4" cellspacing="0" border="0" style="width:80%"> 
        <tr> 
		<td colspan="4" class="PageTitle"><h4>Project Files</h4><br /></td> 
	</tr>
         <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
        <tr>
            <td>Country </td><td><asp:textbox id="txtCountry" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td>
        </tr>
        <tr>
            <td>Project Name</td><td colspan="3"><asp:textbox id="txtProjectName" runat="server"  CssClass="form-control" Width="700px" Enabled="False"></asp:textbox> </td>
        </tr>
        <tr>
            <td>Project Code</td><td><asp:textbox id="txtProjectCode" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td><td>Acronym</td><td><asp:textbox id="txtAcronym" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td>
        </tr>
        <tr>
            <td style="height: 55px">Start Date</td><td style="height: 55px"><asp:textbox id="txtStartDate" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td><td style="height: 55px">End Date</td><td style="height: 55px"><asp:textbox id="txtEndDate" runat="server"  CssClass="form-control" Enabled="False"></asp:textbox> </td>
        </tr>

        <tr><td><asp:textbox id="txtProjectId" runat="server"  CssClass="form-control" Visible="False" Enabled="False"></asp:textbox> <asp:textbox id="txtCountryId" runat="server"  CssClass="form-control" Visible="False" Enabled="False"></asp:textbox> </td></tr>
        <tr><td colspan="4"><div class="CustomHr">.</div></td></tr>
         <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	 </tr> 
        <tr><td></td></tr>
   <tr><td></td><td colspan="3">
                <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%">
                    <MasterTableView AutoGenerateColumns="False" AllowFilteringByColumn="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced" PageSize="5">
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
                            <telerik:GridBoundColumn DataField="FileType" UniqueName="FileType" HeaderText="FileType">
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
                        <PagerStyle Position="Top" AlwaysVisible="true" />
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
            </td></tr>

  <tr><td>&nbsp</td></tr>
     
    <tr><td></td>
        <td colspan="3">
            <table width="100%">
                    <tr>
            <td colspan="2"><b>Attach Files Here:</b></td>
        </tr>
        <tr> 
		<td colspan="4"> 
            		<asp:Panel id="Panel1" width="95%" runat="server" EnableViewState="False"><asp:label id="Label1" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> <br />
     </td> 
	</tr> 
    <tr>
            <td>&nbsp;</td>
            <td><br /></td>
        </tr>
        
       <tr>
        <td>Project File Type:</td>
        <td><asp:DropDownList runat="server" ID="drpFileType" CssClass="form-control">
            </asp:DropDownList></td>
     </tr>
    <tr>
        <td>Title:</td>
        <td><asp:TextBox runat="server" ID="txtTitle" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Date:</td>
        <td><telerik:RadDatePicker ID="radDate" runat="server" MinDate="1900-01-01"
                    Width="150px">
                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                        ViewSelectorText="x">
                    </Calendar>
                    <DateInput ID="Dateinput1" runat="server" DateFormat="dd/MMM/yyyy" DisplayDateFormat="dd/MMM/yyyy">
                    </DateInput>
                </telerik:RadDatePicker></td>
    </tr>
    <tr>
        <td>Author</td>
        <td><asp:TextBox runat="server" ID="txtAuthor" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Author Organisation</td>
        <td><asp:TextBox runat="server" ID="txtAuthorOrg" CssClass="form-control"></asp:TextBox></td>
    </tr>
    <tr>
        <td>Description</td>
        <td><asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="5" Columns="40" CssClass="form-control"></asp:TextBox></td>
    </tr>
     <tr>
        <td>Upload File</td>
        <td>
            <asp:FileUpload runat="server" ID="fuFileUpload" />
        </td>
    </tr>
     <tr>
        <td>Apply Security</td>
        <td><asp:CheckBox  runat="server" ID="cbxApplySecurity" Checked="True" Enabled="False"></asp:CheckBox></td>
    </tr>
                <tr>
                    <td></td><td> 
            		<asp:button id="cmdSave" runat="server" Text="Save" class="btn btn-default" Width="75px"></asp:button> 
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:button id="cmdDelete" runat="server" Text="Delete" class="btn btn-default" Width="75px"></asp:button> 
                    </td>
                </tr>
    <tr> 
		<td colspan="2"> 
            		<asp:Panel id="Panel2" width="95%" runat="server" EnableViewState="False">
                        <asp:textbox id="txtFileID" runat="server" Visible="false"></asp:textbox>
                        <asp:TextBox ID="txtFilePath" runat="server" Visible="false"></asp:TextBox>
                    </asp:Panel> 
     </td> 
	</tr> 



        <tr>
        <td colspan="2" class="auto-style1"><br /><br />
            <asp:LinkButton runat="server" ID="lnkBack" Text="&lt;&lt; Back to Projects Listing"></asp:LinkButton>
        </td>
    </tr>

<tr><td colspan="4"></td></tr>






        </table>
        </div>
</asp:Content>
