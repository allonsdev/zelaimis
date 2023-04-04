
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class TransportersList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadTransportersList()
        End If
    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/TransporterDetails.aspx")
    End Sub

    Private Sub loadTransportersList()
        Dim qry As String = "SELECT  T.TransporterId, C.CountryName, T.TransporterName, T.contactPerson AS ContactPerson, T.contactNumber AS " & _
            " ContactNo, T.emailAddress AS EmailAddress, T.physicalAddress AS Address FROM   dbo.tblTransporters AS T INNER JOIN " & _
            "  dbo.luCountries AS C ON T.countryId = C.CountryID   ORDER BY T.TransporterName "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        radTransportersListing.DataSource = ds
        radTransportersListing.DataBind()

    End Sub

    Private Sub radTransportersListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radTransportersListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radTransportersListing.Items(index)

                Dim TransporterID As Long = Server.HtmlDecode(item("TransporterID").Text)

                Response.Redirect("~/TransporterDetails.aspx?TrnsId=" & objUrlEncoder.Encrypt(TransporterID))

            End If


            If e.CommandName = "Delete" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radTransportersListing.Items(index)

                Dim TransporterID As Long = Server.HtmlDecode(item("TransporterID").Text)

                Dim qry As String = "DELETE FROM tblTransporters WHERE TransporterId = " & TransporterID

                obj.ConnectionString = con

                If obj.ExecuteNonQRY(qry) = 1 Then
                    loadTransportersList()
                End If

            End If
        End If
    End Sub

    Protected Sub radTransportersListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radTransportersListing.NeedDataSource
        Dim qry As String = "SELECT  T.TransporterId, C.CountryName, T.TransporterName, T.contactPerson AS ContactPerson, T.contactNumber AS " & _
          " ContactNo, T.emailAddress AS EmailAddress, T.physicalAddress AS Address FROM   dbo.tblTransporters AS T INNER JOIN " & _
          "  dbo.luCountries AS C ON T.countryId = C.CountryID   ORDER BY T.TransporterName "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        radTransportersListing.DataSource = ds
    End Sub


End Class