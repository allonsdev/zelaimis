
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class StrategicOutcomesToStrategicObjectives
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

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radOutcomes

                Dim qry As String = "SELECT [StrategicOutcomeID], [Description] FROM [dbo].[luStrategicOutcomes]"

                Dim sql As String = "SELECT  dbo.luStrategicOutcomes.StrategicOutcomeID " &
                                " FROM  dbo.luStrategicOutcomes INNER JOIN  dbo.tblStrategicObjectiveStrategicOutcomes ON " &
                                " dbo.luStrategicOutcomes.StrategicOutcomeID = dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID " &
                                " WHERE  (dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & ")"

                If chkShowSelectedOnly.Checked = True Then
                    qry = qry & " WHERE StrategicOutcomeID IN (" & sql & ")"
                End If

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                Session("mOutcomes") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedOutcomeIDs() As String

        Dim OutcomeIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radOutcomes.SelectedItems
            OutcomeIDArray.Add(gridRow.Item("StrategicOutcomeID").Text.ToString())
        Next

        Return String.Join(",", OutcomeIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim Outcomes() As String = GetSelectedOutcomeIDs.Split(",")

        If Outcomes.Length > 0 Then

            For i As Long = 0 To Outcomes.Length - 1

                Dim objObjectiveOutcomes As New BusinessLogic.StrategicObjectiveStrategicOutcome(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjectiveOutcomes

                    .ObjectiveID = cboStrategicObjectives.SelectedValue
                    .OutcomeID = Outcomes(i)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub radOutcomes_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutcomes.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutcomes.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objObjectiveOutcome As New BusinessLogic.StrategicObjectiveStrategicOutcome(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objObjectiveOutcome

                        .ObjectiveID = cboStrategicObjectives.SelectedValue
                        .OutcomeID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If
    End Sub

    Private Sub radOutcomes_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radOutcomes.ItemDataBound
        If cboStrategicObjectives.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "SELECT  dbo.luStrategicOutcomes.StrategicOutcomeID, dbo.luStrategicOutcomes.Description " & _
                                " FROM  dbo.luStrategicOutcomes INNER JOIN  dbo.tblStrategicObjectiveStrategicOutcomes ON " & _
                                " dbo.luStrategicOutcomes.StrategicOutcomeID = dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID " & _
                                " WHERE  (dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & ")"

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("StrategicOutcomeID = " & gridItem("StrategicOutcomeID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped to selected Objective"
                    btnImage.Visible = True

                End If

            End If

        End If
    End Sub


    Protected Sub radOutcomes_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radOutcomes.NeedDataSource
        If cboStrategicObjectives.SelectedIndex > 0 Then

            Dim sql As String = "SELECT  dbo.luStrategicOutcomes.StrategicOutcomeID, dbo.luStrategicOutcomes.Description " & _
                                " FROM  dbo.luStrategicOutcomes INNER JOIN  dbo.tblStrategicObjectiveStrategicOutcomes ON " & _
                                " dbo.luStrategicOutcomes.StrategicOutcomeID = dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID " & _
                                " WHERE  (dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & ")"

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radOutcomes.DataSource = Session("mOutcomes")

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Error)

        End If
    End Sub

    Protected Sub cboStrategicObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObjectives.SelectedIndexChanged

        If cboStrategicObjectives.SelectedIndex > 0 Then

            'Dim sql As String = "SELECT O.OutcomeID, O.Description FROM tblOutcomes O inner join tblObjectiveOutcomes OO on OO.OutcomeID = O.OutcomeID "
            'sql &= " inner join tblObjectives Ob on Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboStrategicObjectives.SelectedValue

            'ds = db.ExecuteDataSet(CommandType.Text, sql)


            Dim sql As String = "SELECT  dbo.luStrategicOutcomes.StrategicOutcomeID, dbo.luStrategicOutcomes.Description " & _
                                " FROM  dbo.luStrategicOutcomes INNER JOIN  dbo.tblStrategicObjectiveStrategicOutcomes ON " & _
                                " dbo.luStrategicOutcomes.StrategicOutcomeID = dbo.tblStrategicObjectiveStrategicOutcomes.StrategicOutcomeID " & _
                                " WHERE  (dbo.tblStrategicObjectiveStrategicOutcomes.StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & ")"

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

End Class