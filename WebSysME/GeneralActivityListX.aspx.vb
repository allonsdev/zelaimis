Imports System.Drawing
Imports Telerik.Web.UI

Public Class GeneralActivityList
    Inherits System.Web.UI.Page

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            LoadGrid()

        End If

    End Sub
    Private Sub LoadGrid()

        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim sql As String = "select A.*, AT.Description As Activity from Appointments A inner join tblActivities AT on A.ActivityID = AT.ActivityID "


        sql = "SELECT DISTINCT A.ID, dbo.luCountries.CountryName, dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name AS Project, " &
              " AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, " &
            " A.ProjectId, A.CountryId, A.OrganizationId  FROM            dbo.Appointments AS A INNER JOIN " &
                     "     dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID INNER JOIN " &
                     "     dbo.tblOutputActivities ON AT.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN" &
                      "    dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID INNER JOIN " &
                      "   dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
                      "    dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project INNER JOIN " &
                     "     dbo.luActivityStatus ON A.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER JOIN " &
                     "     dbo.luCountries ON A.CountryId = dbo.luCountries.CountryID INNER JOIN " &
                     "    dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID " &
                     "    WHERE (A.ProjectId IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID &
 ")) And (A.CountryId IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")) " &
        " AND A.OrganizationId IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") "

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            ViewState("qActivities") = .DataSource

        End With


    End Sub

    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/GeneralActivityPage.aspx")

    End Sub

    Private Sub radActivities_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radActivities.ItemCommand

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            Response.Redirect("~/GeneralActivityPage?id=" & objUrlEncoder.Encrypt(GeneralActivityID))
        ElseIf e.CommandName = "Participants" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then

                ' Response.Redirect("~/GeneralActivityAttendantsPage.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))
                Response.Redirect("~/ProjectActivityParticipants.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))


            End If


        ElseIf e.CommandName = "FilesView" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then

                Response.Redirect("~/GeneralActivityFilesView.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))

            End If


        End If

    End Sub

    Private Sub radActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radActivities.NeedDataSource

        radActivities.DataSource = DirectCast(ViewState("qActivities"), DataTable)

    End Sub

    Private Sub radActivities_ItemCreated(sender As Object, e As GridItemEventArgs) Handles radActivities.ItemCreated
        ' If e.Item.un Then
    End Sub

    Private Function countParticipants(ByVal activityID As Long) As Long
        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim qry As String = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfParticipants " &
                            " FROM     dbo.Appointments INNER JOIN  dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = " &
                            " dbo.luActivityStatus.ActivityStatusID INNER JOIN   dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = " &
                            " dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID =  " &
                            "dbo.tblBeneficiaries.BeneficiaryID WHERE dbo.Appointments.ID =" & activityID

        Dim ds As DataSet = objActivities.GetGeneralActivity(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("NumOfParticipants")
        Else
            Return 0
        End If

    End Function

    Private Sub radActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radActivities.ItemDataBound

        Try

            If TypeOf e.Item Is GridDataItem Then

                Dim item As GridDataItem = DirectCast(e.Item, GridDataItem)

                Dim cell As TableCell = item("Participants")
                Dim ap As GridDataItem = e.Item
                If countParticipants(ap("GeneralActivityID").Text) > 0 Then
                    cell.ForeColor = Color.Green
                Else
                    cell.ForeColor = Color.Red
                End If
            End If

        Catch ex As Exception

        End Try

    End Sub

End Class