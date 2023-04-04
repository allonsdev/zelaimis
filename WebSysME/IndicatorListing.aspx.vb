Public Class IndicatorListing
    Inherits System.Web.UI.Page

    Protected Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click
        Response.Redirect("~/Indicators.aspx")
    End Sub

End Class