Public Class Test2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LoadTreeViewData()
    End Sub


    Public Sub LoadTreeViewData()

        Dim myDS As DataSet = CType(CacheWrapper.ReportsCache, DataSet)

        With tvwReportsCategories

            .DataFieldID = "ReportID"
            .DataFieldParentID = "ParentID"
            .DataTextField = "Description"
            .DataValueField = "ReportID"
            .DataSource = myDS
            .DataBind()
            .ExpandAllNodes()

        End With

    End Sub

    Protected Sub tvwReportsCategories_NodeClick(sender As Object, e As Telerik.Web.UI.RadTreeNodeEventArgs) Handles tvwReportsCategories.NodeClick
        CookiesWrapper.thisReportID = e.Node.Value
    End Sub
End Class