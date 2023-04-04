Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class TestsPage
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadTreeViewData()
        End If
    End Sub

    Public Sub LoadTreeViewData()

        ' createDataset()
        loadTreeView()
    End Sub

    Private Sub loadTreeView()
        Dim dt As New DataTable
        Dim ReportID As Long = 0
        Dim LeftValue As Long = 0
        Dim RightValue As Long = 0
        Dim ParentID As Long = 0
        Dim LabelValueId As Long = 0
        Dim labelId As Long = 0
        Dim LabelName As String = ""

        dt.Columns.Add("ReportID", Type.[GetType]("System.Int32"))
        dt.Columns.Add("LeftValue", Type.[GetType]("System.Int32"))
        dt.Columns.Add("RightValue", Type.[GetType]("System.Int32"))
        dt.Columns.Add("ParentID", Type.[GetType]("System.Int32"))
        dt.Columns.Add("LabelNameValue", Type.[GetType]("System.String"))


        If Not IsNothing(DisaggregationLayers) Then

            Dim ctr = DisaggregationLayers.Tables(0).Rows.Count - 1
            Dim i As Integer = 0

            'If ctr > 0 Then
            '    ReportID = DisaggregationLayers.Tables(0).Rows(i).Item("IndicatorDisaggregationLabelValueID")
            '    LabelNameValue = DisaggregationLayers.Tables(0).Rows(i).Item("Description")
            '    dt.Rows.Add(ReportID, 2 * i, 2 * i + 1, Nothing, LabelNameValue)
            'End If

            For i = ctr To 0 Step -1

                ReportID = DisaggregationLayers.Tables(0).Rows(i).Item("IndicatorDisaggregationLabelValueID")
                labelId = DisaggregationLayers.Tables(0).Rows(i).Item("IndicatorDisaggregationLabelID")
                LabelValueId = DisaggregationLayers.Tables(0).Rows(i).Item("IndicatorDisaggregationLabelValueID")
                LabelName = DisaggregationLayers.Tables(0).Rows(i).Item("IndicatorDisaggregationLabelValueID")

                If ctr = i Then
                    dt.Rows.Add(ReportID, 2 * i, 2 * i + 1, Nothing, LabelName)
                Else
                    Dim dsst As DataSet = getParentId(26, labelId, LabelValueId)

                    If Not IsNothing(dsst) Then
                        If dsst.Tables(0).Rows.Count > 0 Then
                            For x = 0 To dsst.Tables(0).Rows.Count - 1
                                'dsst.Tables(0).Rows
                                ParentID = dsst.Tables(0).Rows(x).Item("IndicatorDisaggregationLabelValueID")
                                ' ParentID = getParentId(26, labelId, LabelValueId)
                                dt.Rows.Add(ReportID, 2 * i, 2 * i + 1, ParentID, LabelName)
                            Next
                        End If
                    End If
                   
                End If
            Next


            'get first level entries
            ' Dim dr As DataRow = DisaggregationLayers.Tables(0).Select





            Dim dst As DataSet = New DataSet
            dst.Tables.Add(dt)

            'With tvwReportsCategories

            '    .DataFieldID = "ReportID"
            '    .DataFieldParentID = "ParentID"
            '    .DataTextField = "LabelNameValue"
            '    .DataValueField = "ReportID"
            '    .DataSource = dst
            '    .DataBind()
            '    .ExpandAllNodes()


            '    'TreeView.DataTextField = "Name"
            '    'TreeView.DataValueField = "Description"
            '    'TreeView.DataFieldID = "ID"
            '    'TreeView.DataFieldParentID = "ParentID"
            '    'TreeView.DataSource = DataTable
            '    'TreeView.DataBind()

            'End With

            radLabelValues.DataSource = dst
            radLabelValues.DataBind()



        End If

    End Sub


    Private Function DisaggregationLayers() As DataSet
        'Dim qry As String = "SELECT DISTINCT TOP (100) PERCENT dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber " & _
        '                    " FROM            dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
        '                    "  dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
        '                    " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID =" & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
        '                    " dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = " & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND  " & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
        '                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
        '                    " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID " & _
        '                    " WHERE(dbo.tblIndicators.IndicatorID = 26) ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "


        Dim qry As String = "SELECT DISTINCT dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, " & _
            " dbo.luIndicatorDisaggregationLabels.Description AS Label, dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
            " dbo.luIndicatorDisaggregationLabelValues.Description, dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
            " FROM dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
            " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
            " dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
            " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID " & _
            " WHERE(dbo.tblIndicators.IndicatorID = 26) ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber ASC "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            DisaggregationLayers = ds
        Else
            DisaggregationLayers = Nothing
        End If


    End Function

    Private Sub createDataset()

        Dim qry As String = "SELECT TOP (100) PERCENT dbo.luIndicatorDisaggregationLabels.Description AS LabelName, " & _
                            " dbo.luIndicatorDisaggregationLabelValues.Description AS LabelValue, " & _
                            " dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, dbo.tblIndicators.IndicatorID, " & _
                            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
                            " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
                            " FROM            dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
                            " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
                            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
                       "  dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
                       " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
                       "  dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
                      "   dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = " & _
                      " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
                    " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID WHERE(dbo.tblIndicators.IndicatorID = 26) " & _
                    " ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "


        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        Dim dt As New DataTable

        'dt.Columns.Add("ReportID", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("LeftValue", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("RightValue", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("ParentID", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("LabelName", Type.[GetType]("System.String"))
        'dt.Columns.Add("LabelValue", Type.[GetType]("System.String"))
        'dt.Columns.Add("hierarchyOrderNumber", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("IndicatorID", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("IndicatorDisaggregationLabelID", Type.[GetType]("System.Int32"))
        'dt.Columns.Add("IndicatorDisaggregationLabelValueID", Type.[GetType]("System.Int32"))

        'Dim ReportID As Long = 0
        'Dim LeftValue As Long = 0
        'Dim RightValue As Long = 0
        'Dim ParentID As Long = 0
        'Dim Description = ""

        Dim ctrDsRowsCount As Integer = ds.Tables(0).Rows.Count

        dt.Rows.Add(0, 1, 2, Nothing, ds.Tables(0).Rows(0).Item("LabelName"), ds.Tables(0).Rows(0).Item("LabelValue"), ds.Tables(0).Rows(0).Item("hierarchyOrderNumber"), ds.Tables(0).Rows(0).Item("IndicatorID"), ds.Tables(0).Rows(0).Item("IndicatorDisaggregationLabelID"), ds.Tables(0).Rows(0).Item("IndicatorDisaggregationLabelValueID"))


        For ctr = 1 To ctrDsRowsCount
            ' ds.Tables(0).Rows(ctr).Item("IndicatorDisaggregationLabelValueID")




            dt.Rows.Add(ctr, 2 * ctr, 2 * ctr + 1, Nothing, ds.Tables(0).Rows(ctr).Item("LabelName"), ds.Tables(0).Rows(ctr).Item("LabelValue"), ds.Tables(0).Rows(ctr).Item("hierarchyOrderNumber"), ds.Tables(0).Rows(ctr).Item("IndicatorID"), ds.Tables(0).Rows(ctr).Item("IndicatorDisaggregationLabelID"), ds.Tables(0).Rows(ctr).Item("IndicatorDisaggregationLabelValueID"))

        Next




        ' dt.Rows.Add(1,  1, 2, Nothing, "jhghgug")
        'dt.Rows.Add(2, 3, 4, 1, "gghbb")
        'dt.Rows.Add(3, 5, 6, 1, "ghjutd")
        'dt.Rows.Add(4, 7, 8, 3, "dctvui")
        'dt.Rows.Add(5, 9, 10, 2, "oihuft")
        'dt.Rows.Add(7, 11, 12, Nothing, "ugydt")
        'dt.Rows.Add(8, 13, 14, 7, "dctvui")


        'For ctrRow = 1 To ds.Tables(0).Rows.Count - 1

        '    dt.Rows.Add(ctrRow, ctrRow + 1, ctrRow + 2, 1, "gghbb")

        'Next


        'ds.Tables.Add(dt)




        With tvwReportsCategories

            .DataFieldID = "IndicatorDisaggregationLabelValueID"
            .DataFieldParentID = "IndicatorDisaggregationLabelID"
            .DataTextField = "LabelName"
            .DataValueField = "LabelValue"
            .DataSource = ds
            .DataBind()
            .ExpandAllNodes()

        End With


    End Sub

    Private Function getParentId(ByVal indicatorId As Long, ByVal labelId As Long, ByVal labelValueId As Long) As DataSet

        Dim qry As String = "SELECT  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID , dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber " & _
            " FROM  dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
            " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN dbo.tblIndicatorIndicatorDisaggregationLabels ON " & _
            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID " & _
            " INNER JOIN dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
            " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
            " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID " & _
            " WHERE  (dbo.tblIndicators.IndicatorID = " & indicatorId & ") AND (dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & labelId & _
            ") AND (dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = " & labelValueId & ") " & _
            "  AND  (hierarchyOrderNumber = hierarchyOrderNumber + 1)  ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        Dim childId As Long = 0
        If ds.Tables(0).Rows.Count > 0 Then
            getParentId = ds.Tables(0).Rows(0).Item("IndicatorDisaggregationLabelValueID")
            childId = ds.Tables(0).Rows(0).Item("hierarchyOrderNumber")

            qry = "SELECT  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
                     " FROM  dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
                     " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
                     " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN dbo.tblIndicatorIndicatorDisaggregationLabels ON " & _
                     " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID " & _
                     " INNER JOIN dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
                     " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
                     " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
                     " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID " & _
                     " WHERE  (dbo.tblIndicators.IndicatorID = " & indicatorId & ") AND (dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber = " & childId + 1 & _
                     ")  ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "

            ds = obj.ExecuteDsQRY(qry)
            If ds.Tables(0).Rows.Count > 0 Then
                Return ds
            End If
        Else
            Return Nothing
        End If



    End Function


    Private Function getParentsIDsDataset(ByVal indicatorId As Long, ByVal hierarchyId As Long) As DataSet

        Dim qry As String = "SELECT  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
           " FROM  dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
           " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
           " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN dbo.tblIndicatorIndicatorDisaggregationLabels ON " & _
           " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID " & _
           " INNER JOIN dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
           " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
           " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
           " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID " & _
           " WHERE  (dbo.tblIndicators.IndicatorID = " & indicatorId & ") AND (dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber = " & hierarchyId + 1 & _
           ")  ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        Return ds

    End Function




    Private Sub getDistinctLabels()
        Dim qry As String = "SELECT TOP (100) PERCENT dbo.luIndicatorDisaggregationLabels.Description AS LabelName, " & _
                            " dbo.luIndicatorDisaggregationLabelValues.Description AS LabelValue, " & _
                            " dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, dbo.tblIndicators.IndicatorID, " & _
                            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
                            " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
                            " FROM            dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
                            " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
                            " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
                       "  dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
                       " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
                       "  dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
                      "   dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID = " & _
                      " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And " & _
                    " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = " & _
                    " dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID WHERE(dbo.tblIndicators.IndicatorID = 26) " & _
                    " ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC "





    End Sub

    '    Imports System.Data.SqlClient
    'Imports Telerik.Web.UI
    'Imports System.Data
    'Namespace RadTreeView_DataBindDataTable
    '        Partial Public Class _Default
    '            Inherits System.Web.UI.Page
    '            Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
    '                If (Not IsPostBack) Then
    '                    BindToDataTable(RadTreeView1)
    '                End If
    '            End Sub
    '            Private Sub BindToDataTable(ByVal treeView As RadTreeView)
    '                Dim connection As New SqlConnection(Properties.Settings.[Default].NwindConnectionString)
    '                Dim adapter As New SqlDataAdapter("select CategoryID, CategoryName, Description from Categories", connection)
    '                Dim dataTable As New DataTable()
    '                adapter.Fill(dataTable)
    '                treeView.DataTextField = "CategoryName"
    '                treeView.DataFieldID = "CategoryID"
    '                treeView.DataValueField = "Description"
    '                treeView.DataSource = dataTable
    '                treeView.DataBind()
    '            End Sub
    '        End Class
    '    End Namespace




End Class