Imports System
Imports BusinessLogic
Imports System.Web.UI.WebControls
Imports Telerik.Web.UI
Imports Telerik.Web.UI.HtmlChart.Enums
Imports Telerik.Web.UI.HtmlChart
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions


Public Class CumulativeIndicatorAchievement
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Public dstt As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

End Class