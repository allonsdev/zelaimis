
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class TertiaryInstituteStudentsList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
                On Error Resume Next
                loadInstitution(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadStudents(objUrlEncoder.Decrypt(Request.QueryString("id")))
            End If
        End If

    End Sub

    Private Sub loadInstitution(ByVal instituteID As Long)
        Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
        Dim db As Database = obj.Database
        Dim con As String = db.ConnectionString

        Dim qry As String = "SELECT [Name] FROM  [dbo].[tblTertiaryInstitution] WHERE [TertiaryInstitutionID] = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ""

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtInstitutionName.Text = ds.Tables(0).Rows(0).Item("Name")
        End If

    End Sub

    Private Sub loadStudents(ByVal instituteID As Long)
        'RetrieveStudents
        Dim objInstituitions As New BusinessLogic.TertiaryInstitution(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        With radSchoolListing
            .DataSource = objInstituitions.RetrieveStudents(instituteID).Tables(0)
            .DataBind()
            ' ViewState("SchoolsList") = .DataSource
        End With
    End Sub

    Private Sub radSchoolListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSchoolListing.ItemCommand
        If e.CommandName = "View" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radSchoolListing.Items(index)
            Dim BeneficiaryID As Integer

            BeneficiaryID = Server.HtmlDecode(item("BeneficiaryID").Text)
            Response.Redirect("~/Beneficiary.aspx?id=" & objUrlEncoder.Encrypt(BeneficiaryID))

        End If
    End Sub

    Protected Sub radSchoolListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSchoolListing.NeedDataSource

    End Sub
End Class