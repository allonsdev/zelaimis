
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class IndividualContacts
    Inherits System.Web.UI.Page

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        loadGrid()

    End Sub


    Private Sub loadGrid()

        Dim objStaff As New BusinessLogic.StaffMember(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With radContacts

            .DataSource = objStaff.GetAllStaffMember().Tables(0)
            .DataBind()

            Session("IndiContacts") = .DataSource

        End With

    End Sub
    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/StaffMembers.aspx")

    End Sub

    Private Sub radContacts_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radContacts.ItemCommand

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As Telerik.Web.UI.GridDataItem = radContacts.Items(index1)
            Dim StaffID As Integer

            StaffID = Server.HtmlDecode(item1("StaffID").Text)

            Response.Redirect("~/StaffMembers.aspx?id=" & objUrlEncoder.Encrypt(StaffID))

        ElseIf e.CommandName = "cmdDelete" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As Telerik.Web.UI.GridDataItem = radContacts.Items(index1)
            Dim StaffID As Integer

            StaffID = Server.HtmlDecode(item1("StaffID").Text)

            Dim qry As String = "DELETE FROM tblStaffMembers  WHERE  StaffID = " & StaffID

            Try
                db.ExecuteNonQuery(CommandType.Text, qry)


                loadGrid()

            Catch ex As Exception

            End Try

        End If

    End Sub

    Private Sub radContacts_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radContacts.NeedDataSource

        radContacts.DataSource = Session("IndiContacts")

    End Sub


End Class