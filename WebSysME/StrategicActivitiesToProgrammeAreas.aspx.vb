
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class StrategicActivitiesToProgrammeAreas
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
        End If
    End Sub

    Protected Sub cboStrategicObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObjectives.SelectedIndexChanged
        Dim sql As String = "SELECT   dbo.luStrategicOutcomes.StrategicOutcomeID, dbo.luStrategicOutcomes.Description " & _
                            " FROM  dbo.tblStrategicObjectiveStrategicOutcomes INNER JOIN   dbo.luStrategicOutcomes ON " & _
                            " dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID = dbo.luStrategicOutcomes.StrategicOutcomeID " & _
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

    End Sub

    Protected Sub cboStrategicOutcomes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicOutcomes.SelectedIndexChanged

        Dim sql As String = "SELECT dbo.luStrategyLevelActivities.StrategyLevelActivityID, dbo.luStrategyLevelActivities.ActivityNumber, dbo.luStrategyLevelActivities.Description " & _
                " FROM  dbo.luStrategyLevelActivities INNER JOIN  dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID " & _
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

    End Sub


    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radProgrammeAreas

                Dim sql As String = "SELECT   ProgrammeAreaID, Description FROM  dbo.luProgrammeAreas"

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                Session("mProgrammeAreas") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Sub cboStratActivities_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStratActivities.SelectedIndexChanged

        If cboStratActivities.SelectedIndex > 0 Then

            Dim sql As String = " SELECT dbo.luProgrammeAreas.ProgrammeAreaID, dbo.luProgrammeAreas.Description FROM   dbo.luProgrammeAreas INNER JOIN " & _
                  " dbo.tblStrategicActivityProgrammeAreas ON dbo.luProgrammeAreas.ProgrammeAreaID = dbo.tblStrategicActivityProgrammeAreas.ProgrammeAreaID " & _
                  " WHERE   (dbo.tblStrategicActivityProgrammeAreas.StrategicActivityID = " & cboStratActivities.SelectedValue & ") "

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()

    End Sub

    Protected Function GetSelectedActivityIDs() As String

        Dim ProjectActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radProgrammeAreas.SelectedItems
            ProjectActivityIDArray.Add(gridRow.Item("ProgrammeAreaID").Text.ToString())
        Next

        Return String.Join(",", ProjectActivityIDArray.ToArray())

    End Function


    Private Function Map() As Boolean

        Dim ProgrammeAreaIDArray() As String = GetSelectedActivityIDs.Split(",")

        If ProgrammeAreaIDArray.Length > 0 Then

            For i As Long = 0 To ProgrammeAreaIDArray.Length - 1

                Dim StrategicActivityID As Long = cboStratActivities.SelectedValue
                Dim ProgrammeAreaID As Long = ProgrammeAreaIDArray(i)

                Dim sql As String = "DELETE FROM [tblStrategicActivityProgrammeAreas] WHERE " & _
                    "[StrategicActivityID] = " & StrategicActivityID & " AND [ProgrammeAreaID] = " & ProgrammeAreaID

                db.ExecuteNonQuery(CommandType.Text, sql)

                sql = "INSERT tblStrategicActivityProgrammeAreas (StrategicActivityID,ProgrammeAreaID)  VALUES " & _
                    "(" & StrategicActivityID & "," & ProgrammeAreaID & ")"

                Try
                    db.ExecuteNonQuery(CommandType.Text, sql)

                Catch ex As Exception
                    Return False
                End Try

            Next

        End If

        Return True

    End Function

    Private Sub radProgrammeAreas_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProgrammeAreas.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProgrammeAreas.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim StrategicActivityID As Long = cboStratActivities.SelectedValue
                    Dim ProgrammeAreaID As Long = Server.HtmlDecode(e.CommandArgument)

                    Try

                        Dim sql As String = "DELETE FROM [tblStrategicActivityProgrammeAreas] WHERE " & _
                  "[StrategicActivityID] = " & StrategicActivityID & " AND [ProgrammeAreaID] = " & ProgrammeAreaID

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

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Error)

        End If

    End Sub

    Private Sub radProgrammeAreas_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProgrammeAreas.ItemDataBound

        If cboStratActivities.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                 Dim sql As String = " SELECT dbo.luProgrammeAreas.ProgrammeAreaID, dbo.luProgrammeAreas.Description FROM   dbo.luProgrammeAreas INNER JOIN " & _
                 " dbo.tblStrategicActivityProgrammeAreas ON dbo.luProgrammeAreas.ProgrammeAreaID = dbo.tblStrategicActivityProgrammeAreas.ProgrammeAreaID " & _
                 " WHERE   (dbo.tblStrategicActivityProgrammeAreas.StrategicActivityID = " & cboStratActivities.SelectedValue & ") "

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("ProgrammeAreaID = " & gridItem("ProgrammeAreaID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped to selected Strategic Activity"
                    btnImage.Visible = True

                End If

            End If

        End If
    End Sub




    Protected Sub radProgrammeAreas_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProgrammeAreas.NeedDataSource

        If cboStratActivities.SelectedIndex > 0 Then

             Dim sql As String = " SELECT dbo.luProgrammeAreas.ProgrammeAreaID, dbo.luProgrammeAreas.Description FROM   dbo.luProgrammeAreas INNER JOIN " & _
                " dbo.tblStrategicActivityProgrammeAreas ON dbo.luProgrammeAreas.ProgrammeAreaID = dbo.tblStrategicActivityProgrammeAreas.ProgrammeAreaID " & _
                " WHERE   (dbo.tblStrategicActivityProgrammeAreas.StrategicActivityID = " & cboStratActivities.SelectedValue & ") "

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radProgrammeAreas.DataSource = Session("mProgrammeAreas")

    End Sub

End Class