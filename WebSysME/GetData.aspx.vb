Imports System.Web.Script.Serialization
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class GetData
    Inherits System.Web.UI.Page

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Public Class MyPageData
        Public Property Name As String
    End Class
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim sql As String = "SELECT        dbo.tblProvinces.Name
FROM            dbo.tblCountryProjectProvinces INNER JOIN
                         dbo.tblProvinces ON dbo.tblCountryProjectProvinces.ProvinceId = dbo.tblProvinces.ProvinceID
WHERE        (dbo.tblCountryProjectProvinces.countryProjectId = " & Session("Pid") & ")"
        Dim ds As DataSet
        ds = db.ExecuteDataSet(CommandType.Text, sql)

        Dim dataList As New List(Of MyPageData)

        For Each row As DataRow In ds.Tables(0).Rows
            Dim dataObj As New MyPageData()
            dataObj.Name = Convert.ToString(row("Name"))
            dataList.Add(dataObj)
        Next

        Dim jsonSerializer As New JavaScriptSerializer()
        Dim jsonData As String = jsonSerializer.Serialize(dataList)

        Response.ContentType = "application/json"
        Response.Write(jsonData)
        Response.End()

    End Sub

End Class