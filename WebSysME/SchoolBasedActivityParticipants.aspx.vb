Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class SchoolBasedActivityParticipants
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Dim ds As DataSet
    ' Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)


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

                Dim objLookup As New BusinessLogic.CommonFunctions
                '  loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                getSchoolActivityDetails()

                With cboBeneficiaryType

                    .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                    .DataValueField = "BeneficiaryTypeID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                With cboCommodity

                    .DataSource = objLookup.Lookup("luCommodities", "CommodityID", "Description").Tables(0)
                    .DataValueField = "CommodityID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                With cboUnit

                    .DataSource = objLookup.Lookup("luCommodityUnits", "CommodityUnitID", "Description").Tables(0)
                    .DataValueField = "CommodityUnitID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With
            End If
        End If

    End Sub

    Private Sub loadSchoolDetails(ByVal SchoolActivityId As Long)

        Dim qry As String = "SELECT  dbo.tblSchools.Name AS School, dbo.tblSchools.SchoolId, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District," & _
                            " dbo.tblWards.Name AS Ward, dbo.luSchoolTypes.Description AS SchoolType, " & _
                            " dbo.tblSchoolBasedActivityDetails.entryId FROM   dbo.tblSchools INNER JOIN " & _
                            " dbo.luSchoolTypes ON dbo.tblSchools.SchoolTypeID = dbo.luSchoolTypes.SchoolTypeID INNER JOIN " & _
                            " dbo.tblWards ON dbo.tblSchools.WardID = dbo.tblWards.WardID INNER JOIN " & _
                            " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN " & _
                            " dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID INNER JOIN " & _
                            " dbo.tblSchoolBasedActivityDetails ON dbo.tblSchools.SchoolID = dbo.tblSchoolBasedActivityDetails.schoolId " & _
                            " WHERE(dbo.tblSchoolBasedActivityDetails.entryId = " & SchoolActivityId & ") "

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtProvince.Text = ds.Tables(0).Rows(0).Item("Province")
                txtDistrict.Text = ds.Tables(0).Rows(0).Item("District")
                ' txtWard.Text = ds.Tables(0).Rows(0).Item("Ward")
                txtSchoolType.Text = ds.Tables(0).Rows(0).Item("SchoolType")
                txtSchoolName.Text = ds.Tables(0).Rows(0).Item("School")
                txtSchoolActivityId.Text = SchoolActivityId
                txtSchoolId.Text = ds.Tables(0).Rows(0).Item("SchoolId")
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


                    Dim qry As String = "INSERT tblSchoolActivityAttendants (SchoolActivityID,AttendantTypeID,AttendantID  )" & _
                        "VALUES (" & objUrlEncoder.Decrypt(Request.QueryString("id")) & "," & cboBeneficiaryType.SelectedValue & "," & Beneficiary(i) & ")"

                    obj.ConnectionString = con

                    obj.ExecuteNonQRY(qry)
                    '                       "[tblSchoolActivityAttendants]([SchoolActivityAttendantID] [int] IDENTITY(1,1) NOT NULL,"
                    '[SchoolActivityID] [int] NOT NULL,
                    '[AttendantTypeID] [int] NULL,
                    '[AttendantID] [int] NULL,"

                    'If Not .Save Then

                    '    log.Error("Error saving...")
                    '    Return False

                    'End If

                End With

            Next

        End If

        Return True

    End Function

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click


        Dim qry As String = "INSERT [tblSchoolActivityCommodities] ([SchoolActivityID],commodityId,commodityUnitId,[AttendantTypeID],Quantity )" & _
                        "  VALUES(" & objUrlEncoder.Decrypt(Request.QueryString("id")) & _
                        ", " & cboCommodity.SelectedValue & ", " & cboUnit.SelectedValue & ", " & cboBeneficiaryType.SelectedValue & ", " & Val(txtQuantity.Text) & ")"

        obj.ConnectionString = con

        obj.ExecuteNonQRY(qry)

        Dim ctr As Long = 0
        For Each gridRow As Telerik.Web.UI.GridDataItem In radBeneficiaries.SelectedItems
            ctr = ctr + 1
        Next

        If ctr = 0 Then
            ShowMessage("No new beneficiary attendancy/recipients has been marked.!", MessageTypeEnum.Error)
            Exit Sub
        End If


        If Map() Then

            '   Dim sql As String = "SELECT * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue
            Dim sql As String = "SELECT * FROM tblSchoolActivityAttendants WHERE SchoolActivityAttendantID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)

            LoadGrid()
            ShowMessage("Attendants/Recipients saved successfully...", MessageTypeEnum.Information)

        Else

            ShowMessage("Failed to save attendants...", MessageTypeEnum.Error)

        End If



    End Sub

    Private Sub LoadGrid()

        Dim sql As String = DertemineBeneficiaryTypeSQL(cboBeneficiaryType.SelectedItem.Text)
        ' ViewState("tBeneficiaries") = Nothing

        If sql <> "" Then

            With radBeneficiaries

                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                .DataBind()

                '  ViewState("tBeneficiaries") = .DataSource

            End With

        End If

    End Sub

    Public Function DertemineBeneficiaryTypeSQL(ByVal Type As String) As String

        Dim sql As String = ""

        Select Case Type

            Case "Community"
                sql = "SELECT dbo.tblCommunities.CommunityID AS ObjectID, dbo.tblCommunities.Name AS CommunityName," & _
                      " dbo.tblCommunities.Description FROM   dbo.tblCommunities INNER JOIN " & _
                      " dbo.tblWards ON dbo.tblCommunities.WardID = dbo.tblWards.WardID INNER JOIN " & _
                      " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN " & _
                      " dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID " & _
                      " WHERE dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") ORDER BY CommunityName "

            Case "Group"
                sql = "SELECT GroupID As ObjectID, GroupName, Description FROM tblGroups"
                sql = "SELECT  dbo.tblGroups.GroupID AS ObjectID, dbo.tblGroups.GroupName, dbo.luGroupTypes.Description AS GroupType, " & _
                       " dbo.tblGroups.Description FROM  dbo.tblGroups INNER JOIN dbo.luGroupTypes ON dbo.tblGroups.GroupTypeID = " & _
                       " dbo.luGroupTypes.GroupTypeID INNER JOIN dbo.tblWards ON dbo.tblGroups.WardID = dbo.tblWards.WardID INNER JOIN " & _
                       " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN " & _
                       "  dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID " & _
                       " WHERE dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

            Case "Organization"
                sql = "SELECT OrganizationID As ObjectID, Name FROM tblOrganization"

            Case "School"
                sql = "SELECT SchoolID As ObjectID, Name FROM tblSchools"

            Case "HealthCenter"
                sql = "SELECT HealthCenterID as ObjectID, Name, Description FROM tblHealthCenters"

            Case "Household"
                sql = "SELECT BeneficiaryID as ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries WHERE Suffix = 1"

            Case "Individual"
                sql = "SELECT BeneficiaryID as ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries"

            Case "Tertiary Institution Students"
                sql = "SELECT tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblTertiaryInstitution.Name AS Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " & _
                        " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
                        " ORDER BY Institution, Name"

            Case "School Students"
                sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " & _
                       " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID WHERE dbo.tblSchools.SchoolID =" & Val(txtSchoolId.Text) & " ORDER BY School, Name "
                'Case "Group"
                '    sql = "SELECT  dbo.tblGroups.GroupID AS ObjectID, dbo.tblGroups.GroupName, dbo.luGroupTypes.Description AS GroupType " & _
                '          " FROM dbo.luGroupTypes INNER JOIN  dbo.tblGroups ON dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID "

            Case "Tertiary Institution Students"
                sql = "SELECT tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblTertiaryInstitution.Name AS Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " & _
                        " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
                        " ORDER BY Institution, Name"
                'Case "School Students"
                '    sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " & _
                '           " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID ORDER BY School, Name "
            Case "School Staff Members"
                sql = "SELECT dbo.tblSchoolStaff.NationalIDNo AS ObjectID, dbo.tblSchoolStaff.FirstName, dbo.tblSchoolStaff.Surname, " & _
                        " dbo.tblSchoolStaff.Sex, dbo.tblSchools.Name AS SchoolName FROM            dbo.tblSchools INNER JOIN " & _
                        " dbo.tblSchoolStaff ON dbo.tblSchools.SchoolID = dbo.tblSchoolStaff.SchoolID  WHERE dbo.tblSchools.SchoolID= " & Val(txtSchoolId.Text)                '   " WHERE        (dbo.tblSchools.SchoolID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

            Case "Stakeholder Organizations"
                sql = "SELECT  dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS Organization, dbo.luOrganizationTypes.Description" & _
                      " AS OrganizationType FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " & _
                      " dbo.luOrganizationTypes.OrganizationTypeID "

            Case "Stakeholder Organization Staff"
                sql = "SELECT  dbo.tblStaffMembers.StaffID AS ObjectID, dbo.tblStaffMembers.FirstName, dbo.tblStaffMembers.Surname, dbo.tblStaffMembers.Sex," & _
                      " dbo.tblStaffMembers.ContactNo, dbo.luOrganizationTypes.Description AS OrganizationType, dbo.tblOrganization.Name AS Organization " & _
                      " FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " & _
                      " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN dbo.tblStaffMembers ON dbo.tblOrganization.OrganizationID = " & _
                      " dbo.tblStaffMembers.OrganizationID "
        End Select

        Return sql

    End Function

    Private Sub getSchoolActivityDetails()

        Dim qry As String = "SELECT  dbo.tblProjects.Name, dbo.tblActivities.Description, dbo.tblSchoolBasedActivityDetails.startDate, " & _
            " dbo.tblSchoolBasedActivityDetails.endDate, dbo.tblSchoolBasedActivityDetails.activityStatus, " & _
            " dbo.tblSchoolBasedActivityDetails.entryId FROM  dbo.tblSchoolBasedActivityDetails INNER JOIN " & _
            " dbo.tblProjects ON dbo.tblSchoolBasedActivityDetails.projectId = dbo.tblProjects.Project INNER JOIN " & _
            " dbo.tblActivities ON dbo.tblSchoolBasedActivityDetails.activityId = dbo.tblActivities.ActivityID " & _
            " WHERE(dbo.tblSchoolBasedActivityDetails.entryId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")"

        obj.ConnectionString = con

        Dim dst As DataSet = obj.ExecuteDsQRY(qry)

        If dst.Tables(0).Rows.Count > 0 Then
            With dst.Tables(0).Rows(0)
                txtProject.Text = .Item("Name")
                txtActivity.Text = .Item("Description")
                txtDate.Text = .Item("startDate")
            End With
        Else

        End If



    End Sub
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
                            ShowMessage("Entry deselected successfully...", MessageTypeEnum.Information)

                        End If

                    End With

            End Select

        End If


    End Sub

    Private Sub radBeneficiaries_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radBeneficiaries.ItemDataBound

        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            If Not IsNothing(ds) AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 AndAlso ds.Tables(0).Select("AttendantID = " & gridItem("ObjectID").Text).Length > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Enabled = False
                chkbx.Checked = True
                chkbx.ToolTip = "Already selected..."
                btnImage.Visible = True

            End If

        End If

    End Sub

    Private Sub radBeneficiaries_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radBeneficiaries.NeedDataSource
        On Error Resume Next
        ' radBeneficiaries.DataSource = DirectCast(ViewState("tBeneficiaries"), DataTable)

    End Sub

    Private Sub cboBeneficiaryType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboBeneficiaryType.SelectedIndexChanged

        Try
            '   Dim sql As String = "SELECT * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue
            Dim sql As String = "SELECT * FROM tblSchoolActivityAttendants WHERE SchoolActivityID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue

            ds = db.ExecuteDataSet(CommandType.Text, sql)
            LoadGrid()

            sql = " select commodityId, commodityUnitId, Quantity FROM [tblSchoolActivityCommodities] WHERE [SchoolActivityID] = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & _
                  " AND [AttendantTypeID] = " & cboBeneficiaryType.SelectedValue

            obj.ConnectionString = con

            Dim dst As DataSet = obj.ExecuteDsQRY(sql)

            If dst.Tables(0).Rows.Count > 0 Then
                With dst.Tables(0).Rows(0)
                    cboCommodity.SelectedValue = .Item("commodityId")
                    cboUnit.SelectedValue = .Item("commodityUnitId")
                    txtQuantity.Text = .Item("Quantity")
                End With
            Else
                cboCommodity.ClearSelection()
                cboUnit.ClearSelection()
                txtQuantity.Text = ""
            End If
        Catch ex As Exception
            ShowMessage("An error occurred. Please reload the page!", MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/SchoolBasedProjectActivityDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolId.Text))

    End Sub


End Class