
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Imports System.IO
Public Class MyInTray
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

#Region "Status Messages"
    Public Sub ShowMessage(ByVal message As Exception, ByVal messageTypeEnum As MessageTypeEnum, Optional ByVal localOnly As Boolean = False)

        Dim type As String = ""

        Select Case messageTypeEnum
            Case 0
                type = "error"
            Case 1
                type = "warning"
            Case 2
                type = "success"
            Case 3
                type = "info"
            Case Else
                type = "info"
        End Select

        ShowToastr(Me.Page, message.Message, "", type)

    End Sub

    Public Sub ShowMessage(ByVal message As String, ByVal messageTypeEnum As MessageTypeEnum, Optional ByVal localOnly As Boolean = False)

        Dim type As String = ""

        Select Case messageTypeEnum
            Case 0
                type = "error"
            Case 1
                type = "warning"
            Case 2
                type = "success"
            Case 3
                type = "info"
            Case Else
                type = "info"
        End Select

        ShowToastr(Me.Page, message, "", type)

    End Sub

    Public Shared Sub ShowToastr(ByVal page As Page, ByVal message As String, ByVal title As String, ByVal type As String)

        page.ClientScript.RegisterStartupScript(page.GetType(), "toastr_message",
          String.Format("toastr.{0}('{1}', '{2}');", type.ToLower(), message, title), True)

    End Sub

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        loadFiles()

    End Sub

    Private Sub loadFiles()


        Dim qry As String = "SELECT        dbo.tblFiles.FileID, dbo.tblFiles.Author, dbo.tblFiles.Title, dbo.tblFiles.Description, dbo.tblFiles.Date, dbo.tblFiles.FilePath, dbo.tblFiles.FileExtension, dbo.tblFiles.AuthorOrganization, dbo.tblFiles.CreatedBy, 
                         dbo.tblFiles.CreatedDate, dbo.tblFiles.UpdatedBy, dbo.tblFiles.UpdatedDate, dbo.tblFiles.ApplySecurity, dbo.tblFiles.FileApprovalStatus, dbo.tblFiles.ActionedBy, dbo.tblFiles.ToBeActionedBy, 
                         dbo.tblUserAccountProfileLink.UserID, dbo.luFileTypes.Description AS FileType
FROM            dbo.tblUserAccountProfileLink INNER JOIN
                         dbo.tblFiles ON dbo.tblUserAccountProfileLink.StaffID = dbo.tblFiles.ToBeActionedBy INNER JOIN
                         dbo.luFileTypes ON dbo.tblFiles.FileTypeID = dbo.luFileTypes.FileTypeID
WHERE        (dbo.tblUserAccountProfileLink.UserID = " & CookiesWrapper.thisUserID & ") AND (dbo.tblFiles.FileApprovalStatus = 0)"
        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With radFileListing

            .DataSource = ds
            .DataBind()

            Session("ApproveFiles") = .DataSource

        End With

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
                        Log.Error("Empty File...")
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

            Response.Redirect("~/Files.aspx?id=" & objUrlEncoder.Encrypt(FileID))

        End If



        If e.CommandName = "Approve" Then
            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)

            With objFiles
                .FileID = Server.HtmlDecode(item1("FileID").Text)
                .Approve()
            End With

            loadFiles()

        End If

        If e.CommandName = "Decline" Then
            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)

            With objFiles
                .FileID = Server.HtmlDecode(item1("FileID").Text)
                .Approve()
            End With

            loadFiles()

        End If




    End Sub
    Protected Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource
        radFileListing.DataSource = Session("ApproveFiles")
    End Sub
End Class