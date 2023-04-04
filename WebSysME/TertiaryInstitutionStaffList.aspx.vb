Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class TertiaryInstitutionStaffList
    Inherits System.Web.UI.Page

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' If Not IsNothing(Request.QueryString(objUrlEncoder.Decrypt(Request.QueryString("id")))) Then
            On Error Resume Next
            loadInstitution(objUrlEncoder.Decrypt(Request.QueryString("id")))
            loadStaffMembers(objUrlEncoder.Decrypt(Request.QueryString("id")))
            'End If
        End If
    End Sub


    Private Sub loadInstitution(ByVal instituteID As Long)
       

        Dim qry As String = "SELECT [Name] FROM  [dbo].[tblTertiaryInstitution] WHERE [TertiaryInstitutionID] = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ""

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtInstitutionName.Text = ds.Tables(0).Rows(0).Item("Name")
        End If

    End Sub

    Private Sub loadStaffMembers(ByVal instituteID As Long)
        'RetrieveStudents
        Dim objInstituitions As New BusinessLogic.TertiaryInstitution(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Dim qry As String = "SELECT S.StaffID, O.Name AS Organization, S.FirstName, S.Surname, S.ContactNo, S.EmailAddress, S.Address, S.Sex, SP.Description AS Position " & _
                        " FROM dbo.tblStaffMembers AS S INNER JOIN dbo.tblOrganization AS O ON S.OrganizationID = O.OrganizationID INNER JOIN " & _
                        " dbo.tblTertiaryInstitutionOrganization ON O.OrganizationID = dbo.tblTertiaryInstitutionOrganization.OrganizationID LEFT OUTER JOIN " & _
                        " dbo.luStaffPosition AS SP ON SP.PositionID = S.PositionID  WHERE (dbo.tblTertiaryInstitutionOrganization.InstitutionId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")"

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radContacts
            .DataSource = ds
            .DataBind()
            ' ViewState("SchoolsList") = .DataSource
        End With
    End Sub


End Class