Imports System.Data.SqlClient
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class _Default
    Inherits Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            lblUser.Text = CookiesWrapper.thisUserFullName
            lblDayDesc.Text = Now.ToString("dddd")
            lblDay.Text = Now.ToString("dd")
            lblMonth.Text = Now.ToString("MMMM")
            lblYear.Text = Now.ToString("yyyy")

            LoadCompanyLogo()

        End If

        lblTotalReach.Text = "Total Reach = " & GetTotalReach().ToString() & " Participants"
        DonutChart1.PlotArea.Series.Clear()
        DonutChart2.PlotArea.Series.Clear()
        DonutChart3.PlotArea.Series.Clear()


        Dim qry As String = ""
        Dim criteriaQry As String = ""

        criteriaQry = "SELECT dbo.tblProjectObjects.ObjectID FROM   dbo.luObjectTypes INNER JOIN  dbo.tblProjectObjects ON " &
            " dbo.luObjectTypes.ObjectTypeID = dbo.tblProjectObjects.ObjectTypeID  WHERE  (dbo.luObjectTypes.Description = 'Individual') "

        qry = "Select dbo.tblDistricts.Name As TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) As Statistic " &
                  " FROM  dbo.tblDistricts INNER JOIN  dbo.tblWards On dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " &
                  "   dbo.tblBeneficiaries On dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID  GROUP BY dbo.tblDistricts.Name "

        CreateDonutChart(DonutChart1, qry)



        qry = "Select Sex As TheVariableName, COUNT(BeneficiaryID) As Statistic " &
               " FROM     dbo.tblBeneficiaries    GROUP BY Sex  "

        CreateDonutChart(DonutChart2, qry)

        qry = "SELECT        ISNULL(AgeCategory, 'Unspecified') AS TheVariableName, COUNT(BeneficiaryID) AS Statistic
FROM            dbo.tblBeneficiaries
GROUP BY AgeCategory"

        CreateDonutChart(DonutChart3, qry)

        qry = " SELECT     AA.Project AS TheVariableName, COUNT(AA.ObjectID)  AS Statistic  FROM (SELECT DISTINCT  dbo.tblProjects.Name Project, 
                 dbo.tblProjectObjects.ObjectID    FROM     dbo.luObjectTypes INNER JOIN
                  dbo.tblProjectObjects ON dbo.luObjectTypes.ObjectTypeID = dbo.tblProjectObjects.ObjectTypeID INNER JOIN
                  dbo.tblProjects ON dbo.tblProjectObjects.ProjectID = dbo.tblProjects.Project
                    WHERE  (dbo.luObjectTypes.Description = 'Individual')) as  AA GROUP BY AA.Project"

        CreateDonutChart(DonutChart4, qry)

        qry = "SELECT dbo.luGroupTypes.Description AS TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Statistic
                    FROM     dbo.luGroupTypes INNER JOIN  dbo.tblGroups ON dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID INNER JOIN
                    dbo.tblBeneficiaryGroup ON dbo.tblGroups.GroupID = dbo.tblBeneficiaryGroup.GroupID INNER JOIN
                    dbo.tblBeneficiaries ON dbo.tblBeneficiaryGroup.BeneficiaryID = dbo.tblBeneficiaries.BeneficiaryID
                    GROUP BY dbo.luGroupTypes.Description"

        CreateDonutChart(RadHtmlChartReachByGroupTypes, qry)

        qry = "SELECT        COALESCE (dbo.tblDisability.Description, 'Unspecified') AS TheVariableName, COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic
FROM            dbo.tblGeneralActivityAttendants INNER JOIN
                         dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID LEFT OUTER JOIN
                         dbo.tblDisability ON dbo.tblBeneficiaries.Disability = dbo.tblDisability.ObjectID
GROUP BY COALESCE (dbo.tblDisability.Description, 'Unspecified')"

        CreateDonutChart(RadHtmlChartDisabilities, qry)

        qry = "SELECT        ISNULL(dbo.tblDisabilityStatus.Description, 'Unspecified') AS TheVariableName, COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic
