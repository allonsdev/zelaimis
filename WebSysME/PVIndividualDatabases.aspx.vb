Imports Telerik.Web.UI
Imports System.IO
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class PVIndividualDatabases

    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ProjectID As String = objUrlEncoder.Decrypt(Request.QueryString("id"))

        Dim sql As String = "SELECT        S.StaffID, O.Name AS Organization, SP.Description AS Position, S.FirstName, S.Surname, S.ContactNo, S.EmailAddress, S.Address, S.Sex, dbo.tblProjectObjects.ObjectTypeID
FROM            dbo.tblStaffMembers AS S INNER JOIN
                         dbo.tblOrganization AS O ON S.OrganizationID = O.OrganizationID INNER JOIN
                         dbo.tblProjectObjects ON S.StaffID = dbo.tblProjectObjects.ObjectID LEFT OUTER JOIN
                         dbo.luStaffPosition AS SP ON SP.PositionID = S.PositionID
WHERE        (dbo.tblProjectObjects.ProjectID = " & ProjectID & ") AND (dbo.tblProjectObjects.ObjectTypeID = 2)"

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

    Private Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click
        Response.Redirect("~/PVIndividualDetails.aspx?id=" & Request.QueryString("id"))

    End Sub
End Class