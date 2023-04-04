Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class LogFrameComponentsCountSummary
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadCountsSummary()
        End If
    End Sub

    Private Sub loadCountsSummary()

        Try
            Dim qry As String = "SELECT TOP (100) PERCENT Project, NoOfObjectives, NoOfOutcomes, NoOfOutputs, NoOfActivities " &
                                " FROM     dbo.vwAddedLogFrameComponentsCount   ORDER BY Project "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With radLogframeComponentsCountSummary
                .DataSource = ds
                .DataBind()

                Session("CountsSummary") = ds

            End With
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub radLogframeComponentsCountSummary_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radLogframeComponentsCountSummary.NeedDataSource
        radLogframeComponentsCountSummary.DataSource = Session("CountsSummary")
    End Sub


End Class