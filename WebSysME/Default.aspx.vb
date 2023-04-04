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

        qry = "Select Case When Age < 18 Then '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END AS TheVariableName, " &
               " COUNT(BeneficiaryID) AS Statistic FROM     dbo.tblBeneficiaries GROUP BY CASE WHEN Age < 18 THEN '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END"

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

    End Sub

    Private Function PortionColor(ByVal colorNumber As Integer) As Drawing.Color

        Select Case colorNumber
            Case 1
                Return Drawing.Color.AliceBlue
            Case 2
                Return Drawing.Color.Aqua
            Case 3
                Return Drawing.Color.Azure
            Case 4
                Return Drawing.Color.Beige
            Case 5
                Return Drawing.Color.BurlyWood
            Case 6
                Return Drawing.Color.Aquamarine
            Case 7
                Return Drawing.Color.Bisque
            Case 8
                Return Drawing.Color.BlanchedAlmond
            Case 9
                Return Drawing.Color.BlueViolet
            Case 10
            Case 11
            Case 12
            Case 13
            Case 14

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