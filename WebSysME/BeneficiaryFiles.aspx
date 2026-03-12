<%@ Page Title="Beneficiary Files" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="BeneficiaryFiles.aspx.vb" Inherits="WebSysME.BeneficiaryFiles" %>
<%@ Register Src="~/Controls/ComplementaryListboxes.ascx" TagName="ComplementaryListboxes" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="padding-left:2%">
<table width="80%" cellpadding="3">

    <tr>
        <td>Firstname</td><td><asp:textbox id="txtFirstName" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Surname</td><td><asp:textbox id="txtSurname" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>DOB</td><td><asp:textbox id="txtDOB" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Sex</td><td><asp:textbox id="txtSex" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Country of Origin</td><td><asp:textbox id="txtCountryOfOrigin" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>National ID No</td><td><asp:textbox id="txtNationalIDNo" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>District of Abode</td><td><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Ward</td><td><asp:textbox id="txtWard" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Section</td><td><asp:textbox id="txtSection" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>School</td><td><asp:textbox id="txtSchool" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>
    <tr>
        <td>Client Code</td><td><asp:textbox id="txtClientCode" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
        <td>Contact No.</td><td><asp:textbox id="txtContactNo" runat="server" CssClass="form-control" Enabled="False"></asp:textbox></td>
    </tr>

    <tr>
        <td>
            <h3>File Details</h3>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td>Upload File</td>
        <td>
            <asp:FileUpload runat="server" ID="fuFileUpload" />
        </td>
        <td>Beneficiary File Type:</td>
        <td><asp:DropDownList runat="server" ID="drpFileType" CssClass="form-control" Width="200px">
            </asp:DropDownList></td>
    </tr>
    <tr>
        <td>File Title:</td>
        <td><asp:TextBox runat="server" ID="txtTitle" CssClass="form-control"></asp:TextBox></td>
        <td>File Date:</td>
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
        <td>Description</td>
        <td><asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="5" Columns="40" CssClass="form-control"></asp:TextBox></td>
    </tr>
     <tr>
        <td>Apply Security</td>
        <td><asp:CheckBox  runat="server" ID="cbxApplySecurity" AutoPostBack="true"></asp:CheckBox></td>
    </tr>
    <tr> 
		<td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr> 
    <tr>
        <td>&nbsp</td>
        <td colspan="2">
            <asp:Panel ID="pnlPermissions" runat="server" GroupingText="File Permissions" Visible="false" >
                <p style="color:red;font-size:8pt">This section defines who can have access to the document uploaded.</p>
                <br />
                Applies to:&nbsp;<asp:DropDownList ID="cboLevelOfSecurity" runat="server" AutoPostBack="true" >
                    <asp:ListItem Text ="Users" Value="1" Selected="True"></asp:ListItem>
                    <asp:ListItem Text ="Organizations" Value="2"></asp:ListItem>
                </asp:DropDownList><br />
                &nbsp;
                <uc2:ComplementaryListboxes ID="ucComplementaryListboxes" runat="server" CssClass="form-control"></uc2:ComplementaryListboxes>
            </asp:Panel>
        </td>
    </tr>
	<tr> <td>&nbsp</td>
		<td colspan="3"> 
            		<asp:button id="cmdSave" runat="server" Text="Save" class="btn btn-default" Width="75px"></asp:button> &nbsp;&nbsp;&nbsp
                    <asp:button id="cmdClear" runat="server" Text="New File" class="btn btn-default" Width="75px"></asp:button> &nbsp;&nbsp;&nbsp
                    <asp:button id="cmdDelete" runat="server" Text="Delete" class="btn btn-default" Width="75px"></asp:button> 
        </td>
	</tr> 
	<tr> 
		<td colspan="2"> 
			<asp:textbox id="txtFileID" runat="server" Visible="false"></asp:textbox>
            <asp:TextBox ID="txtFilePath" runat="server" Visible="false"></asp:TextBox>
		</td> 
	</tr> 
 <tr>
        <td>
            <h3>Beneficiary Files</h3> 
        </td>
    </tr>
    <tr>
            <td colspan="4">
                <telerik:RadGrid ID="radFileListing" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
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
                            <telerik:GridBoundColumn DataField="Author" UniqueName="Author" HeaderText="Author" Visible="False">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AuthorOrganization" UniqueName="AuthorOrganization" HeaderText="AuthorOrganization" Visible="False">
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
            </td>
        </tr>
</table>
</div>
</asp:Content>