FROM            dbo.tblGeneralActivityAttendants INNER JOIN
                         dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID LEFT OUTER JOIN
                         dbo.tblDisabilityStatus ON dbo.tblBeneficiaries.DisabilityStatus = dbo.tblDisabilityStatus.ObjectID
GROUP BY ISNULL(dbo.tblDisabilityStatus.Description, 'Unspecified')"

        CreateDonutChart(RadHtmlChartDisabilityStatus, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratObjectives.OrganizationalObjective,25) AS TheVariableName
FROM     dbo.tblActivities INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN
                  dbo.tblProjectActivitesStrategicObjectives ON dbo.tblActivities.ActivityID = dbo.tblProjectActivitesStrategicObjectives.ProjectActivityID INNER JOIN
                  dbo.luOrganizationalStratObjectives ON dbo.tblProjectActivitesStrategicObjectives.StrategicObjectiveID = dbo.luOrganizationalStratObjectives.OrganizationalObjectiveID
GROUP BY dbo.luOrganizationalStratObjectives.OrganizationalObjective"

        CreateDonutChart(RadHtmlChart1, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratGoalAreas.OrganizationalGoalArea,25) AS TheVariableName
FROM     dbo.tblProjectActivitesGoalAreas INNER JOIN
                  dbo.tblActivities INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID ON dbo.tblProjectActivitesGoalAreas.ProjectActivityID = dbo.tblActivities.ActivityID INNER JOIN
                  dbo.luOrganizationalStratGoalAreas ON dbo.tblProjectActivitesGoalAreas.ProjectActivityGoalAreaID = dbo.luOrganizationalStratGoalAreas.OrganizationalGoalAreaID
GROUP BY dbo.luOrganizationalStratGoalAreas.OrganizationalGoalArea"

        CreateDonutChart(RadHtmlChart2, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratKeyExpectedResults.OrganizationalKeyExpectedResult,20) AS TheVariableName
FROM     dbo.luOrganizationalStratKeyExpectedResults INNER JOIN
                  dbo.tblActivities INNER JOIN
                  dbo.tblProjectActivitesKeyExpectedResults ON dbo.tblActivities.ActivityID = dbo.tblProjectActivitesKeyExpectedResults.ProjectActivityID INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID ON 
                  dbo.luOrganizationalStratKeyExpectedResults.OrganizationalKeyExpectedResultID = dbo.tblProjectActivitesKeyExpectedResults.ProjectActivityKeyExpectedResultID
GROUP BY dbo.luOrganizationalStratKeyExpectedResults.OrganizationalKeyExpectedResult"

        CreateDonutChart(RadHtmlChart3, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratOutputs.OrganizationalStratOutput,25) AS TheVariableName
FROM     dbo.tblProjectActivitesOutputs INNER JOIN
                  dbo.tblActivities INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID ON dbo.tblProjectActivitesOutputs.ProjectActivityID = dbo.tblActivities.ActivityID INNER JOIN
                  dbo.luOrganizationalStratOutputs ON dbo.tblProjectActivitesOutputs.OutputID = dbo.luOrganizationalStratOutputs.OrganizationalStratOutputID
GROUP BY dbo.luOrganizationalStratOutputs.OrganizationalStratOutput"

        CreateDonutChart(RadHtmlChart4, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratOutcomes.OrganizationalStratOutcome,25) AS TheVariableName
FROM     dbo.tblActivities INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN
                  dbo.tblProjectActivitesOutcomes ON dbo.tblActivities.ActivityID = dbo.tblProjectActivitesOutcomes.ProjectActivityID INNER JOIN
                  dbo.luOrganizationalStratOutcomes ON dbo.tblProjectActivitesOutcomes.ProjectActivityOutcomeID = dbo.luOrganizationalStratOutcomes.OrganizationalStratOutcomeID
GROUP BY dbo.luOrganizationalStratOutcomes.OrganizationalStratOutcome"

        CreateDonutChart(RadHtmlChart5, qry)

        qry = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Statistic, LEFT(dbo.luOrganizationalStratKeyInterventions.OrganizationalStratKeyIntervention,25) AS TheVariableName
