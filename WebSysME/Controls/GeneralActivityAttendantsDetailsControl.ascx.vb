Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Partial Class GeneralActivityAttendantsDetailsControl
    Inherits System.Web.UI.UserControl

    Dim ds As DataSet
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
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


    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            If Not IsNothing(Request.QueryString("id")) Then

                Dim objLookup As New BusinessLogic.CommonFunctions

                With cboActivity

                    .DataSource = objLookup.Lookup("Appointments", "ID", "Subject", , "ID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))).Tables(0)
                    .DataValueField = "ID"
                    .DataTextField = "Subject"
                    .DataBind()
                    cboActivity.Enabled = False
                End With

                With cboBeneficiaryType

                    .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                    .DataValueField = "BeneficiaryTypeID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                loadGeneralActivityDetails()

            End If

        End If

    End Sub

    Private Sub loadGeneralActivityDetails()

        Dim sql As String = "SELECT A.ID, 'Zimbabwe' AS CountryName, dbo.tblOrganization.Name AS Organization, dbo.tblProjects.Name AS Project,  dbo.tblProjects.Project AS ProjectID,  AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, A.ProjectId, 
                  A.CountryId, A.OrganizationId  From dbo.tblObjectiveOutcomes INNER Join  dbo.tblProjects INNER Join
                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER Join
                  dbo.tblOutcomeOutputs ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID INNER Join
                  dbo.luActivityStatus INNER Join   dbo.Appointments AS A INNER Join
                  dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID INNER Join
                  dbo.tblOutputActivities ON AT.ActivityID = dbo.tblOutputActivities.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER Join
                  dbo.luCountries ON A.CountryId = dbo.luCountries.CountryID INNER Join
                  dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID ON dbo.tblOutcomeOutputs.OutputID = dbo.tblOutputActivities.OutputID
                  WHERE  (A.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

        Try
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    ' txtCountry.Text = .Item("CountryName")
                    txtOrganization.Text = .Item("Organization")
                    txtProject.Text = .Item("Project")
                    txtActivitySite.Text = .Item("ActivitySite")
                    txtFromDate.Text = .Item("Start")
                    txtToDate.Text = .Item("End")
                    txtActivityStatus.Text = .Item("ActivityStatus")
                    txtProjectID.Text = .Item("ProjectID")
                End With
            End If
        Catch

        End Try


    End Sub


    Protected Function GetSelectedBeneficiaryIDs() As String

        Dim BeneficiaryIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radBeneficiaries.SelectedItems
            BeneficiaryIDArray.Add(gridRow.Item("ObjectID").Text.ToString())
        Next

        Return String.Join(",", BeneficiaryIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim Beneficiary() As String = GetSelectedBeneficiaryIDs.Split(",")

        If Beneficiary.Length > 0 Then

            For i As Long = 0 To Beneficiary.Length - 1

                Dim objAttendants As New BusinessLogic.GeneralActivityAttendants(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objAttendants

                    .AttendantTypeID = cboBeneficiaryType.SelectedValue
                    .GeneralActivityID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                    .AttendantID = Beneficiary(i)

                    saveProjectObject(Val(txtProjectID.Text), .AttendantTypeID, .AttendantID)

                    If Not .Save Then

                        log.Error("Error saving...")
                        Return False

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Private Sub saveProjectObject(ByVal projectID As Long, ByVal ObjectTypeID As Long, ByVal ObjectID As Long)

        Dim qry As String = "DELETE FROM tblProjectObjects WHERE ProjectID = " & projectID & " AND  ObjectID = " & ObjectID & " AND ObjectTypeID = 9 "

        db.ExecuteNonQuery(CommandType.Text, qry)

        qry = "INSERT tblProjectObjects (ProjectID,ObjectID,ObjectTypeID )   VALUES  (" & projectID & "," & ObjectID & ",9 )"

        db.ExecuteNonQuery(CommandType.Text, qry)

    End Sub
    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        Dim ctr As Long = 0

        For Each gridRow As Telerik.Web.UI.GridDataItem In radBeneficiaries.SelectedItems
            ctr = ctr + 1
        Next

        If ctr = 0 Then
            ShowMessage("No New Benefciary attendancy has been marked.!", MessageTypeEnum.Error)
            Exit Sub
        End If

        If Map() Then

            Dim sql As String = "Select * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " And AttendantTypeID =" & cboBeneficiaryType.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

            LoadGrid()
            ShowMessage("Attendants saved successfully...", MessageTypeEnum.Information)

        Else

            ShowMessage("Failed To save attendants...", MessageTypeEnum.Error)

        End If

    End Sub

    Private Sub LoadGrid()

        Dim sql As String = DertemineBeneficiaryTypeSQL(cboBeneficiaryType.SelectedItem.Text)

        '  Session("tBeneficiaries") = Nothing

        If sql <> "" Then

            With radBeneficiaries

                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                .DataBind()

                Session("tBeneficiaries") = .DataSource

            End With

        End If

    End Sub

    Public Function DertemineBeneficiaryTypeSQL(ByVal Type As String) As String

        Dim sql As String = ""

        Select Case Type

            Case "Community"
                '  sql = "Select CommunityID As ObjectID, Name, Description FROM tblCommunities"
                sql = "Select        TOP (100) PERCENT dbo.tblCommunities.CommunityID As ObjectID, dbo.tblDistricts.Name As District," & _
                      " dbo.tblWards.Name As Ward, dbo.tblCommunities.Name As CommunityName, dbo.tblCommunities.Description " & _
                      " FROM            dbo.tblCommunities INNER JOIN  dbo.tblWards On dbo.tblCommunities.WardID = dbo.tblWards.WardID INNER JOIN " & _
                      "   dbo.tblDistricts On dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID ORDER BY District, Ward, CommunityName"
            Case "Group"
                'sql = "Select  dbo.tblGroups.GroupID As ObjectID, dbo.tblGroups.GroupName, dbo.luGroupTypes.Description As GroupType " & _
                '      " FROM dbo.luGroupTypes INNER JOIN  dbo.tblGroups On dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID "

                sql = "Select TOP (100) PERCENT dbo.tblGroups.GroupID As ObjectID, dbo.tblDistricts.Name As District, dbo.luGroupTypes.Description " & _
                      " As GroupType, dbo.tblGroups.GroupName FROM  dbo.luGroupTypes INNER JOIN " & _
                      "   dbo.tblGroups On dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID INNER JOIN " & _
                      "   dbo.tblWards On dbo.tblGroups.WardID = dbo.tblWards.WardID INNER JOIN " & _
                      "   dbo.tblDistricts On dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID " & _
                      " ORDER BY District, dbo.tblGroups.GroupName "

            Case "Group Members"

                sql = "Select  TOP (100) PERCENT dbo.luGroupTypes.Description As GroupType, dbo.tblGroups.GroupName, " & _
                      " dbo.tblBeneficiaries.BeneficiaryID As ObjectID, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " & _
                      " dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.NationlIDNo FROM            dbo.tblGroups INNER JOIN " & _
                      " dbo.tblGroupComitteeAttendants On dbo.tblGroups.GroupID = dbo.tblGroupComitteeAttendants.GroupID INNER JOIN " & _
                      " dbo.tblBeneficiaries On dbo.tblGroupComitteeAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN " & _
                      " dbo.luGroupTypes On dbo.tblGroups.GroupTypeID = dbo.luGroupTypes.GroupTypeID "

                sql = "Select  dbo.tblBeneficiaries.BeneficiaryID As ObjectID, dbo.luGroupTypes.Description As GroupType, dbo.tblGroups.GroupName, " &
                      " dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
                      " dbo.tblBeneficiaries.NationlIDNo FROM    dbo.tblBeneficiaries INNER JOIN " &
                      " dbo.tblHouseholdGroups On dbo.tblBeneficiaries.BeneficiaryID = dbo.tblHouseholdGroups.HouseholdID INNER JOIN " &
                      " dbo.tblGroups On dbo.tblHouseholdGroups.GroupID = dbo.tblGroups.GroupID INNER JOIN " &
                      " dbo.luGroupTypes On dbo.tblGroups.GroupTypeID = dbo.luGroupTypes.GroupTypeID "


                sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.luGroupTypes.Description AS GroupType, dbo.tblGroups.GroupName, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, 
                  dbo.tblBeneficiaries.NationlIDNo   FROM     dbo.luGroupTypes INNER JOIN
                  dbo.tblGroups ON dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID INNER JOIN
                  dbo.tblBeneficiaryGroup ON dbo.tblGroups.GroupID = dbo.tblBeneficiaryGroup.GroupID INNER JOIN
                  dbo.tblBeneficiaries ON dbo.tblBeneficiaryGroup.BeneficiaryID = dbo.tblBeneficiaries.BeneficiaryID"

            Case "Organization"
                ' sql = "Select OrganizationID As ObjectID, Name FROM tblOrganization"

                sql = "Select  TOP (100) PERCENT dbo.tblOrganization.OrganizationID As ObjectID, dbo.tblOrganization.Name As OrgnaizationName, " & _
                      " dbo.luOrganizationTypes.Description As OrganizationType FROM   dbo.tblOrganization INNER JOIN " & _
                      "   dbo.luOrganizationTypes On dbo.tblOrganization.OrganizationTypeID = dbo.luOrganizationTypes.OrganizationTypeID " & _
                      " ORDER BY OrgnaizationName, OrganizationType "

            Case "School"
                '  sql = "Select SchoolID As ObjectID, Name FROM tblSchools"
                sql = "Select   TOP (100) PERCENT dbo.tblSchools.SchoolID As ObjectID, dbo.tblDistricts.Name As District, " & _
                      " dbo.luSchoolTypes.Description As SchoolType, dbo.tblSchools.Name As SchoolName FROM    dbo.luSchoolTypes INNER JOIN " & _
                      "   dbo.tblSchools INNER JOIN   dbo.tblDistricts INNER JOIN  dbo.tblWards On dbo.tblDistricts.DistrictID = " & _
                      " dbo.tblWards.DistrictID On dbo.tblSchools.WardID = dbo.tblWards.WardID On dbo.luSchoolTypes.SchoolTypeID = " & _
                      " dbo.tblSchools.SchoolTypeID ORDER BY District, SchoolType, SchoolName "

            Case "HealthCenter"
                '  sql = "Select HealthCenterID As ObjectID, Name, Description FROM tblHealthCenters"
                sql = "Select        TOP (100) PERCENT dbo.tblHealthCenters.HealthCenterID As ObjectID, dbo.tblDistricts.Name As District," & _
                      " dbo.tblHealthCenters.Name As HealthCentre, dbo.luHealthCenterTypes.Description As HealthCentreType, " & _
                      " dbo.tblHealthCenters.Description FROM  dbo.tblDistricts INNER JOIN " & _
                      " dbo.tblWards On dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " & _
                      "  dbo.tblHealthCenters On dbo.tblWards.WardID = dbo.tblHealthCenters.WardID INNER JOIN " & _
                      " dbo.luHealthCenterTypes On dbo.tblHealthCenters.HealthCenterTypeID = dbo.luHealthCenterTypes.HealthCenterTypeID " & _
                      "  ORDER BY District, HealthCentre "

            Case "Household"
                sql = "Select BeneficiaryID As ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries WHERE Suffix = 1"

            Case "Individual"
                sql = "SELECT BeneficiaryID as ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries"


                sql = "SELECT TOP 10 dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, " &
                      " dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, ISNULL(tblBeneficiaries.FirstName, '') + ' ' + ISNULL(tblBeneficiaries.Surname,'') As Name " &
                      " , [Sex], [NationlIDNo]  FROM     dbo.tblBeneficiaries INNER JOIN  dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID INNER JOIN " &
                      " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID " &
                      " ORDER BY District, Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "

                If chkShowSelectedOnly.Checked = True Then

                    sql = "SELECT TOP 10 District, Ward, ObjectID, Name, NationlIDNo  FROM   " &
                        "(SELECT TOP (100) PERCENT dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, B.BeneficiaryID AS ObjectID, " &
                        "ISNULL(B.FirstName, '') + ' ' + ISNULL(B.Surname, '') AS Name, B.Sex, B.NationlIDNo  FROM      dbo.tblBeneficiaries AS B INNER JOIN " &
                        " dbo.tblWards ON B.wardID = dbo.tblWards.WardID INNER JOIN  dbo.tblDistricts ON dbo.tblWards.DistrictID = " &
                        " dbo.tblDistricts.DistrictID INNER JOIN dbo.tblGeneralActivityAttendants ON B.BeneficiaryID = " &
                        " dbo.tblGeneralActivityAttendants.AttendantID  WHERE   (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2)) AS AA " &
                        " ORDER BY District, Ward, Name "

                End If

            Case "Tertiary Institution Students"
                sql = "Select tblBeneficiaries.BeneficiaryID As ObjectID, dbo.tblTertiaryInstitution.Name As Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " & _
                        " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
                        " ORDER BY Institution, Name"

            Case "School Students"
                sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " & _
                       " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID ORDER BY School, Name "


                'Case "Tertiary Institution Students"
                '    sql = "SELECT tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblTertiaryInstitution.Name AS Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " & _
                '            " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
                '            " ORDER BY Institution, Name"
                'Case "School Students"
                '    sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " & _
                '           " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID ORDER BY School, Name "
            Case "School Staff Members"

                sql = "SELECT dbo.tblSchoolStaff.NationalIDNo AS ObjectID, dbo.tblSchoolStaff.FirstName, dbo.tblSchoolStaff.Surname, " & _
                        " dbo.tblSchoolStaff.Sex, dbo.tblSchools.Name AS SchoolName FROM            dbo.tblSchools INNER JOIN " & _
                        " dbo.tblSchoolStaff ON dbo.tblSchools.SchoolID = dbo.tblSchoolStaff.SchoolID "
            '   " WHERE        (dbo.tblSchools.SchoolID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

            Case "Stakeholder Organizations"

                sql = "SELECT  dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS Organization, dbo.luOrganizationTypes.Description" &
                      " AS OrganizationType FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                      " dbo.luOrganizationTypes.OrganizationTypeID "

                If chkShowSelectedOnly.Checked = True Then
                    sql = "SELECT DISTINCT dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS Organization, dbo.luOrganizationTypes.Description " &
                        " AS OrganizationType FROM     dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                        " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN   dbo.tblGeneralActivityAttendants ON dbo.tblOrganization.OrganizationID = " &
                        " dbo.tblGeneralActivityAttendants.AttendantID WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2009) ORDER BY dbo.tblOrganization.Name "

                End If

            Case "Stakeholder Organization Staff"
                sql = "Select  dbo.tblStaffMembers.StaffID As ObjectID, dbo.tblStaffMembers.FirstName, dbo.tblStaffMembers.Surname, dbo.tblStaffMembers.Sex," &
                      " dbo.tblStaffMembers.ContactNo, dbo.luOrganizationTypes.Description As OrganizationType, dbo.tblOrganization.Name As Organization " &
                      " FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes On dbo.tblOrganization.OrganizationTypeID = " &
                      " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN dbo.tblStaffMembers On dbo.tblOrganization.OrganizationID = " &
                      " dbo.tblStaffMembers.OrganizationID "

                If chkShowSelectedOnly.Checked = True Then

                    sql = "SELECT TOP (100) PERCENT dbo.tblStaffMembers.StaffID AS ObjectID, dbo.tblStaffMembers.FirstName, " &
                        " dbo.tblStaffMembers.Surname, dbo.tblStaffMembers.Sex, dbo.tblStaffMembers.ContactNo, " &
                        " dbo.luOrganizationTypes.Description AS OrganizationType, dbo.tblOrganization.Name AS Organization " &
                        " FROM     dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                        " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN " &
                        "  dbo.tblStaffMembers ON dbo.tblOrganization.OrganizationID = dbo.tblStaffMembers.OrganizationID INNER JOIN " &
                        "  dbo.tblGeneralActivityAttendants ON dbo.tblStaffMembers.StaffID = dbo.tblGeneralActivityAttendants.AttendantID " &
                        " WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2010) " &
                        " ORDER BY dbo.tblStaffMembers.FirstName, dbo.tblStaffMembers.Surname "

                End If
                'Case "Group Members"

        End Select

        Return sql

    End Function

    Private Sub radBeneficiaries_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radBeneficiaries.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radBeneficiaries.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim objAttendants As New BusinessLogic.GeneralActivityAttendants(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With objAttendants

                        .GeneralActivityID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                        .AttendantID = Server.HtmlDecode(e.CommandArgument)

                        If .DeleteEntries() Then

                            LoadGrid()
                            ShowMessage("Record deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If


    End Sub

    Private Sub radBeneficiaries_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radBeneficiaries.ItemDataBound



        Try
            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)


                Dim sql As String = "SELECT * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue & " AND AttendantID = " & gridItem("ObjectID").Text

                Dim dst As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                If dst.Tables(0).Rows.Count > 0 Then
                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.Checked = True
                    chkbx.ToolTip = "Already selected..."
                    btnImage.Visible = True
                End If

                'ds = db.ExecuteDataSet(CommandType.Text, sql)
                'If Not IsNothing(ds) AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 AndAlso ds.Tables(0).Select("AttendantID = " & gridItem("ObjectID").Text).Length > 0 Then

                '    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                '    chkbx.Enabled = False
                '    chkbx.Checked = True
                '    chkbx.ToolTip = "Already selected..."
                '    btnImage.Visible = True

                'End If
            End If

        Catch ex As Exception

        End Try


    End Sub

    Private Sub radBeneficiaries_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radBeneficiaries.NeedDataSource

        If cboBeneficiaryType.SelectedValue = "" Then Exit Sub

        Dim sql As String = "Select * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " And AttendantTypeID =" & cboBeneficiaryType.SelectedValue

        ds = db.ExecuteDataSet(CommandType.Text, sql)


        radBeneficiaries.DataSource = Session("tBeneficiaries")



        '  radBeneficiaries.DataSource = ds

        '  LoadGrid()

    End Sub

    Private Sub cboBeneficiaryType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboBeneficiaryType.SelectedIndexChanged

        Dim sql As String = "Select * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " And AttendantTypeID =" & cboBeneficiaryType.SelectedValue

        ds = db.ExecuteDataSet(CommandType.Text, sql)

        LoadGrid()

    End Sub

    Private Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/GeneralActivityPage.aspx?id=" & Request.QueryString("id"))

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

End Class

