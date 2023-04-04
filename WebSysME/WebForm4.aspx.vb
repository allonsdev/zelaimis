Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Public Class WebForm4
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        On Error Resume Next

        Dim qry As String = ""

        qry = "SELECT dbo.tblDistricts.Name AS TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Statistic " &
              " FROM  dbo.tblDistricts INNER JOIN  dbo.tblWards ON dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " &
              "   dbo.tblBeneficiaries ON dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID GROUP BY dbo.tblDistricts.Name "

        CreateDonutChart(DonutChart1, qry)

        qry = "SELECT Sex AS TheVariableName, COUNT(BeneficiaryID) AS Statistic " &
               " FROM     dbo.tblBeneficiaries  GROUP BY Sex"

        CreateDonutChart(DonutChart2, qry)

        qry = "SELECT CASE WHEN Age < 18 THEN '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END AS TheVariableName, " &
               " COUNT(BeneficiaryID) AS Statistic FROM     dbo.tblBeneficiaries " &
               " GROUP BY CASE WHEN Age < 18 THEN '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END"

        CreateDonutChart(DonutChart3, qry)

    End Sub

    Private Sub CreateDonutChart(ByVal DonutChart As Telerik.Web.UI.RadHtmlChart, ByVal Qry As String)
        Dim dSeries As New Telerik.Web.UI.DonutSeries

        dSeries.HoleSize = 50
        dSeries.LabelsAppearance.Visible = True

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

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


    End Function


End Class