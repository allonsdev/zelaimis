Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class StrategicActivityToObjectiveMapping
    Inherits System.Web.UI.Page

    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Public ds As DataSet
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

            With cboStrategicObjectives

                .DataSource = objLookup.Lookup("luFACTStrategicObjectives", "StrategicObjectiveID", "StrategicObjective").Tables(0)
                .DataValueField = "StrategicObjectiveID"
                .DataTextField = "StrategicObjective"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            LoadGrid()

        End If

    End Sub

    Private Sub LoadGrid()

        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
            ' <SelectQuery>SELECT [StrategicActivityID], [StrategicActivity] FROM [luFACTStrategicActivities]</SelectQuery>
            With radStrategicActivities
                Dim qry As String = "SELECT StrategicActivityID, StrategicActivity FROM luFACTStrategicActivities "

                If chkShowSelectedOnly.Checked = True Then
                    qry = qry & " WHERE StrategicActivityID IN (SELECT   StrategicActivityID   FROM  tblStrategicObjectiveActivities  WHERE StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & " ) "
                End If

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                Session("StrategicActivities") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub
    Protected Function GetSelectedStrategicActivitiesIDs() As String

        Dim StrategicActivitiesArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radStrategicActivities.SelectedItems
            StrategicActivitiesArray.Add(gridRow.Item("StrategicActivityID").Text.ToString())
        Next

        Return String.Join(",", StrategicActivitiesArray.ToArray())

    End Function


    Private Function Map() As Boolean

        Dim StrategicActivities() As String = GetSelectedStrategicActivitiesIDs.Split(",")

        If StrategicActivities.Length > 0 Then

            For i As Long = 0 To StrategicActivities.Length - 1

                Dim qry As String = "DELETE FROM  tblStrategicObjectiveActivities  WHERE   StrategicObjectiveID = " & cboStrategicObjectives.SelectedValue & "  and  
                                     StrategicActivityID =" & StrategicActivities(i)

                db.ExecuteNonQuery(CommandType.Text, qry)

                qry = "INSERT  tblStrategicObjectiveActivities (StrategicObjectiveID,StrategicActivityID )    VALUES 
                         ( " & cboStrategicObjectives.SelectedValue & ", " & StrategicActivities(i) & ")       "

                db.ExecuteNonQuery(CommandType.Text, qry)

            Next

        End If

        Return True

    End Function

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()

            ShowMessage("Process succeeded...", MessageTypeEnum.Information)

        Else

            ShowMessage("Error during save...", MessageTypeEnum.Error)

        End If

    End Sub

    Private Sub radStrategicActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radStrategicActivities.ItemDataBound

        If cboStrategicObjectives.SelectedIndex > 0 Then

            'If TypeOf e.Item Is GridDataItem Then

            '    Dim gridItem As GridDataItem = e.Item

            '    If Not IsNothing(ds) AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Select("StrategicActivityID = " & gridItem("StrategicActivityID").Text).Length > 0 Then

            '        Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

            '        chkbx.Enabled = False
            '        chkbx.ToolTip = "Already mapped to selected"

            '    End If

            'End If


            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                If ds.Tables(0).Select("StrategicActivityID = " & gridItem("StrategicActivityID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped To selected Output"
                    btnImage.Visible = True

                End If

            End If

        End If

    End Sub

    Protected Sub cboStrategicObjectives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObjectives.SelectedIndexChanged

        LoadGrid()

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

    Private Sub radStrategicActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radStrategicActivities.NeedDataSource

        radStrategicActivities.DataSource = Session("StrategicActivities")

    End Sub
End Class