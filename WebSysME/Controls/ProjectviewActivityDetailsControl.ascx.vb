Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectviewActivityDetailsControl
    Inherits System.Web.UI.UserControl
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim objAppointmentFacilitators As New BusinessLogic.ActivityFacilitators(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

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
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions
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
                .SelectedIndex = 0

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
                ' .SelectedIndex = 0
                .SelectedValue = 254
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
                ' .SelectedIndex = 0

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
                ' .SelectedIndex = 0
                '.DataSource = objLookup.Lookup("tblOrganization", "OrganizationID", "Name").Tables(0)
                '.DataValueField = "OrganizationID"
                '.DataTextField = "Name"
                '.DataBind()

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

            If Not IsNothing(Request.QueryString("a_id")) Then

                LoadGeneralActivity(objUrlEncoder.Decrypt(Request.QueryString("a_id")))

            ElseIf Not IsNothing(CookiesWrapper.GeneralActivityID) And Val(CookiesWrapper.GeneralActivityID) > 0 Then
                LoadGeneralActivity(CookiesWrapper.GeneralActivityID)
                LoadGridFacilitators()
            End If

        End If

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
    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If validSave() = False Then Exit Sub

        Save()
    End Sub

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
    Public Function LoadGeneralActivity(ByVal GeneralActivityID As Long) As Boolean

        Try

            Dim objGeneralActivity As New Appointments(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objGeneralActivity

                If .Retrieve(GeneralActivityID) Then

                    txtGeneralActivityID.Text = .ID

                    'If cboProject.SelectedIndex > -1 Then .ProjectID = cboProject.SelectedValue
                    'If cboCountry.SelectedIndex > -1 Then .CountryID = cboCountry.SelectedValue
                    'If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue

                    If Not IsNothing(cboProject.Items.FindByValue(.ProjectID)) Then cboProject.SelectedValue = .ProjectID
                    If Not IsNothing(cboCountry.Items.FindByValue(.CountryID)) Then cboCountry.SelectedValue = .CountryID
                    If Not IsNothing(cboOrganization.Items.FindByValue(.OrganizationID)) Then cboOrganization.SelectedValue = .OrganizationID

                    loadProjectActivities()

                    Try
                        Dim sql As String = "SELECT dbo.tblActivities.ActivityType FROM dbo.tblActivities WHERE  dbo.tblActivities.ActivityID = " & .ActivityID

                        obj.ConnectionString = con

                        Dim ds As DataSet = obj.ExecuteDsQRY(sql)
                        cboActivityType.SelectedValue = ds.Tables(0).Rows(0)(0)
                    Catch ex As Exception

                    End Try

                    If Not IsNothing(cboDistrict.Items.FindByValue(.DistrictID)) Then cboDistrict.SelectedValue = .DistrictID

                    If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID
                    If Not IsNothing(cboActivityStatus.Items.FindByValue(.ActivityStatusID)) Then cboActivityStatus.SelectedValue = .ActivityStatusID
                    If Not IsNothing(cboStaff.Items.FindByValue(.UserID)) Then cboStaff.SelectedValue = .UserID
                    If Not .Start = "" Then radDate.SelectedDate = .Start
                    If Not .EndDate = "" Then radEnd.SelectedDate = .EndDate
                    txtDescription.Text = .Description
                    txtSubject.Text = .Subject
                    txtActivitySite.Text = .ActivitySite

                    ShowMessage("GeneralActivity loaded successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Failed to loadGeneralActivity...", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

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

                        LoadGridFacilitators()
                        LoadGeneralActivity(.ID)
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

    Protected Function GetSelectedStaffIDs() As String

        Dim StaffIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radGridFacilitators.SelectedItems
            StaffIDArray.Add(gridRow.Item("StaffID").Text.ToString())
        Next

        Return String.Join(",", StaffIDArray.ToArray())

    End Function
    Public Sub Clear()

        txtGeneralActivityID.Text = ""
        If Not IsNothing(cboActivity.Items.FindByValue("")) Then
            cboActivity.SelectedValue = ""
        ElseIf Not IsNothing(cboActivity.Items.FindByValue(0)) Then
            cboActivity.SelectedValue = 0
        Else
            cboActivity.SelectedIndex = -1
        End If
        cboActivityStatus.SelectedValue = Nothing
        cboDistrict.SelectedValue = Nothing
        cboStaff.SelectedValue = Nothing
        cboOrganization.SelectedValue = Nothing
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


    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        loadProjectActivities()

    End Sub
    Private Sub loadProjectActivities()

        Dim sql As String = "SELECT dbo.tblActivities.ActivityID, dbo.tblActivities.Description  FROM     dbo.tblOutputActivities INNER JOIN
                  dbo.tblActivities ON dbo.tblOutputActivities.ActivityID = dbo.tblActivities.ActivityID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                  WHERE  dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(sql)
        With cboActivity
            .DataSource = ds
            .DataValueField = "ActivityID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub radGridFacilitators_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radGridFacilitators.ItemDataBound
        If Not IsNothing(CookiesWrapper.GeneralActivityID) Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "SELECT FacilitatorID AS StaffID FROM dbo.tblAppointmentFacilitators WHERE AppointmentID =" & CookiesWrapper.GeneralActivityID

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("StaffID = " & gridItem("StaffID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped To selected Appointment"
                    btnImage.Visible = True

                End If

            End If

        End If
    End Sub

    Private Sub radGridFacilitators_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radGridFacilitators.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radGridFacilitators.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objActivityFacilitators As New BusinessLogic.ActivityFacilitators(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objActivityFacilitators

                        .AppointmentID = CookiesWrapper.GeneralActivityID
                        .FacilitatorID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGridFacilitators()

                            ShowMessage("entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/PVActivitiesTracking.aspx?id=" & Request.QueryString("id"))
    End Sub

    Protected Sub cboActivity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboActivity.SelectedIndexChanged

    End Sub

    Private Sub radGridFacilitators_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radGridFacilitators.NeedDataSource
        radGridFacilitators.DataSource = Session("Facilitors")
    End Sub
End Class