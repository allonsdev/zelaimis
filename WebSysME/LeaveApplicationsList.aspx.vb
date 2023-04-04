Public Class LeaveApplicationsList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            With radContacts
                .DataSource = String.Empty
                .DataBind()
            End With
        End If
    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/HR/LeaveApplicationForm.aspx")
    End Sub

End Class