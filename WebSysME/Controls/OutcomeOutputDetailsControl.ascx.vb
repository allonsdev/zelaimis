Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Public Class OutcomeOutputDetailsControl
    Inherits System.Web.UI.UserControl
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
            With cboProjects

                .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then
                cboProjects.SelectedValue = Val(objUrlEncoder.Decrypt(Request.QueryString("id")))
                cboProjects.Enabled = False

                loadProjectObjectives()

            End If

        End If

    End Sub

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radOutputs

                Dim sql As String = ""

                If chkShowSelectedOnly.Checked = True Then
                    sql = "SELECT O.OutputID, O.Description FROM tblOutputs O inner join tblOutcomeOutputs OO on OO.OutputID = O.OutputID "
                    sql &= " inner join tblOutcomes Ob on Ob.OutcomeID = OO.OutcomeID where OO.OutcomeID = " & cboOutcomes.SelectedValue
                Else
                    sql = "SELECT OutputId, Description FROM tblOutputs"
                End If

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                Session("mOutputs") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedOutputIDs() As String

        Dim OutputIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radOutputs.SelectedItems
            OutputIDArray.Add(gridRow.Item("OutputID").Text.ToString())
        Next

        Return String.Join(",", OutputIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim Outputs() As String = GetSelectedOutputIDs.Split(",")

        If Outputs.Length > 0 Then

            For i As Long = 0 To Outputs.Length - 1

                Dim objOutcomeOutputs As New BusinessLogic.OutcomeOutputs(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objOutcomeOutputs

                    .OutcomeID = cboOutcomes.SelectedValue
                    .OutputID = Outputs(i)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub radOutputs_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutputs.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutputs.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry As String = "DELETE FROM tblOutcomeOutputs WHERE OutcomeID = " & cboOutcomes.SelectedValue & "  AND  OutputID = " & Server.HtmlDecode(e.CommandArgument)

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    LoadGrid()

                    ShowMessage("Entry deselected successfully...", MessageTypeEnum.Information)

            End Select

        End If

    End Sub

    Private Sub radOutputs_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radOutputs.ItemDataBound

        If cboOutcomes.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "SELECT O.OutputID, O.Description FROM tblOutputs O inner join tblOutcomeOutputs OO on OO.OutputID = O.OutputID "
                sql &= " inner join tblOutcomes Ob on Ob.OutcomeID = OO.OutcomeID where OO.OutcomeID = " & cboOutcomes.SelectedValue

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("OutputID = " & gridItem("OutputID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped to selected Outcome"
                    btnImage.Visible = True

                End If

            End If

        End If



      

    End Sub

    Private Sub radOutputs_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radOutputs.NeedDataSource

        If cboOutcomes.SelectedIndex > 0 Then

            Dim sql As String = "SELECT O.OutputID, O.Description FROM tblOutputs O inner join tblOutcomeOutputs OO on OO.OutputID = O.OutputID "
            sql &= " inner join tblOutcomes Ob on Ob.OutcomeID = OO.OutcomeID where OO.OutcomeID = " & cboOutcomes.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radOutputs.DataSource = Session("mOutputs")

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Private Sub cboOutcomes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOutcomes.SelectedIndexChanged

        If cboOutcomes.SelectedIndex > 0 Then

            Dim sql As String = "SELECT O.OutputID, O.Description FROM tblOutputs O inner join tblOutcomeOutputs OO on OO.OutputID = O.OutputID "
            sql &= " inner join tblOutcomes Ob on Ob.OutcomeID = OO.OutcomeID where OO.OutcomeID = " & cboOutcomes.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()
       
    End Sub

    Protected Sub cboProjects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProjects.SelectedIndexChanged

        loadProjectObjectives()

    End Sub

    Private Sub loadProjectObjectives()

        Dim qry As String = "SELECT DISTINCT dbo.tblObjectives.ObjectiveID, dbo.tblObjectives.Description FROM     dbo.tblProjectObjectives INNER JOIN " &
             " dbo.tblObjectives ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectives.ObjectiveID " &
             " WHERE  (dbo.tblProjectObjectives.ProjectID =  " & cboProjects.SelectedValue & " )   "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboObjectives
            .DataSource = ds
            .DataValueField = "ObjectiveID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0
        End With

    End Sub
    Protected Sub cboObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjectives.SelectedIndexChanged

        Dim qry As String = "SELECT DISTINCT O.OutcomeID, O.Description FROM dbo.tblObjectiveOutcomes INNER JOIN " &
              " dbo.tblOutcomes AS O ON dbo.tblObjectiveOutcomes.OutcomeID = O.OutcomeID WHERE  (dbo.tblObjectiveOutcomes.ObjectiveID = " & cboObjectives.SelectedValue & ") "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboOutcomes
            .DataSource = ds
            .DataValueField = "OutcomeID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0
        End With
    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged

        If Val(cboOutcomes.SelectedValue) = 0 Then Exit Sub

        LoadGrid()

    End Sub

    Protected Sub cmdAddNewObjective_Click(sender As Object, e As EventArgs) Handles cmdAddNewObjective.Click

        If txtOutput.Text = "" Then
            ShowMessage("Please enter the Output, It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf OutputExists() = True Then
            ShowMessage("The save operation was aborted because the Output already exists.", MessageTypeEnum.Warning)
            Exit Sub
        Else

            Dim qry As String = "INSERT [tblOutputs] ([Description])  VALUES  ('" & txtOutput.Text & "')"

            db.ExecuteNonQuery(CommandType.Text, qry)

            qry = "SELECT TOP 1 [OutputID] FROM tblOutputs WHERE Description ='" & txtOutput.Text & "' "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim OutputID As Long = ds.Tables(0).Rows(0).Item("OutputID")

                If IsNumeric(OutputID) And OutputID > 0 Then
                    qry = "INSERT  [tblOutcomeOutputs] (OutcomeID,OutputID)  VALUES  (" & cboOutcomes.SelectedValue & ", " & OutputID & ")  "
                    db.ExecuteNonQuery(CommandType.Text, qry)
                    LoadGrid()
                End If
            Else

            End If

        End If

    End Sub

    Private Function OutputExists() As Boolean

        Dim qry As String = "SELECT * FROM tblOutputs WHERE [Description] =  '" & txtOutput.Text & "'"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function


End Class