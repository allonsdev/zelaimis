Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class OutputActivityDetailsControl
    Inherits System.Web.UI.UserControl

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

            With cboProject

                .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            'Dim objLookup As New BusinessLogic.CommonFunctions

            'With cboOutputs

            '    .DataSource = objLookup.Lookup("tblOutput", "OutputID", "Description").Tables(0)
            '    .DataValueField = "OutputID"
            '    .DataTextField = "Description"
            '    .DataBind()

            '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '    .SelectedIndex = 0

            'End With

        End If

    End Sub

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        Dim sql As String = "SELECT DISTINCT dbo.tblObjectives.ObjectiveID, dbo.tblObjectives.Description " & _
                             " FROM  dbo.tblObjectives INNER JOIN  dbo.tblProjectObjectives ON dbo.tblObjectives.ObjectiveID = " & _
                             "dbo.tblProjectObjectives.ObjectiveID WHERE  (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)


        With cboObjectives

            .DataSource = ds
            .DataValueField = "ObjectiveID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub
    Private Sub LoadGrid()

        If cboOutputs.SelectedIndex > 0 Then

            Dim sql As String = "SELECT A.ActivityID, A.Description FROM tblOutput O inner join tblOutputActivities OA on OA.OutputID = O.OutputID "
            sql &= " inner join tblActivities A on OA.ActivityID = A.ActivityID where O.OutputID = " & cboOutputs.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
            Dim sql As String = "SELECT ActivityID, A.ActivityNo,A.Description As Activity FROM  "
            sql &= " tblActivities A "

            If chkShowSelectedOnly.Checked = True Then
                sql = sql & " WHERE A.ActivityID IN (SELECT ActivityID FROM tblOutputActivities WHERE OutputID = " & cboOutputs.SelectedValue & ")"
            End If

            With radOutputActivity

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                Session("OutputsActivities") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedActivityIDs() As String

        Dim ActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radOutputActivity.SelectedItems
            ActivityIDArray.Add(gridRow.Item("ActivityID").Text.ToString())
        Next

        Return String.Join(",", ActivityIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim Activity() As String = GetSelectedActivityIDs.Split(",")

        If Activity.Length > 0 Then

            For i As Long = 0 To Activity.Length - 1

                Dim objOutput As New BusinessLogic.OutputActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objOutput

                    .OutputID = cboOutputs.SelectedValue
                    .ActivityID = Activity(i)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub radOutputActivity_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutputActivity.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutputActivity.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objOutputActivity As New BusinessLogic.OutputActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objOutputActivity

                        .OutputID = cboOutputs.SelectedValue
                        .ActivityID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If

    End Sub

    Private Sub radOutputActivity_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radOutputActivity.ItemDataBound

        If cboOutputs.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                If ds.Tables(0).Select("ActivityID = " & gridItem("ActivityID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped To selected Output"
                    btnImage.Visible = True

                End If

            End If

        End If

    End Sub

    Private Sub radOutputActivity_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radOutputActivity.NeedDataSource

        If cboOutputs.SelectedIndex > 0 Then

            Dim sql As String = "Select A.ActivityID, A.Description FROM tblOutput O inner join tblOutputActivities OA On OA.OutputID = O.OutputID "
            sql &= " inner join tblActivities A On OA.ActivityID = A.ActivityID where O.OutputID = " & cboOutputs.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radOutputActivity.DataSource = Session("OutputsActivities")

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error While saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Private Sub cboOutputs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOutputs.SelectedIndexChanged

        LoadGrid()

    End Sub

    Protected Sub cboObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjectives.SelectedIndexChanged

        Dim sql As String = "Select       DISTINCT  dbo.tblOutput.OutputID, dbo.tblOutput.Description " & _
                            " FROM   dbo.tblOutput INNER JOIN  dbo.tblObjectiveOutputs On dbo.tblOutput.OutputID = " & _
                            " dbo.tblObjectiveOutputs.OutputID WHERE  (dbo.tblObjectiveOutputs.ObjectiveID = " & cboObjectives.SelectedValue & ") " & _
                            " ORDER BY dbo.tblOutput.Description "


        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With cboOutputs

            .DataSource = ds
            .DataValueField = "OutputID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged

        If cboOutputs.SelectedIndex > 0 Then

            LoadGrid()

        End If

    End Sub


End Class