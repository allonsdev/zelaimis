Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI

Public Class ActivityParticipation
    Inherits System.Web.UI.Page
    Dim ds As DataSet
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboBeneficiaryType

                .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                .DataValueField = "BeneficiaryTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


        End If

    End Sub


    Private Sub loadProjectActivitiesList()

        'Dim qry As String = "SELECT DISTINCT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.Appointments.ActivitySite AS Location, " & _
        '                    " dbo.Appointments.Start AS [Start Date], dbo.Appointments.[End] AS [End Date], dbo.Appointments.Subject, " & _
        '                    " dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS [Activity Status] " & _
        '                    " FROM  dbo.tblObjectiveOutputs INNER JOIN " & _
        '                 " dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID INNER JOIN " & _
        '                 " dbo.Appointments INNER JOIN dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = " & _
        '                 " dbo.luActivityStatus.ActivityStatusID ON dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " & _
        '                 " dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID " & _
        '                " WHERE (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ")"


        'Dim qry As String = "SELECT DISTINCT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.tblProjects.Name AS Project, " &
        '      " dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, dbo.Appointments.[End] AS EndDate, " &
        '      " dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS ActivityStatus " &
        '      " FROM  dbo.tblObjectiveOutputs INNER JOIN dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = " &
        '      " dbo.tblOutputActivities.OutputID INNER JOIN  dbo.Appointments INNER JOIN " &
        '      " dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID ON " &
        '      " dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN dbo.tblProjectObjectives ON " &
        '      " dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
        '      " dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project "

        Dim qry As String = "SELECT DISTINCT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.Appointments.ActivitySite AS Location, " &
                            " dbo.Appointments.Start AS [Start Date], dbo.Appointments.[End] AS [End Date], dbo.Appointments.Subject, " &
                            " dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS [Activity Status] " &
                            " FROM  dbo.tblObjectiveOutputs INNER JOIN " &
                         " dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID INNER JOIN " &
                         " dbo.Appointments INNER JOIN dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = " &
                         " dbo.luActivityStatus.ActivityStatusID ON dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " &
                         " dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID " &
                        " WHERE   (Appointments.Start >= CONVERT(DATETIME, '" & radFromDate.selecteddate & "', 102)  AND   Appointments.[End] <= CONVERT(DATETIME, '" & radToDate.selecteddate & "', 102))    ORDER BY   dbo.Appointments.[End] DESC   "


        Dim dst = db.ExecuteDataSet(CommandType.Text, qry)

        With radActivities
            .DataSource = dst
            .DataBind()
        End With



    End Sub


    Protected Sub btnLoadActivities_Click(sender As Object, e As EventArgs) Handles btnLoadActivities.Click
        loadProjectActivitiesList()
    End Sub

    Protected Sub btnShowTheNumbers_Click(sender As Object, e As EventArgs) Handles btnShowTheNumbers.Click
        ' Dim dt As New DataTable
        Dim sql As String = ""
        
       txtTotal.Text = ""
        txtMen.Text = ""
        txtWomen.Text = ""
        txtUnSpecifiedSex.Text = ""


        Dim ctr As Integer = 0
        For Each gridRow As Telerik.Web.UI.GridDataItem In radActivities.SelectedItems
            ctr = ctr + 1

            If ctr = 1 Then
                sql = "  ( tblGeneralActivityAttendants.GeneralActivityID = " & gridRow.Item("ObjectID").Text.ToString() & ")  "
            Else
                sql = sql & "OR (tblGeneralActivityAttendants.GeneralActivityID = " & gridRow.Item("ObjectID").Text.ToString() & ")  "
            End If

        Next



        'If dt.Rows.Count > 0 Then
        '    Dim dst As DataSet = New DataSet
        '    dst.Tables.Add(dt)
        '    Dim qry As String = ""
        '    'ds.Tables(0).Select("AttendantID = " & gridItem("ObjectID").Text).Length
        Select Case cboBeneficiaryType.SelectedValue
            Case 2
                ShowIndividualParticipantNumbers(sql)
        End Select

        'End If

    End Sub

    Private Sub ShowIndividualParticipantNumbers(ByVal activities As String)

       

        Dim qry As String = ""

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfBens " & _
              " FROM  dbo.tblGeneralActivityAttendants INNER JOIN dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = " & _
              " dbo.tblBeneficiaries.BeneficiaryID WHERE (" & activities & ") " & _
              " AND (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2) AND (dbo.tblBeneficiaries.Sex = 'M')"

        Dim ds = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtMen.Text = ds.Tables(0).Rows(0).Item("NumOfBens")
        End If

        qry = "SELECT  COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfBens " & _
              " FROM  dbo.tblGeneralActivityAttendants INNER JOIN dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = " & _
              " dbo.tblBeneficiaries.BeneficiaryID WHERE (" & activities & ") " & _
              " AND (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2) AND (dbo.tblBeneficiaries.Sex = 'F')"

        ds = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtWomen.Text = ds.Tables(0).Rows(0).Item("NumOfBens")
        End If

        qry = "SELECT  COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfBens " & _
             " FROM  dbo.tblGeneralActivityAttendants INNER JOIN dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = " & _
             " dbo.tblBeneficiaries.BeneficiaryID WHERE (" & activities & ") " & _
             " AND (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2) AND ((dbo.tblBeneficiaries.Sex <> 'F') OR  (dbo.tblBeneficiaries.Sex = 'M'))"

        ds = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtUnSpecifiedSex.Text = ds.Tables(0).Rows(0).Item("NumOfBens")
        End If

        txtTotal.Text = Val(txtMen.Text) + Val(txtWomen.Text) + Val(txtUnSpecifiedSex.Text)
        txtTotalAdults.Text = Val(txtMen.Text) + Val(txtWomen.Text) + Val(txtUnSpecifiedSex.Text)

    End Sub

    Protected Sub radActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radActivities.NeedDataSource

        Dim qry As String = "SELECT DISTINCT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.tblProjects.Name AS Project, " & _
              " dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, dbo.Appointments.[End] AS EndDate, " & _
              " dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS ActivityStatus " & _
              " FROM  dbo.tblObjectiveOutputs INNER JOIN dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = " & _
              " dbo.tblOutputActivities.OutputID INNER JOIN  dbo.Appointments INNER JOIN " & _
              " dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID ON " & _
              " dbo.tblOutputActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN dbo.tblProjectObjectives ON " & _
              " dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " & _
              " dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project "


        qry = "SELECT DISTINCT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, dbo.tblProjects.Name AS Project, " & _
              " dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, dbo.Appointments.[End] AS EndDate, " & _
              " dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS ActivityStatus " & _
              " FROM  dbo.tblObjectiveOutputs INNER JOIN dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = " & _
              " dbo.tblOutputActivities.OutputID INNER JOIN dbo.Appointments INNER JOIN " & _
              " dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID ON dbo.tblOutputActivities.ActivityID = " & _
              " dbo.Appointments.ActivityID INNER JOIN " & _
              " dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " & _
              " dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project AND dbo.Appointments.ProjectId = dbo.tblProjects.Project "

        Dim dst = db.ExecuteDataSet(CommandType.Text, qry)

        With radActivities
            .DataSource = dst
            ' .DataBind()
        End With

    End Sub

End Class