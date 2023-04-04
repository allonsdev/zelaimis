Public Class TestUserControl1
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Public Property FirstName() As String
        Get
            Return txtFirstname.Text
        End Get
        Set(ByVal value As String)
            txtFirstname.Text = value
        End Set
    End Property

    Public Function Summation() As Long
        Return 1000
    End Function

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim x As UserControl = Me.Parent.FindControl("TestUserControl2")
        x.Request.QueryString("a_id") = "aefewgfwr"
        x.Visible = True

        Me.Visible = False

    End Sub

End Class