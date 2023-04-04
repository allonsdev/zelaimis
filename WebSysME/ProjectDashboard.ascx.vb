Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectDashboard
    Inherits System.Web.UI.UserControl
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' On Error Resume Next


        If Not IsNothing(Request.QueryString("id")) Then
                Dim ProjectID As Integer = objUrlEncoder.Decrypt(Request.QueryString("id"))

                DonutChart1.PlotArea.Series.Clear()
                DonutChart2.PlotArea.Series.Clear()
                DonutChart3.PlotArea.Series.Clear()

                Dim qry As String = ""
                Dim criteriaQry As String = ""

            criteriaQry = "SELECT dbo.tblProjectObjects.ObjectID FROM   dbo.luObjectTypes INNER JOIN  dbo.tblProjectObjects ON " &
                " dbo.luObjectTypes.ObjectTypeID = dbo.tblProjectObjects.ObjectTypeID  WHERE  (dbo.luObjectTypes.Description = 'Individual') " &
                " And (dbo.tblProjectObjects.ProjectID =" & ProjectID & ")"

            qry = "Select dbo.tblDistricts.Name As TheVariableName, COUNT(dbo.tblBeneficiaries.BeneficiaryID) As Statistic " &
                      " FROM  dbo.tblDistricts INNER JOIN  dbo.tblWards On dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " &
                      "   dbo.tblBeneficiaries On dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID WHERE tblBeneficiaries.BeneficiaryID IN (" & criteriaQry & ") GROUP BY dbo.tblDistricts.Name "

                CreateDonutChart(DonutChart1, qry)

                qry = "Select Sex As TheVariableName, COUNT(BeneficiaryID) As Statistic " &
                       " FROM     dbo.tblBeneficiaries  WHERE  BeneficiaryID IN  (" & criteriaQry & ")  GROUP BY Sex  "

                CreateDonutChart(DonutChart2, qry)

                qry = "Select Case When Age < 18 Then '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END AS TheVariableName, " &
                       " COUNT(BeneficiaryID) AS Statistic FROM     dbo.tblBeneficiaries WHERE BeneficiaryID IN  (" & criteriaQry &
                       ") GROUP BY CASE WHEN Age < 18 THEN '<18' WHEN (Age >= 18 AND Age < 26) THEN '18-25' WHEN Age > 25 THEN '>25' WHEN AGE IS NULL THEN 'Missing' END"

                CreateDonutChart(DonutChart3, qry)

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