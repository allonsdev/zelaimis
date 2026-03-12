Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class StrategicImplementationTrackerDetails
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

        If Not IsPostBack Then

            For ctr = 2020 To 2025
                cboYear.Items.Add(ctr)
            Next

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboStrategicObj

                .DataSource = objLookup.Lookup("luOrganizationalStratObjectives", "OrganizationalObjectiveID", "OrganizationalObjective").Tables(0)
                .DataValueField = "OrganizationalObjectiveID"
                .DataTextField = "OrganizationalObjective"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboStrategicObj

                .DataSource = objLookup.Lookup("luOrganizationalStratObjectives", "OrganizationalObjectiveID", "OrganizationalObjective").Tables(0)
                .DataValueField = "OrganizationalObjectiveID"
                .DataTextField = "OrganizationalObjective"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboKeyOutputPerformanceIndicator

                .DataSource = objLookup.Lookup("luOrganizationalStratKeyPerformanceIndicators", "StratKeyPerformanceIndicatorID", "StratKeyPerformanceIndicator").Tables(0)
                .DataValueField = "StratKeyPerformanceIndicatorID"
                .DataTextField = "StratKeyPerformanceIndicator"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            hfTrackerID.Value = 0
            If Not IsNothing(Request.QueryString("id")) Then
                Dim TrackerID As Integer = objUrlEncoder.Decrypt(Request.QueryString("id"))
                hfTrackerID.Value = TrackerID
                LoadTracker(TrackerID)
            End If

        End If
    End Sub
    Private Sub LoadTracker(ByVal TrackerID As Long)

        Dim sql As String = "SELECT * FROM tblStrategicImplementationTracker WHERE EntryID =" & TrackerID

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            Dim row As DataRow = ds.Tables(0).Rows(0)

            txtProgressUpdate.Text = row("ProgressUpdate").ToString()
            txtCommentsOnQuarterlyProgress.Text = row("commentsOnQuarterlyProgress").ToString()
            txtCommentsOnCummulativeProgress.Text = row("commentsOnCummulativeProgress").ToString()
            cboYear.SelectedValue = row("yYear").ToString()
            cboQuarter.SelectedValue = row("strQuarter").ToString()
            cboStrategicObj.SelectedValue = Convert.ToInt32(row("strategicObectiveID"))

            Dim qry As String = "SELECT   OrganizationalGoalAreaID,  OrganizationalGoalArea  FROM luOrganizationalStratGoalAreas  
                             WHERE   OrganizationalObjectiveID = " & Val(cboStrategicObj.SelectedValue)

            Dim ds1 As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With cboGoalFocusArea

                .DataSource = ds1
                .DataValueField = "OrganizationalGoalAreaID"
                .DataTextField = "OrganizationalGoalArea"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            qry = "SELECT   OrganizationalKeyExpectedResultID,  OrganizationalKeyExpectedResult  FROM    luOrganizationalStratKeyExpectedResults 
                             WHERE   OrganizationalObjectiveID = " & Val(cboStrategicObj.SelectedValue)

            ds1 = db.ExecuteDataSet(CommandType.Text, qry)

            With cboExpectedResults

                .DataSource = ds1
                .DataValueField = "OrganizationalKeyExpectedResultID"
                .DataTextField = "OrganizationalKeyExpectedResult"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With
            cboGoalFocusArea.SelectedValue = Convert.ToInt32(row("GoalFocusAreaID"))
            cboExpectedResults.SelectedValue = Convert.ToInt32(row("ExpectedResultID"))
            cboKeyOutputPerformanceIndicator.SelectedValue = Convert.ToInt32(row("KeyOutputIndictorID"))
            cboStatusOfActualOutputPerfForTheYear.SelectedValue = row("strStatus").ToString()

        End If

    End Sub
    Protected Sub cboStrategicObj_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStrategicObj.SelectedIndexChanged

        Dim qry As String = "SELECT   OrganizationalGoalAreaID,  OrganizationalGoalArea  FROM luOrganizationalStratGoalAreas  
                             WHERE   OrganizationalObjectiveID = " & Val(cboStrategicObj.SelectedValue)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboGoalFocusArea

            .DataSource = ds
            .DataValueField = "OrganizationalGoalAreaID"
            .DataTextField = "OrganizationalGoalArea"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With


        qry = "SELECT   OrganizationalKeyExpectedResultID,  OrganizationalKeyExpectedResult  FROM    luOrganizationalStratKeyExpectedResults 
                             WHERE   OrganizationalObjectiveID = " & Val(cboStrategicObj.SelectedValue)

        ds = db.ExecuteDataSet(CommandType.Text, qry)

        With cboExpectedResults

            .DataSource = ds
            .DataValueField = "OrganizationalKeyExpectedResultID"
            .DataTextField = "OrganizationalKeyExpectedResult"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub cmdAddNewActivity_Click(sender As Object, e As EventArgs) Handles cmdAddNewActivity.Click

        If validSave() = False Then Exit Sub

        Dim qry As String

        If hfTrackerID.Value <= 0 Then

            qry = "INSERT    tblStrategicImplementationTracker (	yYear , 	strQuarter ,	strategicObectiveID ,	GoalFocusAreaID ,
	ExpectedResultID ,	KeyOutputIndictorID ,	ProgressUpdate ,	commentsOnQuarterlyProgress ,	commentsOnCummulativeProgress ,	strStatus ,
	dateCaptured ,	capturedBy)      VALUES    (" & Val(cboYear.SelectedItem.Text) & " , '" & cboQuarter.SelectedItem.Text & "',
	" & cboStrategicObj.SelectedValue & " , " & cboGoalFocusArea.SelectedValue & " , " & cboExpectedResults.SelectedValue & " ,
	" & cboKeyOutputPerformanceIndicator.SelectedValue & " , '" & txtProgressUpdate.Text & "' , '" & txtCommentsOnQuarterlyProgress.Text & "' ,
	 '" & txtCommentsOnCummulativeProgress.Text & "' ,  '" & cboStatusOfActualOutputPerfForTheYear.SelectedItem.Text & "'	 , 	'" & Now & "' ,
	" & CookiesWrapper.thisUserID & ")"

        Else

            qry = "UPDATE tblStrategicImplementationTracker SET " &
                    "yYear = " & Val(cboYear.SelectedItem.Text) & ", " &
                    "strQuarter = '" & cboQuarter.SelectedItem.Text & "', " &
                    "strategicObectiveID = " & cboStrategicObj.SelectedValue & ", " &
                    "GoalFocusAreaID = " & cboGoalFocusArea.SelectedValue & ", " &
                    "ExpectedResultID = " & cboExpectedResults.SelectedValue & ", " &
                    "KeyOutputIndictorID = " & cboKeyOutputPerformanceIndicator.SelectedValue & ", " &
                    "ProgressUpdate = '" & txtProgressUpdate.Text & "', " &
                    "commentsOnQuarterlyProgress = '" & txtCommentsOnQuarterlyProgress.Text & "', " &
                    "commentsOnCummulativeProgress = '" & txtCommentsOnCummulativeProgress.Text & "', " &
                    "strStatus = '" & cboStatusOfActualOutputPerfForTheYear.SelectedItem.Text & "', " &
                    "dateCaptured = '" & Now & "', " &
                    "capturedBy = " & CookiesWrapper.thisUserID & " " &
                    "WHERE EntryID = " & hfTrackerID.Value

        End If



        Try

            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Strategic Implementation tracker entry successfully saved.", MessageTypeEnum.Information)

        Catch ex As Exception

            ShowMessage(ex.Message, MessageTypeEnum.Error)

        End Try

    End Sub

    Private Function validSave() As Boolean

        validSave = False

        If cboYear.SelectedValue = 0 Then
            ShowMessage("Invalid  Year. Please select a valid year.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboQuarter.Text = "" Then
            ShowMessage("Invalid  Quarter. Please select a valid Quarter.", MessageTypeEnum.Error)
            Exit Function
        ElseIf Val(cboStrategicObj.SelectedValue) = 0 Then
            ShowMessage("Invalid  Strategic Objective. Please select a valid Strategic Objective.", MessageTypeEnum.Error)
            Exit Function
        ElseIf Val(cboGoalFocusArea.SelectedValue) = 0 Then
            ShowMessage("Invalid  Goal Focus Area. Please select a valid Goal Focus Area.", MessageTypeEnum.Error)
            Exit Function
        ElseIf Val(cboExpectedResults.SelectedValue) = 0 Then
            ShowMessage("Invalid  Expected Result. Please select a valid Expected Result.", MessageTypeEnum.Error)
            Exit Function
        ElseIf Val(cboKeyOutputPerformanceIndicator.SelectedValue) = 0 Then
            ShowMessage("Invalid  Key Output Performance Indicator. Please select a valid Key Output Performance Indicator.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtProgressUpdate.Text = "" Then
            ShowMessage("Invalid  Progress Update. Please enter valid Progress Update.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboStatusOfActualOutputPerfForTheYear.Text = "" Then
            ShowMessage("Invalid  status of actual output perfomance. Please select valid status of actual output perfomance.", MessageTypeEnum.Error)
            Exit Function
        End If

        'txtCommentsOnQuarterlyProgress

        'txtCommentsOnCummulativeProgress

        validSave = True

    End Function


End Class