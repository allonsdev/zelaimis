Imports Telerik.Web.UI

Public Class IndicatorTracking

    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim objTracking As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
    'Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            CreateGrid()

        End If

    End Sub
    Public Function CreateGrid()

        Dim ds As DataSet = New DataSet

        If IsNothing(Request.QueryString("id")) Then

        Else
            ds = objTracking.GetIndicators(objUrlEncoder.Decrypt(Request.QueryString("id")))
        End If

        Session("GetIndicators") = ds

        If ds.Tables(0).Rows.Count > 0 Then

            With RadGrid1
                .DataSource = ds
                .DataBind()
            End With
        End If
    End Function
    Protected Sub RadGrid1_NeedDataSource(ByVal sender As Object, ByVal e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles RadGrid1.NeedDataSource
        If Not e.IsFromDetailTable Then
            RadGrid1.DataSource = Session("GetIndicators")
        End If
    End Sub

    Protected Sub RadGrid1_DetailTableDataBind(source As Object, e As Telerik.Web.UI.GridDetailTableDataBindEventArgs) Handles RadGrid1.DetailTableDataBind
        Dim dataItem As GridDataItem = DirectCast(e.DetailTableView.ParentItem, GridDataItem)
        Dim IndicatorId As Integer
        IndicatorId = CInt(dataItem.GetDataKeyValue("IndicatorID").ToString())
        e.DetailTableView.DataSource = objTracking.GetIndicatorTracking(IndicatorId)
    End Sub
    Protected Sub RadGrid1_PreRender(sender As Object, e As EventArgs) Handles RadGrid1.PreRender
        If Not Page.IsPostBack Then
            RadGrid1.MasterTableView.Items(0).Expanded = True
            RadGrid1.MasterTableView.Items(0).ChildItem.NestedTableViews(0).Items(0).Expanded = True
        End If
    End Sub

    Public Function CalculatePercentage(target As Object, achievement As Object) As String
        Dim targetValue As Decimal
        Dim achievementValue As Decimal

        If Decimal.TryParse(target.ToString(), targetValue) AndAlso Decimal.TryParse(achievement.ToString(), achievementValue) Then
            Dim percentage As Decimal = If(targetValue > 0, (achievementValue / targetValue) * 100, 0)
            Return percentage.ToString("F2") & "%"
        End If

        Return ""
    End Function

End Class