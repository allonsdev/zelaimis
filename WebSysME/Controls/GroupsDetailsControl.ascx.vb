Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Partial Class GroupsDetailsControl
    Inherits System.Web.UI.UserControl

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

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

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboProvince

                .DataSource = objLookup.Lookup("tblProvinces", "ProvinceID", "Name").Tables(0)
                .DataValueField = "ProvinceID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboGroupType

                .DataSource = objLookup.Lookup("luGroupTypes", "GroupTypeID", "Description").Tables(0)
                .DataValueField = "GroupTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then

                LoadGroupDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

                '   LoadGroupMembersGrid(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadGroupMembersList()
            End If

        End If

    End Sub

    Private Sub LoadCombo()

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboDistrict

            .DataSource = objLookup.Lookup("tblDistricts", "DistrictID", "Name").Tables(0)
            .DataValueField = "DistrictID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboWard

            .DataSource = objLookup.Lookup("tblWards", "WardID", "Name").Tables(0)
            .DataValueField = "WardID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboMonth

            .DataSource = objLookup.Lookup("luMonths", "MonthID", "Description").Tables(0)
            .DataValueField = "MonthID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboYear

            .DataSource = objLookup.Lookup("luYear", "YearID", "Description").Tables(0)
            .DataValueField = "YearID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboKeyArea

            .DataSource = objLookup.Lookup("luMaturityArea", "MaturityAreaID", "Description").Tables(0)
            .DataValueField = "MaturityAreaID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub LoadGroupMembersGrid(ByVal GroupID As Long)

        Dim objBeneficiaries As New Groups(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim objMaturityIndex As New GroupMaturityIndex(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)


        With radGroupMembership

            .DataSource = objBeneficiaries.GetGroupMembership(GroupID).Tables(0)
            .DataBind()

            ViewState("mGroups") = .DataSource

        End With

        With radMaturityIndexListing

            .DataSource = objMaturityIndex.GetGroupMaturityIndex(GroupID).Tables(0)
            .DataBind()

            ViewState("mMaturityIndex") = .DataSource

        End With

    End Sub

    Private Sub loadGroupMembersList()

        Dim sql1 As String = ""

        Dim sql As String = ""

        'If Request.QueryString("type") = "Committee" Then

        '    sql = "Select B.BeneficiaryID As ObjectID, B.FirstName + ' ' + B.Surname As Name, G.GroupName as Group From tblBeneficiaries B "
        '    sql &= " inner Join tblHouseholdGroups HG On B.BeneficiaryID = HG.HouseholdID inner join tblGroups G on G.GroupID = HG.GroupID"
        '    sql &= " Where Suffix = 1"

        '    sql1 = "Select AttendantID as BeneficiaryID, * FROM tblGroupComitteeAttendants WHERE GroupID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))

        'Else

        '    sql = "Select BeneficiaryID as ObjectID, FirstName + ' ' + Surname As Name FROM tblBeneficiaries"

        '    sql1 = "Select HouseholdID as BeneficiaryID, * FROM tblHouseholdGroups WHERE GroupID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))

        'End If

        sql = "SELECT DISTINCT TOP (100) PERCENT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblDistricts.Name AS District, " &
               " dbo.tblWards.Name AS Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
               " dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.IsSponsorshipBeneficiary, dbo.tblSchools.Name AS School " &
               " FROM  dbo.tblWards INNER JOIN dbo.tblBeneficiaries ON dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID INNER JOIN " &
               "    dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID LEFT OUTER JOIN " &
               " dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID  WHERE dbo.tblDistricts.DistrictID = " & Val(cboDistrict.SelectedValue) &
                 " ORDER BY District, Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "

        sql1 = " SELECT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
              " dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.IsSponsorshipBeneficiary, " &
              " dbo.tblSchools.Name AS School From dbo.tblBeneficiaries LEFT OUTER Join " &
              " dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID LEFT OUTER Join " &
              " dbo.tblSchools ON dbo.tblWards.WardID = dbo.tblSchools.WardID " &
             " WHERE BeneficiaryID IN (SELECT BeneficiaryID FROM tblBeneficiaryGroup WHERE GroupID = " & Val(txtGroupID.Text) & ")"

        sql1 = "SELECT DISTINCT TOP (100) PERCENT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblDistricts.Name AS District, " &
               " dbo.tblWards.Name AS Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
               " dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.IsSponsorshipBeneficiary, dbo.tblSchools.Name AS School " &
               " FROM  dbo.tblWards INNER JOIN dbo.tblBeneficiaries ON dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID INNER JOIN " &
               "    dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID LEFT OUTER JOIN " &
               " dbo.tblSchools ON dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID  WHERE   dbo.tblDistricts.DistrictID = " & Val(cboDistrict.SelectedValue) &
               " AND  tblBeneficiaries.BeneficiaryID IN (SELECT BeneficiaryID FROM tblBeneficiaryGroup WHERE GroupID = " & Val(txtGroupID.Text) & ")  " &
               " ORDER BY District, Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "


        '   ds = db.ExecuteDataSet(CommandType.Text, sql1)

        With radGroupMembership

            .DataSource = db.ExecuteDataSet(CommandType.Text, sql1).Tables(0)
            .DataBind()

            Session("GroupBeneficiaries") = .DataSource

        End With



    End Sub
    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        Save()

    End Sub

    Public Function LoadGroupDetails(ByVal GroupID As Long) As Boolean

        Try

            Dim objGroups As New Groups(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objGroups

                If .Retrieve(GroupID) Then

                    LoadCombo()
                    txtGroupID.Text = .GroupID
                    If Not IsNothing(cboProvince.Items.FindByValue(.ProvinceID)) Then cboProvince.SelectedValue = .ProvinceID
                    If Not IsNothing(cboDistrict.Items.FindByValue(.DistrictID)) Then cboDistrict.SelectedValue = .DistrictID
                    If Not IsNothing(cboWard.Items.FindByValue(.WardID)) Then cboWard.SelectedValue = .WardID
                    If Not IsNothing(cboGroupType.Items.FindByValue(.GroupTypeID)) Then cboGroupType.SelectedValue = .GroupTypeID
                    txtDescription.Text = .Description
                    txtGroupSize.Text = .GroupSize
                    txtGroupName.Text = .GroupName

                    ShowMessage("Groups loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to loadGroups: & .ErrorMessage", MessageTypeEnum.Error)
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

            Dim objGroups As New Groups(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objGroups

                .GroupID = IIf(IsNumeric(txtGroupID.Text), txtGroupID.Text, 0)
                If cboWard.SelectedIndex > -1 Then .WardID = cboWard.SelectedValue
                If cboGroupType.SelectedIndex > -1 Then .GroupTypeID = cboGroupType.SelectedValue
                .Description = txtDescription.Text
                .GroupSize = IIf(IsNumeric(txtGroupSize.Text), txtGroupSize.Text, 0)
                .GroupName = txtGroupName.Text

                If .Save Then

                    If Not IsNumeric(txtGroupID.Text) OrElse Trim(txtGroupID.Text) = 0 Then txtGroupID.Text = .GroupID
                    LoadGroupDetails(GroupID:= .GroupID)
                    ShowMessage("Group saved successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Error: Failed to save group", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Sub Clear()

        txtGroupID.Text = ""
        If Not IsNothing(cboWard.Items.FindByValue("")) Then
            cboWard.SelectedValue = ""
        ElseIf Not IsNothing(cboWard.Items.FindByValue(0)) Then
            cboWard.SelectedValue = 0
        Else
            cboWard.SelectedIndex = -1
        End If
        If Not IsNothing(cboGroupType.Items.FindByValue("")) Then
            cboGroupType.SelectedValue = ""
        ElseIf Not IsNothing(cboGroupType.Items.FindByValue(0)) Then
            cboGroupType.SelectedValue = 0
        Else
            cboGroupType.SelectedIndex = -1
        End If
        txtDescription.Text = ""
        txtGroupSize.Text = ""
        txtGroupName.Text = ""

    End Sub

    Private Sub cboProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProvince.SelectedIndexChanged

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboProvince.SelectedIndex > 0 Then

            With cboDistrict

                .DataSource = objLookup.Lookup("tblDistricts", "DistrictID", "Name", , "ProvinceID = " & cboProvince.SelectedValue).Tables(0)
                .DataValueField = "DistrictID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboDistrict.SelectedIndex > 0 Then

            With cboWard

                .DataSource = objLookup.Lookup("tblWards", "WardID", "Name", , "DistrictID = " & cboDistrict.SelectedValue).Tables(0)
                .DataValueField = "WardID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Sub radMaturityIndexListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radMaturityIndexListing.NeedDataSource

        radMaturityIndexListing.DataSource = DirectCast(ViewState("mMaturityIndex"), DataTable)

    End Sub

    Private Sub cmdPlus_Click(sender As Object, e As EventArgs) Handles cmdPlus.Click

        If IsNumeric(txtGroupID.Text) Then

            Dim objMaturityIndex As New GroupMaturityIndex(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objMaturityIndex

                .GroupID = txtGroupID.Text
                .KeyAreaID = cboDistrict.SelectedValue
                .MonthID = cboMonth.SelectedValue
                .Year = cboYear.SelectedItem.Text
                .Score = txtScore.Text

                If .Save Then

                    LoadGroupDetails(.GroupID)
                    ShowMessage("Entry Saved successfully", MessageTypeEnum.Information)

                Else

                    ShowMessage("Some details have not been saved", MessageTypeEnum.Error)

                End If

            End With

        End If

    End Sub

    Private Sub lnkGroupMembership_Click(sender As Object, e As EventArgs) Handles lnkGroupMembership.Click

        If Val(txtGroupID.Text) = 0 Then
            ShowMessage("Invalid Group.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Response.Redirect("~/GroupMembersPage.aspx?id=" & objUrlEncoder.Encrypt(txtGroupID.Text) & "&type=" & cboGroupType.SelectedItem.Text)

    End Sub

    Protected Sub lnkSoftware_Click(sender As Object, e As EventArgs) Handles lnkSoftware.Click
        If Val(txtGroupID.Text) = 0 Then
            ShowMessage("Invalid Group.", MessageTypeEnum.Error)
            Exit Sub
        End If
        '   Response.Redirect("~/GroupActivityDetails.aspx")
        Response.Redirect("~/GroupActivityDetails.aspx?id=" & objUrlEncoder.Encrypt(txtGroupID.Text))

    End Sub



    Protected Sub lnkStaffList_Click(sender As Object, e As EventArgs) Handles lnkStaffList.Click
        Response.Redirect("~/ISALDetails.aspx")
    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/GroupsListing.aspx")
    End Sub

    Protected Sub lnkGroupsListing_Click(sender As Object, e As EventArgs) Handles lnkGroupsListing.Click
        Response.Redirect("~/GroupsListing.aspx")
    End Sub

End Class


