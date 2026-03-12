Imports Telerik.Web.UI

Public Class IndicatorListingControl
    Inherits System.Web.UI.UserControl

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            LoadGrid()

        End If

    End Sub

    Public Sub LoadGrid()

        ViewState("Indicator") = Nothing

        Dim objIndicator As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet

        If Not IsNothing(Request.QueryString("id")) Then
            ds = objIndicator.GetAllIndicators(Val(objUrlEncoder.Decrypt(Request.QueryString("id"))))
        Else
            ds = objIndicator.GetAllIndicators()
        End If

        With radIndicatorListing

            .DataSource = ds
            .DataBind()

            ViewState("Indicator") = .DataSource

        End With

    End Sub

    Private Sub radIndicatorListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radIndicatorListing.ItemCommand


        If e.CommandName = "ViewIndicatorDetails" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radIndicatorListing.Items(index)

            Dim IndicatorID As Long = Server.HtmlDecode(item("IndicatorID").Text)

            If IsNothing(Request.QueryString("id")) Then
                Response.Redirect("~/Indicators?Inid=" & objUrlEncoder.Encrypt(IndicatorID))
            Else
                Session("showIndicatorDetailsControl") = True

                Response.Redirect("~/ProjectView?Inid=" & objUrlEncoder.Encrypt(IndicatorID) & "&id=" & Request.QueryString("id"))
            End If
        End If

    End Sub

    Private Sub radIndicatorListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radIndicatorListing.NeedDataSource

        '  radIndicatorListing.DataSource = DirectCast(ViewState("Indicator"), DataTable)

        ViewState("Indicator") = Nothing

        Dim objIndicator As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet = objIndicator.GetAllIndicators()

        With radIndicatorListing

            .DataSource = ds
            ' .DataBind()

            ViewState("Indicator") = .DataSource

        End With

    End Sub




End Class