Imports System.IO
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectFiles
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private ProjectID As Long

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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
        If Not IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With drpFileType

                .DataSource = objLookup.Lookup("luFileTypes", "FileTypeID", "Description").Tables(0)
                .DataValueField = "FileTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then
                loadProjectDetails()
                With radFileListing
                    .DataSource = getfiles(objUrlEncoder.Decrypt(Request.QueryString("id")))
                    .DataBind()
                End With

            End If

        End If
    End Sub


    Private Sub loadProjectDetails()

        Try

            ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

            Dim qry As String = "SELECT  dbo.tblProjects.Name AS ProjectName, dbo.tblProjects.Project AS ProjectId, dbo.tblProjects.Acronym," & _
                                " dbo.tblProjects.StartDate, dbo.tblProjects.EndDate, dbo.tblProjects.CountryId, dbo.luCountries.CountryName,  " & _
                                "   dbo.tblProjects.ProjectCode FROM dbo.tblProjects INNER JOIN  dbo.luCountries ON dbo.tblProjects.CountryId = dbo.luCountries.CountryID " & _
                                " WHERE  (dbo.tblProjects.Project =" & ProjectID & ")  "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    txtAcronym.Text = .Item("Acronym")
                    txtCountry.Text = .Item("CountryName")
                    txtCountryId.Text = .Item("CountryId")
                    txtEndDate.Text = .Item("EndDate")
                    txtProjectCode.Text = .Item("Acronym")
                    txtProjectId.Text = .Item("ProjectId")
                    txtProjectName.Text = .Item("ProjectName")
                    txtStartDate.Text = .Item("StartDate")
                End With
            End If

            loadProjectFiles()

        Catch ex As Exception

            ShowMessage("Failed to load Projects Details.", MessageTypeEnum.Error)

        End Try


    End Sub


    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Not IsNumeric(txtFileID.Text) Then

            If fuFileUpload.HasFile Then

                Try

                    Dim FilePath As String = Path.GetFileName(fuFileUpload.FileName)
                    Dim Ext As String = Path.GetExtension(FilePath)

                    fuFileUpload.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext)

                    ShowMessage("File saved successfully...", MessageTypeEnum.Information)
                Catch ex As Exception

                    '    log.Error(ex)
                    ShowMessage("Error while uplading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("Please select a file before saving!!", MessageTypeEnum.Error)

            End If

        Else

            Save(txtFilePath.Text, Path.GetExtension(txtFilePath.Text))
            ShowMessage("File saved successfully...", MessageTypeEnum.Information)
        End If
        If Not IsNothing(Request.QueryString("id")) Then
            'loadProjectDetails()
            With radFileListing
                .DataSource = getfiles(objUrlEncoder.Decrypt(Request.QueryString("id")))
                .DataBind()
            End With

        End If

    End Sub

    Private Function getfiles(projectid As Integer)
        Dim ds As DataSet
        Dim qry = "SELECT        dbo.tblFiles.FileID, dbo.tblFiles.FilePath, dbo.tblFiles.Title, dbo.luFileTypes.Description AS FileType, dbo.tblFiles.Author, dbo.tblFiles.AuthorOrganization, dbo.tblFiles.Description, dbo.tblFiles.Date AS DateUploaded
FROM            dbo.tblFiles INNER JOIN
                         dbo.tblDocumentPermissions ON dbo.tblFiles.FileID = dbo.tblDocumentPermissions.DocumentID INNER JOIN
                         dbo.tblProjects ON dbo.tblDocumentPermissions.ObjectID = dbo.tblProjects.Project INNER JOIN
                         dbo.luFileTypes ON dbo.tblFiles.FileTypeID = dbo.luFileTypes.FileTypeID
WHERE        (dbo.tblDocumentPermissions.LevelOfSecurityID = 3) AND (dbo.tblProjects.Project = " & projectid & ")"
        Try
            ds = db.ExecuteDataSet(CommandType.Text, qry)
        Catch ex As Exception
            ds = Nothing
        End Try

        Return ds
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

                        '   pnlPermissions.Visible = True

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

                If .Save Then

                    If Not IsNumeric(txtFileID.Text) OrElse Trim(txtFileID.Text) = 0 Then txtFileID.Text = .FileID

                    If cbxApplySecurity.Checked Then

                        'If SavePermissions(ucComplementaryListboxes, .FileID, cboLevelOfSecurity.SelectedValue) Then

                        '    PermissionMsg = "?File permissions applied successfully..."

                        'Else

                        '    PermissionMsg = "!However permissions failed to apply..."

                        'End If

                        Dim qry As String = "INSERT [dbo].[tblDocumentPermissions] ([DocumentID],[LevelOfSecurityID],[ObjectID]) " & _
                            " VALUES (" & .FileID & ",3," & Val(txtProjectId.Text) & ")"

                        db.ExecuteNonQuery(CommandType.Text, qry)


                    End If

                    LoadGrid(objFiles)

                    '  ShowMessage("Files uploaded successfully..." & Replace(Replace(PermissionMsg, "?", ""), "!", ""), IIf(PermissionMsg.Contains("?"), MessageTypeEnum.Information, MessageTypeEnum.Warning))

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
    Private Sub loadProjectFiles()
        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        LoadGrid(objFiles)
    End Sub
    Private Sub LoadGrid(ByVal objFiles As BusinessLogic.Files)

        With radFileListing

            ' .DataSource = objFiles.GetAllFiles()
            .DataSource = objFiles.GetProjectFiles(Val(txtProjectId.Text))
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
                        '  log.Error("Empty File...")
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

    'Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

    '    Clear()

    'End Sub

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

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/ProjectListing.aspx")
    End Sub


End Class