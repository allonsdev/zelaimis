Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.Drawing
Public Class PVActivitiesTracking

    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
    Dim objAppointmentFacilitators As New BusinessLogic.ActivityFacilitators(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Dim objLookup As New BusinessLogic.CommonFunctions

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageTypeEnum)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageTypeEnum)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

    End Sub

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadComboBoxes()

            If IsNothing(Request.QueryString("id")) Then
                LoadGrid()
            Else
                Dim projectId As Long = objUrlEncoder.Decrypt(Request.QueryString("id"))
                LoadGridByProject(projectId)
                LoadGridFacilitators()
            End If
        End If

    End Sub
    Private Sub LoadComboBoxes()

        Dim qry As String = ""

        With cboActivityType

            .DataSource = objLookup.Lookup("luActivityTypes", "ActivityTypeID", "Description").Tables(0)
            .DataValueField = "ActivityTypeID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        qry = "SELECT  Project , Name FROM tblProjects WHERE Project IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboProject

            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "Project"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedValue = objUrlEncoder.Decrypt(Request.QueryString("id"))

        End With

        qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries"

        With cboCountry
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "CountryID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedValue = 254
        End With

        Dim sql As String = "SELECT dbo.tblActivities.ActivityID, dbo.tblActivities.Description  FROM     dbo.tblOutputActivities INNER JOIN
                  dbo.tblActivities ON dbo.tblOutputActivities.ActivityID = dbo.tblActivities.ActivityID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                  WHERE  dbo.tblProjectObjectives.ProjectID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))

        obj.ConnectionString = con

        With cboActivity
            Dim ds As DataSet = obj.ExecuteDsQRY(sql)
            .DataSource = ds
            .DataValueField = "ActivityID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        qry = "SELECT TOP (100) PERCENT dbo.tblDistricts.DistrictID, dbo.tblDistricts.Name 
                   FROM     dbo.tblDistricts  ORDER BY dbo.tblDistricts.Name "

        With cboDistrict
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "DistrictID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))


        End With

        qry = "Select  Name, OrganizationID FROM tblOrganization  WHERE OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboOrganization
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "OrganizationID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))


        End With

        With cboStaff

            .DataSource = objLookup.Lookup("tblStaffMembers", "StaffID", "StaffFullName").Tables(0)
            .DataValueField = "StaffID"
            .DataTextField = "StaffFullName"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboActivityStatus

            .DataSource = objLookup.Lookup("luActivityStatus", "ActivityStatusID", "Description").Tables(0)
            .DataValueField = "ActivityStatusID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With
    End Sub
    Protected Function GetSelectedStaffIDs() As String

        Dim StaffIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radGridFacilitators.SelectedItems
            StaffIDArray.Add(gridRow.Item("StaffID").Text.ToString())
        Next

        Return String.Join(",", StaffIDArray.ToArray())

    End Function

    Public Function validSave() As Boolean

        If cboOrganization.Text = "" Then
            ShowMessage("Please enter the Organization, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf cboProject.Text = "" Then
            ShowMessage("Please enter the Project, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf cboDistrict.Text = "" Then
            ShowMessage("Please enter the District, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf cboActivity.Text = "" Then
            ShowMessage("Please enter the Activity, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf cboStaff.Text = "" Then
            ShowMessage("Please enter the Focal Point Person, the field cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf txtActivitySite.Text = "" Then
            ShowMessage("Please enter the Activity Site, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf radDate.IsEmpty Then
            ShowMessage("Please enter the Activity Start date, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf radEnd.IsEmpty Then
            ShowMessage("Please enter the Activity End date, it cannot be empty.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf radDate.SelectedDate > radEnd.SelectedDate Then
            ShowMessage("End date can not be set to a date that is before Start date.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
        ElseIf radDate.SelectedDate < radEnd.SelectedDate > 0 Then
            ShowMessage("The Activity End date cannot be earlier the start date.", MessageTypeEnum.Error)
            validSave = False
            Exit Function
            'If radFromDate.SelectedDate > radToDate.SelectedDate Then
        End If

        validSave = True

    End Function

    Public Function Save() As Boolean

        Try

            Dim objGeneralActivity As New Appointments(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objGeneralActivity

                .ID = IIf(IsNumeric(txtGeneralActivityID.Text), txtGeneralActivityID.Text, 0)

                If cboProject.SelectedIndex > -1 Then .ProjectID = cboProject.SelectedValue
                If cboCountry.SelectedIndex > -1 Then .CountryID = cboCountry.SelectedValue
                If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue
                If cboDistrict.SelectedIndex > -1 Then .DistrictID = cboDistrict.SelectedValue

                If cboActivity.SelectedIndex > -1 Then .ActivityID = cboActivity.SelectedValue
                If cboStaff.SelectedIndex > -1 Then .UserID = cboStaff.SelectedValue
                If radDate.SelectedDate.HasValue Then .Start = radDate.SelectedDate.Value.ToString("yyyy/MM/dd")
                If radEnd.SelectedDate.HasValue Then .EndDate = radEnd.SelectedDate.Value.ToString("yyyy/MM/dd")
                .Description = txtDescription.Text
                .Subject = txtSubject.Text
                .ActivitySite = txtActivitySite.Text
                .ActivityStatusID = cboActivityStatus.SelectedValue

                If .Save Then

                    If Not IsNumeric(txtGeneralActivityID.Text) OrElse Trim(txtGeneralActivityID.Text) = 0 Then txtGeneralActivityID.Text = .ID
                    If Map(.ID) Then

                        NewActivityClear()
                        Dim projectId As Long = objUrlEncoder.Decrypt(Request.QueryString("id"))
                        LoadGridByProject(projectId)
                        LoadGridFacilitators()
                        ShowMessage("GeneralActivity saved successfully...", MessageTypeEnum.Information)

                        Return True

                    End If
                Else

                    ShowMessage("Failed to save details...", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function
    Private Function Map(ByVal AppointmentID As Long) As Boolean

        Dim Staff() As String = GetSelectedStaffIDs.Split(",")

        If Staff.Length > 0 Then

            For i As Long = 0 To Staff.Length - 1

                Dim objAppointmentFacilitators As New BusinessLogic.ActivityFacilitators(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objAppointmentFacilitators

                    .AppointmentID = AppointmentID
                    .FacilitatorID = Staff(i)

                    If Not .Save Then

                        ShowMessage("Error saving...", MessageTypeEnum.Error)
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Public Sub Clear()

        txtGeneralActivityID.Text = ""
        'If Not IsNothing(cboActivity.Items.FindByValue("")) Then
        '    cboActivity.SelectedValue = ""
        'ElseIf Not IsNothing(cboActivity.Items.FindByValue(0)) Then
        '    cboActivity.SelectedValue = 0
        'Else
        '    cboActivity.SelectedIndex = -1
        'End If
        cboActivity.SelectedValue = Nothing
        cboActivityStatus.SelectedValue = Nothing
        cboDistrict.SelectedValue = Nothing
        cboStaff.SelectedValue = Nothing
        cboOrganization.SelectedValue = Nothing
        cboActivityType.SelectedValue = Nothing
        txtActivitySite.Text = Nothing
        radDate.Clear()
        radEnd.Clear()
        txtSubject.Text = ""
        txtDescription.Text = ""

    End Sub
    Public Sub NewActivityClear()
        Clear()
        cboProject.SelectedValue = objUrlEncoder.Decrypt(Request.QueryString("id"))
        cboProject.Enabled = False
    End Sub

    Private Sub LoadGridFacilitators()

        Dim sql As String = "SELECT        dbo.tblStaffMembers.StaffID, CONCAT(dbo.tblStaffMembers.FirstName, ' ', dbo.tblStaffMembers.Surname) AS Name, 
       dbo.tblOrganization.Name AS Organisation
FROM            dbo.tblOrganization RIGHT OUTER JOIN
                         dbo.tblStaffMembers ON dbo.tblOrganization.OrganizationID = dbo.tblStaffMembers.OrganizationID"

        With radGridFacilitators

            .DataSource = objAppointmentFacilitators.GetAppointmentFacilitators(sql).Tables(0)
            .DataBind()

            Session("Facilitors") = .DataSource

        End With
    End Sub
    Private Sub LoadGrid()

        Dim sql As String = "SELECT DISTINCT 
                         TOP (100) PERCENT A.ID, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description AS ActivityStatus, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator, dbo.tblDistricts.Name AS District, 
                         dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name AS Project, tblGeneralActivityAttendants_1.GeneralActivityID,
                             (SELECT        COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfParticipants
                               FROM            dbo.Appointments INNER JOIN
                                                         dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER JOIN
                                                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                                                         dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID
                               WHERE        (dbo.Appointments.ID = A.ID)) AS Participants, AT.ActivityType
FROM            dbo.luActivityStatus AS luActivityStatus_1 INNER JOIN
                         dbo.Appointments AS A INNER JOIN
                         dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON luActivityStatus_1.ActivityStatusID = A.ActivityStatusID INNER JOIN
                         dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER JOIN
                         dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
                         dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.tblOutputActivities ON A.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN
                         dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                         dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN
                         dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project LEFT OUTER JOIN
                         dbo.tblGeneralActivityAttendants AS tblGeneralActivityAttendants_1 ON A.ID = tblGeneralActivityAttendants_1.GeneralActivityID
GROUP BY A.ID, AT.Description, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description, dbo.tblStaffMembers.StaffFullName, dbo.tblDistricts.Name, dbo.tblOrganization.Name, dbo.tblProjects.Name, 
                         tblGeneralActivityAttendants_1.GeneralActivityID, AT.ActivityType
ORDER BY A.Start DESC"

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub

    Private Sub LoadGridByProject(ByVal ProjectID As Long)

        Dim sql As String = "SELECT DISTINCT 
                         TOP (100) PERCENT A.ID, AT.Description As Activity, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description As ActivityStatus, dbo.tblStaffMembers.StaffFullName As LeadStaffFacilitator, dbo.tblDistricts.Name As District, 
                         dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name As Project, tblGeneralActivityAttendants_1.GeneralActivityID,
                             (SELECT        COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfParticipants
                               From            dbo.Appointments INNER Join
                                                         dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER Join
                                                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER Join
                                                         dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID
                               Where        (dbo.Appointments.ID = A.ID)) As Participants,(Select        COUNT(dbo.tblAppointmentFacilitators.FacilitatorID) As NumOfFacilitators
                               From            dbo.Appointments INNER Join
                                                         dbo.tblAppointmentFacilitators ON dbo.Appointments.ID = dbo.tblAppointmentFacilitators.AppointmentID
                               Where        (dbo.Appointments.ID = A.ID))As Facilitators,  AT.ActivityType
From            dbo.luActivityStatus AS luActivityStatus_1 INNER Join
                         dbo.Appointments AS A INNER Join
                         dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON luActivityStatus_1.ActivityStatusID = A.ActivityStatusID INNER Join
                         dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER Join
                         dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER Join
                         dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER Join
                         dbo.tblOutputActivities ON A.ActivityID = dbo.tblOutputActivities.ActivityID INNER Join
                         dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER Join
                         dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER Join
                         dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER Join
                         dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project LEFT OUTER Join
                         dbo.tblAppointmentFacilitators ON A.ID = dbo.tblAppointmentFacilitators.AppointmentID LEFT OUTER Join
                         dbo.tblGeneralActivityAttendants AS tblGeneralActivityAttendants_1 ON A.ID = tblGeneralActivityAttendants_1.GeneralActivityID
Where        (A.ProjectId = " & ProjectID & ") And tblAppointmentFacilitators.AppointmentID = GeneralActivityID
Group By A.ID, AT.Description, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description, dbo.tblStaffMembers.StaffFullName, dbo.tblDistricts.Name, dbo.tblOrganization.Name, dbo.tblProjects.Name, 
                         tblGeneralActivityAttendants_1.GeneralActivityID, AT.ActivityType
Order By A.Start DESC"

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub
    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        pnlAddNew.Visible = True

    End Sub

    Private Sub loadActivitiesByDates()

        Dim ProjectID As Long = objUrlEncoder.Decrypt(Request.QueryString("id"))

        Dim sql As String = "SELECT DISTINCT 
                         TOP (100) PERCENT A.ID, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description AS ActivityStatus, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator, dbo.tblDistricts.Name AS District, 
                         dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name AS Project, tblGeneralActivityAttendants_1.GeneralActivityID,
                             (SELECT        COUNT(DISTINCT dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfParticipants
                               FROM            dbo.Appointments INNER JOIN
                                                         dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER JOIN
                                                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN
                                                         dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID
                               WHERE        (dbo.Appointments.ID = A.ID)) AS Participants, COUNT(dbo.tblAppointmentFacilitators.FacilitatorID) AS Facilitators, AT.ActivityType
FROM            dbo.luActivityStatus AS luActivityStatus_1 INNER JOIN
                         dbo.Appointments AS A INNER JOIN
                         dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON luActivityStatus_1.ActivityStatusID = A.ActivityStatusID INNER JOIN
                         dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER JOIN
                         dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
                         dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.tblOutputActivities ON A.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN
                         dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                         dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN
                         dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project LEFT OUTER JOIN
                         dbo.tblAppointmentFacilitators ON A.ID = dbo.tblAppointmentFacilitators.AppointmentID LEFT OUTER JOIN
                         dbo.tblGeneralActivityAttendants AS tblGeneralActivityAttendants_1 ON A.ID = tblGeneralActivityAttendants_1.GeneralActivityID
WHERE        (A.ProjectId = " & ProjectID & ") AND (A.Start > CONVERT(DATETIME, '" & radFromDate.SelectedDate.Value.ToString("yyyy-MM-dd") & "', 102)) AND (A.[End] < CONVERT(DATETIME, '" & radToDate.SelectedDate.Value.ToString("yyyy-MM-dd") & "', 102))
GROUP BY A.ID, AT.Description, A.ActivitySite, A.Start, A.[End], luActivityStatus_1.Description, dbo.tblStaffMembers.StaffFullName, dbo.tblDistricts.Name, dbo.tblOrganization.Name, dbo.tblProjects.Name, 
                         tblGeneralActivityAttendants_1.GeneralActivityID, AT.ActivityType
ORDER BY A.Start DESC"

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub

    Protected Sub cmdLoadActivitiesByDates_Click(sender As Object, e As EventArgs) Handles cmdLoadActivitiesByDates.Click

        If radFromDate.IsEmpty Then
            ShowMessage("Please specify the activity Start Date", MessageTypeEnum.Error)
            Exit Sub
        End If

        If radToDate.IsEmpty Then
            ShowMessage("Please specify the activity End Date", MessageTypeEnum.Error)
            Exit Sub
        End If

        ' Dim x As Integer = DateDiff(DateInterval.Day, radFromDate.SelectedDate, radToDate.SelectedDate)
        If radFromDate.SelectedDate > radToDate.SelectedDate Then
            ShowMessage("The Activity End Date cannot be smaller that the activity start date.", MessageTypeEnum.Error)
            Exit Sub
        End If

        loadActivitiesByDates()

    End Sub

    Private Sub radActivities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radActivities.ItemCommand

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            CookiesWrapper.GeneralActivityID = GeneralActivityID

            If IsNothing(Request.QueryString("id")) Then
                Response.Redirect("~/Activities?a_id=" & objUrlEncoder.Encrypt(GeneralActivityID))
            Else
                Response.Redirect("~/PVActivityDetails?id=" & Request.QueryString("id"))
            End If

        ElseIf e.CommandName = "Participants" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then
                Dim currentUrl As String = HttpContext.Current.Request.Url.AbsoluteUri.ToLower()

                If currentUrl.Contains("id") Then
                    CookiesWrapper.GeneralActivityID = GeneralActivityID
                    Response.Redirect("~/PVActivityParticipants.aspx?id=" & Request.QueryString("id"))

                Else
                    ' Response.Redirect("~/GeneralActivityAttendantsPage.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))
                    Response.Redirect("~/ProjectActivityParticipants.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))
                End If
            End If

        ElseIf e.CommandName = "FilesView" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then

                Response.Redirect("~/GeneralActivityFilesView.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))

            End If

        ElseIf e.CommandName = "Delete" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then
                Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                If objActivities.Delete(GeneralActivityID) Then
                    ShowMessage("Record deleted successully", MessageTypeEnum.Information)
                    LoadGrid()
                    Exit Sub
                Else
                    ShowMessage("Error while deleting record.", MessageTypeEnum.Error)
                    Exit Sub
                End If

            End If

        End If

    End Sub

    Protected Sub radActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radActivities.NeedDataSource

        radActivities.DataSource = Session("qActivities")

    End Sub

    Private Sub radGridFacilitators_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radGridFacilitators.NeedDataSource

        radGridFacilitators.DataSource = Session("Facilitors")

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        If validSave() = False Then Exit Sub

        Save()
    End Sub

    Private Sub radActivities_GroupsChanging(sender As Object, e As GridGroupsChangingEventArgs) Handles radActivities.GroupsChanging

    End Sub

    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click
        pnlAddNew.Visible = False
    End Sub

    Private Sub cboActivity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboActivity.SelectedIndexChanged
        Try
            Dim sql As String = "SELECT dbo.tblActivities.ActivityType FROM dbo.tblActivities WHERE  dbo.tblActivities.ActivityID = " & cboActivity.SelectedValue

            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(sql)
            cboActivityType.SelectedValue = ds.Tables(0).Rows(0)(0)
        Catch ex As Exception

        End Try

    End Sub
End Class