Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class StrategicImplementationTracker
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

            loadGrid()

        End If

    End Sub

    Private Sub loadGrid()

        Dim qry As String = "SELECT SIT.EntryID, SIT.yYear, SIT.strQuarter, dbo.luOrganizationalStratObjectives.OrganizationalObjective, dbo.luOrganizationalStratKeyExpectedResults.OrganizationalKeyExpectedResult, 
                  dbo.luOrganizationalStratGoalAreas.OrganizationalGoalArea, dbo.luOrganizationalStratKeyPerformanceIndicators.StratKeyPerformanceIndicator, SIT.ProgressUpdate, SIT.commentsOnQuarterlyProgress, 
                  SIT.commentsOnCummulativeProgress, SIT.strStatus     FROM     dbo.tblStrategicImplementationTracker AS SIT INNER JOIN
                  dbo.luOrganizationalStratObjectives ON SIT.strategicObectiveID = dbo.luOrganizationalStratObjectives.OrganizationalObjectiveID INNER JOIN
                  dbo.luOrganizationalStratKeyPerformanceIndicators ON SIT.KeyOutputIndictorID = dbo.luOrganizationalStratKeyPerformanceIndicators.StratKeyPerformanceIndicatorID INNER JOIN
                  dbo.luOrganizationalStratKeyExpectedResults ON SIT.ExpectedResultID = dbo.luOrganizationalStratKeyExpectedResults.OrganizationalKeyExpectedResultID INNER JOIN
                  dbo.luOrganizationalStratGoalAreas ON SIT.GoalFocusAreaID = dbo.luOrganizationalStratGoalAreas.OrganizationalGoalAreaID"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With radStrategicImplementationTracker

            .DataSource = ds
            .DataBind()

        End With

    End Sub

    Protected Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click

        Response.Redirect("~/StrategicImplementationTrackerDetails.aspx")

    End Sub

    Private Sub radStrategicImplementationTracker_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radStrategicImplementationTracker.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radStrategicImplementationTracker.Items(index)

            Dim EntryID As Long = Server.HtmlDecode(item("EntryID").Text)

            Select Case e.CommandName

                Case "Edit"

                    Response.Redirect("~/StrategicImplementationTrackerDetails.aspx?id=" & objUrlEncoder.Encrypt(EntryID))

                Case "Delete"

                    Try
                        Dim sql As String = "DELETE FROM dbo.tblStrategicImplementationTracker WHERE [EntryID] = " & EntryID

                        db.ExecuteNonQuery(CommandType.Text, sql)
                        loadGrid()
                        ShowMessage("Tracker deleted successfully...", MessageTypeEnum.Information)
                    Catch ex As Exception
                        ShowMessage("Error while trying to delete tracker...", MessageTypeEnum.Error)
                    End Try
            End Select
        End If
    End Sub
End Class