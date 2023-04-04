
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Public Class WebForm2
    Inherits System.Web.UI.Page
    Protected db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        AddColumnNames()
        'addTrackingColumbs()
    End Sub


    Private Sub TwoColumnDisaggregation(ByVal dsColNames As DataSet)

        Dim dt As New DataTable
        Dim dtTree As New DataTable
        Dim parentId As Integer
        Dim child As String = ""

        dtTree.Columns.Add("Ctr", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("ParentId", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("LabelValue", Type.[GetType]("System.String"))

        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)
        Dim ctrx As Integer = 24
        If dstt.Tables(0).Rows.Count > 0 Then
            Dim ctrTreeID As Integer = 0
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
                child = dstt.Tables(0).Rows(ctrRow).Item("LabelValue")

                dtTree.Rows.Add(ctrTreeID, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)
                ctrx = ctrx + 7
                If dstt2.Tables(0).Rows.Count > 0 Then
                    parentId = ctrTreeID
                    ctrTreeID = ctrTreeID + 1
                    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                        child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"), ctrx + 7, ctrRow + 13, "Test Comments" & ctrx - 9)
                        'dt.Rows.Add(Nothing, Nothing, Nothing, dx.Tables(0).Rows(ctrRow4).Item("LabelValue"), 4, 7, "Test Comments")
                        dtTree.Rows.Add(ctrTreeID, parentId, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
                        ctrTreeID = ctrTreeID + 1
                    Next
                End If
            Next

        End If

        '  bindDataToGrid(dt)


        With tvwReportsCategories

            .DataFieldID = "Ctr"
            .DataFieldParentID = "ParentId"
            .DataTextField = "LabelValue"
            .DataValueField = "LabelValue"
            .DataSource = dtTree
            .DataBind()
            .ExpandAllNodes()

        End With


    End Sub

    Private Function DisaggregationCoreString() As String

        Dim qry As String = "SELECT        TOP (100) PERCENT dbo.luIndicatorDisaggregationLabels.Description AS LabelName,  " & _
       " dbo.luIndicatorDisaggregationLabelValues.Description AS LabelValue,  " & _
          "  dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, dbo.tblIndicators.IndicatorID, " & _
          "  dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
          "  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
   " FROM            dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
   " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID =  " & _
   " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN  " & _
   " dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID =  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND  " & _
        "    dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
        "    dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And  " & _
       "     dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = " & _
       "   dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID WHERE(dbo.tblIndicators.IndicatorID = 1)  " & _
        "  ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC"

        Return qry

    End Function

    Private Sub AddColumnNames()
        Dim qry As String = "SELECT DISTINCT TOP (100) PERCENT hierarchyOrderNumber, LabelName " & _
        " FROM  (" & DisaggregationCoreString() & ") AS AA  ORDER BY hierarchyOrderNumber DESC "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Select Case ds.Tables(0).Rows.Count
                Case 1
                    ' OneColumnDisaggregation(ds)
                Case 2
                    TwoColumnDisaggregation(ds)
                Case 3
                    '  ThreeColumnDisaggregation(ds)
                Case 4
                    '  FourColumnDisaggregation(ds)
                Case 5
                Case 6
                Case Else

            End Select



        Else

        End If

    End Sub


   
    Private Sub tvwReportsCategories_NodeClick(sender As Object, e As RadTreeNodeEventArgs) Handles tvwReportsCategories.NodeClick

        Dim parentValue As String = e.Node.ParentNode.Value
        Dim childValue As String = e.Node.Value

        txtCompositeValue.Text = parentValue.ToString() & "." & childValue.ToString()

    End Sub
End Class