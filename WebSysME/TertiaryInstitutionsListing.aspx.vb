Imports Telerik.Web.UI

Public Class TertiaryInstitutionsListing
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Dim objSchools As New BusinessLogic.Schools(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim objInstituitions As New BusinessLogic.TertiaryInstitution(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        With radSchoolListing
            .DataSource = objInstituitions.RetrieveAll().Tables(0)
            .DataBind()
            ' ViewState("SchoolsList") = .DataSource
        End With
    End Sub

    Private Sub LoadGrid(ByVal objBeneficiaries As BusinessLogic.Beneficiary)

        'With radSchoolListing
        '    'RetrieveStudents
        '    .DataSource = objBeneficiaries.GetBeneficiaryHousehold(CookiesWrapper.BeneficiaryID)
        '    .DataBind()

        '    ViewState("Beneficiaries") = .DataSource

        'End With

    End Sub

    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/TertiaryInstitutions.aspx")
    End Sub

   
    Private Sub radSchoolListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSchoolListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radSchoolListing.Items(index)

            Select Case e.CommandName

                Case "View"
                    Dim str As String = item("InstitutionID").Text
                    Response.Redirect("~/TertiaryInstitutions.aspx?id=" & objUrlEncoder.Encrypt(Server.HtmlDecode(item("InstitutionID").Text)))

                Case "Delete"

                    'Dim objHealthCenter As New BusinessLogic.HealthCenter(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    'With objHealthCenter

                    '    .HealthCenterID = Server.HtmlDecode(e.CommandArgument)

                    '    If .Delete() Then

                    '        ShowMessage("Health Center deleted successfully...", MessageTypeEnum.Information)

                    '    End If

                    'End With

            End Select

        End If
    End Sub
End Class