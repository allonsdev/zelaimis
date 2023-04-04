
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class CountryLevelProjectsList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            '   Response.Redirect("~/CountryLevelProjectsList.aspx?GPrjID=" & objUrlEncoder.Encrypt(txtProject.Text))
            If Not IsNothing(Request.QueryString("GPrjID")) Then
                Dim GlobalPrjID As Long = Val(objUrlEncoder.Decrypt(Request.QueryString("GPrjID")))
                loadCountryProjectsList(GlobalPrjID)
            End If


        End If
    End Sub

    Private Sub loadCountryProjectsList(ByVal GlobalProjectID As Long)
        Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet = objProjects.GetGlobalProjectCountryProjects(GlobalProjectID)

        If ds.Tables(0).Rows.Count > 0 Then
            radIndicatorListing.DataSource = ds
            radIndicatorListing.DataBind()
        Else
            radIndicatorListing.DataSource = String.Empty
            radIndicatorListing.DataBind()
        End If

    End Sub

    Private Sub radIndicatorListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radIndicatorListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "ViewCPrjDetails" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radIndicatorListing.Items(index)

                Dim countryProjectId As Long = Server.HtmlDecode(item("countryProjectId").Text)

                Response.Redirect("~/CountryProjectDetails.aspx?CPrjID=" & objUrlEncoder.Encrypt(countryProjectId))

            End If

        End If
    End Sub

    Protected Sub radIndicatorListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radIndicatorListing.NeedDataSource

    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/CountryProjectDetails.aspx")
        '  Response.Redirect("~/CountryProjectDetails.aspx?CPrjID=" & objUrlEncoder.Encrypt(countryProjectId))
    End Sub



End Class