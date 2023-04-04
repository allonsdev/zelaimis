
Imports Telerik.Web.UI

Public Class BeneficiaryReachPivotGrid
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        hideDashboards()
    End Sub
    Protected Sub cboDashboard_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDashboard.SelectedIndexChanged

        hideDashboards()

        Select Case cboDashboard.Text

            Case "Reach by Strategy Areas"
                Response.Redirect("~/ReachByStrategyAreasPage.aspx")
            Case "Reach by Programme Areas"
                Response.Redirect("~/ReachByProgrammeAreasPage.aspx")
            Case "Reach by Areas of Global Distinctiveness"
                Response.Redirect("~/ReachByAreasOfGlobalDistinctiveness.aspx")
        End Select

    End Sub

    Private Sub hideDashboards()
        ReachByStrategyAreas.Visible = False
        ReachByProgrammeArea.Visible = False
        ReachByAreaOfGlobalDistinctiveness.Visible = False
    End Sub




End Class