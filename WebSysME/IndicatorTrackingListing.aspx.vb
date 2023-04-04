Public Class IndicatorTrackingListing
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim objTracking As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With radFileListing

            .DataSource = objTracking.GetTracking
            .DataBind()

        End With

    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

    End Sub

    'Protected Sub cmdIndicatorDisagg_Click(sender As Object, e As EventArgs) Handles cmdIndicatorDisagg.Click
    '    Response.Redirect("~/IndicatorDisaggregation.aspx")
    'End Sub

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

    End Sub
End Class