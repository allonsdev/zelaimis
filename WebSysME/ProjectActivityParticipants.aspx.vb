Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectActivityParticipants
    Inherits System.Web.UI.Page

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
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

            Try
                With cboActivity

                    .DataSource = objLookup.Lookup("Appointments", "ID", "Subject", , "ID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))).Tables(0)
                    .DataValueField = "ID"
                    .DataTextField = "Subject"
                    .DataBind()
                    cboActivity.Enabled = False
                End With

                loadGeneralActivityDetails()
                loadParticipants()

                ShowMessage("Project Activity Participants Details Loaded.", MessageTypeEnum.Information)

            Catch ex As Exception
                ShowMessage("ERROR while loading Project Activity Participants Details.", MessageTypeEnum.Information)
            End Try

        End If

    End Sub

    Private Sub loadParticipants()

        Dim sql As String = "SELECT DISTINCT TOP (100) PERCENT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, " &
                         " dbo.tblProjects.Name AS Project, dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, " &
                       "  dbo.Appointments.[End] AS EndDate, dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, " &
                       " dbo.luActivityStatus.Description AS ActivityStatus, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
                       "  dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.NationlIDNo " &
                       " FROM  dbo.tblObjectiveOutputs INNER JOIN " &
                       "  dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID INNER JOIN " &
                       "  dbo.Appointments INNER JOIN " &
                       "  dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID ON " &
                       " dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " &
                       "  dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
                       "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project INNER JOIN " &
                       "  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
                       "  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID " &
                       " WHERE  dbo.Appointments.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) &
                       " ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "


        sql = "SELECT DISTINCT 
                  TOP (100) PERCENT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.tblProjects.Name AS Project, dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, 
                  dbo.Appointments.[End] AS EndDate, dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS ActivityStatus, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, 
                  dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.NationlIDNo  FROM     dbo.tblObjectiveOutcomes INNER JOIN
                  dbo.tblProjects INNER JOIN   dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID INNER JOIN    dbo.tblGeneralActivityAttendants INNER JOIN
                  dbo.tblOutputActivities INNER JOIN  dbo.Appointments INNER JOIN
                  dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID ON dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID ON 
                  dbo.tblGeneralActivityAttendants.GeneralActivityID = dbo.Appointments.ID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID ON dbo.tblOutcomeOutputs.OutputID = dbo.tblOutputActivities.OutputID
                  WHERE  dbo.Appointments.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "
        '  obj.ConnectionString = con

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With radParticipants
            .DataSource = ds
            .DataBind()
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

    Protected Sub radParticipants_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radParticipants.NeedDataSource

        Dim sql As String = "Select DISTINCT TOP (100) PERCENT dbo.Appointments.ActivityID, dbo.Appointments.ID As ObjectID, " &
                      " dbo.tblProjects.Name As Project, dbo.Appointments.ActivitySite As Location, dbo.Appointments.Start As StartDate, " &
                    "  dbo.Appointments.[End] As EndDate, dbo.Appointments.Subject, dbo.Appointments.Description As Activity, " &
                    " dbo.luActivityStatus.Description As ActivityStatus, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
                    "  dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.NationlIDNo " &
                    " FROM            dbo.tblObjectiveOutputs INNER JOIN " &
                    "  dbo.tblOutputActivities On dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID INNER JOIN " &
                    "  dbo.Appointments INNER JOIN " &
                    "  dbo.luActivityStatus On dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID On " &
                    " dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " &
                    "  dbo.tblProjectObjectives On dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
                    "  dbo.tblProjects On dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project INNER JOIN " &
                    "  dbo.tblGeneralActivityAttendants On dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
                    "  dbo.tblBeneficiaries On dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID " &
                    " WHERE  dbo.Appointments.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) &
                    " ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "

        '  obj.ConnectionString = con

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With radParticipants
            .DataSource = ds
            ' .DataBind()
        End With

    End Sub

    Protected Sub cmdExportToExcel_Click(sender As Object, e As EventArgs) Handles cmdExportToExcel.Click

        radParticipants.ExportSettings.Excel.Format = GridExcelExportFormat.ExcelML
        radParticipants.ExportSettings.IgnorePaging = True
        radParticipants.ExportSettings.ExportOnlyData = True
        radParticipants.ExportSettings.OpenInNewWindow = True
        radParticipants.MasterTableView.ExportToExcel()

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/GeneralActivityPage.aspx?id=" & Request.QueryString("id"))

    End Sub

End Class