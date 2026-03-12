Imports BusinessLogic
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Partial Class ProjectObjectiveDetailsControl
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

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load

        If Not Page.IsPostBack Then

            On Error Resume Next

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
                cboProject.Enabled = False
            End If
            LoadGrid()
        End If

    End Sub

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
            '  Dim sql As String = "SELECT ObjectiveID, ObjectiveNo, Description FROM tblObjectives "

            Dim sql As String = "SELECT ObjectiveID, Description FROM tblObjectives "

            If Val(cboProject.SelectedValue) > 0 Then
                If chkShowSelectedOnly.Checked = True Then
                    sql = sql & " WHERE tblObjectives.ObjectiveID IN (SELECT ObjectiveID FROM tblProjectObjectives WHERE ProjectID = " & cboProject.SelectedValue & ")"
                End If
            Else
                ShowMessage("Please select the Project.", MessageTypeEnum.Error)
            End If

            With radProjectObjective

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                .DataSource = ds

                .DataBind()

                Session("ProjectObjectives") = .DataSource

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedObjectiveIDs() As String

        Dim ObjectiveIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radProjectObjective.SelectedItems
            ObjectiveIDArray.Add(gridRow.Item("ObjectiveID").Text.ToString())
        Next

        Return String.Join(",", ObjectiveIDArray.ToArray())

    End Function

    Private Function Map() As Boolean
        Try


            Dim Objective() As String = GetSelectedObjectiveIDs.Split(",")

            If Objective.Length > 0 Then

                For i As Long = 0 To Objective.Length - 1

                    Dim objProjectObjective As New BusinessLogic.ProjectObjective(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objProjectObjective

                        .ProjectID = cboProject.SelectedValue
                        .ObjectiveID = Objective(i)

                        If Not .Save Then

                            log.Error("Error saving...")
                            Return False

                        End If

                    End With

                Next

                Return True

            End If

            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Information)

        End If

    End Sub

    'Public Function LoadProjectObjective(ByVal ProjectObjectiveID As Long) As Boolean

    '    Try

    '        Dim objProjectObjective As New ProjectObjective(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

    '        With objProjectObjective

    '            If .Retrieve(ProjectObjectiveID) Then

    '                txtProjectObjectiveID.Text = .ProjectObjectiveID
    '                If Not IsNothing(cboProject.Items.FindByValue(.ProjectID)) Then cboProject.SelectedValue = .ProjectID

    '                ShowMessage("ProjectObjective loaded successfully...", MessageTypeEnum.Information)
    '                Return True

    '            Else

    '                ShowMessage("Failed to loadProjectObjective: & .ErrorMessage", MessageTypeEnum.Error)
    '                Return False

    '            End If

    '        End With

    '    Catch ex As Exception

    '        ShowMessage(ex, MessageTypeEnum.Error)
    '        Return False

    '    End Try

    'End Function

    'Public Function Save() As Boolean

    '    Try

    '        Dim objProjectObjective As New ProjectObjective(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

    '        With objProjectObjective

    '            .ProjectObjectiveID = IIf(IsNumeric(txtProjectObjectiveID.Text), txtProjectObjectiveID.Text, 0)
    '            If cboProject.SelectedIndex > -1 Then .ProjectID = cboProject.SelectedValue
    '            If cboObjective.SelectedIndex > -1 Then .ObjectiveID = cboObjective.SelectedValue

    '            If .Save Then

    '                'If Not IsNumeric(txtProjectObjectiveID.Text) OrElse Trim(txtProjectObjectiveID.Text) = 0 Then txtProjectObjectiveID.Text = .ProjectObjectiveID
    '                ShowMessage("Project Objective mapped successfully...", MessageTypeEnum.Information)

    '                Return True

    '            Else

    '                ShowMessage("Failed to save project objective", MessageTypeEnum.Error)
    '                Return False

    '            End If

    '        End With


    '    Catch ex As Exception

    '        ShowMessage(ex, MessageTypeEnum.Error)
    '        Return False

    '    End Try

    'End Function

    Public Sub Clear()

        txtProjectObjectiveID.Text = ""
        If Not IsNothing(cboProject.Items.FindByValue("")) Then
            cboProject.SelectedValue = ""
        ElseIf Not IsNothing(cboProject.Items.FindByValue(0)) Then
            cboProject.SelectedValue = 0
        Else
            cboProject.SelectedIndex = -1
        End If

    End Sub

    Private Sub radProjectObjective_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radProjectObjective.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectObjective.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objProjectObjective As New BusinessLogic.ProjectObjective(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objProjectObjective

                        .ProjectID = cboProject.SelectedValue
                        .ObjectiveID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If

    End Sub

    Private Sub radProjectObjective_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radProjectObjective.ItemDataBound

        If cboProject.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "select O.ObjectiveID, O.Description from tblObjectives O inner join tblProjectObjectives "
                sql &= " PO on O.ObjectiveID = PO.ObjectiveID inner join tblProjects P on P.Project = PO.ProjectID where P.Project = " & cboProject.SelectedValue

                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("ObjectiveID = " & gridItem("ObjectiveID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped to selected Project"
                    btnImage.Visible = True

                End If

            End If

        End If

    End Sub

    Private Sub radProjectObjective_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProjectObjective.NeedDataSource

        If cboProject.SelectedIndex > 0 Then

            Dim sql As String = "select O.ObjectiveID, O.Description from tblObjectives O inner join tblProjectObjectives "
            sql &= " PO on O.ObjectiveID = PO.ObjectiveID inner join tblProjects P on P.Project = PO.ProjectID where P.Project = " & cboProject.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        radProjectObjective.DataSource = Session("ProjectObjectives")

    End Sub

    Private Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        If cboProject.SelectedIndex > 0 Then

            Dim sql As String = "select O.ObjectiveID, O.Description from tblObjectives O inner join tblProjectObjectives "
            sql &= " PO on O.ObjectiveID = PO.ObjectiveID inner join tblProjects P on P.Project = PO.ProjectID where P.Project = " & cboProject.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

    Protected Sub cmdAddNewObjective_Click(sender As Object, e As EventArgs) Handles cmdAddNewObjective.Click

        If txtProjectObjective.Text = "" Then
            ShowMessage("Please enter the Objective, It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf ObjectiveExists = True Then
            ShowMessage("The save operation was aborted because the objective already exists.", MessageTypeEnum.Warning)
            Exit Sub
        Else
            Dim qry As String = "INSERT [tblObjectives] ([Description])  VALUES  ('" & txtProjectObjective.Text & "')"

            db.ExecuteNonQuery(CommandType.Text, qry)

            qry = "SELECT TOP 1 [ObjectiveID] FROM tblObjectives WHERE Description ='" & txtProjectObjective.Text & "' "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Dim ObjectiveID As Long = ds.Tables(0).Rows(0).Item("ObjectiveID")

                If Val(cboProject.SelectedValue) > 0 Then
                    If IsNumeric(ObjectiveID) And ObjectiveID > 0 Then
                        qry = "INSERT  tblProjectObjectives (ProjectID,ObjectiveID)  VALUES  (" & Val(cboProject.SelectedValue) & ", " & ObjectiveID & ")  "
                        db.ExecuteNonQuery(CommandType.Text, qry)
                        LoadGrid()
                    End If
                Else
                    ShowMessage("Please specify the Project first.", MessageTypeEnum.Error)
                End If
            Else
            End If
        End If
    End Sub

    Private Function ObjectiveExists() As Boolean

        Dim qry As String = "SELECT * FROM tblObjectives WHERE [Description] =  '" & txtProjectObjective.Text & "'"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Protected Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click

        txtProjectObjective.Text = ""

    End Sub


End Class

