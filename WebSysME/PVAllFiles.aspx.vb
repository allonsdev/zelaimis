Imports System.IO
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class PVAllFiles
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private PermissionMsg As String = "?"

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageType As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageType)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageType)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

    End Sub

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            Session("Files") = Nothing

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            LoadGrid(objFiles:=objFiles)

            Dim objLookup As New BusinessLogic.CommonFunctions

            With drpFileType

                .DataSource = objLookup.Lookup("luFileTypes", "FileTypeID", "Description").Tables(0)
                .DataValueField = "FileTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With
            loadFileApprovers()

            ucComplementaryListboxes.SelectedOptionsCaption = "Authorized"

            ucComplementaryListboxes.AvailableOptionsCaption = "UnAuthorised"

            If Not IsNothing(Request.QueryString("file_id")) Then

                LoadFiles(objUrlEncoder.Decrypt(Request.QueryString("file_id")))

                LoadAvailableUserPermmisions(objUrlEncoder.Decrypt(Request.QueryString("file_id")), 1)
                LoadAssignedUserPermmisions(objUrlEncoder.Decrypt(Request.QueryString("file_id")), 1)

            Else

                LoadAvailableUserPermmisions(0, 1)
                LoadAssignedUserPermmisions(0, 1)

            End If

        End If

    End Sub

    Private Sub loadFileApprovers()
        Dim qry As String = "Select *  from tblStaffMembers"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboFileUploadToBeApprovedBy

            .DataSource = ds
            .DataValueField = "StaffID"
            .DataTextField = "StaffFullName"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With



    End Sub
    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Not IsNumeric(txtFileID.Text) Then

            If fuFileUpload.HasFile Then

                Try

                    Dim FilePath As String = Path.GetFileName(fuFileUpload.FileName)
                    Dim Ext As String = Path.GetExtension(FilePath)

                    fuFileUpload.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    If Save(FilePath, Ext) Then

                    End If

                Catch ex As Exception

                    log.Error(ex)
                    ShowMessage("Error while uploading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("Please select a file before saving!!", MessageTypeEnum.Error)

            End If

        Else

            Save(txtFilePath.Text, Path.GetExtension(txtFilePath.Text))

        End If

    End Sub
    Private Function Map(docID) As Boolean

        Dim objObjects As New BusinessLogic.DocumentObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objObjects

            .ObjectTypeID = 5
            .ObjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
            .DocumentID = docID
            .CreatedBy = CookiesWrapper.thisUserID

            If Not .Save Then

                log.Error("Error saving...")
                Return False

            End If

        End With

        Return True

    End Function
    Public Function LoadFiles(ByVal FileID As Long) As Boolean

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                If .Retrieve(FileID) Then

                    txtFileID.Text = .FileID
                    radDate.SelectedDate = .FileDate
                    If Not IsNothing(drpFileType.Items.FindByValue(.FileTypeID)) Then drpFileType.SelectedValue = .FileTypeID
                    txtTitle.Text = .Title
                    txtAuthor.Text = .Author
                    txtDescription.Text = .Description
                    txtFilePath.Text = .FilePath
                    txtAuthorOrg.Text = .AuthorOrganization
                    cbxApplySecurity.Checked = .ApplySecurity

                    If .ApplySecurity Then

                        pnlPermissions.Visible = True

                    End If

                    ShowMessage("Files details loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to load file details...", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function
    Public Function Save(ByVal FilePath As String, ByVal FileExt As String) As Boolean

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                .FileID = IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0)
                .FileDate = radDate.SelectedDate.Value.ToString("yyyy/MM/dd")
                .FileTypeID = drpFileType.SelectedValue
                .Title = txtTitle.Text
                .Author = txtAuthor.Text
                .Description = txtDescription.Text
                .FilePath = FilePath
                .FileExtension = FileExt
                .AuthorOrganization = txtAuthorOrg.Text
                .ApplySecurity = cbxApplySecurity.Checked
                .TobeApprovedBy = cboFileUploadToBeApprovedBy.SelectedValue

                If .Save Then



                    If Not IsNumeric(txtFileID.Text) OrElse Trim(txtFileID.Text) = 0 Then
                        txtFileID.Text = .FileID

                        Map(.FileID)
                    End If

                    If cbxApplySecurity.Checked Then

                        If SavePermissions(ucComplementaryListboxes, .FileID, cboLevelOfSecurity.SelectedValue) Then

                            PermissionMsg = "?File permissions applied successfully..."

                        Else

                            PermissionMsg = "However permissions failed to apply..."

                        End If

                    End If

                    LoadGrid(objFiles)
                    ShowMessage("Files uploaded successfully..." & Replace(Replace(PermissionMsg, "?", ""), "!", ""), IIf(PermissionMsg.Contains("?"), MessageTypeEnum.Information, MessageTypeEnum.Warning))

                    Return True

                Else

                    ShowMessage("Error while uploading File to server", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Private Sub LoadGrid(ByVal objFiles As BusinessLogic.Files)

        With radFileListing

            .DataSource = objFiles.GetProjectFiles(objUrlEncoder.Decrypt(Request.QueryString("id")))
            .DataBind()

            Session("Files") = .DataSource

        End With

    End Sub

    Public Sub Clear()

        txtFileID.Text = ""
        radDate.Clear()
        If Not IsNothing(drpFileType.Items.FindByValue("")) Then
            drpFileType.SelectedValue = ""
        ElseIf Not IsNothing(drpFileType.Items.FindByValue(0)) Then
            drpFileType.SelectedValue = 0
        Else
            drpFileType.SelectedIndex = -1
        End If
        txtAuthor.Text = ""
        txtDescription.Text = ""
        txtAuthorOrg.Text = ""
        txtFilePath.Text = ""
        txtTitle.Text = ""

    End Sub

    Private Sub radFileListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radFileListing.ItemCommand

        If e.CommandName = "Download" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radFileListing.Items(index)
            Dim FilePath As String

            FilePath = Server.HtmlDecode(item("FilePath").Text)

            With Response

                .Clear()
                .ClearContent()
                .ClearHeaders()
                .BufferOutput = True

            End With

            If File.Exists(Request.PhysicalApplicationPath & FilePath) Or File.Exists(Server.MapPath("~/FileUploads/" & FilePath)) Then

                Dim oFileStream As FileStream
                Dim fileLen As Long

                Try

                    oFileStream = File.Open(Server.MapPath("~/FileUploads/" & FilePath), FileMode.Open, FileAccess.Read, FileShare.None)
                    fileLen = oFileStream.Length

                    Dim ByteFile(fileLen - 1) As Byte

                    If fileLen > 0 Then
                        oFileStream.Read(ByteFile, 0, oFileStream.Length - 1)
                        oFileStream.Close()

                        With Response

                            .AddHeader("Content-Disposition", "attachment; filename=" & FilePath.Replace(" ", "_"))
                            .ContentType = "application/octet-stream"
                            .BinaryWrite(ByteFile)
                            '.WriteFile(Server.MapPath("~/FileUploads/" & FilePath))
                            .End()
                            HttpContext.Current.ApplicationInstance.CompleteRequest()

                        End With

                    Else
                        log.Error("Empty File...")
                    End If

                Catch ex As Exception

                End Try

            Else

                ShowMessage("Error: File not found!!!", MessageTypeEnum.Error)

            End If
        End If

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)
            Dim FileID As Integer

            FileID = Server.HtmlDecode(item1("FileID").Text)

            LoadFiles(FileID)

        End If

    End Sub

    Private Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

        radFileListing.DataSource = Session("Files")

    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

        Clear()

    End Sub

    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click

        Try

            If IsNumeric(txtFileID) Then

                File.Delete(txtFilePath.Text)

                If Not File.Exists(txtFilePath.Text) Then

                    Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objFiles

                        .FileID = txtFileID.Text

                        If .Delete Then

                            ShowMessage("File deleted successfully...", MessageTypeEnum.Information)

                        End If

                    End With

                End If

            End If

        Catch ex As Exception

            ShowMessage("An error occured! Contact your administrator. Error: " & ex.Message, MessageTypeEnum.Error)

        End Try

    End Sub

    Sub LoadAvailableUserPermmisions(ByVal FileID As Long, ByVal LevelOfSecurity As Long)

        Dim objPermmisions As New Global.SysPermissionsManager.FilePermissions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If IsNumeric(FileID) Then

            If FileID > 0 Then

                Dim ds As DataSet = objPermmisions.GetForbiddenUsersOrOrganizations(FileID, LevelOfSecurity)

                ucComplementaryListboxes.AvailableOptions.DataSource = ds

                ucComplementaryListboxes.AvailableOptions.DataTextField = "Name"

                ucComplementaryListboxes.AvailableOptions.DataValueField = "ObjectID"

                ucComplementaryListboxes.AvailableOptions.DataBind()

            End If

        End If

    End Sub

    Sub LoadAssignedUserPermmisions(ByVal FileID As Long, ByVal LevelOfSecurity As Long)

        Dim objPermmisions As New Global.SysPermissionsManager.FilePermissions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If IsNumeric(FileID) Then

            If FileID > 0 Then

                Dim ds As DataSet = objPermmisions.GetPermittedUsersOrOrganizations(FileID, LevelOfSecurity)

                ucComplementaryListboxes.SelectedOptions.DataSource = ds

                ucComplementaryListboxes.SelectedOptions.DataTextField = "Name"

                ucComplementaryListboxes.SelectedOptions.DataValueField = "ObjectID"

                ucComplementaryListboxes.SelectedOptions.DataBind()

            End If

        End If

    End Sub
    Private Function SavePermissions(ByVal ucComplementaryListBox As ComplementaryListboxes, ByVal FileID As Long, ByVal LevelOfSecurity As Long) As Boolean

        Dim objPermissions As New Global.SysPermissionsManager.FilePermissions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Try
            objPermissions.Revoke(FileID, LevelOfSecurity)

            'save selected
            For i As Integer = 0 To ucComplementaryListBox.SelectedOptions.Items.Count - 1

                ucComplementaryListBox.SelectedOptions.SelectedIndex = i

                If ucComplementaryListBox.SelectedOptions.SelectedValue <> 0 Then

                    objPermissions.SaveDetail(ucComplementaryListBox.SelectedOptions.SelectedValue, FileID, LevelOfSecurity)

                End If

            Next

            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Sub cboLevelOfSecurity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLevelOfSecurity.SelectedIndexChanged

        LoadAssignedUserPermmisions(IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0), cboLevelOfSecurity.SelectedValue)
        LoadAvailableUserPermmisions(IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0), cboLevelOfSecurity.SelectedValue)

    End Sub

    Private Sub cbxApplySecurity_CheckedChanged(sender As Object, e As EventArgs) Handles cbxApplySecurity.CheckedChanged

        pnlPermissions.Visible = cbxApplySecurity.Checked

    End Sub
    Protected Sub cmdAddNewFile_Click(sender As Object, e As EventArgs) Handles cmdAddNewFile.Click

        pnlFileDetails.Visible = True

    End Sub

    Protected Sub cmdListing_Click(sender As Object, e As EventArgs) Handles cmdListing.Click

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        LoadGrid(objFiles:=objFiles)

        pnlFileListing.Visible = True
        pnlFileDetails.Visible = False

    End Sub

    Public Sub PanelClose()
        pnlFileDetails.Visible = False
        pnlFileListing.Visible = True
    End Sub

    Private Sub radFileListing_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radFileListing.ItemDataBound
        If TypeOf e.Item Is GridDataItem Then
            Dim dataItem As GridDataItem = CType(e.Item, GridDataItem)
            Dim fileType As String = DataBinder.Eval(dataItem.DataItem, "FileExtension").ToString()
            Dim iconUrl As String = GetIconUrlForFileType(fileType)

            Dim ltFileTypeIcon As Literal = CType(dataItem.FindControl("ltFileTypeIcon"), Literal)
            If ltFileTypeIcon IsNot Nothing Then
                ltFileTypeIcon.Text = $"<img src='{iconUrl}' alt='{fileType}' />"
            End If
        End If
    End Sub
    Protected Function GetIconUrlForFileType(fileType As String) As String
        ' Your logic to map file types to icon URLs
        ' For example:
        Select Case fileType.ToLower()
            Case ".pdf"
                Return "icons/pdficon.png"
            Case ".doc", ".docx"
                Return "icons/doc-icon.png"
            Case ".xls", ".xlsx"
                Return "icons/xls-icon.png"
            Case ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tif", ".tiff", ".ico", ".svg"
                Return "./images/icons/folder.svg" ' Use a common icon for image file types
            Case Else
                Return "icons/generic-icon.png" ' A default icon for unknown file types
        End Select
    End Function
End Class