Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class ProjectActivitiesToImpactAreas
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet
    Private dst As DataSet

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


            With cboImpactArea

                .DataSource = objLookup.Lookup("luImpactAreas", "ImpactAreaID", "Description").Tables(0)
                .DataValueField = "ImpactAreaID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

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

    Protected Sub cboObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjectives.SelectedIndexChanged
       
        If cboObjectives.SelectedIndex > 0 Then

            Dim qry As String = "SELECT O.OutputID, O.Description FROM tblOutput O inner join tblObjectiveOutputs OO on OO.OutputID = O.OutputID "
            qry &= " inner join tblObjectives Ob on Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue


            qry = "SELECT DISTINCT  A.ActivityID, A.Description FROM  dbo.tblOutput AS O INNER JOIN " & _
                 " dbo.tblOutputActivities AS OA ON OA.OutputID = O.OutputID INNER JOIN dbo.tblActivities AS A ON OA.ActivityID = A.ActivityID INNER JOIN " & _
                 "  dbo.tblObjectiveOutputs AS OO ON O.OutputID = OO.OutputID INNER JOIN  dbo.tblObjectives AS OBJ ON OO.ObjectiveID = OBJ.ObjectiveID " & _
                 " INNER JOIN dbo.tblProjectObjectives AS PO ON OBJ.ObjectiveID = PO.ObjectiveID " & _
                 " WHERE  (PO.ProjectID = " & cboProject.SelectedValue & ") AND (PO.ObjectiveID = " & cboObjectives.SelectedValue & ") "

            ds = db.ExecuteDataSet(CommandType.Text, qry)

        End If

        loadActivities()

    End Sub

    Private Sub loadActivities()

        findMappedActitivies()

        LoadGrid()

    End Sub

    Private Sub findMappedActitivies()

        If Val(cboImpactArea.SelectedValue) > 0 And Val(cboProject.SelectedValue) > 0 And Val(cboObjectives.SelectedValue) > 0 Then
            'INSERT [tblImpactAreaProjectActivities] ([ImpactAreaID],[ProjectID],[ObjectiveID],[ActivityID])
            Dim qry As String = "SELECT [ActivityID] FROM [tblImpactAreaProjectActivities] WHERE [ImpactAreaID] = " & cboImpactArea.SelectedValue & _
                " AND [ProjectID] = " & cboProject.SelectedValue & " AND [ObjectiveID] = " & cboObjectives.SelectedValue

            dst = db.ExecuteDataSet(CommandType.Text, qry)

        End If

    End Sub
    Private Sub LoadGrid()

        If Val(cboObjectives.SelectedValue) = 0 Then Exit Sub

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radOutputs

                Dim qry As String = "SELECT DISTINCT A.ActivityID, A.Description FROM  dbo.tblOutput AS O INNER JOIN " & _
                 " dbo.tblOutputActivities AS OA ON OA.OutputID = O.OutputID INNER JOIN dbo.tblActivities AS A ON OA.ActivityID = A.ActivityID INNER JOIN " & _
                 "  dbo.tblObjectiveOutputs AS OO ON O.OutputID = OO.OutputID INNER JOIN  dbo.tblObjectives AS OBJ ON OO.ObjectiveID = OBJ.ObjectiveID " & _
                 " INNER JOIN dbo.tblProjectObjectives AS PO ON OBJ.ObjectiveID = PO.ObjectiveID " & _
                 " WHERE  (PO.ProjectID = " & cboProject.SelectedValue & ") AND (PO.ObjectiveID = " & cboObjectives.SelectedValue & ") "

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                Session("mProjectActivities") = ds

                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

    Protected Function GetSelectedActivityIDs() As String

        Dim ActivityIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radOutputs.SelectedItems
            ActivityIDArray.Add(gridRow.Item("ActivityID").Text.ToString())
        Next

        Return String.Join(",", ActivityIDArray.ToArray())

    End Function

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            findMappedActitivies()

            LoadGrid()

            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Private Sub radOutputs_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutputs.ItemCommand


        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutputs.Items(index)
            Dim activityId As Long = Val(item("ActivityID").Text)

            Select Case e.CommandName

                Case "Delete"
                    'INSERT [tblImpactAreaProjectActivities] ([ImpactAreaID],[ProjectID],[ObjectiveID],[ActivityID])
                    Try
                        Dim qry As String = "DELETE FROM tblImpactAreaProjectActivities WHERE  ImpactAreaID = " & cboImpactArea.SelectedValue & _
                             "  AND  ProjectID = " & cboProject.SelectedValue & "  AND ObjectiveID = " & cboObjectives.SelectedValue & _
                             " AND ActivityID =  " & activityId

                        db.ExecuteNonQuery(CommandType.Text, qry)

                        ShowMessage("Entry Deselected Successfully...", MessageTypeEnum.Information)

                        LoadGrid()

                        findMappedActitivies()

                    Catch ex As Exception

                    End Try

            End Select

        End If

    End Sub

    Private Sub radOutputs_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radOutputs.ItemDataBound

        If Val(cboImpactArea.SelectedIndex) > 0 And Val(cboObjectives.SelectedValue) > 0 And Val(cboProject.SelectedValue) > 0 Then

            Try

                If TypeOf e.Item Is GridDataItem Then

                    Dim gridItem As GridDataItem = e.Item

                    Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                    If dst.Tables(0).Select("ActivityID = " & gridItem("ActivityID").Text).Length > 0 Then

                        Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                        chkbx.Enabled = False
                        chkbx.ToolTip = "Already mapped to selected Output"
                        btnImage.Visible = True

                    End If

                End If

            Catch ex As Exception
            End Try

        End If
    End Sub

    Protected Sub cboProgrammeArea_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboImpactArea.SelectedIndexChanged

        If cboObjectives.SelectedIndex > 0 Then

            Dim qry As String = "SELECT O.OutputID, O.Description FROM tblOutput O inner join tblObjectiveOutputs OO on OO.OutputID = O.OutputID "
            qry &= " inner join tblObjectives Ob on Ob.ObjectiveID = OO.ObjectiveID where OO.ObjectiveID = " & cboObjectives.SelectedValue


            qry = "SELECT A.ActivityID, A.Description FROM  dbo.tblOutput AS O INNER JOIN " & _
                 " dbo.tblOutputActivities AS OA ON OA.OutputID = O.OutputID INNER JOIN dbo.tblActivities AS A ON OA.ActivityID = A.ActivityID INNER JOIN " & _
                 "  dbo.tblObjectiveOutputs AS OO ON O.OutputID = OO.OutputID INNER JOIN  dbo.tblObjectives AS OBJ ON OO.ObjectiveID = OBJ.ObjectiveID " & _
                 " INNER JOIN dbo.tblProjectObjectives AS PO ON OBJ.ObjectiveID = PO.ObjectiveID " & _
                 " WHERE  (PO.ProjectID = " & cboProject.SelectedValue & ") AND (PO.ObjectiveID = " & cboObjectives.SelectedValue & ") "

            ds = db.ExecuteDataSet(CommandType.Text, qry)

        End If

        ' LoadGrid()

        loadActivities()

    End Sub

    Private Function Map() As Boolean

        Dim Activity() As String = GetSelectedActivityIDs.Split(",")

        If Activity.Length > 0 Then
            Dim qry As String = ""
            For i As Long = 0 To Activity.Length - 1
                'INSERT [tblImpactAreaProjectActivities] ([ImpactAreaID],[ProjectID],[ObjectiveID],[ActivityID])
                Try
                    qry = "DELETE FROM tblImpactAreaProjectActivities WHERE  ImpactAreaID = " & cboImpactArea.SelectedValue & _
                        "  AND  ProjectID = " & cboProject.SelectedValue & "  AND ObjectiveID = " & cboObjectives.SelectedValue & _
                        " AND ActivityID =  " & Activity(i)

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    qry = "INSERT tblImpactAreaProjectActivities (ImpactAreaID,ProjectID, ObjectiveID,ActivityID)  VALUES " & _
                        "(" & cboImpactArea.SelectedValue & "," & cboProject.SelectedValue & ", " & cboObjectives.SelectedValue & _
                        ", " & Activity(i) & ")"


                    db.ExecuteNonQuery(CommandType.Text, qry)

                Catch ex As Exception
                    Return False
                End Try

            Next

        End If

        Return True

    End Function

    Protected Sub radOutputs_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radOutputs.NeedDataSource

        radOutputs.DataSource = Session("mProjectActivities")

        findMappedActitivies()

    End Sub

End Class