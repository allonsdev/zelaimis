Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class ProjectActivitesKeyExpectedResults
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageType As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageType)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageType)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

    End Sub

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboStrategicObjectives

                .DataSource = objLookup.Lookup("luOrganizationalStratObjectives", "OrganizationalObjectiveID", "OrganizationalObjective").Tables(0)
                .DataValueField = "OrganizationalObjectiveID"
                .DataTextField = "OrganizationalObjective"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            With cboProject

                Dim qry As String = ""
                qry = "SELECT  Project , Name FROM tblProjects WHERE Project IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                .DataSource = ds
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If
    End Sub

    Private Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        Try

            If cboProject.SelectedIndex > 0 And cboKeyExpectedResult.SelectedValue > 0 Then
                LoadGrid()

            Else
                radProjectActivities.DataSource = Nothing
                radProjectActivities.DataBind()
            End If

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try
    End Sub
    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radProjectActivities

                Dim sql As String = "SELECT tblActivities.ActivityID, tblActivities.Description
FROM     tblActivities INNER JOIN
                  tblOutputActivities ON tblActivities.ActivityID = tblOutputActivities.ActivityID INNER JOIN
                  tblOutcomeOutputs ON tblOutputActivities.OutputID = tblOutcomeOutputs.OutputID INNER JOIN
                  tblObjectiveOutcomes ON tblOutcomeOutputs.OutcomeID = tblObjectiveOutcomes.OutcomeID INNER JOIN
                  tblProjectObjectives ON tblObjectiveOutcomes.ObjectiveID = tblProjectObjectives.ObjectiveID
WHERE  (tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") ORDER BY tblActivities.Description "

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                Session("ProjectActivitesKeyExpectedResults") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub
    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        Try


            If Map() Then

                LoadGrid()
                ShowMessage("Process completed successfully", MessageTypeEnum.Information)

            Else

                ShowMessage("Error while saving...", MessageTypeEnum.Error)

            End If

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try
    End Sub

    Private Function Map() As Boolean

        Dim ProjectActivityIDArray() As String = GetSelectedActivityIDs.Split(",")

        If ProjectActivityIDArray.Length > 0 Then

            For i As Long = 0 To ProjectActivityIDArray.Length - 1

                Dim ProjectID As Long = cboProject.SelectedValue
                Dim ActivityId As Long = ProjectActivityIDArray(i)
                Dim KeyExpectedResultID As Long = cboKeyExpectedResult.SelectedValue

                Dim sql As String = "DELETE FROM [tblProjectActivitesKeyExpectedResults] WHERE " &
                    "[KeyExpectedResultID] = " & KeyExpectedResultID & "  AND [ProjectActivityID] = " & ActivityId

                db.ExecuteNonQuery(CommandType.Text, sql)


                sql = "INSERT tblProjectActivitesKeyExpectedResults (KeyExpectedResultID,ProjectActivityID )  VALUES " &
                    "(" & KeyExpectedResultID & "," & ActivityId & ")"

                Try
                    db.ExecuteNonQuery(CommandType.Text, sql)

                Catch ex As Exception
                    Return False
                End Try

            Next

        End If

        Return True

    End Function

    Private Sub radProjectActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProjectActivities.ItemDataBound
        Try



            If cboStrategicObjectives.SelectedIndex > 0 Then

                If TypeOf e.Item Is GridDataItem Then

                    Dim gridItem As GridDataItem = e.Item

                    Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                    Dim sql As String = "SELECT tblActivities.ActivityID, tblActivities.Description
FROM     tblActivities INNER JOIN
                  tblOutputActivities ON tblActivities.ActivityID = tblOutputActivities.ActivityID INNER JOIN
                  tblOutcomeOutputs ON tblOutputActivities.OutputID = tblOutcomeOutputs.OutputID INNER JOIN
                  tblObjectiveOutcomes ON tblOutcomeOutputs.OutcomeID = tblObjectiveOutcomes.OutcomeID INNER JOIN
                  tblProjectObjectives ON tblObjectiveOutcomes.ObjectiveID = tblProjectObjectives.ObjectiveID
WHERE  (tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") " &
                               " AND tblActivities.ActivityID IN (SELECT [ProjectActivityID] AS ActivityID FROM [tblProjectActivitesKeyExpectedResults] WHERE [KeyExpectedResultID] = " & cboKeyExpectedResult.SelectedValue & " )"

                    ds = db.ExecuteDataSet(CommandType.Text, sql)

                    If ds.Tables(0).Select("ActivityID = " & gridItem("ActivityID").Text).Length > 0 Then

                        Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                        chkbx.Enabled = False
                        chkbx.ToolTip = "Already mapped to selected Result"
                        btnImage.Visible = True

                    End If

                End If

            End If

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub radProjectActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProjectActivities.NeedDataSource
        radProjectActivities.DataSource = Session("ProjectActivitesKeyExpectedResults")
    End Sub

    Protected Function GetSelectedActivityIDs() As String

        Dim ProjectActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radProjectActivities.SelectedItems
            ProjectActivityIDArray.Add(gridRow.Item("ActivityID").Text.ToString())
        Next

        Return String.Join(",", ProjectActivityIDArray.ToArray())

    End Function

    Private Sub cboStrategicObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObjectives.SelectedIndexChanged
        If cboStrategicObjectives.Text <> "" Then
            With cboKeyExpectedResult

                Dim qry As String = ""
                qry = "SELECT TOP 1000 [OrganizationalKeyExpectedResultID]
      ,[OrganizationalObjectiveID]
      ,[OrganizationalKeyExpectedResult]
  FROM [PrimasysZELA].[dbo].[luOrganizationalStratKeyExpectedResults] WHERE OrganizationalObjectiveID = " & cboStrategicObjectives.SelectedValue

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                .DataSource = ds
                .DataValueField = "OrganizationalKeyExpectedResultID"
                .DataTextField = "OrganizationalKeyExpectedResult"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With
        End If
    End Sub
    Private Sub radProjectActivities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProjectActivities.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectActivities.Items(index)

            Select Case e.CommandName

                Case "Delete"


                    Dim ProjectID As Long = cboProject.SelectedValue
                    Dim KeyExpectedResultID As Long = cboKeyExpectedResult.SelectedValue
                    Dim ActivityId As Long = Server.HtmlDecode(e.CommandArgument)

                    Try
                        Dim sql As String = "DELETE FROM [tblProjectActivitesKeyExpectedResults] WHERE " &
                    "[KeyExpectedResultID] = " & KeyExpectedResultID & "  AND [ProjectActivityID] = " & ActivityId

                        db.ExecuteNonQuery(CommandType.Text, sql)
                        LoadGrid()
                        ShowMessage("Entry deselected successfully...", MessageTypeEnum.Information)
                    Catch ex As Exception
                        ShowMessage("Error while trying to Delete...", MessageTypeEnum.Error)
                    End Try
            End Select

        End If
    End Sub

    Private Sub cboKeyExpectedResult_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKeyExpectedResult.SelectedIndexChanged
        If cboProject.SelectedIndex > 0 And cboKeyExpectedResult.SelectedValue > 0 Then
            LoadGrid()

        Else
            radProjectActivities.DataSource = Nothing
            radProjectActivities.DataBind()
        End If
    End Sub
End Class