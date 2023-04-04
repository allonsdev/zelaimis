
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class SchoolBasedProjectActivityDetails
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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
        If Not IsNothing(Request.QueryString("id")) Then
            If Not IsPostBack Then
                '  loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

                Dim userPrj As String = "SELECT DISTINCT dbo.tblProjects.Name, dbo.tblProjects.Project FROM  dbo.tblProjects INNER JOIN " & _
                    " dbo.tbl_StaffMemberProjects ON dbo.tblProjects.Project = dbo.tbl_StaffMemberProjects.projectId INNER JOIN " & _
                    " dbo.tblUsers ON dbo.tbl_StaffMemberProjects.UserId = dbo.tblUsers.userId " & _
                    " WHERE  (dbo.tblUsers.UserId = " & CookiesWrapper.thisUserID & ")"

                '         Dim userCountries As String = "SELECT dbo.lu_Countries.CountryID, dbo.lu_Countries.CountryName FROM dbo.tbl_StaffMemberCountries " & _
                '" INNER JOIN dbo.tbl_systemUsers ON dbo.tbl_StaffMemberCountries.UserId = dbo.tbl_systemUsers.userId INNER JOIN " & _
                '" dbo.lu_Countries ON dbo.tbl_StaffMemberCountries.CountryId = dbo.lu_Countries.CountryID " & _
                '" WHERE(dbo.tbl_systemUsers.ctr = " & CookiesWrapper.thisUserID & ")"

                userPrj = "SELECT DISTINCT dbo.tblProjects.Name, dbo.tblProjects.Project FROM  dbo.tblProjects"

                obj.loadComboBox(cboProject, userPrj, "Name", "Project")
                '   obj.loadComboBox(, userCountries, "CountryName", "CountryID")

                '  obj.loadComboBox(cboProject, "SELECT [Name], [Project] FROM [dbo].[tblProjects]", "Name", "Project")

                '     obj.loadComboBox(cboQualification, "SELECT SchoolStaffQualificationID, [Description] FROM luSchoolStaffQualifications ORDER BY [Description]", "Description", "SchoolStaffQualificationID")
                '  radList.DataSource = String.Empty
                '  radList.DataBind()

                cboProject.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                cboProject.SelectedIndex = 0

                Dim objLookup As New BusinessLogic.CommonFunctions

                With cboStaff

                    .DataSource = objLookup.Lookup("tblStaffMembers", "StaffID", "StaffFullName").Tables(0)
                    .DataValueField = "StaffID"
                    .DataTextField = "StaffFullName"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                userPrj = "SELECT  Name,OrganizationID FROM tblOrganization  WHERE OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

                With cboOrganization
                    obj.ConnectionString = con

                    Dim ds As DataSet = obj.ExecuteDsQRY(userPrj)

                    .DataSource = ds
                    .DataValueField = "OrganizationID"
                    .DataTextField = "Name"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

            End If
        End If
    End Sub


    Private Sub loadSchoolDetails(ByVal SchoolId As Long)

        Dim qry As String = "Select dbo.tblSchools.Name As School, dbo.tblProvinces.Name As Province, dbo.tblDistricts.Name As District, " &
                            " dbo.tblWards.Name As Ward, dbo.luSchoolTypes.Description As SchoolType FROM  dbo.tblSchools INNER JOIN " &
                            " dbo.luSchoolTypes On dbo.tblSchools.SchoolTypeID = dbo.luSchoolTypes.SchoolTypeID INNER JOIN " &
                            " dbo.tblWards On dbo.tblSchools.WardID = dbo.tblWards.WardID INNER JOIN dbo.tblDistricts On dbo.tblWards.DistrictID " &
                            " = dbo.tblDistricts.DistrictID INNER JOIN dbo.tblProvinces On dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID " &
                            " WHERE (dbo.tblSchools.SchoolID = " & SchoolId & ")"
        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtProvince.Text = ds.Tables(0).Rows(0).Item("Province")
                txtDistrict.Text = ds.Tables(0).Rows(0).Item("District")
                ' txtWard.Text = ds.Tables(0).Rows(0).Item("Ward")
                txtSchoolType.Text = ds.Tables(0).Rows(0).Item("SchoolType")
                txtSchoolName.Text = ds.Tables(0).Rows(0).Item("School")
                txtSchoolID.Text = SchoolId

                loadExistingSchoolActivities()

            End If
        Catch ex As Exception
            ShowMessage("Error While loading School details.", MessageTypeEnum.Error)
        End Try

        'If obj.ExecuteNonQRY(qry) = 1 Then
        '    ShowMessage("School Infrastructure details loaded successfully...", MessageTypeEnum.Information)
        'Else
        '    ShowMessage("Error While loading School Infrastructure details.", MessageTypeEnum.Error)
        'End If

    End Sub

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        Dim sql As String = "SELECT DISTINCT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " & _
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

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If txtSchoolID.Text = "" Then
            ShowMessage("The application could not establish the School Id.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim qry As String = "INSERT tblSchoolBasedActivityDetails(schoolId, projectId, activityLevel, activityId, staffId, startDate," & _
                            "endDate, activityStatus, comments) " & _
                            " VALUES(" & txtSchoolID.Text & "," & cboProject.SelectedValue & ",'" & cboLevel.Text & "'," & _
                             cboActivity.SelectedValue & "," & cboStaff.SelectedValue & ",'" & radDate.SelectedDate & "', '" & _
                             radEnd.SelectedDate & "', '" & cboActivityStatus.Text & "','" & txtDescription.Text & "')"

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("Activity details saved successfully.", MessageTypeEnum.Information)
            loadExistingSchoolActivities()
        Else
            ShowMessage("Error while saving school activity details.", MessageTypeEnum.Error)
        End If

    End Sub


    Private Sub loadExistingSchoolActivities()

        'CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.endDate, 10) AS EndDate

        Dim qry As String = "SELECT  dbo.tblSchoolBasedActivityDetails.entryId AS EntryId, dbo.tblProjects.Name AS Project," & _
                            " dbo.tblActivities.Description AS Activity, dbo.tblSchoolBasedActivityDetails.activityLevel AS ActivityLevel, " & _
                      "   dbo.tblStaffMembers.FirstName + ' ' + dbo.tblStaffMembers.Surname AS LeadStaffMember, CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.startDate, 10) " & _
                    " AS StartDate, CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.endDate, 10) AS EndDate, " & _
                    "     dbo.tblSchoolBasedActivityDetails.activityStatus AS ActivityStatus " & _
                    " FROM            dbo.tblSchoolBasedActivityDetails INNER JOIN " & _
                  "       dbo.tblProjects ON dbo.tblSchoolBasedActivityDetails.projectId = dbo.tblProjects.Project INNER JOIN " & _
                   "      dbo.tblActivities ON dbo.tblSchoolBasedActivityDetails.activityId = dbo.tblActivities.ActivityID INNER JOIN " & _
                  "       dbo.tblStaffMembers ON dbo.tblSchoolBasedActivityDetails.staffId = dbo.tblStaffMembers.StaffID " & _
                " WHERE (dbo.tblSchoolBasedActivityDetails.schoolId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")"

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            radSchoolListing.DataSource = ds
            radSchoolListing.DataBind()

            For Each gridRow As GridDataItem In radSchoolListing.Items
                If gridRow("ActivityStatus").Text = "Abandoned" Then
                    gridRow.BackColor = Drawing.Color.Red
                End If
            Next

        Catch ex As Exception
            ShowMessage("Error while loading school activity details.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub radSchoolListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSchoolListing.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radSchoolListing.Items(index)
            Dim ID As Long = item("EntryId").Text

            Select Case e.CommandName

                Case "View"

                    '       Response.Redirect("~/SchoolManagement.aspx?id=" & objUrlEncoder.Encrypt(Server.HtmlDecode(item("SchoolID").Text)))

                Case "Participants"

                    '  If IsNumeric(txtGeneralActivityID.Text) Then
                    'SchoolBasedActivityParticipants

                    Response.Redirect("~/SchoolBasedActivityParticipants.aspx?id=" & objUrlEncoder.Encrypt(ID))
                    '     End If
                    '        Response.Redirect("~/SchoolManagement.aspx?id=" & objUrlEncoder.Encrypt(Server.HtmlDecode(item("SchoolID").Text)))
                Case "Delete"

                    Dim qry As String = "DELETE FROM tblSchoolBasedActivityDetails WHERE EntryId =  " & Val(ID)

                    obj.ConnectionString = con
                    obj.ExecuteNonQRY(qry)

                    loadExistingSchoolActivities()
                Case "Files"
                    Response.Redirect("~/SchoolBasedActivityFiles.aspx?id=" & objUrlEncoder.Encrypt(ID))

            End Select

        End If

        'Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
        'Dim item As GridDataItem = radEnrolment.Items(index)

        'Dim ID As Long = item("entryNumber").Text

        'showEnrolmentDetailsForEdit(ID)

        'ElseIf e.CommandName = "Delete" Then

        'End If

    End Sub

    'Protected Sub lnkFiles_Click(sender As Object, e As EventArgs) Handles lnkFiles.Click
    '    Response.Redirect("~/Files.aspx")
    'End Sub

    'Protected Sub lnkDistributionPlan_Click(sender As Object, e As EventArgs) Handles lnkDistributionPlan.Click
    '    '  Response.Redirect("~/DistributionsPage.aspx")
    '    Response.Redirect("~/DistributionsPage.aspx?id=" & objUrlEncoder.Encrypt(1))
    'End Sub

    'Protected Sub lnkDistributionManifest_Click(sender As Object, e As EventArgs) Handles lnkDistributionManifest.Click
    '    Response.Redirect("~/DistributionManifest.aspx?id=" & objUrlEncoder.Encrypt(1))
    'End Sub

    Protected Sub radSchoolListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSchoolListing.NeedDataSource
        Dim qry As String = "SELECT  dbo.tblSchoolBasedActivityDetails.entryId AS EntryId, dbo.tblProjects.Name AS Project," & _
                          " dbo.tblActivities.Description AS Activity, dbo.tblSchoolBasedActivityDetails.activityLevel AS ActivityLevel, " & _
                    "   dbo.tblStaffMembers.FirstName + ' ' + dbo.tblStaffMembers.Surname AS LeadStaffMember, CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.startDate, 10) " & _
                  " AS StartDate, CONVERT(VARCHAR(10), dbo.tblSchoolBasedActivityDetails.endDate, 10) AS EndDate, " & _
                  "     dbo.tblSchoolBasedActivityDetails.activityStatus AS ActivityStatus " & _
                  " FROM            dbo.tblSchoolBasedActivityDetails INNER JOIN " & _
                "       dbo.tblProjects ON dbo.tblSchoolBasedActivityDetails.projectId = dbo.tblProjects.Project INNER JOIN " & _
                 "      dbo.tblActivities ON dbo.tblSchoolBasedActivityDetails.activityId = dbo.tblActivities.ActivityID INNER JOIN " & _
                "       dbo.tblStaffMembers ON dbo.tblSchoolBasedActivityDetails.staffId = dbo.tblStaffMembers.StaffID " & _
              " WHERE (dbo.tblSchoolBasedActivityDetails.schoolId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")"

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            radSchoolListing.DataSource = ds
            '  radSchoolListing.DataBind()

            For Each gridRow As GridDataItem In radSchoolListing.Items
                If gridRow("ActivityStatus").Text = "Abandoned" Then
                    gridRow.BackColor = Drawing.Color.Red
                End If
            Next

        Catch ex As Exception
            ShowMessage("Error while loading school activity details.", MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/SchoolManagement.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

End Class