Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.IO

Public Class GeneralActivityFilesView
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
                loadOrganizationsList()
                loadGeneralActivityDetails()
                LoadGrid()
            End If
        End If
    End Sub

    Private Sub loadOrganizationsList()

        Dim qry As String = "SELECT  Name,OrganizationID FROM tblOrganization  WHERE OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboOrganization
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "OrganizationID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With
    End Sub
    Private Sub loadGeneralActivityDetails()

        Dim sql As String = "SELECT  A.ID, dbo.luCountries.CountryName, dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name " & _
                            " AS Project, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS " & _
                            " ActivityStatus, A.ProjectId, A.CountryId, A.OrganizationId FROM   dbo.Appointments AS A INNER JOIN " & _
                            " dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID INNER JOIN " & _
                            " dbo.tblOutputActivities ON AT.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " & _
                            " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID INNER JOIN " & _
                            " dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " & _
                            " dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project INNER JOIN " & _
                            " dbo.luActivityStatus ON A.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER JOIN " & _
                            " dbo.luCountries ON A.CountryId = dbo.luCountries.CountryID INNER JOIN " & _
                            " dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID " & _
                            " WHERE  (A.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

        sql = "SELECT A.ID, dbo.luCountries.CountryName, dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name AS Project, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, A.ProjectId, 
                  A.CountryId, A.OrganizationId   FROM     dbo.luActivityStatus INNER JOIN   dbo.Appointments AS A INNER JOIN
                  dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID INNER JOIN
                  dbo.tblOutputActivities ON AT.ActivityID = dbo.tblOutputActivities.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER JOIN
                  dbo.luCountries ON A.CountryId = dbo.luCountries.CountryID INNER JOIN  dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                  WHERE(A.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "


        Try
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    txtActivityName.Text = .Item("Activity")
                    txtCountry.Text = .Item("CountryName")
                    txtOrganization.Text = .Item("Organization")
                    txtProject.Text = .Item("Project")
                    txtActivitySite.Text = .Item("ActivitySite")
                    txtFromDate.Text = .Item("Start")
                    txtToDate.Text = .Item("End")
                    txtActivityStatus.Text = .Item("ActivityStatus")
                End With
            End If
        Catch

        End Try


    End Sub

    Private Sub LoadGrid()

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim sql As String = "SELECT * FROM tblFiles F inner join tblDocumentObjects DO on F.FileID = DO.DocumentID inner join luObjectTypes O on"
        sql &= " O.ObjectTypeID = DO.ObjectTypeID WHERE O.Description = 'GeneralActivity' AND DO.ObjectID = " & IIf(IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("id"))), objUrlEncoder.Decrypt(Request.QueryString("id")), 0)

        With radFileListing

            .DataSource = objFiles.GetFiles(sql)

            .DataBind()
            ViewState("mActivities") = .DataSource

        End With

    End Sub

    Protected Sub cmdUpload_Click(sender As Object, e As EventArgs) Handles cmdUpload.Click

        If IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("id"))) Then

            If fuTraining.HasFile Then

                Dim ObjectTypeID As Integer = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 ObjectTypeID FROM luObjectTypes WHERE Description = 'GeneralActivity'")

                Try

                    Dim FilePath As String = IO.Path.GetFileName(fuTraining.FileName)
                    Dim Ext As String = IO.Path.GetExtension(FilePath)

                    fuTraining.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext, ObjectTypeID)

                    LoadGrid()

                Catch ex As Exception

                    log.Error(ex)
                    ShowMessage("Error while uplading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("No file selected...", MessageTypeEnum.Error)

            End If

        Else

            ShowMessage("No staff member has been selected/saved yet!...", MessageTypeEnum.Warning)

        End If

    End Sub

    Private Sub Save(ByVal FilePath As String, ByVal Ext As String, ByVal ObjectTypeID As Long)

        Dim FileType As Long = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 FileTypeID FROM luFileTypes where Description = 'GeneralActivity'")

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
            .AuthorOrganization = cboOrganization.SelectedItem.Text

            If .Save() Then

                Dim objObjects As New BusinessLogic.DocumentObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjects

                    .ObjectTypeID = ObjectTypeID
                    .ObjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                    .DocumentID = objFiles.FileID

                    If .Save() Then

                        ShowMessage("File uploaded successfully...", MessageTypeEnum.Information)

                    Else

                        ShowMessage("File upload failed...", MessageTypeEnum.Error)

                    End If

                End With

            Else

                ShowMessage("Operation failed!...", MessageTypeEnum.Error)

            End If

        End With

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/GeneralActivityPage.aspx?id=" & Request.QueryString("id"))

    End Sub


End Class