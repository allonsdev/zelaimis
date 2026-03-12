Public Class ProjectActivityDetailsMergedControls
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub HideControls()

        PVGeneralActivityAttendantsControl.Visible = False
        PVActivityFilesControl.Visible = False
        PVActivityParticipantsUploadControl.Visible = False
        ActivityParticipantsCapturing.Visible = False

    End Sub

    Protected Sub lnkAttendants_Click(sender As Object, e As EventArgs) Handles lnkAttendants.Click

        HideControls()
        PVGeneralActivityAttendantsControl.Visible = True

    End Sub

    Protected Sub lnkFiles_Click(sender As Object, e As EventArgs) Handles lnkFiles.Click

        HideControls()
        PVActivityFilesControl.Visible = True

    End Sub

    Protected Sub lnkParticipantsUpload_Click(sender As Object, e As EventArgs) Handles lnkParticipantsUpload.Click

        HideControls()
        PVActivityParticipantsUploadControl.Visible = True

    End Sub

    Private Sub lnkParticipantsCapturing_Click(sender As Object, e As EventArgs) Handles lnkParticipantsCapturing.Click

        HideControls()
        ActivityParticipantsCapturing.Visible = True

    End Sub

    Public Property ActivityID() As String
        Get
            Return txtActivityID.Text
        End Get
        Set(ByVal value As String)
            txtActivityID.Text = value
        End Set
    End Property

End Class