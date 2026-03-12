Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class PVOutcomes
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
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

            If Not IsNothing(Request.QueryString("id")) Then
                cboProject.SelectedValue = Val(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadProjectObjectives()
                cboProject.Enabled = False
            End If
            LoadGrid()
        End If

    End Sub

    Private Sub loadProjectObjectives()

        Dim sql As String = "Select DISTINCT dbo.tblObjectives.ObjectiveID, dbo.tblObjectives.Description " &
                             " FROM  dbo.tblObjectives INNER JOIN  dbo.tblProjectObjectives On dbo.tblObjectives.ObjectiveID = " &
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

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
            Dim qry As String = "SELECT OutcomeID, Description FROM tblOutcomes "

            If chkShowSelectedOnly.Checked = True Then
                If Val(cboObjectives.SelectedValue) = 0 Then
                    ShowMessage("Invalid Project Objective selected.", MessageTypeEnum.Error)
                    Exit Sub
                Else
                    qry = qry & " WHERE OutcomeID In ( Select O.OutcomeID FROM tblOutcomes O inner join tblObjectiveOutcomes OO On OO.OutcomeID = O.OutcomeID " &
                   " inner join tblObjectives Ob On Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue & ")"
                End If
            End If


            With radOutcomes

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
            OutcomeIDArray.Add(gridRow.Item("OutcomeID").Text.ToString())
        Next

        Return String.Join(",", OutcomeIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim Outputs() As String = GetSelectedOutcomeIDs.Split(",")

        If Outputs.Length > 0 Then

            For i As Long = 0 To Outputs.Length - 1

                Dim objObjectiveOutcomes As New BusinessLogic.ObjectiveOutcomes(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjectiveOutcomes

                    .ObjectiveID = cboObjectives.SelectedValue
                    .OutcomeID = Outputs(i)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub radOutputs_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutcomes.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutcomes.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objObjectiveOutcome As New BusinessLogic.ObjectiveOutcomes(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objObjectiveOutcome

                        .ObjectiveID = cboObjectives.SelectedValue
                        .OutcomeID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If

    End Sub

    Private Sub radOutputs_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radOutcomes.ItemDataBound

        If cboObjectives.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "Select O.OutcomeID, O.Description FROM tblOutcomes O inner join tblObjectiveOutcomes OO On OO.OutcomeID = O.OutcomeID "
                sql &= " inner join tblObjectives Ob On Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("OutcomeID = " & gridItem("OutcomeID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped To selected Objective"
                    btnImage.Visible = True

                End If

            End If

        End If

    End Sub

    Private Sub radOutputs_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radOutcomes.NeedDataSource

        If cboObjectives.SelectedIndex > 0 Then

            Dim sql As String = "Select O.OutcomeID, O.Description FROM tblOutcomes O inner join tblObjectiveOutcomes OO On OO.OutcomeID = O.OutcomeID "
            sql &= " inner join tblObjectives Ob On Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radOutcomes.DataSource = Session("mOutcomes")

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error While saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Private Sub cboObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjectives.SelectedIndexChanged

        If cboObjectives.SelectedIndex > 0 Then

            Dim sql As String = "Select O.OutcomeID, O.Description FROM tblOutcomes O inner join tblObjectiveOutcomes OO On OO.OutcomeID = O.OutcomeID "
            sql &= " inner join tblObjectives Ob On Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()

    End Sub

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        loadProjectObjectives()



    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

    Protected Sub cmdAddNewObjective_Click(sender As Object, e As EventArgs) Handles cmdAddNewObjective.Click

        If txtOutcome.Text = "" Then
            ShowMessage("Please enter the Outcome, It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf OutcomeExists() = True Then
            ShowMessage("The save operation was aborted because the Outcome already exists.", MessageTypeEnum.Warning)
            Exit Sub
        Else

            Dim qry As String = "INSERT [tblOutcomes] ([Description])  VALUES  ('" & txtOutcome.Text & "')"

            db.ExecuteNonQuery(CommandType.Text, qry)

            qry = "SELECT TOP 1 [OutcomeID] FROM tblOutcomes WHERE Description ='" & txtOutcome.Text & "' "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim OutcomeID As Long = ds.Tables(0).Rows(0).Item("OutcomeID")

                If IsNumeric(OutcomeID) And OutcomeID > 0 Then
                    qry = "INSERT  [tblObjectiveOutcomes] (ObjectiveID,OutcomeID)  VALUES  (" & cboObjectives.SelectedValue & ", " & OutcomeID & ")  "
                    db.ExecuteNonQuery(CommandType.Text, qry)
                    LoadGrid()
                End If
            Else

            End If

        End If

    End Sub

    Private Function OutcomeExists() As Boolean

        Dim qry As String = "SELECT * FROM tblOutcomes WHERE [Description] =  '" & txtOutcome.Text & "'"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click
        txtOutcome.Text = ""
    End Sub
End Class