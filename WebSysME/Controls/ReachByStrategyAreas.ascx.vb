Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class ReachByStrategyAreas
    Inherits System.Web.UI.UserControl
    Protected db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private columnNames As New HashSet(Of String)()
    Private columnSeriesByRowName As New Dictionary(Of String, ColumnSeries)()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadPivotControls()
        End If
    End Sub

    Private Sub loadPivotControls()

        Dim qry As String = "SELECT DISTINCT dbo.luStrategicObjectives.Description AS StratObjective, dbo.luStrategicOutcomes.Description AS StratOutcome," &
            " dbo.luStrategyLevelActivities.Description AS StratActivity, dbo.tblDistricts.Name AS District, " &
            " dbo.tblProjects.Name AS Project, dbo.tblActivities.Description AS ProjectActivity, dbo.tblBeneficiaries.Sex, " &
            " COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Count FROM     dbo.tblStrategyLevelActivityProjectActivity INNER JOIN " &
            "      dbo.tblActivities INNER JOIN  dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " &
            "      dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
               "         dbo.tblBeneficiaries On dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN " &
            "            dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID INNER JOIN " &
           "             dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID ON dbo.tblStrategyLevelActivityProjectActivity.ProjectActivityID = dbo.tblActivities.ActivityID INNER JOIN " &
           "             dbo.tblStrategicObjectiveStrategicOutcomes INNER JOIN " &
           "             dbo.luStrategicOutcomes ON dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID = dbo.luStrategicOutcomes.StrategicOutcomeID INNER JOIN " &
          "              dbo.luStrategicObjectives ON dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID = dbo.luStrategicObjectives.StrategicObjectiveID INNER JOIN " &
          "              dbo.tblStrategicOutcomesStrategicActivities INNER JOIN " &
          "              dbo.luStrategyLevelActivities ON dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID = dbo.luStrategyLevelActivities.StrategyLevelActivityID ON  " &
          "              dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID = dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID INNER JOIN " &
          "              dbo.tblStrategicActivityProgrammeAreas ON dbo.luStrategyLevelActivities.StrategyLevelActivityID = dbo.tblStrategicActivityProgrammeAreas.StrategicActivityID INNER JOIN " &
          "              dbo.luProgrammeAreas ON dbo.tblStrategicActivityProgrammeAreas.ProgrammeAreaID = dbo.luProgrammeAreas.ProgrammeAreaID ON  " &
          "              dbo.tblStrategyLevelActivityProjectActivity.StrategyLevelActivityID = dbo.luStrategyLevelActivities.StrategyLevelActivityID INNER JOIN " &
           "             dbo.tblProjects ON dbo.tblStrategyLevelActivityProjectActivity.ProjectID = dbo.tblProjects.Project " &
  "    WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2) " &
  "    GROUP BY dbo.tblBeneficiaries.Sex, dbo.tblDistricts.Name, dbo.tblProjects.Name, dbo.luStrategyLevelActivities.Description, dbo.luStrategicOutcomes.Description, dbo.luStrategicObjectives.Description, dbo.tblActivities.Description "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
        Session("Pivot") = ds
        RadPivotGridStrategy.DataSource = ds

    End Sub



    Private Function GetName(indexes As Object()) As String

        Dim builder As New StringBuilder()
        For Each index As Object In indexes
            builder.Append(index.ToString())
            builder.Append(" / ")
        Next
        builder.Remove(builder.Length - 3, 3)
        Return builder.ToString()

    End Function



    Private Sub RadPivotGrid1_CellDataBound(sender As Object, e As PivotGridCellDataBoundEventArgs) Handles RadPivotGridStrategy.CellDataBound
        Dim dataCell As PivotGridDataCell = TryCast(e.Cell, PivotGridDataCell)
        If columnNames.Count = 0 Then
            Me.RadHtmlChartForRadGridStratAreas.PlotArea.XAxis.Items.Clear()
            Me.RadHtmlChartForRadGridStratAreas.PlotArea.Series.Clear()
        End If
        If dataCell IsNot Nothing AndAlso dataCell.CellType = PivotGridDataCellType.DataCell Then
            Dim rowName As String = GetName(dataCell.ParentRowIndexes)
            Dim columnName As String = GetName(dataCell.ParentColumnIndexes)
            columnName = columnName.Replace("'"c, " "c)
            If columnNames.Add(columnName) Then
                Dim axisItem As New AxisItem(columnName)
                Me.RadHtmlChartForRadGridStratAreas.PlotArea.XAxis.Items.Add(axisItem)
            End If
            Dim columnSeries As ColumnSeries = Nothing

            If columnSeriesByRowName.ContainsKey(rowName) Then
                columnSeries = columnSeriesByRowName(rowName)
            Else
                columnSeries = New ColumnSeries()
                columnSeriesByRowName.Add(rowName, columnSeries)
                columnSeries.Name = rowName
                ' columnSeries.LabelsAppearance.DataFormatString = "C"
                Me.RadHtmlChartForRadGridStratAreas.PlotArea.Series.Add(columnSeries)
            End If
            Dim item As New CategorySeriesItem()
            Dim value As Decimal = 0
            If e.Cell.DataItem IsNot Nothing AndAlso Decimal.TryParse(e.Cell.DataItem.ToString(), value) Then
                item.Y = value
            Else
                item.Y = Nothing
            End If
            columnSeries.SeriesItems.Add(item)
        End If
    End Sub

    Protected Sub RadPivotGridStrategy_NeedDataSource(sender As Object, e As PivotGridNeedDataSourceEventArgs) Handles RadPivotGridStrategy.NeedDataSource
        Try
            RadPivotGridStrategy.DataSource = Session("Pivot")
        Catch ex As Exception

        End Try
    End Sub

End Class