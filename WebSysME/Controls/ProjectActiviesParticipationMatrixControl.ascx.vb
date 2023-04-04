Public Class ProjectActiviesParticipationMatrixControl
    Inherits System.Web.UI.UserControl
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim objLookup As New BusinessLogic.CommonFunctions
            With cboParticipantType

                .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                .DataValueField = "BeneficiaryTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            End With
        End If

    End Sub

    Protected Sub cboParticipantType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboParticipantType.SelectedIndexChanged

        Select Case cboParticipantType.SelectedItem.Text
            Case "Individual"
                IndvBensProjectActivityParticipationMatrix.Visible = True
            Case ""
            Case ""
            Case ""
            Case ""
        End Select

    End Sub

    Private Sub hideControls()
        IndvBensProjectActivityParticipationMatrix.Visible = False
    End Sub


End Class