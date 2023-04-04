Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class GroupActivityDetails
    Inherits System.Web.UI.Page

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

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

            Dim objLookup As New BusinessLogic.CommonFunctions
            Dim qry As String = ""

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


            qry = "SELECT  Name,OrganizationID FROM tblOrganization"  ' WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

            With cboOrganization
                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "OrganizationID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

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

            If Not IsNothing(Request.QueryString("id")) Then
                loadGroupDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadExistingGroupActivities()
            Else
                cmdSave.Enabled = False
            End If

        End If
    End Sub


    Private Sub loadGroupDetails(ByVal groupId As Long)

        Dim sql = "SELECT  dbo.luGroupTypes.Description AS GroupType, dbo.tblWards.Name AS Ward, dbo.tblDistricts.Name AS District, " & _
                  " dbo.tblGroups.GroupName, dbo.tblGroups.Description, dbo.tblGroups.GroupSize, dbo.tblGroups.GroupID " & _
                  " FROM  dbo.luGroupTypes INNER JOIN  dbo.tblDistricts INNER JOIN " & _
                  " dbo.tblWards ON dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " & _
                  " dbo.tblGroups ON dbo.tblWards.WardID = dbo.tblGroups.WardID ON dbo.luGroupTypes.GroupTypeID = " & _
                  " dbo.tblGroups.GroupTypeID   WHERE (dbo.tblGroups.GroupID = " & groupId & ") "

        Dim dst As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        If dst.Tables(0).Rows.Count > 0 Then
            With dst.Tables(0).Rows(0)
                txtGroupName.Text = .Item("GroupName")
                txtGroupType.Text = .Item("GroupType")
                txtDistrict.Text = .Item("District")
                txtWard.Text = .Item("Ward")
                txtGroupId.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))
            End With
        End If

    End Sub


    Private Sub loadProjectActivities()

        Dim sql As String = "SELECT  dbo.tblActivities.ActivityID, dbo.tblActivities.Description " & _
                           " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " & _
                           " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " & _
                           " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " & _
                           " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " & _
                           " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") ORDER BY dbo.tblActivities.Description "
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


    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        loadProjectActivities()
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If txtGroupId.Text = "" Then
            ShowMessage("Group ID could not be established.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim qry As String = "INSERT [tblGroupBasedActivityDetails] ([GroupId],[OrganizationId],[ProjectId], [ActivityLevel]," & _
                            " [ActivityId],[LeadStaffId],[startDate],[endDate],[ActivityStatus],[Comments]) " & _
                            " VALUES(" & txtGroupId.Text & ", " & cboOrganization.SelectedValue & ", " & cboProject.SelectedValue & ", " & _
                            " 'Group', " & cboActivity.SelectedValue & ", " & cboStaff.SelectedValue & "," & _
                            " '" & radStart.SelectedDate & "','" & radEnd.SelectedDate & "', '" & cboActivityStatus.Text & "', '" & txtDescription.Text & "')"

        obj.ConnectionString = con

        Try
            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Activity details saved successfully.", MessageTypeEnum.Information)
                loadExistingGroupActivities()
            Else
                ShowMessage("Error while saving school activity details.", MessageTypeEnum.Error)
            End If
        Catch
        End Try

    End Sub

    Private Sub loadExistingGroupActivities()

        'CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.endDate, 10) AS EndDate

        Dim qry As String = "SELECT DISTINCT A.entryId AS EntryId,    A.GroupId, A.OrganizationId, A.ProjectId, A.ActivityLevel, A.ActivityId, A.LeadStaffId, " & _
              " A.startDate, A.endDate, A.ActivityStatus, A.Comments, dbo.tblProjects.Name AS Project, dbo.tblStaffMembers.StaffFullName AS LeadStaff, " & _
              " dbo.tblOrganization.Name AS Organization, dbo.tblActivities.Description AS Activity FROM dbo.tblGroupBasedActivityDetails AS A INNER JOIN " & _
              " dbo.tblStaffMembers ON A.OrganizationId = dbo.tblStaffMembers.OrganizationID INNER JOIN dbo.tblProjects ON A.ProjectId = " & _
              " dbo.tblProjects.Project INNER JOIN dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN " & _
              "  dbo.tblActivities ON A.ActivityId = dbo.tblActivities.ActivityID WHERE (A.GroupId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "
        'INNER JOIN dbo.tblStaffMembers ON A.LeadStaffId = dbo.tblStaffMembers.StaffID


        qry = "SELECT  A.GroupId, A.OrganizationId, A.ProjectId, A.ActivityLevel, A.ActivityId, A.LeadStaffId, A.startDate, A.endDate, " & _
              " A.ActivityStatus, A.Comments, dbo.tblProjects.Name AS Project, dbo.tblStaffMembers.StaffFullName AS LeadStaffMember, " & _
              " dbo.tblOrganization.Name AS Organization, dbo.tblActivities.Description AS Activity FROM  dbo.tblGroupBasedActivityDetails AS A INNER JOIN " & _
              " dbo.tblProjects ON A.ProjectId = dbo.tblProjects.Project INNER JOIN  dbo.tblActivities ON A.ActivityId = dbo.tblActivities.ActivityID INNER JOIN " & _
              " dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN  dbo.tblStaffMembers ON A.LeadStaffId = dbo.tblStaffMembers.StaffID " & _
              " WHERE (A.GroupId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            radGroupActivities.DataSource = ds
            radGroupActivities.DataBind()

            For Each gridRow As GridDataItem In radGroupActivities.Items
                If gridRow("ActivityStatus").Text = "Abandoned" Then
                    gridRow.BackColor = Drawing.Color.Red
                End If
            Next

        Catch ex As Exception
            ShowMessage("Error while loading Group Activity Details.", MessageTypeEnum.Error)
        End Try

    End Sub
End Class