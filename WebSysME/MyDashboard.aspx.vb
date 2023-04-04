
Imports System
Imports BusinessLogic
Imports System.Web.UI.WebControls
Imports Telerik.Web.UI
Imports Telerik.Web.UI.HtmlChart.Enums
Imports Telerik.Web.UI.HtmlChart
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions
Public Class MyDashboard
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Public dstt As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim ctr As Integer = 0

            For ctr = 2015 To 2025
                cboYear.Items.Add(ctr)
            Next

            loadIndicatorsList()

            Dim qry As String = "SELECT  [Description],MonthID FROM luMonths ORDER BY MonthID"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With cboMonths
                .DataSource = ds
                .DataTextField = "Description"
                .DataValueField = "MonthID"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            ' LoadCombo(cboMonths, "luMonths", "Description", "MonthID")

        End If
     
    End Sub


    Public Sub LoadCombo(ByVal cboCombo As DropDownList, ByVal Table As String, ByVal TextField As String, ByVal ValueField As String)

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboCombo

            .DataSource = objLookup.Lookup(Table, ValueField, TextField).Tables(0)
            .DataValueField = ValueField
            .DataTextField = TextField
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub loadCumulativeMonthlyIndicatorTracking(ByVal indicatorId As Long, ByVal indicatorName As String)


        Dim yYear As Long = Val(cboYear.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem

        'jan.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 1), Nothing)

        jan.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 1)
        feb.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 2)
        mar.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 3)
        apr.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 4)
        may.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 5)
        jun.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 6)
        jul.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 7)
        aug.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 8)
        sep.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 9)
        oct.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 10)
        nov.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 11)
        dec.Y = getCumulativeIndicatorMonthAchievement(indicatorId, yYear, 12)

        ls1.MissingValues = Telerik.Web.UI.HtmlChart.MissingValuesBehavior.Interpolate

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = indicatorName

        RadHtmlChart5.PlotArea.Series.Add(ls1)

    End Sub


    Private Sub loadIndicatorTracking(ByVal indicatorId As Long, ByVal indicatorName As String)

        Dim yYear As Long = Val(cboYear.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem



        'jan.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 1), Nothing)
        'feb.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 2), Nothing)
        'mar.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 3), Nothing)
        'apr.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 4), Nothing)
        'may.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 5), Nothing)
        'jun.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 6), Nothing)
        'jul.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 7), Nothing)
        'aug.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 8), Nothing)
        'sep.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 9), Nothing)
        'oct.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 10), Nothing)
        'nov.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 11), Nothing)
        'dec.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 12), Nothing)

        jan.Y = getIndicatorMonthAchievement(indicatorId, yYear, 1)
        feb.Y = getIndicatorMonthAchievement(indicatorId, yYear, 2)
        mar.Y = getIndicatorMonthAchievement(indicatorId, yYear, 3)
        apr.Y = getIndicatorMonthAchievement(indicatorId, yYear, 4)
        may.Y = getIndicatorMonthAchievement(indicatorId, yYear, 5)
        jun.Y = getIndicatorMonthAchievement(indicatorId, yYear, 6)
        jul.Y = getIndicatorMonthAchievement(indicatorId, yYear, 7)
        aug.Y = getIndicatorMonthAchievement(indicatorId, yYear, 8)
        sep.Y = getIndicatorMonthAchievement(indicatorId, yYear, 9)
        oct.Y = getIndicatorMonthAchievement(indicatorId, yYear, 10)
        nov.Y = getIndicatorMonthAchievement(indicatorId, yYear, 11)
        dec.Y = getIndicatorMonthAchievement(indicatorId, yYear, 12)

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = indicatorName


        LineChart.PlotArea.Series.Add(ls1)

        ls1.MissingValues = Telerik.Web.UI.HtmlChart.MissingValuesBehavior.Interpolate


    End Sub

    Private Sub loadMonthlyCumulativeIndicatorTracking(ByVal indicatorId As Long, ByVal indicatorName As String)
        Dim yYear As Long = Val(cboYear.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem

        'jan.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 1), Nothing)
        'feb.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 2), Nothing)

        jan.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 1)
        feb.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 2)
        mar.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 3)
        apr.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 4)
        may.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 5)
        jun.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 6)
        jul.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 7)
        aug.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 8)
        sep.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 9)
        oct.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 10)
        nov.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 11)
        dec.Y = getMonthlyCumulativeIndicatorAchievement(indicatorId, yYear, 12)

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = indicatorName


        LineChart.PlotArea.Series.Add(ls1)
        ls1.MissingValues = Telerik.Web.UI.HtmlChart.MissingValuesBehavior.Interpolate

    End Sub


    Private Function getIndicatorQuarterAchievement(ByVal indicatorId As Long, ByVal yYear As Long, ByVal mQuarter As String) As Long


        Try
            Dim qry As String = " Select SUM(Achievement) As Achievement From dbo.tblIndicatorTracking " &
                                " Group By IndicatorID, [Year], Quarter HAVING (IndicatorID = " & indicatorId & ") And ([Year] = " & yYear & ") And (Quarter = '" & mQuarter & "')  "


            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("Achievement")
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try


    End Function

    Private Function getMonthlyCumulativeIndicatorAchievement(ByVal indicatorId As Long, ByVal yYear As Long, ByVal mMonth As Long) As Long

        Try
            Dim qry As String = "Select  Achievement FROM dbo.tblIndicatorTracking WHERE (IndicatorID = " & indicatorId &
                ") And (Year = " & yYear & ") And (Month = " & mMonth & ")"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("Achievement")
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function


    Private Function getIndicatorMonthAchievement(ByVal indicatorId As Long, ByVal yYear As Long, ByVal mMonth As Long) As Long

        Try
            Dim qry As String = "Select  Achievement FROM dbo.tblIndicatorTracking WHERE (IndicatorID = " & indicatorId &
                ") And (Year = " & yYear & ") And (Month = " & mMonth & ")"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("Achievement")
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Private Function getCumulativeIndicatorMonthAchievement(ByVal indicatorId As Long, ByVal yYear As Long, ByVal mMonth As Long) As Long

        Try

            Dim dt As Date = CStr(mMonth) & "/" & "28/" & CStr(yYear)

            Dim qry As String = " SELECT SUM(Achievement) AS Achievement, SUM(Target) AS TotalTarget FROM     dbo.tblIndicatorTracking " &
                  " WHERE  (IndicatorID =  " & indicatorId & ") AND (checkDate <= '" & dt & "')   "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("Achievement")
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function


    Private Function getIndicatorsAchievementsForMonth(ByVal indicatorId As Long, ByVal yYear As Long, ByVal mMonth As Long) As DataSet

        Try
            Dim qry As String = "Select dbo.tblIndicators.Name As Indicator, " & _
                " dbo.tblIndicatorTracking.Achievement / dbo.tblIndicatorTracking.Target * 100 As Achievement " & _
                " FROM  dbo.tblIndicatorTracking INNER JOIN " & _
                " dbo.tblIndicators On dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID " & _
               " WHERE        (dbo.tblIndicatorTracking.Achievement Is Not NULL) And (dbo.tblIndicatorTracking.Target <> 0) And (tblIndicators.IndicatorID = " & indicatorId & _
                                ") And (Year = " & yYear & ") And (Month = " & mMonth & ")"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Private Sub loadCumulativeMonthlyAchievementsChart()

        RadHtmlChart5.PlotArea.Series.Clear()

        Dim ds As DataSet = New DataSet
        Dim dt As New DataTable

        dt.Columns.Add("IndicatorId", Type.[GetType]("System.Int32"))
        dt.Columns.Add("IndicatorName", Type.[GetType]("System.String"))

        For Each gridRow As GridDataItem In radIndicatorListing.Items
            If gridRow.Selected = True Then
                loadIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)
                dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
            End If
        Next

        RadHtmlChart5.Visible = True

    End Sub


    Private Sub loadLineChart()

        LineChart.PlotArea.Series.Clear()
        RadHtmlChart5.PlotArea.Series.Clear()

        Dim ds As DataSet = New DataSet
        Dim dt As New DataTable

        dt.Columns.Add("IndicatorId", Type.[GetType]("System.Int32"))
        dt.Columns.Add("IndicatorName", Type.[GetType]("System.String"))

        For Each gridRow As GridDataItem In radIndicatorListing.Items
            If gridRow.Selected = True Then
                loadIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)
                loadCumulativeMonthlyIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)
                dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
            End If
        Next

        If dt.Rows.Count > 0 Then
            ds.Tables.Add(dt)
            With cboIndicatorsList
                .DataSource = ds

                .DataValueField = "IndicatorId"
                .DataTextField = "IndicatorName"

                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboSpecifyIndicator
                .DataSource = ds

                .DataValueField = "IndicatorId"
                .DataTextField = "IndicatorName"

                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With
        End If

        '   ls1.MissingValues = Telerik.Web.UI.HtmlChart.MissingValuesBehavior.Interpolate


        LineChart.Visible = True

    End Sub

    Private Sub loadQuarterLineChart()

        RadHtmlChart4.PlotArea.Series.Clear()

        Dim ds As DataSet = New DataSet
        Dim dt As New DataTable

        dt.Columns.Add("IndicatorId", Type.[GetType]("System.Int32"))
        dt.Columns.Add("IndicatorName", Type.[GetType]("System.String"))

        For Each gridRow As GridDataItem In radIndicatorListing.Items
            If gridRow.Selected = True Then
                loadQuarterIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)
                dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
            End If
        Next

        RadHtmlChart4.Visible = True

    End Sub

    Private Sub loadQuarterIndicatorTracking(ByVal IndicatorId As Long, ByVal IndicatorName As String)

        Dim yYear As Long = Val(cboYear.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim Q1 As CategorySeriesItem = New CategorySeriesItem
        Dim Q2 As CategorySeriesItem = New CategorySeriesItem
        Dim Q3 As CategorySeriesItem = New CategorySeriesItem
        Dim Q4 As CategorySeriesItem = New CategorySeriesItem

        'jan.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 1), Nothing)
        'feb.Y = Catchnull(getIndicatorMonthAchievement(indicatorId, yYear, 2), Nothing)

        Q1.Y = getQuarterlyIndicatorAchievement(IndicatorId, yYear, "Q1")
        Q2.Y = getQuarterlyIndicatorAchievement(IndicatorId, yYear, "Q2")
        Q3.Y = getQuarterlyIndicatorAchievement(IndicatorId, yYear, "Q3")
        Q4.Y = getQuarterlyIndicatorAchievement(IndicatorId, yYear, "Q4")

        ls1.SeriesItems.Add(Q1)
        ls1.SeriesItems.Add(Q2)
        ls1.SeriesItems.Add(Q3)
        ls1.SeriesItems.Add(Q4)

        ls1.Name = IndicatorName

        RadHtmlChart4.PlotArea.Series.Add(ls1)

    End Sub

    Private Function getQuarterlyIndicatorAchievement(ByVal IndicatorId As Long, ByVal yYear As Long, ByVal qQuarter As String) As Long

        Dim qry As String = "Select SUM(Achievement) As Achievement FROM     dbo.tblIndicatorTracking  WHERE  (IndicatorID = " & IndicatorId & ") " &
                            " GROUP BY Year, Quarter HAVING (Year = " & yYear & ") And (Quarter = '" & qQuarter & "') "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("Achievement")
        Else
            Return Nothing
        End If


    End Function


    Private Sub loadIndicatorsList()

        Dim qry As String = "Select AA.IndicatorID, AA.Project, AA.IndicatorType, AA.Name, AA.BaselineValue, AA.ProgramTargetValue, AA.ResponsibleParty FROM " & _
 " (Select        TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name As Project, dbo.luIndicatorType.Description As IndicatorType, " & _
             " dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue As nvarchar)  " & _
                    "    As BaselineValue, CAST(dbo.tblIndicators.ProgramTargetValue As nvarchar) As ProgramTargetValue, dbo.tblIndicators.ResponsibleParty " & _
                   " FROM            dbo.tblProjectObjectives LEFT OUTER JOIN " & _
                      "  dbo.tblProjects On dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " & _
                      "  dbo.tblObjectiveOutputs On dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN " & _
                      "  dbo.tblIndicators INNER JOIN " & _
                      "  dbo.luIndicatorType On dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID On " & _
      " dbo.tblObjectiveOutputs.OutputID = dbo.tblIndicators.OutputID " & _
                   " WHERE        (dbo.tblIndicators.IndicatorType = 3)) As AA "

        '" UNION ( " & _
        '         " Select        TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name As Project, dbo.luIndicatorType.Description As " & _
        '          " IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue As nvarchar) " & _
        '                   "  As BaselineValue, CAST(dbo.tblIndicators.ProgramTargetValue As nvarchar) As ProgramTargetValue, dbo.tblIndicators.ResponsibleParty " & _
        '                " FROM            dbo.tblIndicators INNER JOIN " & _
        '                    "  dbo.luIndicatorType On dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN " & _
        '                    "  dbo.tblOutcomes On dbo.tblIndicators.OutcomeID = dbo.tblOutcomes.OutcomeID INNER JOIN " & _
        '                    "  dbo.tblObjectiveOutcomes On dbo.tblOutcomes.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN " & _
        '                    "  dbo.tblObjectives On dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblObjectives.ObjectiveID INNER JOIN " & _
        '                    "  dbo.tblProjectObjectives On dbo.tblObjectives.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " & _
        '                    "  dbo.tblProjects On dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project " & _
        '                    " WHERE    (dbo.luIndicatorType.IndicatorTypeID = 1) " & _
        '         " ) " & _
        '"  UNION " & _
        '          " (Select  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name As Project, " & _
        '          "  dbo.luIndicatorType.Description As IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " & _
        '          "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " & _
        '          "  dbo.tblProjects On dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " & _
        '          "  dbo.tblObjectiveOutputs On dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " & _
        '          "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType On dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " & _
        '           " On dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) As AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "






        Try

            Dim objIndicator As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
            Dim ds As DataSet = objIndicator.GetAllIndicators()

            With radIndicatorListing

                .DataSource = ds
                .DataBind()

                Session("IndicatorsList") = ds

            End With

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cboIndicatorsList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIndicatorsList.SelectedIndexChanged

        lblIndicator.Text = ""
        Dim ds As DataSet = New DataSet

        '   RadHtmlChart1.PlotArea.Series.Clear()

        Try
            ds = getTheIndicatorTrackingColumnsDataSet(Val(cboYear.Text), cboIndicatorsList.SelectedValue)

            If ds.Tables(0).Rows.Count > 0 Then
                lblIndicator.Text = ds.Tables(0).Rows(0).Item("Indicator")

                With RadHtmlChart1
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Months"
                    .PlotArea.YAxis.TitleAppearance.Text = "Indicator Value"

                    loadLineChart()
                End With
            Else
                BindChartToEmptyString(RadHtmlChart1)
            End If
        Catch ex As Exception
            BindChartToEmptyString(RadHtmlChart1)
        End Try

    End Sub

    Private Sub BindChartToEmptyString(ByVal cChart As RadHtmlChart)
        With cChart
            .DataSource = String.Empty
            .DataBind()
            .PlotArea.XAxis.TitleAppearance.Text = ""
            .PlotArea.YAxis.TitleAppearance.Text = ""

            loadLineChart()

        End With
    End Sub
    Private Function getTheIndicatorTrackingColumnsDataSet(ByVal yYear As Long, ByVal indicatorId As Long) As DataSet

        Try
            Dim qry As String = "Select dbo.tblIndicators.Name As Indicator, dbo.luMonths.Description As Month, dbo.tblIndicatorTracking.Target, " & _
                                " dbo.tblIndicatorTracking.Achievement FROM            dbo.tblIndicatorTracking INNER JOIN " & _
                        "  dbo.tblIndicators On dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
                       "  dbo.luMonths On dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID " & _
                        " WHERE(dbo.tblIndicatorTracking.Year = " & yYear & ") And (dbo.tblIndicatorTracking.IndicatorID = " & indicatorId & ") " & _
                        " ORDER BY dbo.luMonths.MonthID "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Protected Sub cboYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYear.SelectedIndexChanged

    End Sub

    Protected Sub cboMonths_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMonths.SelectedIndexChanged

        Dim ds As DataSet = New DataSet
        Dim dt As New DataTable

        dt.Columns.Add("Achievement", Type.[GetType]("System.Double"))
        dt.Columns.Add("Indicator", Type.[GetType]("System.String"))

        'dt.Columns.Add("Price", Type.[GetType]("System.Double"))

        For Each gridRow As GridDataItem In radIndicatorListing.Items
            If gridRow.Selected = True Then
                '  loadIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)

                Dim dst As DataSet = getIndicatorsAchievementsForMonth(gridRow("IndicatorId").Text, cboYear.Text, cboMonths.SelectedValue)
                If Not IsNothing(dst) Then
                    If dst.Tables(0).Rows.Count > 0 Then
                        dt.Rows.Add(dst.Tables(0).Rows(0).Item("Achievement"), dst.Tables(0).Rows(0).Item("Indicator"))
                    End If
                End If
            End If

        Next

        If dt.Rows.Count > 0 Then
            ds.Tables.Add(dt)

            If ds.Tables(0).Rows.Count > 0 Then
                lblMonth.Text = cboMonths.Text

                With RadHtmlChart2
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Indicators"
                    .PlotArea.YAxis.TitleAppearance.Text = "% Achievement"

                    loadLineChart()
                End With
            Else
                BindChartToEmptyString(RadHtmlChart2)
            End If

        End If
    End Sub

    Protected Sub radIndicatorListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radIndicatorListing.NeedDataSource

        radIndicatorListing.DataSource = Session("IndicatorsList")

    End Sub

    Protected Sub cmdViewIndicatorTracking_Click(sender As Object, e As EventArgs) Handles cmdViewIndicatorTracking.Click

        loadLineChart()

        loadQuarterLineChart()

        '  loadCumulativeMonthlyIndicatorTracking()

    End Sub

    Private Sub loadDistrictIndicatorTracking(ByVal IndicatorId As Long)

        BindChartToEmptyString(RadHtmlChart3)
        RadHtmlChart3.PlotArea.Series.Clear()

        Dim qry As String = " Select DISTINCT dbo.tblDistricts.DistrictID, dbo.tblDistricts.Name As DistrictName FROM  dbo.tblIndicatorTracking INNER JOIN " &
                            " dbo.tblDistricts On dbo.tblIndicatorTracking.DistrictID = dbo.tblDistricts.DistrictID  " &
                            " WHERE  (dbo.tblIndicatorTracking.IndicatorID = " & IndicatorId & " )   "

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                For ctr = 0 To ds.Tables(0).Rows.Count - 1
                    loadIndicatorTrackingByDistrict(IndicatorId, ds.Tables(0).Rows(ctr).Item("DistrictID"), ds.Tables(0).Rows(ctr).Item("DistrictName"))
                Next
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub loadIndicatorTrackingByDistrict(ByVal indicatorId As Long, ByVal DistrictID As Long, ByVal DistrictName As String)

        Dim yYear As Long = Val(cboYear.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem


        jan.Y = getIndicatorValue(indicatorId, yYear, 1, DistrictID)
        feb.Y = getIndicatorValue(indicatorId, yYear, 2, DistrictID)
        mar.Y = getIndicatorValue(indicatorId, yYear, 3, DistrictID)
        apr.Y = getIndicatorValue(indicatorId, yYear, 4, DistrictID)
        may.Y = getIndicatorValue(indicatorId, yYear, 5, DistrictID)
        jun.Y = getIndicatorValue(indicatorId, yYear, 6, DistrictID)
        jul.Y = getIndicatorValue(indicatorId, yYear, 7, DistrictID)
        aug.Y = getIndicatorValue(indicatorId, yYear, 8, DistrictID)
        sep.Y = getIndicatorValue(indicatorId, yYear, 9, DistrictID)
        oct.Y = getIndicatorValue(indicatorId, yYear, 10, DistrictID)
        nov.Y = getIndicatorValue(indicatorId, yYear, 11, DistrictID)
        dec.Y = getIndicatorValue(indicatorId, yYear, 12, DistrictID)

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = DistrictName

        RadHtmlChart3.PlotArea.Series.Add(ls1)

    End Sub

    Private Function getIndicatorValue(IndicatorId As Long, yYear As Long, mMonth As Long, DistrictID As Long) As Long

        Dim qry As String = " Select Year, Month, IndicatorID, DistrictID, SUM(Achievement) As Achievement " &
                            " FROM     dbo.tblIndicatorTracking GROUP BY Year, Month, IndicatorID, DistrictID " &
                            " HAVING (Year = " & yYear & ") And (Month = " & mMonth & ") And (IndicatorID = " & IndicatorId & " ) And (DistrictID = " & DistrictID & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("Achievement")
        Else
            Return 0
        End If

    End Function

    Protected Sub cboSpecifyIndicator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSpecifyIndicator.SelectedIndexChanged
        loadDistrictIndicatorTracking(Val(cboSpecifyIndicator.SelectedValue))
    End Sub

End Class