FROM     dbo.tblActivities INNER JOIN
                  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN
                  dbo.tblProjectActivitesKeyInterventions ON dbo.tblActivities.ActivityID = dbo.tblProjectActivitesKeyInterventions.ProjectActivityID INNER JOIN
                  dbo.luOrganizationalStratKeyInterventions ON dbo.tblProjectActivitesKeyInterventions.KeyInterventionID = dbo.luOrganizationalStratKeyInterventions.OrganizationalStratKeyInterventionID
GROUP BY dbo.luOrganizationalStratKeyInterventions.OrganizationalStratKeyIntervention"

        CreateDonutChart(RadHtmlChart6, qry)

    End Sub
    Private Function GetTotalReach() As Integer
        Dim qry As String = "SELECT COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS TotalReach FROM dbo.tblBeneficiaries INNER JOIN dbo.tblGeneralActivityAttendants ON dbo.tblBeneficiaries.BeneficiaryID = dbo.tblGeneralActivityAttendants.AttendantID"

        Dim cmd As New SqlCommand(qry, New SqlConnection(con))
        cmd.CommandType = CommandType.Text

        Dim totalReachValue As Integer = 0

        Try

            cmd.Connection.Open()
            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Integer.TryParse(result.ToString(), totalReachValue) Then

            Else

                totalReachValue = 0
            End If
        Catch ex As Exception

            totalReachValue = 0
        Finally

            cmd.Connection.Close()
        End Try

        Return totalReachValue
    End Function
    Private Function PortionColor(ByVal colorNumber As Integer) As Drawing.Color

        Select Case colorNumber
            Case 1
                Return System.Drawing.ColorTranslator.FromHtml("#008000")
            Case 2
                Return System.Drawing.ColorTranslator.FromHtml("#FFA500")
            Case 3
                Return System.Drawing.ColorTranslator.FromHtml("#FFFF00")
            Case 4
                Return System.Drawing.ColorTranslator.FromHtml("#FF0000")
            Case 5
                Return System.Drawing.ColorTranslator.FromHtml("#00FFFF")
            Case 6
                Return System.Drawing.ColorTranslator.FromHtml("#0000FF")
            Case 7
                Return System.Drawing.ColorTranslator.FromHtml("#800080")
            Case 8
                Return System.Drawing.ColorTranslator.FromHtml("#FFC0CB")
            Case 9
                Return System.Drawing.ColorTranslator.FromHtml("#A52A2A")
        End Select





        'Select Case colorNumber
        '    Case 1
        '        Return Drawing.Color.Aqua
        '    Case 2
        '        Return Drawing.Color.Beige
        '    Case 3
        '        Return Drawing.Color.Aquamarine
        '    Case 4
        '        Return Drawing.Color.Bisque
        '    Case 5
        '        Return Drawing.Color.BurlyWood
        '    Case 6
        '        Return Drawing.Color.Chartreuse
        '    Case 7
        '        Return Drawing.Color.Coral
        '    Case 8
        '        Return Drawing.Color.DarkOliveGreen
        '    Case 9
        '        Return Drawing.Color.BlueViolet
        '    Case 10
        '    Case 11
        '    Case 12
        '    Case 13
        '    Case 14

        'End Select


    End Function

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

    Private Sub LoadCompanyLogo()

        imgCompanyLogo.ImageUrl = "~/Settings/" & CookiesWrapper.thisConnectionName & "/Images/CompanyLogo.jpg"

    End Sub


    'C:\inetpub\wwwroot\WebSysMEFACT\WebSysME\OrganizationalPlanning\StrategicActivityToObjectiveMapping.aspx
    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    'TestsWebForm
    '    Response.Redirect("~/OrganizationalPlanning/IndividualOperatingPlan.aspx?id=" & objUrlEncoder.Encrypt(1) & "&a_id=" & objUrlEncoder.Encrypt(4))

    'End Sub



End Class