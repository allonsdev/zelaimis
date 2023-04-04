
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectActivitiesToStrategicActivities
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

                .DataSource = objLookup.Lookup("luStrategicObjectives", "StrategicObjectiveID", "Description").Tables(0)
                .DataValueField = "StrategicObjectiveID"
                .DataTextField = "Description"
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


    Protected Sub cboStrategicObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObjectives.SelectedIndexChanged

        cboStrategicOutcomes.ClearSelection()
        cboStratActivities.ClearSelection()

        Try


            Dim sql As String = "SELECT   dbo.luStrategicOutcomes.StrategicOutcomeID, dbo.luStrategicOutcomes.Description " &
                            " FROM  dbo.tblStrategicObjectiveStrategicOutcomes INNER JOIN   dbo.luStrategicOutcomes ON " &
                            " dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID = dbo.luStrategicOutcomes.StrategicOutcomeID " &
                            " WHERE  (dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID =" & cboStrategicObjectives.SelectedValue & ") "

            Dim dst As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            With cboStrategicOutcomes
                .DataSource = dst
                .DataValueField = "StrategicOutcomeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try


    End Sub

    Protected Sub cboStrategicOutcomes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicOutcomes.SelectedIndexChanged

        cboStratActivities.ClearSelection()

        Try


            Dim sql As String = "SELECT dbo.luStrategyLevelActivities.StrategyLevelActivityID, dbo.luStrategyLevelActivities.ActivityNumber, dbo.luStrategyLevelActivities.Description " &
                " FROM  dbo.luStrategyLevelActivities INNER JOIN  dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID " &
                " = dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID WHERE  (dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID = " & cboStrategicOutcomes.SelectedValue & ")"

            Dim dst As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            With cboStratActivities
                .DataSource = dst
                .DataValueField = "StrategyLevelActivityID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radProjectActivities

                Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " & _
                         " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " & _
                         " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " & _
                         " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " & _
                         " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " & _
                         " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") ORDER BY dbo.tblActivities.Description "

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                Session("mProjectActivities") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        Try


            If cboProject.SelectedIndex > 0 And cboStratActivities.SelectedValue > 0 Then

                Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " &
                               " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " &
                               " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " &
                               " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " &
                               " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " &
                               " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") " &
                               " AND tblActivities.ActivityID IN (SELECT [ProjectActivityID] AS ActivityID FROM [tblStrategyLevelActivityProjectActivity] WHERE [ProjectID] = " &
                               cboProject.SelectedValue & " AND [StrategyLevelActivityID] = " & cboStratActivities.SelectedValue & " )"

                ds = db.ExecuteDataSet(CommandType.Text, sql)

            End If

            LoadGrid()


        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Function GetSelectedActivityIDs() As String

        Dim ProjectActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radProjectActivities.SelectedItems
            ProjectActivityIDArray.Add(gridRow.Item("ActivityID").Text.ToString())
        Next

        Return String.Join(",", ProjectActivityIDArray.ToArray())

    End Function


    Private Function Map() As Boolean

        Dim ProjectActivityIDArray() As String = GetSelectedActivityIDs.Split(",")

        If ProjectActivityIDArray.Length > 0 Then

            For i As Long = 0 To ProjectActivityIDArray.Length - 1

                'Dim objOutcomeActivities As New BusinessLogic.StrategicOutcomesStrategyLevelActivities(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                'With objOutcomeActivities
                Dim ProjectID As Long = cboProject.SelectedValue
                Dim StrategyLevelActivityID As Long = cboStratActivities.SelectedValue
                Dim ActivityId As Long = ProjectActivityIDArray(i)

                Dim sql As String = "DELETE FROM [tblStrategyLevelActivityProjectActivity] WHERE " & _
                    "[StrategyLevelActivityID] = " & StrategyLevelActivityID & " AND [ProjectID] = " & ProjectID & " AND [ProjectActivityID] = " & ActivityId

                db.ExecuteNonQuery(CommandType.Text, sql)


                sql = "INSERT tblStrategyLevelActivityProjectActivity (StrategyLevelActivityID,ProjectID,ProjectActivityID )  VALUES " & _
                    "(" & StrategyLevelActivityID & "," & ProjectID & "," & ActivityId & ")"

                Try
                    db.ExecuteNonQuery(CommandType.Text, sql)

                Catch ex As Exception
                    Return False
                End Try

            Next

        End If

        Return True

    End Function

    Private Sub radProjectActivities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProjectActivities.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectActivities.Items(index)

            Select Case e.CommandName

                Case "Delete"


                    Dim ProjectID As Long = cboProject.SelectedValue
                    Dim StrategyLevelActivityID As Long = cboStratActivities.SelectedValue
                    Dim ActivityId As Long = Server.HtmlDecode(e.CommandArgument)

                    Try
                        Dim sql As String = "DELETE FROM [tblStrategyLevelActivityProjectActivity] WHERE " & _
                   "[StrategyLevelActivityID] = " & StrategyLevelActivityID & ",[ProjectID] = " & ProjectID & ",[ProjectActivityID] = " & ActivityId

                        db.ExecuteNonQuery(CommandType.Text, sql)
                        LoadGrid()
                        ShowMessage("Entry deselected successfully...", MessageTypeEnum.Information)
                    Catch ex As Exception
                        ShowMessage("Error while trying to Delete...", MessageTypeEnum.Error)
                    End Try
            End Select

        End If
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

    Private Sub radProjectActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProjectActivities.ItemDataBound
        Try



            If cboStrategicOutcomes.SelectedIndex > 0 Then

                If TypeOf e.Item Is GridDataItem Then

                    Dim gridItem As GridDataItem = e.Item

                    Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                    Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " &
                               " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " &
                               " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " &
                               " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " &
                               " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " &
                               " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") " &
                               " AND tblActivities.ActivityID IN (SELECT [ProjectActivityID] AS ActivityID FROM [tblStrategyLevelActivityProjectActivity] WHERE [ProjectID] = " &
                               cboProject.SelectedValue & " AND [StrategyLevelActivityID] = " & cboStratActivities.SelectedValue & " )"

                    ds = db.ExecuteDataSet(CommandType.Text, sql)

                    If ds.Tables(0).Select("ActivityID = " & gridItem("ActivityID").Text).Length > 0 Then

                        Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                        chkbx.Enabled = False
                        chkbx.ToolTip = "Already mapped to selected Objective"
                        btnImage.Visible = True

                    End If

                End If

            End If

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub radProjectActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProjectActivities.NeedDataSource
        Try



            If cboStratActivities.SelectedIndex > 0 And cboProject.SelectedIndex > 0 Then

                Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " &
                               " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " &
                               " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " &
                               " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " &
                               " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " &
                               " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") " &
                               " AND tblActivities.ActivityID IN (SELECT [ProjectActivityID] AS ActivityID FROM [tblStrategyLevelActivityProjectActivity] WHERE [ProjectID] = " &
                               cboProject.SelectedValue & " AND [StrategyLevelActivityID] = " & cboStratActivities.SelectedValue & " )"

                ds = db.ExecuteDataSet(CommandType.Text, sql)

            End If

            radProjectActivities.DataSource = Session("mProjectActivities")


        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub cboStratActivities_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStratActivities.SelectedIndexChanged
        If cboProject.Text <> "" Then
            LoadGrid()
        End If
    End Sub

End Class