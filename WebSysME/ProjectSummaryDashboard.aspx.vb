Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class ProjectSummaryDashboard
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            Dim qry As String = "SELECT [Project],[Name] FROM [dbo].[tblProjects]"

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                With cboProjects
                    .DataSource = ds
                    .DataTextField = "Name"
                    .DataValueField = "Project"
                    .DataBind()
                End With
            Else
                '  Return Nothing
            End If

        End If
    End Sub

    Protected Sub cboProjects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProjects.SelectedIndexChanged
        ' loaddonut(cboProjects.SelectedValue)
        loadtextboxes(cboProjects.SelectedValue)
    End Sub
    Private Sub loadtextboxes(ByVal pid As Integer)
        'Objective count
        Dim qry As String = "SELECT COUNT(dbo.tblProjectObjectives.ObjectiveID) AS objectives
FROM            dbo.tblProjects INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID
GROUP BY dbo.tblProjects.Project
HAVING        (dbo.tblProjects.Project = " & pid & ") "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtObjectives.Text = ds.Tables(0).Rows(0)("objectives")
        End If

        'output count
        qry = "SELECT        COUNT(dbo.tblObjectiveOutputs.OutputID) AS Outputs
FROM            dbo.tblProjects INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
                         dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID
GROUP BY dbo.tblProjects.Project
HAVING        (dbo.tblProjects.Project = " & pid & ") "

        obj.ConnectionString = con

        ds = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtOutputs.Text = ds.Tables(0).Rows(0)("Outputs")
        End If



        'Outcome count
        qry = "SELECT        COUNT(dbo.tblObjectiveOutcomes.OutcomeID) AS Outcomes
FROM            dbo.tblProjects INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
                         dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID
GROUP BY dbo.tblProjects.Project
HAVING        (dbo.tblProjects.Project = " & pid & ")"

        obj.ConnectionString = con

        ds = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtOutcomes.Text = ds.Tables(0).Rows(0)("outcomes")
        End If







        qry = "SELECT        CASE WHEN Age < 25 AND (sex = 'm' OR sex = 'male') THEN 'Male Youth' 
WHEN Age > 24 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Adult' WHEN AGE IS NULL AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Missing' WHEN Age < 25 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Youth' WHEN Age > 24 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Adult' WHEN AGE IS NULL AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Missing' END AS TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Statistic
FROM            dbo.Appointments INNER JOIN
                         dbo.tblBeneficiaries INNER JOIN
                         dbo.tblGeneralActivityAttendants ON dbo.tblBeneficiaries.BeneficiaryID = dbo.tblGeneralActivityAttendants.AttendantID ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                         dbo.tblProjectObjectives INNER JOIN
                         dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID INNER JOIN
                         dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID ON dbo.Appointments.ActivityID = dbo.tblOutputActivities.ActivityID
GROUP BY CASE WHEN Age < 25 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Youth' WHEN Age > 24 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Adult' WHEN AGE IS NULL AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Missing' WHEN Age < 25 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Youth' WHEN Age > 24 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Adult' WHEN AGE IS NULL AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Missing' END, dbo.tblProjectObjectives.ProjectID
HAVING        (dbo.tblProjectObjectives.ProjectID =" & pid & ")"
        obj.ConnectionString = con

        ds = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                If r("TheVariableName").ToString.ToLower = "male youth" Then
                    txtmaleyouth.Text = r("Statistic")
                ElseIf r("TheVariableName").ToString.ToLower = "female youth"
                    txtfemaleyouth.Text = r("Statistic")
                ElseIf r("TheVariableName").ToString.ToLower = "male adult"
                    txtMaleAdult.Text = r("Statistic")
                ElseIf r("TheVariableName").ToString.ToLower = "female adult"
                    txtFemaleAdult.Text = r("Statistic")
                End If
            Next
            qry = "SELECT        CASE WHEN Age < 25 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Youth' WHEN Age > 24 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Adult' WHEN AGE IS NULL AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Missing' WHEN Age < 25 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Youth' WHEN Age > 24 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Adult' WHEN AGE IS NULL AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Missing' END AS TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Statistic
FROM            dbo.Appointments INNER JOIN
                         dbo.tblBeneficiaries INNER JOIN
                         dbo.tblGeneralActivityAttendants ON dbo.tblBeneficiaries.BeneficiaryID = dbo.tblGeneralActivityAttendants.AttendantID ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                         dbo.tblProjectObjectives INNER JOIN
                         dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID INNER JOIN
                         dbo.tblOutputActivities ON dbo.tblObjectiveOutputs.OutputID = dbo.tblOutputActivities.OutputID ON dbo.Appointments.ActivityID = dbo.tblOutputActivities.ActivityID
GROUP BY CASE WHEN Age < 25 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Youth' WHEN Age > 24 AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Adult' WHEN AGE IS NULL AND (sex = 'm' OR
                         sex = 'male') THEN 'Male Missing' WHEN Age < 25 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Youth' WHEN Age > 24 AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Adult' WHEN AGE IS NULL AND (sex = 'f' OR
                         sex = 'female') THEN 'Female Missing' END, dbo.tblProjectObjectives.ProjectID
HAVING        (dbo.tblProjectObjectives.ProjectID =" & pid & ")"
            CreateDonutChart(DonutChart1, qry)
            'ds = obj.ExecuteDsQRY(qry)
            'DonutChart1.DataSource = ds.Tables(0)
            'DonutChart1.DataBind()

        End If

    End Sub
    Private Sub CreateDonutChart(ByVal DonutChart As Telerik.Web.UI.RadHtmlChart, ByVal Qry As String)
        Dim dSeries As New Telerik.Web.UI.DonutSeries

        dSeries.HoleSize = 40
        dSeries.LabelsAppearance.Visible = True

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(Qry)

        Dim yValue As Decimal = 0

        If ds.Tables(0).Rows.Count > 0 Then
            For ctr = 0 To ds.Tables(0).Rows.Count - 1
                Dim pItem As New Telerik.Web.UI.PieSeriesItem
                pItem.Name = ds.Tables(0).Rows(ctr).Item("TheVariableName")
                yValue = ds.Tables(0).Rows(ctr).Item("Statistic")
                pItem.Y = yValue
                pItem.BackgroundColor = PortionColor(ctr + 1)
                dSeries.SeriesItems.Add(pItem)
            Next

            DonutChart.PlotArea.Series.Add(dSeries)
            DonutChart.Visible = True

        Else

        End If
    End Sub
    Private Function PortionColor(ByVal colorNumber As Integer) As Drawing.Color
        Select Case colorNumber
            Case 1
                Return Drawing.Color.Aqua
            Case 2
                Return Drawing.Color.Beige
            Case 3
                Return Drawing.Color.Aquamarine
            Case 4
                Return Drawing.Color.Bisque
            Case 5
                Return Drawing.Color.BurlyWood
            Case 6
                Return Drawing.Color.Chartreuse
            Case 7
                Return Drawing.Color.Coral
            Case 8
                Return Drawing.Color.DarkOliveGreen

            Case 9
                Return Drawing.Color.BlueViolet
            Case 10
            Case 11
            Case 12
            Case 13
            Case 14

        End Select


    End Function


End Class