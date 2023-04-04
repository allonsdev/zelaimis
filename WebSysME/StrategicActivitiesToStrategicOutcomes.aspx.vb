Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class StrategicActivitiesToStrategicOutcomes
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

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radStrategicActivities

                Dim qry As String = "SELECT  StrategyLevelActivityID, ActivityNumber, Description FROM dbo.luStrategyLevelActivities "

                If chkShowSelectedOnly.Checked = True Then
                    Dim sql As String = " SELECT   dbo.luStrategyLevelActivities.StrategyLevelActivityID  FROM   dbo.luStrategyLevelActivities INNER JOIN " &
                                         " dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID = " &
                                         " dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID WHERE  (dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID = " & cboStrategicOutcomes.SelectedValue & ")"

                    qry = qry & "  WHERE  StrategyLevelActivityID IN (" & sql & ")"
                End If


                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                Session("mStrategicActivities") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedOutcomeIDs() As String

        Dim StrategyLevelActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radStrategicActivities.SelectedItems
            StrategyLevelActivityIDArray.Add(gridRow.Item("StrategyLevelActivityID").Text.ToString())
        Next

        Return String.Join(",", StrategyLevelActivityIDArray.ToArray())

    End Function


    Private Function Map() As Boolean

        Dim StrategyLevelActivities() As String = GetSelectedOutcomeIDs.Split(",")

        If StrategyLevelActivities.Length > 0 Then

            For i As Long = 0 To StrategyLevelActivities.Length - 1

                Dim objOutcomeActivities As New BusinessLogic.StrategicOutcomesStrategyLevelActivities(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objOutcomeActivities

                    .OutcomeID = cboStrategicOutcomes.SelectedValue
                    .ActivityID = StrategyLevelActivities(i)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub radStrategicActivities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radStrategicActivities.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radStrategicActivities.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objOutcomeActivities As New BusinessLogic.StrategicOutcomesStrategyLevelActivities(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objOutcomeActivities

                        .OutcomeID = cboStrategicOutcomes.SelectedValue
                        .ActivityID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If
    End Sub

    Private Sub radStrategicActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radStrategicActivities.ItemDataBound
        If cboStrategicOutcomes.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "SELECT   dbo.luStrategyLevelActivities.StrategyLevelActivityID, dbo.luStrategyLevelActivities.ActivityNumber, " & _
                                    " dbo.luStrategyLevelActivities.Description FROM   dbo.luStrategyLevelActivities INNER JOIN " & _
                                    " dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID = " & _
                                    " dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID WHERE  (dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID = " & cboStrategicOutcomes.SelectedValue & ")"

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("StrategyLevelActivityID = " & gridItem("StrategyLevelActivityID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped to selected Objective"
                    btnImage.Visible = True

                End If

            End If

        End If
    End Sub

    Protected Sub radStrategicActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radStrategicActivities.NeedDataSource
        If cboStrategicOutcomes.SelectedIndex > 0 Then

            Dim sql As String = "SELECT   dbo.luStrategyLevelActivities.StrategyLevelActivityID, dbo.luStrategyLevelActivities.ActivityNumber, " & _
                                     " dbo.luStrategyLevelActivities.Description FROM   dbo.luStrategyLevelActivities INNER JOIN " & _
                                     " dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID = " & _
                                     " dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID WHERE  (dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID = " & cboStrategicOutcomes.SelectedValue & ")"

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radStrategicActivities.DataSource = Session("mStrategicActivities")

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Error)

        End If

    End Sub


    Protected Sub cboStrategicOutcomes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicOutcomes.SelectedIndexChanged
        If cboStrategicOutcomes.SelectedIndex > 0 Then

            Dim sql As String = "SELECT   dbo.luStrategyLevelActivities.StrategyLevelActivityID, dbo.luStrategyLevelActivities.ActivityNumber, " & _
                                     " dbo.luStrategyLevelActivities.Description FROM   dbo.luStrategyLevelActivities INNER JOIN " & _
                                     " dbo.tblStrategicOutcomesStrategicActivities ON dbo.luStrategyLevelActivities.StrategyLevelActivityID = " & _
                                     " dbo.tblStrategicOutcomesStrategicActivities.StrategicActivityID WHERE  (dbo.tblStrategicOutcomesStrategicActivities.StrategicOutcomeID = " & cboStrategicOutcomes.SelectedValue & ")"

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()
    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub
End Class