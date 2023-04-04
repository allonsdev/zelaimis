
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class IndicatorsCountSummary
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadIndicatorsCounts()
        End If
    End Sub


    Private Sub loadIndicatorsCounts()

        Try
            Dim qry As String = "SELECT Project, IndicatorType, COUNT(IndicatorID) AS NumberOfIndicatorsAdded " &
                            " FROM     dbo.vwIndicatorsInventoryNew GROUP BY Project, IndicatorType "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With radIndicatorsCount
                .DataSource = ds
                .DataBind()

                Session("IndicatorsCount") = ds
            End With
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub radIndicatorsCount_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radIndicatorsCount.NeedDataSource
        radIndicatorsCount.DataSource = Session("IndicatorsCount")
    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/IndicatorListing.aspx")
    End Sub

End Class