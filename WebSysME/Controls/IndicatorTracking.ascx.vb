
Public Class IndicatorTracking
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ds As DataSet

        Dim objTracking As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If IsNothing(Request.QueryString("id")) Then
            ds = objTracking.GetTracking()
        Else
            ds = objTracking.GetTracking(objUrlEncoder.Decrypt(Request.QueryString("id")))
        End If

        Session("Tracking") = ds

        With radFileListing

            .DataSource = ds
            .DataBind()

        End With

    End Sub

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

        radFileListing.DataSource = Session("Tracking")

    End Sub

End Class