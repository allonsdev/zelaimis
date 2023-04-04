Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.IO

Public Class SchoolBasedActivityFiles
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString


    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageTypeEnum)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageTypeEnum)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

    End Sub

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
                loadSchoolAndActivityDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                LoadGrid()
            End If
        End If
    End Sub
    Private Sub loadSchoolAndActivityDetails(ByVal SchoolActivityID As Long)

        Dim qry As String = "SELECT  dbo.tblSchools.Name AS School, dbo.tblSchools.SchoolID, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS " & _
                             " District, dbo.tblWards.Name AS Ward, dbo.luSchoolTypes.Description AS SchoolType, " & _
                             " dbo.tblSchoolBasedActivityDetails.entryId, dbo.tblProjects.Name AS Project, dbo.tblActivities.Description AS Activity," & _
                             " dbo.tblSchoolBasedActivityDetails.startDate, dbo.tblSchoolBasedActivityDetails.activityStatus FROM  dbo.tblSchools INNER JOIN " & _
                          " dbo.luSchoolTypes ON dbo.tblSchools.SchoolTypeID = dbo.luSchoolTypes.SchoolTypeID INNER JOIN " & _
                          " dbo.tblWards ON dbo.tblSchools.WardID = dbo.tblWards.WardID INNER JOIN " & _
                          " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN " & _
                          " dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID INNER JOIN " & _
                          " dbo.tblSchoolBasedActivityDetails ON dbo.tblSchools.SchoolID = dbo.tblSchoolBasedActivityDetails.schoolId INNER JOIN " & _
                          " dbo.tblProjects ON dbo.tblSchoolBasedActivityDetails.projectId = dbo.tblProjects.Project INNER JOIN " & _
                          " dbo.tblActivities ON dbo.tblSchoolBasedActivityDetails.activityId = dbo.tblActivities.ActivityID " & _
                           "  WHERE(dbo.tblSchoolBasedActivityDetails.entryId = " & SchoolActivityID & ")"

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtProvince.Text = ds.Tables(0).Rows(0).Item("Province")
                txtDistrict.Text = ds.Tables(0).Rows(0).Item("District")
                ' txtWard.Text = ds.Tables(0).Rows(0).Item("Ward")
                txtSchoolType.Text = ds.Tables(0).Rows(0).Item("SchoolType")
                txtSchoolName.Text = ds.Tables(0).Rows(0).Item("School")
                txtSchoolInfrustructureID.Text = SchoolActivityID

                txtProject.Text = ds.Tables(0).Rows(0).Item("Project")
                txtActivity.Text = ds.Tables(0).Rows(0).Item("Activity")
                txtStartDate.Text = ds.Tables(0).Rows(0).Item("startDate")
                txtActivityStatus.Text = ds.Tables(0).Rows(0).Item("activityStatus")

                txtSchoolId.Text = ds.Tables(0).Rows(0).Item("schoolId")
            End If
        Catch ex As Exception
            ShowMessage("Error While loading selected School Infructure Details.", MessageTypeEnum.Error)
        End Try


    End Sub

    Private Sub LoadGrid()

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim sql As String = "SELECT * FROM tblFiles F inner join tblDocumentObjects DO on F.FileID = DO.DocumentID inner join luObjectTypes O on"
        sql &= " O.ObjectTypeID = DO.ObjectTypeID WHERE O.Description = 'SchoolActivity' AND DO.ObjectID = " & IIf(IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("id"))), objUrlEncoder.Decrypt(Request.QueryString("id")), 0)

        With radFileListing

            .DataSource = objFiles.GetFiles(sql)

            .DataBind()
            ViewState("mSchoolInfrustructureFiles") = .DataSource

        End With

    End Sub

    Private Sub cmdUpload_Click(sender As Object, e As EventArgs) Handles cmdUpload.Click

        If IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("id"))) Then

            If fuTraining.HasFile Then

                Dim ObjectTypeID As Integer = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 ObjectTypeID FROM luObjectTypes WHERE Description = 'SchoolActivity'")

                Try

                    Dim FilePath As String = IO.Path.GetFileName(fuTraining.FileName)
                    Dim Ext As String = IO.Path.GetExtension(FilePath)

                    fuTraining.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext, ObjectTypeID)

                Catch ex As Exception

                    log.Error(ex)
                    ShowMessage("Error while uplading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("No file selected...", MessageTypeEnum.Error)

            End If

        Else

            '  ShowMessage("No staff member has been selected/saved yet!...", MessageTypeEnum.Warning)

        End If

    End Sub

    Private Sub Save(ByVal FilePath As String, ByVal Ext As String, ByVal ObjectTypeID As Long)

        Dim FileType As Long = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 FileTypeID FROM luFileTypes where Description = 'SchoolActivity'")

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objFiles

            .FileID = 0
            .FileDate = Now
            .FileTypeID = FileType
            .Title = txtTitle.Text
            .Author = txtAuthor.Text
            .Description = txtDescription.Text
            .FilePath = FilePath
            .FileExtension = Ext

            If .Save() Then

                Dim objObjects As New BusinessLogic.DocumentObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjects

                    .ObjectTypeID = ObjectTypeID
                    .ObjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                    .DocumentID = objFiles.FileID

                    If .Save() Then

                        ShowMessage("File uploaded successfully...", MessageTypeEnum.Information)
                        LoadGrid()

                    Else

                        ShowMessage("File upload failed...", MessageTypeEnum.Error)

                    End If

                End With

            Else

                ShowMessage("Operation failed!...", MessageTypeEnum.Error)

            End If

        End With

    End Sub

    Private Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/SchoolBasedProjectActivityDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolId.Text))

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

        ElseIf e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)
            Dim FileID As Integer

            FileID = Server.HtmlDecode(item1("FileID").Text)

            ' Response.Redirect("~/Files.aspx?id=" & objUrlEncoder.Encrypt(FileID))
        ElseIf e.CommandName = "Delete" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)
            Dim FileID As Integer

            Dim qry As String = "DELETE FROM tblFiles WHERE FileID = " & FileID

            db.ExecuteNonQuery(qry)

            'DELETE FROM OTHER RELATED TABLES
        End If

    End Sub

    Private Sub radFileListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

        radFileListing.DataSource = DirectCast(ViewState("mSchoolInfrustructureFiles"), DataTable)

    End Sub
End Class