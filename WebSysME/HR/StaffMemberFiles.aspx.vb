
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.IO
Imports Telerik.Web.UI
Public Class StaffMemberFiles
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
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

        If Not IsPostBack Then
            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboFileType

                .DataSource = objLookup.Lookup("luFileTypes", "FileTypeID", "Description").Tables(0)
                .DataValueField = "FileTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then
                txtStaffID.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))
                loadStaffDetails()
                LoadGrid()
            End If

        End If

    End Sub
    Private Sub loadStaffDetails()

        Dim qry As String = "SELECT Firstname, Surname, NationalIDNumber, ContactNo  FROM  tblStaffMembers  WHERE StaffID = " & Val(txtStaffID.Text)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtName.Text = ds.Tables(0).Rows(0).Item("Firstname")
                txtSurname.Text = ds.Tables(0).Rows(0).Item("Surname")
                txtNationalIDNumber.Text = ds.Tables(0).Rows(0).Item("NationalIDNumber")
                txtContactNumber.Text = ds.Tables(0).Rows(0).Item("ContactNo")
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Not IsNumeric(txtFileID.Text) Then

            If fuFileUpload.HasFile Then

                Try

                    Dim FilePath As String = Path.GetFileName(fuFileUpload.FileName)
                    Dim Ext As String = Path.GetExtension(FilePath)

                    fuFileUpload.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext)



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

    Public Function Save(ByVal FilePath As String, ByVal FileExt As String) As Boolean

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                .FileID = IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0)
                .FileDate = Now
                .FileTypeID = cboFileType.SelectedValue
                .Title = cboFileType.SelectedItem.Text & " for " & txtName.Text & " " & txtSurname.Text
                .Author = "Primasys"
                .Description = .Title
                .FilePath = FilePath
                .FileExtension = FileExt
                .AuthorOrganization = "N/A"
                ' .ApplySecurity = cbxApplySecurity.Checked

                If .Save Then

                    If Not IsNumeric(txtFileID.Text) OrElse Trim(txtFileID.Text) = 0 Then txtFileID.Text = .FileID

                    Dim qry As String = "DELETE FROM tblDocumentObjects WHERE DocumentID = " & txtFileID.Text & "  AND  ObjectID = " & txtStaffID.Text &
                        "  AND  ObjectTypeID = 9 "

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    qry = "INSERT tblDocumentObjects (DocumentID, ObjectID,ObjectTypeID)     
                                         VALUES   (" & txtFileID.Text & ", " & txtStaffID.Text & ",9)"

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    LoadGrid()

                    ShowMessage("File uploaded successfully", MessageTypeEnum.Information, MessageTypeEnum.Warning)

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

    Private Sub LoadGrid()

        Dim ObjectTypeId As Long = 9

        Session("MemberFiles") = getStaffMemberFiles(ObjectTypeId)
        With radFileListing

            .DataSource = Session("MemberFiles")
            .DataBind()

            Session("Files") = .DataSource

        End With

    End Sub


    Private Function getStaffMemberFiles(ByVal ObjectTypeId As Long) As DataSet

        Dim sql As String

        sql = "SELECT F.*, O.Description As FileType From dbo.tblFiles AS F INNER Join dbo.luFileTypes AS O ON F.FileTypeID = O.FileTypeID INNER Join"
        sql &= "  dbo.tblDocumentObjects ON F.FileID = dbo.tblDocumentObjects.DocumentID "
        sql &= " Where (dbo.tblDocumentObjects.ObjectID = " & txtStaffID.Text & ") And (dbo.tblDocumentObjects.ObjectTypeID = " & ObjectTypeId & ") "

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

        radFileListing.DataSource = Session("MemberFiles")

    End Sub

    Private Sub radFileListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radFileListing.ItemCommand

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

    End Sub
End Class