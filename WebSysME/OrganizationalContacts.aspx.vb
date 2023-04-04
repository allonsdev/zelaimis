Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class OrganizationalContacts
    Inherits System.Web.UI.Page
    Private ReadOnly db As Microsoft.Practices.EnterpriseLibrary.Data.Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            loadGrid()

        End If

    End Sub

    Private Sub loadGrid()

        Dim objOrganizationContacts As New BusinessLogic.Organization(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With radContacts

            .DataSource = objOrganizationContacts.RetrieveAll().Tables(0)
            .DataBind()

            Session("OrgContacts") = .DataSource

        End With

    End Sub
    Private Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click

        Response.Redirect("~/OrganizationDetails.aspx")

    End Sub

    Private Sub radContacts_DetailTableDataBind(sender As Object, e As Telerik.Web.UI.GridDetailTableDataBindEventArgs) Handles radContacts.DetailTableDataBind

        Dim dataItem As Telerik.Web.UI.GridDataItem = CType(e.DetailTableView.ParentItem, Telerik.Web.UI.GridDataItem)
        Dim objSubOffices As New BusinessLogic.SubOffices(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If e.DetailTableView.Name = "dsContacts" Then

            e.DetailTableView.DataSource = objSubOffices.GetSubOfficesByOrganization(dataItem.GetDataKeyValue("OrganizationID").ToString())

        End If

    End Sub

    Private Sub radContacts_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radContacts.ItemCommand

        If TypeOf e.Item Is Telerik.Web.UI.GridDataItem Then
            Try
                If e.CommandName = "View" Then

                    Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                    Dim item1 As Telerik.Web.UI.GridDataItem = radContacts.Items(index1)
                    Dim OrganizationID As Integer

                    OrganizationID = item1.GetDataKeyValue("OrganizationID")

                    Response.Redirect("~/OurOrganization?id=" & objUrlEncoder.Encrypt(OrganizationID))

                ElseIf e.CommandName = "cmdDelete" Then

                    Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                    Dim item1 As Telerik.Web.UI.GridDataItem = radContacts.Items(index1)
                    Dim OrganizationID As Integer

                    OrganizationID = item1.GetDataKeyValue("OrganizationID")

                    Dim qry As String = "DELETE FROM tblOrganization WHERE OrganizationID = " & OrganizationID

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    loadGrid()

                End If

            Catch ex As Exception

            End Try

        End If

    End Sub

    Private Sub radContacts_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radContacts.NeedDataSource

        If Not e.IsFromDetailTable Then

            radContacts.DataSource = Session("OrgContacts")

        End If

    End Sub

End Class