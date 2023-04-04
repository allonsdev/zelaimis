Imports Telerik.Web.UI
Public Class CoreIndicatorsList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            LoadGrid()

        End If
    End Sub

    Public Sub LoadGrid()

        Session("CoreIndicators") = Nothing

        Dim objIndicator As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet = objIndicator.GetCoreIndicatorsListing()

        With radIndicatorListing

            .DataSource = ds
            .DataBind()

            Session("CoreIndicators") = .DataSource

        End With


    End Sub

    Private Sub radIndicatorListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radIndicatorListing.ItemCommand

        If e.CommandName = "ViewIndicatorDetails" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radIndicatorListing.Items(index)

            Dim IndicatorID As Long = Server.HtmlDecode(item("IndicatorID").Text)

            Response.Redirect("~/CoreIndicatorDetails?Inid=" & objUrlEncoder.Encrypt(IndicatorID))

        End If

    End Sub

    Private Sub radIndicatorListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radIndicatorListing.NeedDataSource

        radIndicatorListing.DataSource = Session("CoreIndicators")

        '  radIndicatorListing.DataSource = DirectCast(ViewState("Indicator"), DataTable)

        'Session("Indicator") = Nothing

        'Dim objIndicator As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        'Dim ds As DataSet = objIndicator.GetAllIndicators()

        'With radIndicatorListing

        '    .DataSource = ds
        '    ' .DataBind()

        '    Session("Indicator") = .DataSource

        'End With

        ' radGroupListing.DataSource = Session("CoreIndicators")


    End Sub

    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/CoreIndicatorDetails.aspx")

    End Sub

End Class