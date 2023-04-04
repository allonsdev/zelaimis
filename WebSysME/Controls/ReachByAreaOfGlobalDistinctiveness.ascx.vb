Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ReachByAreaOfGlobalDistinctiveness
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

        Dim qry As String = " SELECT DISTINCT  dbo.luAreasOfGlobalDistinctiveness.Description AS AreaOfGlobalDistintiveness, " &
                            " dbo.tblProjects.Name As Project, dbo.tblDistricts.Name As District, dbo.tblBeneficiaries.Sex,  " &
                            " COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS Count FROM     dbo.tblProjects INNER JOIN " &
                  " dbo.luAreasOfGlobalDistinctiveness INNER JOIN      dbo.tblAreaOfGlobalDistinctivesnessProjectActivities ON  " &
                    " dbo.luAreasOfGlobalDistinctiveness.AreaOfGlobalDistinctivenessID =  " &
                    " dbo.tblAreaOfGlobalDistinctivesnessProjectActivities.AreaOfGlobalDistinctivesnessID ON  " &
                  " dbo.tblProjects.Project = dbo.tblAreaOfGlobalDistinctivesnessProjectActivities.ProjectID RIGHT OUTER JOIN " &
                  " dbo.tblActivities INNER JOIN " &
                  " dbo.Appointments ON dbo.tblActivities.ActivityID = dbo.Appointments.ActivityID INNER JOIN " &
                  " dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
                  " dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN " &
                  " dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID INNER JOIN " &
                  " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID ON dbo.tblAreaOfGlobalDistinctivesnessProjectActivities.ActivityID = " &
                   "  dbo.tblActivities.ActivityID  WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2) " &
                   "  GROUP BY dbo.tblBeneficiaries.Sex, dbo.tblDistricts.Name, dbo.tblProjects.Name, dbo.luAreasOfGlobalDistinctiveness.Description "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
        Session("PivotGlobalAreas") = ds
        RadPivotGridGlobalAreas.DataSource = ds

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

    Private Sub RadPivotGrid1_CellDataBound(sender As Object, e As PivotGridCellDataBoundEventArgs) Handles RadPivotGridGlobalAreas.CellDataBound
        Dim dataCell As PivotGridDataCell = TryCast(e.Cell, PivotGridDataCell)
        If columnNames.Count = 0 Then
            Me.RadHtmlChartForRadGridGlobalAreas.PlotArea.XAxis.Items.Clear()
            Me.RadHtmlChartForRadGridGlobalAreas.PlotArea.Series.Clear()
        End If
        If dataCell IsNot Nothing AndAlso dataCell.CellType = PivotGridDataCellType.DataCell Then
            Dim rowName As String = GetName(dataCell.ParentRowIndexes)
            Dim columnName As String = GetName(dataCell.ParentColumnIndexes)
            columnName = columnName.Replace("'"c, " "c)
            If columnNames.Add(columnName) Then
                Dim axisItem As New AxisItem(columnName)
                Me.RadHtmlChartForRadGridGlobalAreas.PlotArea.XAxis.Items.Add(axisItem)
            End If
            Dim columnSeries As ColumnSeries = Nothing

            If columnSeriesByRowName.ContainsKey(rowName) Then
                columnSeries = columnSeriesByRowName(rowName)
            Else
                columnSeries = New ColumnSeries()
                columnSeriesByRowName.Add(rowName, columnSeries)
                columnSeries.Name = rowName
                ' columnSeries.LabelsAppearance.DataFormatString = "C"
                Me.RadHtmlChartForRadGridGlobalAreas.PlotArea.Series.Add(columnSeries)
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

    Protected Sub RadPivotGridGlobalAreas_NeedDataSource(sender As Object, e As PivotGridNeedDataSourceEventArgs) Handles RadPivotGridGlobalAreas.NeedDataSource
        RadPivotGridGlobalAreas.DataSource = Session("PivotGlobalAreas")
    End Sub

End Class