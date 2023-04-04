Imports System.Data
Imports Telerik.Web.UI

Public Class MyTestDashborad
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            'Group data source and bind it to category series:
            Dim x As RadHtmlChart = RadHtmlChart1
            RadHtmlChartGroupDataSource.GroupDataSource(x, GetRawDataSource(), "Year", "ColumnSeries", "Sales", "Quarter")

            'Group data source and bind it to numeric series:
            'RadHtmlChartGroupDataSource.GroupDataSource(RadHtmlChart1, GetRawDataSource(), "Year", "ScatterLineSeries", "Sales", "Purchases")

        End If

    End Sub

    Private Function GetRawDataSource() As DataTable
        Dim dtDataPoints As New DataTable()

        dtDataPoints.Columns.Add(New DataColumn("Year", GetType(String)))
        dtDataPoints.Columns.Add(New DataColumn("Quarter", GetType(String)))
        dtDataPoints.Columns.Add(New DataColumn("Sales", GetType(Integer)))
        dtDataPoints.Columns.Add(New DataColumn("Purchases", GetType(Integer)))

        dtDataPoints.Rows.Add(New Object() {"2012", "Q1", 210000, 110000})
        dtDataPoints.Rows.Add(New Object() {"2012", "Q2", 320000, 250000})
        dtDataPoints.Rows.Add(New Object() {"2012", "Q3", 280000, 300000})
        dtDataPoints.Rows.Add(New Object() {"2012", "Q4", 400000, 350000})
        dtDataPoints.Rows.Add(New Object() {"2014", "Q1", 350000, 100000})
        dtDataPoints.Rows.Add(New Object() {"2014", "Q2", 380000, 180000})
        dtDataPoints.Rows.Add(New Object() {"2014", "Q3", 350000, 280000})
        dtDataPoints.Rows.Add(New Object() {"2014", "Q4", 420000, 300000})

        Return dtDataPoints
    End Function

End Class