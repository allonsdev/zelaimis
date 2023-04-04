Imports BusinessLogic
Imports Telerik.Web.UI

Public Class DistributionsList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadDistributions()
        End If
    End Sub

    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/DistributionsPage.aspx")

    End Sub

    Private Sub loadDistributions()

        'GetAllDistributions
        Try
            Dim objDistributions As New Distributions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
            'convert(varchar(10), dbo.tblDistributions.DistributionDate,10) AS DistributionDate
            Dim qry As String = "SELECT  dbo.tblOrganization.Name AS Organization, dbo.tblDistributions.DistributionID, CONVERT(varchar(10), " & _
                               " dbo.tblDistributions.DistributionDate, 10) AS DistributionDate, dbo.tblDistributions.Name, " & _
                             " dbo.luDistributionTypes.Description AS DistributionType, dbo.tblDistributions.Location, " & _
                             " dbo.luCommodities.Description AS Commodity, dbo.tblDistributions.Quantity AS QuantityDistributed, " & _
                            " dbo.tblDistributions.Description AS [Comments/Notes], dbo.tblActivities.Description AS Activity, dbo.tblProjects.Name AS Project " & _
                            " FROM            dbo.tblDistributions INNER JOIN " & _
                        " dbo.luDistributionTypes ON dbo.tblDistributions.DistributionTypeID = dbo.luDistributionTypes.DistributionTypeID INNER JOIN " & _
                        " dbo.luCommodities ON dbo.tblDistributions.CommodityID = dbo.luCommodities.CommodityID LEFT OUTER JOIN " & _
                       "  dbo.tblActivities ON dbo.tblDistributions.ActivityID = dbo.tblActivities.ActivityID LEFT OUTER JOIN " & _
                       "  dbo.tblProjects ON dbo.tblDistributions.ProjectID = dbo.tblProjects.Project LEFT OUTER JOIN " & _
                       "  dbo.tblOrganization ON dbo.tblDistributions.OrganizationID = dbo.tblOrganization.OrganizationID "

            With radDistributions
                .DataSource = objDistributions.GetAllDistributions(qry)
                .DataBind()
            End With


        Catch ex As Exception

        End Try

    End Sub

    Private Sub radTraining_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radDistributions.ItemCommand

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radDistributions.Items(index1)
            Dim DistributionID As Integer

            DistributionID = Server.HtmlDecode(item1("DistributionID").Text)

            Response.Redirect("~/DistributionsPage.aspx?id=" & objUrlEncoder.Encrypt(DistributionID))

        End If

    End Sub

    Protected Sub radTraining_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radDistributions.NeedDataSource
        loadDistributions()
    End Sub
End Class