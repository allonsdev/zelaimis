Imports Telerik.Web.UI
Imports System.IO
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectView2
    Inherits System.Web.UI.MasterPage

    Private dsFileTypes As DataSet
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init

        If Not Page.IsPostBack Then

            CookiesWrapper.RadTreeSelectedNode = ""
            '  this.UserControl2.setValue(this.UserControl1.TextBox1.Value)

        End If

    End Sub

    Private Sub LoadProjectDetails()

        Dim objProject As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        If Not IsNothing(Request.QueryString("id")) Then

            If objProject.Retrieve(objUrlEncoder.Decrypt(Request.QueryString("id"))) Then

                lblProject.Text = "Project Name: " & objProject.Name
                lblProject.ForeColor = Drawing.Color.DarkBlue

            End If

        End If



    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            LoadProjectDetails()

        End If
        'Dim node As RadTreeNode = radProjectTree.FindNodeByValue(CookiesWrapper.RadTreeSelectedNode)
        'If Not IsNothing(node) Then
        '    node.Selected = True
        'End If
    End Sub

    Private Sub radProjectTree_NodeClick(sender As Object, e As RadTreeNodeEventArgs) Handles radProjectTree.NodeClick

        Select Case radProjectTree.SelectedNode.Value
            Case "ProjectBrief"
                CookiesWrapper.RadTreeSelectedNode = "ProjectBrief"
                Response.Redirect("~/PVBrief.aspx?id=" & Request.QueryString("id"))

            Case "Goal"
                CookiesWrapper.RadTreeSelectedNode = "Goal"
                Response.Redirect("~/PVGoal.aspx?id=" & Request.QueryString("id"))

            Case "GeoCoverage"
                CookiesWrapper.RadTreeSelectedNode = "GeoCoverage"
                Response.Redirect("~/PVGeoCoverage.aspx?id=" & Request.QueryString("id"))

            Case "ProjectDashboard"
                CookiesWrapper.RadTreeSelectedNode = "ProjectDashboard"
                Response.Redirect("~/PVDashboard.aspx?id=" & Request.QueryString("id"))

            Case "ObjectMapping"
                CookiesWrapper.RadTreeSelectedNode = "ObjectMapping"
                Response.Redirect("~/PVObjectMapping.aspx?id=" & Request.QueryString("id"))

            Case "Objectives"
                CookiesWrapper.RadTreeSelectedNode = "Objectives"
                Response.Redirect("~/PVObjectives.aspx?id=" & Request.QueryString("id"))

            Case "Outcomes"
                CookiesWrapper.RadTreeSelectedNode = "Outcomes"
                Response.Redirect("~/PVOutcomes.aspx?id=" & Request.QueryString("id"))

            Case "Outputs"
                CookiesWrapper.RadTreeSelectedNode = "Outputs"
                Response.Redirect("~/PVOutputs.aspx?id=" & Request.QueryString("id"))

            Case "Activities"
                CookiesWrapper.RadTreeSelectedNode = "Activities"
                Response.Redirect("~/PVActivities.aspx?id=" & Request.QueryString("id"))

            Case "AndNewIndicator"
                CookiesWrapper.RadTreeSelectedNode = "AndNewIndicator"
                Response.Redirect("~/PVAddIndicator.aspx?id=" & Request.QueryString("id"))

            Case "Inventory"
                CookiesWrapper.RadTreeSelectedNode = "Inventory"
                Response.Redirect("~/PVIndicatorInventory.aspx?id=" & Request.QueryString("id"))

            Case "OrganizationalContacts"
                CookiesWrapper.RadTreeSelectedNode = "OrganizationalContacts"
                Response.Redirect("~/PVOrganisationalDatabases.aspx?id=" & Request.QueryString("id"))

            Case "TertiaryInstitutions"
                CookiesWrapper.RadTreeSelectedNode = "TertiaryInstitutions"
                Response.Redirect("~/PV.aspx?id=" & Request.QueryString("id"))

            Case "Schedule"
                CookiesWrapper.RadTreeSelectedNode = "Schedule"
                Response.Redirect("~/PVSchedule.aspx?id=" & Request.QueryString("id"))

            Case "Tracking"
                CookiesWrapper.RadTreeSelectedNode = "Tracking"
                Response.Redirect("~/PVIndicatorTracking.aspx?id=" & Request.QueryString("id"))

            Case "ActivitiesTracking"
                CookiesWrapper.RadTreeSelectedNode = "ActivitiesTracking"
                Response.Redirect("~/PVActivitiesTracking.aspx?id=" & Request.QueryString("id"))

            Case "ActivitiesParticipationMatrix"
                CookiesWrapper.RadTreeSelectedNode = "ActivitiesParticipationMatrix"
                Response.Redirect("~/PVActivitiesParticipationMatrix.aspx?id=" & Request.QueryString("id"))

            Case "Library"
                CookiesWrapper.RadTreeSelectedNode = "All Files"
                Response.Redirect("~/PVAllFiles.aspx?id=" & Request.QueryString("id"))

            Case "All Files"
                CookiesWrapper.RadTreeSelectedNode = "All Files"
                Response.Redirect("~/PVAllFiles.aspx?id=" & Request.QueryString("id"))

            Case "IndividualContacts"
                CookiesWrapper.RadTreeSelectedNode = "IndividualContacts"
                Response.Redirect("~/PVIndividualDatabases.aspx?id=" & Request.QueryString("id"))

            Case "Community"
                CookiesWrapper.RadTreeSelectedNode = "Community"
                Response.Redirect("~/PVCommunityLevel.aspx?id=" & Request.QueryString("id"))

            Case "Groups"
                CookiesWrapper.RadTreeSelectedNode = "Groups"
                Response.Redirect("~/PVGroups.aspx?id=" & Request.QueryString("id"))

            Case "Households"
                CookiesWrapper.RadTreeSelectedNode = "Households"
                Response.Redirect("~/PVHouseholds.aspx?id=" & Request.QueryString("id"))

            Case "Individuals"
                CookiesWrapper.RadTreeSelectedNode = "Individuals"
                Response.Redirect("~/PVIndividuals.aspx?id=" & Request.QueryString("id"))

            Case "Pictures"
                CookiesWrapper.RadTreeSelectedNode = "Pictures"
                Response.Redirect("~/PVPictures.aspx?id=" & Request.QueryString("id"))

            Case "Audio"
                CookiesWrapper.RadTreeSelectedNode = "Audio"
                Response.Redirect("~/PVAudio.aspx?id=" & Request.QueryString("id"))

            Case "Video"
                CookiesWrapper.RadTreeSelectedNode = "Video"
                Response.Redirect("~/PVVideo.aspx?id=" & Request.QueryString("id"))

            Case "Rapid Assessments"
                CookiesWrapper.RadTreeSelectedNode = "Rapid Assessments"
                Response.Redirect("~/PV.aspx?id=" & Request.QueryString("id"))

            Case "Key Informant Interviews"
                CookiesWrapper.RadTreeSelectedNode = "Key Informant Interviews"
                Response.Redirect("~/PVKeyInformantInterviews.aspx?id=" & Request.QueryString("id"))

            Case "Focus Group Discussions"
                CookiesWrapper.RadTreeSelectedNode = "Focus Group Discussions"
                Response.Redirect("~/PVFocusGroupDiscussions.aspx?id=" & Request.QueryString("id"))

            Case "Case Studies"
                CookiesWrapper.RadTreeSelectedNode = "Case Studies"
                Response.Redirect("~/PVCaseStudies.aspx?id=" & Request.QueryString("id"))

            Case "Success Stories"
                CookiesWrapper.RadTreeSelectedNode = "Success Stories"
                Response.Redirect("~/PVSuccessStories.aspx?id=" & Request.QueryString("id"))

            Case "Most Significant Change"
                CookiesWrapper.RadTreeSelectedNode = "Most Significant Change"
                Response.Redirect("~/PVMostSignificantChange.aspx?id=" & Request.QueryString("id"))

            Case "ProjectSites"
                CookiesWrapper.RadTreeSelectedNode = "ProjectSites"
                Response.Redirect("~/PVProjectSites.aspx?id=" & Request.QueryString("id"))

            Case "ProjectAreas"
                CookiesWrapper.RadTreeSelectedNode = "ProjectAreas"
                Response.Redirect("~/PVProjectAreas.aspx?id=" & Request.QueryString("id"))

            Case "Evaluation"
                CookiesWrapper.RadTreeSelectedNode = "Evaluation"
                Response.Redirect("~/PVEvaluation.aspx?id=" & Request.QueryString("id"))

            Case "MidTermEvaluation"
                CookiesWrapper.RadTreeSelectedNode = "MidTermEvaluation"
                Response.Redirect("~/PVMidTermEvaluation.aspx?id=" & Request.QueryString("id"))

            Case "FinalEvaluation"
                CookiesWrapper.RadTreeSelectedNode = "FinalEvaluation"
                Response.Redirect("~/PVFinalEvaluation.aspx?id=" & Request.QueryString("id"))

            Case "Contacts"
                CookiesWrapper.RadTreeSelectedNode = "Contacts"
                Response.Redirect("~/PVContacts.aspx?id=" & Request.QueryString("id"))

            Case "Assignments"
                CookiesWrapper.RadTreeSelectedNode = "Assignments"
                Response.Redirect("~/PVActivityAssignments.aspx?id=" & Request.QueryString("id"))

            Case Else

        End Select


    End Sub
End Class