
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class DashboardBenProfile
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        RadHtmlChart1.DataSource = ProjectClientNumbersByDistrictBySex()
        RadHtmlChart1.DataBind()
    End Sub


    Public Function ProjectClientNumbersByDistrictBySex() As DataTable

        Dim qry As String = "SELECT  dbo.luCountries.CountryName AS Country, SUM(dbo.tblSchoolEnrolmentDetails.totPrjBoys) AS Male, " & _
                            " SUM(dbo.tblSchoolEnrolmentDetails.totPrjGirls) AS Female FROM   dbo.luCountries INNER JOIN  " & _
                            " dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
                            " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID INNER JOIN " & _
                            " dbo.tblSchoolEnrolmentDetails INNER JOIN dbo.tblSchools ON dbo.tblSchoolEnrolmentDetails.schoolId = " & _
                            " dbo.tblSchools.SchoolID INNER JOIN dbo.tblWards ON dbo.tblSchools.WardID = dbo.tblWards.WardID ON dbo.tblDistricts.DistrictID " & _
                            " = dbo.tblWards.DistrictID GROUP BY dbo.luCountries.CountryName "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0)
        Else
            Return Nothing
        End If

    End Function

End Class