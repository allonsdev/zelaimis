
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.IO

Public Class BeneficiaryFiles
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Private PermissionMsg As String = "?"
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsNothing(Request.QueryString("id")) And Not IsPostBack Then

            loadBeneficiaryDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

            '  LoadGrid(objBeneficiary)
            Session("Files") = Nothing

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            LoadGrid(objFiles:=objFiles)

            '   Dim objLookup As New BusinessLogic.CommonFunctions

            'With drpFileType

            '    .DataSource = objLookup.Lookup("luFileTypes", "FileTypeID", "Description").Tables(0)
            '    .DataValueField = "FileTypeID"
            '    .DataTextField = "Description"
            '    .DataBind()

            '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '    .SelectedIndex = 0

            'End With

            Dim qry As String = "SELECT dbo.luFileTypes.FileTypeID, dbo.luFileTypes.Description FROM dbo.luFileTypes INNER JOIN " &
                       "  dbo.tblBeneficiaryFileTypes ON dbo.luFileTypes.FileTypeID = dbo.tblBeneficiaryFileTypes.ProjectFileTypeId " &
                       " ORDER BY dbo.luFileTypes.Description "

            obj.loadComboBox(drpFileType, qry, "Description", "FileTypeID")

            ucComplementaryListboxes.SelectedOptionsCaption = "Authorized"

            ucComplementaryListboxes.AvailableOptionsCaption = "UnAuthorised"

            If Not IsNothing(Request.QueryString("id")) Then

                'LoadFiles(objUrlEncoder.Decrypt(Request.QueryString("id")))

                LoadAvailableUserPermmisions(objUrlEncoder.Decrypt(Request.QueryString("id")), 1)
                LoadAssignedUserPermmisions(objUrlEncoder.Decrypt(Request.QueryString("id")), 1)

            Else

                LoadAvailableUserPermmisions(0, 1)
                LoadAssignedUserPermmisions(0, 1)

            End If

        End If

    End Sub


    Private Sub loadBeneficiaryPortrait()
        '        Dim qry = "SELECT  dbo.tblFiles.FilePath, dbo.tblFiles.FileExtension  "
        'FROM            dbo.luFileTypes INNER JOIN
        '                         dbo.tblBeneficiaryFileTypes ON dbo.luFileTypes.FileTypeID = dbo.tblBeneficiaryFileTypes.ProjectFileTypeId INNER JOIN
        '                         dbo.tblFiles ON dbo.luFileTypes.FileTypeID = dbo.tblFiles.FileTypeID INNER JOIN
        '                         dbo.tblDocumentObjects ON dbo.tblFiles.FileID = dbo.tblDocumentObjects.DocumentID
        'WHERE        (dbo.tblBeneficiaryFileTypes.BeneficiaryFileTypeId = 35) AND (dbo.tblBeneficiaryFileTypes.ProjectFileTypeId = 27) AND (dbo.tblDocumentObjects.ObjectTypeID = 9) AND (dbo.tblDocumentObjects.ObjectID = @Param1)
    End Sub

    Private Sub loadBeneficiaryDetails(ByVal benId As Long)

        Dim sql As String = "Select  dbo.tblBeneficiaries.BeneficiaryID, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
                             " dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.DateOfBirth, dbo.tblBeneficiaries.NationlIDNo, " &
                             " dbo.tblBeneficiaries.ContactNo, dbo.tblSchools.Name, dbo.luCountries.CountryName FROM  " &
                             " dbo.tblBeneficiaries LEFT OUTER JOIN dbo.luCountries On dbo.tblBeneficiaries.CountryOfOriginID = " &
                             " dbo.luCountries.CountryID LEFT OUTER JOIN dbo.tblSchools On dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID " &
                             " WHERE(dbo.tblBeneficiaries.BeneficiaryID = " & benId & ")"

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(sql)

            If ds.Tables(0).Rows.Count > 0 Then
                txtFirstName.Text = ds.Tables(0).Rows(0).Item("FirstName")
                txtSurname.Text = ds.Tables(0).Rows(0).Item("Surname")
                txtDOB.Text = ds.Tables(0).Rows(0).Item("DateOfBirth")
                txtSex.Text = ds.Tables(0).Rows(0).Item("Sex")
                txtCountryOfOrigin.Text = ds.Tables(0).Rows(0).Item("CountryName")
                txtNationalIDNo.Text = ds.Tables(0).Rows(0).Item("NationlIDNo")
                ' txtDistrict.Text = ds.Tables(0).Rows(0).Item("School")
                '  txtWard.Text = ds.Tables(0).Rows(0).Item("School")
                txtSection.Text = ds.Tables(0).Rows(0).Item("SectionName")
                txtSchool.Text = ds.Tables(0).Rows(0).Item("School")
            End If
        Catch ex As Exception
            '  ShowMessage("Error While loading School details.", MessageTypeEnum.Error)
        End Try


    End Sub

    Private Sub LoadGrid(ByVal objFiles As BusinessLogic.Files)

        With radFileListing

            .DataSource = objFiles.GetAllObjectFiles(objUrlEncoder.Decrypt(Request.QueryString("id")), 9)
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
        '  txtAuthor.Text = ""
        txtDescription.Text = ""
        ' txtAuthorOrg.Text = ""
        txtFilePath.Text = ""
        txtTitle.Text = ""

    End Sub

    Public Function LoadFiles(ByVal FileID As Long) As Boolean

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                If .Retrieve(FileID) Then

                    txtFileID.Text = .FileID
                    radDate.SelectedDate = .FileDate
                    If Not IsNothing(drpFileType.Items.FindByValue(.FileTypeID)) Then drpFileType.SelectedValue = .FileTypeID
                    txtTitle.Text = .Title
                    '  txtAuthor.Text = .Author
                    txtDescription.Text = .Description
                    txtFilePath.Text = .FilePath
                    '   txtAuthorOrg.Text = .AuthorOrganization
                    cbxApplySecurity.Checked = .ApplySecurity

                    If .ApplySecurity Then

                        pnlPermissions.Visible = True

                    End If

                    ShowMessage("Files details loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed To load file details...", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function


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

    Private Sub cbxApplySecurity_CheckedChanged(sender As Object, e As EventArgs) Handles cbxApplySecurity.CheckedChanged

        pnlPermissions.Visible = cbxApplySecurity.Checked

    End Sub

    Private Sub cboLevelOfSecurity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLevelOfSecurity.SelectedIndexChanged

        LoadAssignedUserPermmisions(IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0), cboLevelOfSecurity.SelectedValue)
        LoadAvailableUserPermmisions(IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0), cboLevelOfSecurity.SelectedValue)

    End Sub


    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Not IsNumeric(txtFileID.Text) Then

            If fuFileUpload.HasFile Then

                Try

                    Dim FilePath As String = Path.GetFileName(fuFileUpload.FileName)
                    Dim Ext As String = Path.GetExtension(FilePath)

                    fuFileUpload.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext)

                Catch ex As Exception

                    '     Log.Error(ex)
                    ShowMessage("Error While uplading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("Please Select a file before saving!!", MessageTypeEnum.Error)

            End If

        Else

            Save(txtFilePath.Text, Path.GetExtension(txtFilePath.Text))

        End If

    End Sub


    Public Function Save(ByVal FilePath As String, ByVal FileExt As String) As Boolean

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                .FileID = IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0)
                .FileDate = radDate.SelectedDate
                .FileTypeID = drpFileType.SelectedValue
                .Title = txtTitle.Text
                .Author = ""
                .Description = txtDescription.Text
                .FilePath = FilePath
                .FileExtension = FileExt
                .AuthorOrganization = ""
                .ApplySecurity = cbxApplySecurity.Checked

                If .Save Then

                    If Not IsNumeric(txtFileID.Text) OrElse Trim(txtFileID.Text) = 0 Then txtFileID.Text = .FileID

                    If MapFileToBeneficiary(objUrlEncoder.Decrypt(Request.QueryString("id")), Val(txtFileID.Text)) Then

                    End If

                    If cbxApplySecurity.Checked Then

                            If SavePermissions(ucComplementaryListboxes, .FileID, cboLevelOfSecurity.SelectedValue) Then

                                PermissionMsg = "?File permissions applied successfully..."

                            Else

                                PermissionMsg = "!However permissions failed To apply..."

                            End If

                        End If

                        LoadGrid(objFiles)
                        ShowMessage("Files uploaded successfully..." & Replace(Replace(PermissionMsg, "?", ""), "!", ""), IIf(PermissionMsg.Contains("?"), MessageTypeEnum.Information, MessageTypeEnum.Warning))
                    Clear()
                    Return True

                    Else

                        ShowMessage("Error While uploading File To server", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Private Function MapFileToBeneficiary(benId As Long, fileId As Long) As Boolean

        Dim sql As String = "INSERT [dbo].[tblDocumentObjects] ([DocumentID],[ObjectID],[ObjectTypeID],[CreatedBy] ,[CreatedDate]) " &
            "VALUES (" & fileId & "," & benId & ",9," & CookiesWrapper.thisUserID & ",'" & Today & "')"

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(sql) = 1 Then
            Return True
        End If

    End Function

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

    Protected Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click
        Clear()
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
                        '   Log.Error("Empty File...")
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
End Class