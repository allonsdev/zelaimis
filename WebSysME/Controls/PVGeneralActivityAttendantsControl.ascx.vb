Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class PVGeneralActivityAttendantsControl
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

            If Not IsNothing(CookiesWrapper.GeneralActivityID) Then

                Dim objLookup As New BusinessLogic.CommonFunctions

                With cboBeneficiaryType

                    .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                    .DataValueField = "BeneficiaryTypeID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

            End If

        End If

    End Sub

    Protected Function GetSelectedBeneficiaryIDs() As String

        Dim BeneficiaryIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radBeneficiaries.SelectedItems
            BeneficiaryIDArray.Add(gridRow.Item("ObjectID").Text.ToString())
        Next

        Return String.Join(",", BeneficiaryIDArray.ToArray())

    End Function
    Private Sub saveProjectObject(ByVal projectID As Long, ByVal ObjectTypeID As Long, ByVal ObjectID As Long)

        Dim qry As String = "DELETE FROM tblProjectObjects WHERE ProjectID = " & projectID & " AND  ObjectID = " & ObjectID & " AND ObjectTypeID =  9"

        db.ExecuteNonQuery(CommandType.Text, qry)

        qry = "INSERT tblProjectObjects (ProjectID,ObjectID,ObjectTypeID )   VALUES  (" & projectID & "," & ObjectID & ", 9 )"

        db.ExecuteNonQuery(CommandType.Text, qry)

    End Sub
    Private Function Map() As Boolean

        Dim Beneficiary() As String = GetSelectedBeneficiaryIDs.Split(",")

        If Beneficiary.Length > 0 Then

            For i As Long = 0 To Beneficiary.Length - 1

                Dim objAttendants As New BusinessLogic.GeneralActivityAttendants(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objAttendants

                    .AttendantTypeID = cboBeneficiaryType.SelectedValue
                    .GeneralActivityID = CookiesWrapper.GeneralActivityID
                    .AttendantID = Beneficiary(i)

                    If Not .Save Then

                        Log.Error("Error saving...")
                        Return False

                    Else
                        saveProjectObject(Val(objUrlEncoder.Decrypt(Request.QueryString("id"))), 9, Beneficiary(i))

                    End If

                End With

            Next

        End If

        Return True

    End Function

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Not IsNothing(CookiesWrapper.GeneralActivityID) Then

            Dim ctr As Long = 0
            For Each gridRow As Telerik.Web.UI.GridDataItem In radBeneficiaries.SelectedItems
                ctr = ctr + 1
            Next

            If ctr = 0 Then
                ShowMessage("No Benefciary attendants have been marked as having participated in the activity.!", MessageTypeEnum.Error)
                Exit Sub
            End If

            If Map() Then

                Dim sql As String = "SELECT * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & CookiesWrapper.GeneralActivityID & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue

                ds = db.ExecuteDataSet(CommandType.Text, sql)
                LoadGrid()
                ShowMessage("Attendants saved successfully...", MessageTypeEnum.Information)
            Else

                ShowMessage("Failed to save attendants...", MessageTypeEnum.Error)

            End If

        Else
            ShowMessage("ERROR..!! The Activity ID could not be established.", MessageTypeEnum.Error)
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
                '  sql = "SELECT CommunityID As ObjectID, Name, Description FROM tblCommunities"
                sql = "SELECT  DISTINCT dbo.tblCommunities.CommunityID AS ObjectID, dbo.tblDistricts.Name AS District," &
                      " dbo.tblWards.Name AS Ward, dbo.tblCommunities.Name AS CommunityName, dbo.tblCommunities.Description " &
                      " FROM            dbo.tblCommunities INNER JOIN  dbo.tblWards ON dbo.tblCommunities.WardID = dbo.tblWards.WardID INNER JOIN " &
                      "   dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID"
            Case "Group"
                'sql = "SELECT  dbo.tblGroups.GroupID AS ObjectID, dbo.tblGroups.GroupName, dbo.luGroupTypes.Description AS GroupType " & _
                '      " FROM dbo.luGroupTypes INNER JOIN  dbo.tblGroups ON dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID "

                sql = "SELECT DISTINCT dbo.tblGroups.GroupID AS ObjectID, dbo.tblDistricts.Name AS District, dbo.luGroupTypes.Description " &
                      " AS GroupType, dbo.tblGroups.GroupName FROM  dbo.luGroupTypes INNER JOIN " &
                      "   dbo.tblGroups ON dbo.luGroupTypes.GroupTypeID = dbo.tblGroups.GroupTypeID INNER JOIN " &
                      "   dbo.tblWards ON dbo.tblGroups.WardID = dbo.tblWards.WardID INNER JOIN " &
                      "   dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID "

            Case "Group Members"

                sql = "SELECT  DISTINCT dbo.luGroupTypes.Description AS GroupType, dbo.tblGroups.GroupName, " &
                      " dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
                      " dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.NationlIDNo FROM            dbo.tblGroups INNER JOIN " &
                      " dbo.tblGroupComitteeAttendants ON dbo.tblGroups.GroupID = dbo.tblGroupComitteeAttendants.GroupID INNER JOIN " &
                      " dbo.tblBeneficiaries ON dbo.tblGroupComitteeAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN " &
                      " dbo.luGroupTypes ON dbo.tblGroups.GroupTypeID = dbo.luGroupTypes.GroupTypeID "

                sql = "SELECT DISTINCT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.luGroupTypes.Description AS GroupType, dbo.tblGroups.GroupName, " &
                      " dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
                      " dbo.tblBeneficiaries.NationlIDNo FROM            dbo.tblBeneficiaries INNER JOIN " &
                      " dbo.tblHouseholdGroups ON dbo.tblBeneficiaries.BeneficiaryID = dbo.tblHouseholdGroups.HouseholdID INNER JOIN " &
                      " dbo.tblGroups ON dbo.tblHouseholdGroups.GroupID = dbo.tblGroups.GroupID INNER JOIN " &
                      " dbo.luGroupTypes ON dbo.tblGroups.GroupTypeID = dbo.luGroupTypes.GroupTypeID "

            Case "Organization"
                ' sql = "SELECT OrganizationID As ObjectID, Name FROM tblOrganization"

                sql = "SELECT  DISTINCT dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS OrgnaizationName, " &
                      " dbo.luOrganizationTypes.Description AS OrganizationType FROM   dbo.tblOrganization INNER JOIN " &
                      "   dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = dbo.luOrganizationTypes.OrganizationTypeID "


            Case "School"
                '  sql = "SELECT SchoolID As ObjectID, Name FROM tblSchools"
                sql = "SELECT   DISTINCT dbo.tblSchools.SchoolID AS ObjectID, dbo.tblDistricts.Name AS District, " &
                      " dbo.luSchoolTypes.Description AS SchoolType, dbo.tblSchools.Name AS SchoolName FROM    dbo.luSchoolTypes INNER JOIN " &
                      "   dbo.tblSchools INNER JOIN   dbo.tblDistricts INNER JOIN  dbo.tblWards ON dbo.tblDistricts.DistrictID = " &
                      " dbo.tblWards.DistrictID ON dbo.tblSchools.WardID = dbo.tblWards.WardID ON dbo.luSchoolTypes.SchoolTypeID = " &
                      " dbo.tblSchools.SchoolTypeID  "

            Case "HealthCenter"
                '  sql = "SELECT HealthCenterID as ObjectID, Name, Description FROM tblHealthCenters"
                sql = "SELECT     DISTINCT dbo.tblHealthCenters.HealthCenterID AS ObjectID, dbo.tblDistricts.Name AS District," &
                      " dbo.tblHealthCenters.Name AS HealthCentre, dbo.luHealthCenterTypes.Description AS HealthCentreType, " &
                      " dbo.tblHealthCenters.Description FROM  dbo.tblDistricts INNER JOIN " &
                      " dbo.tblWards ON dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " &
                      "  dbo.tblHealthCenters ON dbo.tblWards.WardID = dbo.tblHealthCenters.WardID INNER JOIN " &
                      " dbo.luHealthCenterTypes ON dbo.tblHealthCenters.HealthCenterTypeID = dbo.luHealthCenterTypes.HealthCenterTypeID "


            Case "Household"
                sql = "SELECT DISTINCT BeneficiaryID as ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries WHERE Suffix = 1"

            Case "Individual"
                sql = "SELECT BeneficiaryID as ObjectID, ISNULL(FirstName, '') + ' ' + ISNULL(Surname,'') As Name FROM tblBeneficiaries"


                sql = "SELECT DISTINCT dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, " &
                      " dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, ISNULL(tblBeneficiaries.FirstName, '') + ' ' + ISNULL(tblBeneficiaries.Surname,'') As Name " &
                      " , [Sex], [NationlIDNo]  FROM     dbo.tblBeneficiaries INNER JOIN  dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID INNER JOIN " &
                      " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID "

                If chkShowSelectedOnly.Checked = True Then

                    sql = "SELECT DISTINCT District, Ward, ObjectID, Name, NationlIDNo  FROM   " &
                        "(SELECT TOP (100) PERCENT dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, B.BeneficiaryID AS ObjectID, " &
                        "ISNULL(B.FirstName, '') + ' ' + ISNULL(B.Surname, '') AS Name, B.Sex, B.NationlIDNo  FROM      dbo.tblBeneficiaries AS B INNER JOIN " &
                        " dbo.tblWards ON B.wardID = dbo.tblWards.WardID INNER JOIN  dbo.tblDistricts ON dbo.tblWards.DistrictID = " &
                        " dbo.tblDistricts.DistrictID INNER JOIN dbo.tblGeneralActivityAttendants ON B.BeneficiaryID = " &
                        " dbo.tblGeneralActivityAttendants.AttendantID  WHERE   (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2)) AS AA "

                End If

            Case "Tertiary Institution Students"
                sql = "Select DISTINCT tblBeneficiaries.BeneficiaryID As ObjectID, dbo.tblTertiaryInstitution.Name As Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " &
                        " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID "

            Case "School Students"
                sql = "SELECT DISTINCT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " &
                       " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID "


            'Case "Tertiary Institution Students"
            '    sql = "SELECT tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblTertiaryInstitution.Name AS Institution, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') " & _
            '            " AS Name FROM tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
            '            " ORDER BY Institution, Name"
            'Case "School Students"
            '    sql = "SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblSchools.Name AS School, ISNULL(dbo.tblBeneficiaries.FirstName, '') + ' ' + ISNULL(dbo.tblBeneficiaries.Surname, '') AS Name " & _
            '           " FROM dbo.tblBeneficiaries INNER JOIN dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID ORDER BY School, Name "
            Case "School Staff Members"

                sql = "SELECT DISTINCT dbo.tblSchoolStaff.NationalIDNo AS ObjectID, dbo.tblSchoolStaff.FirstName, dbo.tblSchoolStaff.Surname, " &
                        " dbo.tblSchoolStaff.Sex, dbo.tblSchools.Name AS SchoolName FROM            dbo.tblSchools INNER JOIN " &
                        " dbo.tblSchoolStaff ON dbo.tblSchools.SchoolID = dbo.tblSchoolStaff.SchoolID "
            '   " WHERE        (dbo.tblSchools.SchoolID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ") "

            Case "Stakeholder Organizations"

                sql = "SELECT DISTINCT  dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS Organization, dbo.luOrganizationTypes.Description" &
                      " AS OrganizationType FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                      " dbo.luOrganizationTypes.OrganizationTypeID "

                If chkShowSelectedOnly.Checked = True Then
                    sql = "SELECT DISTINCT dbo.tblOrganization.OrganizationID AS ObjectID, dbo.tblOrganization.Name AS Organization, dbo.luOrganizationTypes.Description " &
                        " AS OrganizationType FROM     dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                        " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN   dbo.tblGeneralActivityAttendants ON dbo.tblOrganization.OrganizationID = " &
                        " dbo.tblGeneralActivityAttendants.AttendantID WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2009) "

                End If

            Case "Stakeholder Organization Staff"
                sql = "Select  DISTINCT  dbo.tblStaffMembers.StaffID As ObjectID, dbo.tblStaffMembers.FirstName, dbo.tblStaffMembers.Surname, dbo.tblStaffMembers.Sex," &
                      " dbo.tblStaffMembers.ContactNo, dbo.luOrganizationTypes.Description As OrganizationType, dbo.tblOrganization.Name As Organization " &
                      " FROM  dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes On dbo.tblOrganization.OrganizationTypeID = " &
                      " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN dbo.tblStaffMembers On dbo.tblOrganization.OrganizationID = " &
                      " dbo.tblStaffMembers.OrganizationID "

                If chkShowSelectedOnly.Checked = True Then

                    sql = "SELECT DISTINCT  dbo.tblStaffMembers.StaffID AS ObjectID, dbo.tblStaffMembers.FirstName, " &
                        " dbo.tblStaffMembers.Surname, dbo.tblStaffMembers.Sex, dbo.tblStaffMembers.ContactNo, " &
                        " dbo.luOrganizationTypes.Description AS OrganizationType, dbo.tblOrganization.Name AS Organization " &
                        " FROM     dbo.tblOrganization INNER JOIN  dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = " &
                        " dbo.luOrganizationTypes.OrganizationTypeID INNER JOIN " &
                        "  dbo.tblStaffMembers ON dbo.tblOrganization.OrganizationID = dbo.tblStaffMembers.OrganizationID INNER JOIN " &
                        "  dbo.tblGeneralActivityAttendants ON dbo.tblStaffMembers.StaffID = dbo.tblGeneralActivityAttendants.AttendantID " &
                        " WHERE  (dbo.tblGeneralActivityAttendants.AttendantTypeID = 2010) "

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

                        .GeneralActivityID = CookiesWrapper.GeneralActivityID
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

                Dim sql As String = "SELECT * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & CookiesWrapper.GeneralActivityID & " AND AttendantTypeID =" & cboBeneficiaryType.SelectedValue & " AND AttendantID = " & gridItem("ObjectID").Text

                Dim dst As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

                If dst.Tables(0).Rows.Count > 0 Then
                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.Checked = True
                    chkbx.ToolTip = "Already selected..."
                    btnImage.Visible = True
                End If

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub radBeneficiaries_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radBeneficiaries.NeedDataSource

        If cboBeneficiaryType.SelectedValue = "" Then Exit Sub

        Dim sql As String = "Select * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & CookiesWrapper.GeneralActivityID & " And AttendantTypeID =" & cboBeneficiaryType.SelectedValue

        ds = db.ExecuteDataSet(CommandType.Text, sql)

        radBeneficiaries.DataSource = Session("tBeneficiaries")

    End Sub

    Private Sub cboBeneficiaryType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboBeneficiaryType.SelectedIndexChanged

        Dim sql As String = "Select * FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & CookiesWrapper.GeneralActivityID & " And AttendantTypeID =" & cboBeneficiaryType.SelectedValue

        ds = db.ExecuteDataSet(CommandType.Text, sql)

        LoadGrid()

    End Sub
    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        LoadGrid()
    End Sub

End Class