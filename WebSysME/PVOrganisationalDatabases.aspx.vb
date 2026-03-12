Imports Telerik.Web.UI
Imports System.IO
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class PVOrganisationalDatabases
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ProjectID As String = objUrlEncoder.Decrypt(Request.QueryString("id"))

        Dim sql As String = "SELECT        TOP (100) PERCENT dbo.tblOrganization.OrganizationID, dbo.tblOrganization.Name AS NameOfOrganization, dbo.luOrganizationTypes.Description AS OrganizationType, dbo.tblOrganization.Address, 
                         dbo.tblOrganization.ContactNo, dbo.tblOrganization.ContactName
FROM            dbo.tblProjectObjects AS PO INNER JOIN
                         dbo.tblOrganization ON PO.ObjectID = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = dbo.luOrganizationTypes.OrganizationTypeID
WHERE        (PO.ProjectID = " & ProjectID & ") AND (PO.ObjectTypeID = 4)
ORDER BY NameOfOrganization"

        LoadRadListing(sql)

    End Sub

    Private Sub LoadRadListing(ByVal sql As String)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With radListing

            .DataSource = ds.Tables(0)
            .DataBind()
            .Rebind()

            ViewState("MyRadList") = .DataSource

        End With

    End Sub

    Protected Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click
        Response.Redirect("~/PVOrganisationDetails.aspx?id=" & Request.QueryString("id"))
    End Sub
End Class