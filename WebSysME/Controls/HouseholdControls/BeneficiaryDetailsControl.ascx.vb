Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.IO


Imports System.Data.OleDb

Imports Universal.CommonFunctions


Partial Class BeneficiaryDetailsControl
    Inherits System.Web.UI.UserControl

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private dsGroups As DataSet

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private objCustomFields As New BusinessLogic.CustomFields.CustomFieldsManager("ConnectionString", CookiesWrapper.thisUserID)

    Public ReadOnly Property HouseholdID As Long
        Get
            Return txtBeneficiaryID1.Text
        End Get
    End Property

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

            Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            InitializeComponents()

            If Not IsNothing(Request.QueryString("id")) Then

                LoadBeneficiary(objUrlEncoder.Decrypt(Request.QueryString("id")))

                LoadGrid(objBeneficiary)

            End If

        End If

        'cboRelationships.Enabled = IIf(IsNumeric(txtSuffix.Text.Trim) AndAlso txtSuffix.Text.Trim <> 1, True, False)

    End Sub

    Private Sub InitializeComponents()

        LoadCombo(cboMaritalStatus, "luMaritalStatus", "Description", "ObjectID")
        LoadCombo(cboHealthStatus, "tblHealthStatus", "Description", "ObjectID")
        LoadCombo(cboDisabilityStatus, "tblDisabilityStatus", "Description", "ObjectID")
        LoadCombo(cboLevelOfEducation, "tblLevelOfEducation", "Level", "ObjectID")
        LoadCombo(cboRegularity, "tblRegularity", "Description", "ObjectID")
        LoadCombo(cboOpharnhood, "tblOrphanhood", "Description", "ObjectID")
        LoadCombo(cboMajorSourceIncome, "tblSourceOfIncome", "Description", "ObjectID")
        LoadCombo(cboCondition, "tblCondition", "Description", "ObjectID")
        LoadCombo(cboAttendance, "tblAttendance", "Description", "ObjectID")
        LoadCombo(cboDisability, "tblDisability", "Description", "ObjectID")
        LoadCombo(cboRelationships, "luRelationships", "Description", "RelationshipID")
        ' LoadCombo(cboInstitutions, "tblTertiaryInstitution", "Name", "TertiaryInstitutionID")
        'SELECT [DistrictID], [Name] FROM [dbo].[tblDistricts]
        'SELECT [SchoolID], [Name] FROM [dbo].[tblSchools]
        ' LoadCombo(cboSchools, "tblSchools", "Name", "SchoolID")

        LoadCombo(cboInfluentialRole, "luInfluentialRoles", "Description", "InfluentialRoleID")

        LoadCombo(cboCountry, "luCountries", "CountryName", "CountryID")

        cboCountry.SelectedValue = 254

        ' LoadCombo(cboDistrict, "tblDistricts", "Name", "DistrictID")
        obj.ConnectionString = con

        obj.loadComboBox(cboDistrict, "SELECT DISTINCT [Name],DistrictID FROM tblDistricts ORDER BY [Name]", "Name", "DistrictID")

        LoadGroupsDataGrid()

    End Sub

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddOrEditBeneficiaryDetails) Then

            If IsValidSave() = False Then Exit Sub
            Save()

        Else

            ShowMessage("You are not authorised to Add or Edit Beneficiary details...", MessageTypeEnum.Error)

        End If

    End Sub


    Private Sub saveConsentFile()

        If fuFileUpload.HasFile Then
            Dim FileName As String = Path.GetFileName(fuFileUpload.PostedFile.FileName)
            Dim Extension As String = Path.GetExtension(fuFileUpload.PostedFile.FileName)
            Dim FolderPath As String = "Temp/"

            Dim FilePath As String = Server.MapPath(FolderPath + FileName)
            fuFileUpload.SaveAs(FilePath)

            Dim qry As String = "DELETE FROM "





        End If

    End Sub


    Public Function Save(ByVal FilePath As String, ByVal FileExt As String) As Boolean

        Exit Function

        Try

            Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objFiles

                '.FileID = IIf(IsNumeric(txtFileID.Text), txtFileID.Text, 0)
                '.FileDate = Today
                '.FileTypeID = drpFileType.SelectedValue
                '.Title = txtTitle.Text
                '.Author = txtAuthor.Text
                '.Description = txtDescription.Text
                '.FilePath = FilePath
                '.FileExtension = FileExt
                '.AuthorOrganization = txtAuthorOrg.Text
                '.ApplySecurity = cbxApplySecurity.Checked

                If .Save Then

                    If Not IsNumeric(txtFileID.Text) OrElse Trim(txtFileID.Text) = 0 Then txtFileID.Text = .FileID

                    'If cbxApplySecurity.Checked Then

                    '    If SavePermissions(ucComplementaryListboxes, .FileID, cboLevelOfSecurity.SelectedValue) Then

                    '        PermissionMsg = "?File permissions applied successfully..."

                    '    Else

                    '        PermissionMsg = "However permissions failed to apply..."

                    '    End If

                    'End If

                    'LoadGrid(objFiles)
                    'ShowMessage("Files uploaded successfully..." & Replace(Replace(PermissionMsg, "?", ""), "!", ""), IIf(PermissionMsg.Contains("?"), MessageTypeEnum.Information, MessageTypeEnum.Warning))

                    Return True

                Else

                    ' ShowMessage("Error while uploading File to server", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function


    Private Sub saveIndvGroupParticipation(ByVal BeneficiaryID As Long)

        Dim sqlQry As String = ""
        Dim sql As String = ""
        Dim sqlQ As String = ""


        Try
            obj.ConnectionString = con

            sqlQ = "DELETE FROM tblBeneficiaryGroup WHERE BeneficiaryID='" & BeneficiaryID & "'"
            obj.ExecuteNonQRY(sqlQ)

            For Each gridRow As GridDataItem In radGroups1.Items
                If gridRow.Selected Then

                    Dim cbPosition As DropDownList = gridRow.FindControl("cbPosition")

                    sqlQry = "INSERT tblBeneficiaryGroup (BeneficiaryID,GroupID,BeneficiaryPositionID) VALUES ('" & BeneficiaryID & "'," & gridRow("GroupID").Text & ", " & Val(cbPosition.SelectedValue) & " )"

                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next

        Catch ex As Exception
        End Try


    End Sub
    Public Function IsValidSave() As Boolean

        IsValidSave = False

        If cboWard.Text = "" Then
            ShowMessage("Please enter the Ward. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtFirstName.Text = "" Then
            ShowMessage("Please enter the Firstname. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtSurname.Text = "" Then
            ShowMessage("Please enter the Surname. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboRelationships.Text = "" Then
            ShowMessage("Please enter the Relationship to household-head. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboSex.Text = "" Then
            ShowMessage("Please enter the Sex. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboAgeCategory.SelectedValue = "" Then
            ShowMessage("Please enter the Age Category. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        End If

        IsValidSave = True


    End Function
    Public Function LoadBeneficiary(ByVal BeneficiaryID As Long) As Boolean

        Try

            Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objBeneficiary

                If .Retrieve(BeneficiaryID) Then

                    txtBeneficiaryID1.Text = .BeneficiaryID
                    txtParentID.Text = .ParentID
                    txtSuffix.Text = .Suffix
                    If Not IsNothing(cboMaritalStatus.Items.FindByValue(.MaritalStatus)) Then cboMaritalStatus.SelectedValue = .MaritalStatus
                    If Not IsNothing(cboHealthStatus.Items.FindByValue(.HealthStatus)) Then cboHealthStatus.SelectedValue = .HealthStatus
                    If Not IsNothing(cboDisabilityStatus.Items.FindByValue(.DisabilityStatus)) Then cboDisabilityStatus.SelectedValue = .DisabilityStatus
                    If Not IsNothing(cboLevelOfEducation.Items.FindByValue(.LevelOfEducation)) Then cboLevelOfEducation.SelectedValue = .LevelOfEducation
                    If Not IsNothing(cboRegularity.Items.FindByValue(.Regularity)) Then cboRegularity.SelectedValue = .Regularity
                    If Not IsNothing(cboOpharnhood.Items.FindByValue(.Opharnhood)) Then cboOpharnhood.SelectedValue = .Opharnhood
                    If Not IsNothing(cboMajorSourceIncome.Items.FindByValue(.MajorSourceIncome)) Then cboMajorSourceIncome.SelectedValue = .MajorSourceIncome
                    If Not IsNothing(cboRelationships.Items.FindByValue(.RelationshipID)) Then cboRelationships.SelectedValue = .RelationshipID
                    txtContactNo.Text = .ContactNo
                    If Not IsNothing(cboCondition.Items.FindByValue(.Condition)) Then cboCondition.SelectedValue = .Condition
                    If Not IsNothing(cboAttendance.Items.FindByValue(.Attendance)) Then cboAttendance.SelectedValue = .Attendance
                    If Not IsNothing(cboDisability.Items.FindByValue(.Disability)) Then cboDisability.SelectedValue = .Disability
                    If Not IsNothing(cboInstitutionOrSchoolName.Items.FindByValue(.InstitutionID)) Then cboInstitutionOrSchoolName.SelectedValue = .InstitutionID
                    If Not .DateOfBirth = "" Then radDateofBirth.SelectedDate = .DateOfBirth
                    txtMemberNo.Text = .MemberNo
                    txtFirstName.Text = .FirstName
                    txtSurname.Text = .Surname
                    txtEmailAddress.Text = .EmailAddress
                    If Not IsNothing(cboSex.Items.FindByValue(.Sex)) Then cboSex.SelectedValue = .Sex
                    txtNationlIDNo.Text = .NationlIDNo
                    cboAgeCategory.SelectedValue = .AgeCategory

                    If Not IsNothing(cboCountry.Items.FindByValue(.CountryOfOriginID)) Then cboCountry.SelectedValue = .CountryOfOriginID
                    'W.WardID, D.DistrictID

                    If Not IsNothing(cboDistrict.Items.FindByValue(.DistrictID)) Then cboDistrict.SelectedValue = .DistrictID

                    obj.loadComboBox(cboWard, "SELECT [WardID], [Name] FROM [dbo].[tblWards] WHERE [DistrictID] = " & cboDistrict.SelectedValue, "Name", "WardID")

                    If Not IsNothing(cboWard.Items.FindByValue(.WardID)) Then cboWard.SelectedValue = .WardID

                    txtSection.Text = .SectionName

                    If Not IsNothing(cboSponsorship.Items.FindByValue(.IsSponsorshipBeneficiary)) Then cboSponsorship.SelectedValue = .IsSponsorshipBeneficiary

                    If Not IsNothing(cboInfluentialRole.Items.FindByValue(.InfluentialRoleId)) Then cboInfluentialRole.SelectedValue = .InfluentialRoleId

                    If .IsDependant <> 0 Then

                        cmdAddDependant.Text = "View Principal"
                        chkAddDependant.Checked = True

                    End If

                    LoadGroupsDataGrid()

                    ShowMessage("Beneficiary loaded successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Failed to load Beneficiary", MessageTypeEnum.Error)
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

            Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objBeneficiary

                .BeneficiaryID = IIf(IsNumeric(txtBeneficiaryID1.Text), txtBeneficiaryID1.Text, 0)
                .Suffix = IIf(txtSuffix.Text <> "", txtSuffix.Text, 0)

                If cboMaritalStatus.SelectedIndex > 0 Then .MaritalStatus = cboMaritalStatus.SelectedValue
                If cboHealthStatus.SelectedIndex > 0 Then .HealthStatus = cboHealthStatus.SelectedValue
                If cboDisabilityStatus.SelectedIndex > 0 Then .DisabilityStatus = cboDisabilityStatus.SelectedValue
                If cboLevelOfEducation.SelectedIndex > 0 Then .LevelOfEducation = cboLevelOfEducation.SelectedValue
                If cboRegularity.SelectedIndex > 0 Then .Regularity = cboRegularity.SelectedValue
                If cboOpharnhood.SelectedIndex > 0 Then .Opharnhood = cboOpharnhood.SelectedValue
                If cboMajorSourceIncome.SelectedIndex > 0 Then .MajorSourceIncome = cboMajorSourceIncome.SelectedValue
                If cboRelationships.SelectedIndex > 0 Then .RelationshipID = cboRelationships.SelectedValue
                .ContactNo = txtContactNo.Text
                If cboCondition.SelectedIndex > 0 Then .Condition = cboCondition.SelectedValue
                If cboAttendance.SelectedIndex > 0 Then .Attendance = cboAttendance.SelectedValue
                If cboDisability.SelectedIndex > 0 Then .Disability = cboDisability.SelectedValue
                If cboCountry.SelectedIndex > 0 Then .CountryOfOriginID = cboCountry.SelectedValue

                cboCountry.SelectedValue = 254

                If cboWard.SelectedValue > 0 Then .WardID = cboWard.SelectedValue

                If Not radDateofBirth.IsEmpty Then
                    Dim yearOfBirth As Integer = radDateofBirth.SelectedDate.Value.Year
                    .DateOfBirth = yearOfBirth.ToString("D4") & "/06/01"
                Else
                    .DateOfBirth = "1900/06/01"
                End If

                .MemberNo = txtMemberNo.Text
                .FirstName = txtFirstName.Text
                .Surname = txtSurname.Text
                .Sex = cboSex.SelectedValue
                .NationlIDNo = txtNationlIDNo.Text
                .SectionName = txtSection.Text
                .EmailAddress = txtEmailAddress.Text
                .AgeCategory = cboAgeCategory.SelectedValue

                If cboMapBeneficiaryTo.Text = "N/A" Then

                ElseIf cboMapBeneficiaryTo.Text = "Tertiary Institution" Then
                    If cboInstitutionOrSchoolName.SelectedIndex > 0 Then .InstitutionID = cboInstitutionOrSchoolName.SelectedValue
                ElseIf cboMapBeneficiaryTo.Text = "School" Then
                    If cboInstitutionOrSchoolName.SelectedIndex > 0 Then .SchoolID = cboInstitutionOrSchoolName.SelectedValue
                ElseIf cboMapBeneficiaryTo.Text = "HealthCenter" Then
                    If cboInstitutionOrSchoolName.SelectedIndex > 0 Then .HealthCenterID = cboInstitutionOrSchoolName.SelectedValue
                End If

                If cboSponsorship.SelectedIndex > 0 Then .IsSponsorshipBeneficiary = cboSponsorship.SelectedValue

                If cboInfluentialRole.SelectedIndex > 0 Then .InfluentialRoleId = cboInfluentialRole.SelectedValue

                'InfluentialRoleId

                If chkAddDependant.Checked Then

                    If IsNumeric(txtParentID.Text) AndAlso txtParentID.Text <> 0 Then

                        .ParentID = txtParentID.Text
                        .MemberNo = txtMemberNo.Text
                        .IsDependant = 1
                        .Suffix = IIf(IsNumeric(txtSuffix.Text) AndAlso txtSuffix.Text > 0, txtSuffix.Text, .GetNextSuffix())

                        If .Save Then

                            saveIndvGroupParticipation(.BeneficiaryID)

                            Dim NumberOfNewFields As Integer = UpdateCustomFieldTemplates(.BeneficiaryID)

                            If (phCustomFields.Controls.Count > 0) Then
                                objCustomFields.SaveCustomFields(DirectCast(phCustomFields.Controls(0), RadPanelBar), .BeneficiaryID, "HH")
                            End If

                            LoadBeneficiary(.BeneficiaryID)
                            LoadGrid(objBeneficiary)
                            ShowMessage("Dependant saved successfully...", MessageTypeEnum.Information)

                            Return True

                        Else

                            ShowMessage("Error: failed to save Dependant", MessageTypeEnum.Error)
                            Return False

                        End If

                    Else

                        ShowMessage("Please load head household details first before adding a a dependant...", MessageTypeEnum.Error)

                    End If

                Else

                    If .Save Then

                        saveIndvGroupParticipation(.BeneficiaryID)

                        Dim NumberOfNewFields As Integer = UpdateCustomFieldTemplates(.BeneficiaryID)

                        If (phCustomFields.Controls.Count > 0) Then
                            objCustomFields.SaveCustomFields(DirectCast(phCustomFields.Controls(0), RadPanelBar), .BeneficiaryID, "HH")
                        End If

                        If Not IsNumeric(txtBeneficiaryID1.Text) OrElse Trim(txtBeneficiaryID1.Text) = 0 Then txtBeneficiaryID1.Text = .BeneficiaryID

                        .MemberNo = IIf(Not IsNumeric(txtMemberNo.Text), .GenerateMemberNo(), txtMemberNo.Text)
                        .IsDependant = 0
                        .Suffix = IIf(Not IsNumeric(txtSuffix.Text), .GetNextSuffix(), txtSuffix.Text)

                        If .MemberNo <> "" AndAlso .Suffix <> 0 Then .Save()

                        LoadBeneficiary(.BeneficiaryID)

                        If Val(CookiesWrapper.BeneficiaryID) = 0 Then
                            CookiesWrapper.BeneficiaryID = .BeneficiaryID
                        End If

                        LoadGrid(objBeneficiary)

                        ShowMessage("Beneficiary saved successfully...", MessageTypeEnum.Information)

                        Return True

                    Else

                        ShowMessage("Error: failed to save Beneficiary", MessageTypeEnum.Error)
                        Return False

                    End If

                End If

                CookiesWrapper.BeneficiaryID = .BeneficiaryID
                CookiesWrapper.MemberNo = .MemberNo

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Sub Clear()

        CookiesWrapper.BeneficiaryID = 0
        txtBeneficiaryID1.Text = ""
        txtSuffix.Text = ""
        cboAgeCategory.SelectedValue = ""
        If Not IsNothing(cboMaritalStatus.Items.FindByValue("")) Then
            cboMaritalStatus.SelectedValue = ""
        ElseIf Not IsNothing(cboMaritalStatus.Items.FindByValue(0)) Then
            cboMaritalStatus.SelectedValue = 0
        Else
            cboMaritalStatus.SelectedIndex = -1
        End If
        If Not IsNothing(cboHealthStatus.Items.FindByValue("")) Then
            cboHealthStatus.SelectedValue = ""
        ElseIf Not IsNothing(cboHealthStatus.Items.FindByValue(0)) Then
            cboHealthStatus.SelectedValue = 0
        Else
            cboHealthStatus.SelectedIndex = -1
        End If
        If Not IsNothing(cboRelationships.Items.FindByValue("")) Then
            cboRelationships.SelectedValue = ""
        ElseIf Not IsNothing(cboRelationships.Items.FindByValue(0)) Then
            cboRelationships.SelectedValue = 0
        Else
            cboRelationships.SelectedIndex = -1
        End If
        If Not IsNothing(cboDisabilityStatus.Items.FindByValue("")) Then
            cboDisabilityStatus.SelectedValue = ""
        ElseIf Not IsNothing(cboDisabilityStatus.Items.FindByValue(0)) Then
            cboDisabilityStatus.SelectedValue = 0
        Else
            cboDisabilityStatus.SelectedIndex = -1
        End If
        If Not IsNothing(cboLevelOfEducation.Items.FindByValue("")) Then
            cboLevelOfEducation.SelectedValue = ""
        ElseIf Not IsNothing(cboLevelOfEducation.Items.FindByValue(0)) Then
            cboLevelOfEducation.SelectedValue = 0
        Else
            cboLevelOfEducation.SelectedIndex = -1
        End If
        If Not IsNothing(cboRegularity.Items.FindByValue("")) Then
            cboRegularity.SelectedValue = ""
        ElseIf Not IsNothing(cboRegularity.Items.FindByValue(0)) Then
            cboRegularity.SelectedValue = 0
        Else
            cboRegularity.SelectedIndex = -1
        End If
        If Not IsNothing(cboOpharnhood.Items.FindByValue("")) Then
            cboOpharnhood.SelectedValue = ""
        ElseIf Not IsNothing(cboRegularity.Items.FindByValue(0)) Then
            cboOpharnhood.SelectedValue = 0
        Else
            cboOpharnhood.SelectedIndex = -1
        End If
        If Not IsNothing(cboMajorSourceIncome.Items.FindByValue("")) Then
            cboMajorSourceIncome.SelectedValue = ""
        ElseIf Not IsNothing(cboMajorSourceIncome.Items.FindByValue(0)) Then
            cboMajorSourceIncome.SelectedValue = 0
        Else
            cboMajorSourceIncome.SelectedIndex = -1
        End If
        txtContactNo.Text = ""
        If Not IsNothing(cboCondition.Items.FindByValue("")) Then
            cboCondition.SelectedValue = ""
        ElseIf Not IsNothing(cboCondition.Items.FindByValue(0)) Then
            cboCondition.SelectedValue = 0
        Else
            cboCondition.SelectedIndex = -1
        End If
        If Not IsNothing(cboAttendance.Items.FindByValue("")) Then
            cboAttendance.SelectedValue = ""
        ElseIf Not IsNothing(cboAttendance.Items.FindByValue(0)) Then
            cboAttendance.SelectedValue = 0
        Else
            cboAttendance.SelectedIndex = -1
        End If
        If Not IsNothing(cboDisability.Items.FindByValue("")) Then
            cboDisability.SelectedValue = ""
        ElseIf Not IsNothing(cboDisability.Items.FindByValue(0)) Then
            cboDisability.SelectedValue = 0
        Else
            cboDisability.SelectedIndex = -1
        End If
        radDateofBirth.Clear()
        txtMemberNo.Text = ""
        txtFirstName.Text = ""
        txtSurname.Text = ""
        cboSex.SelectedValue = ""
        txtNationlIDNo.Text = ""
        txtParentID.Text = ""
        txtEmailAddress.Text = ""
        chkAddDependant.Checked = False

    End Sub

    Public Sub LoadCombo(ByVal cboCombo As DropDownList, ByVal Table As String, ByVal TextField As String, ByVal ValueField As String)

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboCombo

            .DataSource = objLookup.Lookup(Table, ValueField, TextField).Tables(0)
            .DataValueField = ValueField
            .DataTextField = TextField
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub LoadGrid(ByVal objBeneficiaries As BusinessLogic.Beneficiary)

        With radBenListing

            .DataSource = objBeneficiaries.GetBeneficiaryHousehold(CookiesWrapper.BeneficiaryID)
            .DataBind()

            ViewState("Beneficiaries") = .DataSource

        End With

    End Sub



    Private Sub radBenListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radBenListing.ItemCommand

        Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
        Dim item As GridDataItem = radBenListing.Items(index)
        Dim BeneficiaryID As Integer

        BeneficiaryID = Server.HtmlDecode(item("BeneficiaryID").Text)

        If e.CommandName = "View" Then
            LoadBeneficiary(BeneficiaryID)
        ElseIf e.CommandName = "Files" Then
            Response.Redirect("~/BeneficiaryFiles.aspx?id=" & objUrlEncoder.Encrypt(BeneficiaryID))
        ElseIf e.CommandName = "CaseMgt"
            Response.Redirect("~/CaseManagementDetails.aspx?id=" & objUrlEncoder.Encrypt(BeneficiaryID))
        End If


    End Sub

    Private Sub cmdAddDependant_Click(sender As Object, e As EventArgs) Handles cmdAddDependant.Click

        If cmdAddDependant.Text = "Add Dependant" Then

            If IsNumeric(txtBeneficiaryID1.Text) AndAlso txtSuffix.Text = 1 Then

                chkAddDependant.Checked = True

                txtParentID.Text = txtBeneficiaryID1.Text
                txtBeneficiaryID1.Text = ""
                txtSuffix.Text = ""
                If Not IsNothing(cboMaritalStatus.Items.FindByValue("")) Then
                    cboMaritalStatus.SelectedValue = ""
                ElseIf Not IsNothing(cboMaritalStatus.Items.FindByValue(0)) Then
                    cboMaritalStatus.SelectedValue = 0
                Else
                    cboMaritalStatus.SelectedIndex = -1
                End If
                If Not IsNothing(cboHealthStatus.Items.FindByValue("")) Then
                    cboHealthStatus.SelectedValue = ""
                ElseIf Not IsNothing(cboHealthStatus.Items.FindByValue(0)) Then
                    cboHealthStatus.SelectedValue = 0
                Else
                    cboHealthStatus.SelectedIndex = -1
                End If
                If Not IsNothing(cboDisabilityStatus.Items.FindByValue("")) Then
                    cboDisabilityStatus.SelectedValue = ""
                ElseIf Not IsNothing(cboDisabilityStatus.Items.FindByValue(0)) Then
                    cboDisabilityStatus.SelectedValue = 0
                Else
                    cboDisabilityStatus.SelectedIndex = -1
                End If
                If Not IsNothing(cboLevelOfEducation.Items.FindByValue("")) Then
                    cboLevelOfEducation.SelectedValue = ""
                ElseIf Not IsNothing(cboLevelOfEducation.Items.FindByValue(0)) Then
                    cboLevelOfEducation.SelectedValue = 0
                Else
                    cboLevelOfEducation.SelectedIndex = -1
                End If
                If Not IsNothing(cboRegularity.Items.FindByValue("")) Then
                    cboRegularity.SelectedValue = ""
                ElseIf Not IsNothing(cboRegularity.Items.FindByValue(0)) Then
                    cboRegularity.SelectedValue = 0
                Else
                    cboRegularity.SelectedIndex = -1
                End If
                If Not IsNothing(cboOpharnhood.Items.FindByValue("")) Then
                    cboOpharnhood.SelectedValue = ""
                ElseIf Not IsNothing(cboRegularity.Items.FindByValue(0)) Then
                    cboOpharnhood.SelectedValue = 0
                Else
                    cboOpharnhood.SelectedIndex = -1
                End If
                If Not IsNothing(cboMajorSourceIncome.Items.FindByValue("")) Then
                    cboMajorSourceIncome.SelectedValue = ""
                ElseIf Not IsNothing(cboMajorSourceIncome.Items.FindByValue(0)) Then
                    cboMajorSourceIncome.SelectedValue = 0
                Else
                    cboMajorSourceIncome.SelectedIndex = -1
                End If
                txtContactNo.Text = ""
                If Not IsNothing(cboCondition.Items.FindByValue("")) Then
                    cboCondition.SelectedValue = ""
                ElseIf Not IsNothing(cboCondition.Items.FindByValue(0)) Then
                    cboCondition.SelectedValue = 0
                Else
                    cboCondition.SelectedIndex = -1
                End If
                If Not IsNothing(cboAttendance.Items.FindByValue("")) Then
                    cboAttendance.SelectedValue = ""
                ElseIf Not IsNothing(cboAttendance.Items.FindByValue(0)) Then
                    cboAttendance.SelectedValue = 0
                Else
                    cboAttendance.SelectedIndex = -1
                End If
                If Not IsNothing(cboDisability.Items.FindByValue("")) Then
                    cboDisability.SelectedValue = ""
                ElseIf Not IsNothing(cboDisability.Items.FindByValue(0)) Then
                    cboDisability.SelectedValue = 0
                Else
                    cboDisability.SelectedIndex = -1
                End If
                radDateofBirth.Clear()
                txtFirstName.Text = ""
                txtSurname.Text = ""
                cboSex.SelectedValue = ""
                txtNationlIDNo.Text = ""

                cmdAddDependant.Text = "View Principal"

            Else

                ShowMessage("Please save household principal before attempting to save a dependant!", MessageTypeEnum.Error)


            End If

        Else

            Response.Redirect("~/Beneficiary.aspx?id=" & objUrlEncoder.Encrypt(txtParentID.Text))

        End If

    End Sub

    Private Sub BeneficiaryDetailsControl_Init(sender As Object, e As EventArgs) Handles Me.Init

        If Not IsNothing(Request.QueryString("id")) Then

            phCustomFields.Controls.Add(objCustomFields.LoadCustomFieldsPanel(Page, objUrlEncoder.Decrypt(Request.QueryString("id")), "HH", My.Settings.DisplayDateFormat))

        End If

    End Sub
    Protected Sub radGroups1_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radGroups1.NeedDataSource
        radGroups1.DataSource = DirectCast(ViewState("Groups"), DataTable)
    End Sub

    Private Sub radGroups1_ItemDataBound(sender As Object, e As Telerik.Web.UI.GridItemEventArgs) Handles radGroups1.ItemDataBound

        Dim sql As String = "SELECT [PositionID],[Description] AS Description FROM [dbo].[luPosition]"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            If dsGroups.Tables(0).Select("GroupID = " & gridItem("GroupID").Text).Length > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Checked = True

            End If

            Dim cbPosition As DropDownList = gridItem.FindControl("cbPosition")
            With cbPosition
                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                .DataValueField = "PositionID"
                .DataTextField = "Description"

                .DataBind()

                .Items.Insert(0, New ListItem("", ""))

            End With

        End If

    End Sub

    Public Sub LoadGroupsDataGrid()

        Dim sql As String = ""

        Try

            If Val(cboDistrict.SelectedValue) > 0 Then
                sql = "Select  G.GroupID, G.GroupName, dbo.luGroupTypes.Description As GroupType, G.Description " &
                    " From dbo.tblWards INNER Join  dbo.tblGroups AS G INNER Join  dbo.luGroupTypes ON G.GroupTypeID = dbo.luGroupTypes.GroupTypeID ON " &
                    " dbo.tblWards.WardID = G.WardID Where (dbo.tblWards.DistrictID = " & cboDistrict.SelectedValue & ") "
            Else
                sql = "SELECT   G.GroupID, G.GroupName, dbo.luGroupTypes.Description AS GroupType, G.Description " &
                    " FROM    dbo.tblGroups AS G INNER JOIN   dbo.luGroupTypes ON G.GroupTypeID = dbo.luGroupTypes.GroupTypeID "
            End If

            dsGroups = db.ExecuteDataSet(CommandType.Text, sql)

            With radGroups1

                .DataSource = db.ExecuteDataSet(CommandType.Text, sql)
                .DataBind()

                ViewState("Groups") = .DataSource

            End With


            Dim sqlQry As String = ""

            For Each gridRow As GridDataItem In radGroups1.Items
                obj.ConnectionString = con
                sqlQry = "Select * FROM tblBeneficiaryGroup WHERE BeneficiaryID='" & objUrlEncoder.Decrypt(Request.QueryString("id")) & "' AND GroupID=" & gridRow("GroupID").Text

                Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
                Dim cbPosition As DropDownList = gridRow.FindControl("cbPosition")

                If ds.Tables(0).Rows.Count > 0 Then
                    gridRow.Selected = True

                    With cbPosition
                        .SelectedValue = Val(ds.Tables(0).Rows(0).Item("BeneficiaryPositionID").ToString)
                    End With

                End If



                'Dim cbPosition As DropDownList = gridRow.FindControl("cbPosition")
                'Dim Check As String = "Select  BeneficiaryPositionID from  BeneficiaryGroup  where GroupID=" & gridRow("GroupID").Text & " and BeneficiaryID= " & objUrlEncoder.Decrypt(Request.QueryString("id"))

                'ds = db.ExecuteDataSet(CommandType.Text, Check)
                'If (ds.Tables(0).Rows.Count > 0) Then
                '    With cbPosition
                '        .SelectedValue = Val(ds.Tables(0).Rows(0).Item("BeneficiaryPositionID").ToString)
                '    End With
                'End If
            Next


        Catch ex As Exception

        End Try


    End Sub

    Public Function UpdateCustomFieldTemplates(ByVal HouseholdID As Long) As Integer

        'Creating a project: 
        '   - Now we know the type, and/or the status, so we need to 
        '     load the relevant custom fields
        'Updating a project: 
        '   - We check if the type/status has changed, and if so, we 
        '     need to load the relevant custom fields for this new 
        '     project type/status.

        Dim NewStatusTemplates As Long = 0, NewTypeTemplates As Long = 0

        If HouseholdID > 0 Then

            Dim objCustomFields As New BusinessLogic.CustomFields.CustomFieldsManager("ConnectionString", CookiesWrapper.thisUserID)

            objCustomFields.UpdateObjectWithStatusTemplates(HouseholdID, "HH", HouseholdID, BusinessLogic.CustomFields.AutomatorTypes.HealthCenter, RowsAffected:=NewStatusTemplates)

        End If

        Return NewStatusTemplates + NewTypeTemplates

    End Function

    Protected Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged

        obj.loadComboBox(cboWard, "SELECT [WardID], [Name] FROM [dbo].[tblWards] WHERE [DistrictID] = " & cboDistrict.SelectedValue, "Name", "WardID")

        LoadGroupsDataGrid()

    End Sub


    Protected Sub cboBeneficiaryType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMapBeneficiaryTo.SelectedIndexChanged

        Select Case cboMapBeneficiaryTo.Text
            Case "N/A"
                lblTest.Text = ""
                lblTest.Visible = False
                cboInstitutionOrSchoolName.Visible = False
            Case "Tertiary Institution"
                lblTest.Text = "Tertiary Institution"
                lblTest.Visible = True
                cboInstitutionOrSchoolName.Visible = True
                LoadCombo(cboInstitutionOrSchoolName, "tblTertiaryInstitution", "Name", "TertiaryInstitutionID")
            Case "School"
                lblTest.Text = "School Name"
                lblTest.Visible = True
                cboInstitutionOrSchoolName.Visible = True
                LoadCombo(cboInstitutionOrSchoolName, "tblSchools", "Name", "SchoolID")
            Case "HealthCenter"
                lblTest.Text = "Health Centre"
                lblTest.Visible = True
                cboInstitutionOrSchoolName.Visible = True
                LoadCombo(cboInstitutionOrSchoolName, "tblHealthCenters", "Name", "HealthCenterID")

                'If cboDistrict.SelectedValue > 0 Then
                '    With cboInstitutionOrSchoolName
                '        Dim objLookup As New BusinessLogic.CommonFunctions
                '        .DataSource = objLookup.Lookup("tblSchools", "SchoolID", "Name", , "DistrictID = " & cboDistrict.SelectedValue).Tables(0)
                '        .DataValueField = "WardID"
                '        .DataTextField = "Name"
                '        .DataBind()

                '        .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '        .SelectedIndex = 0

                '    End With
                'Else
                '    LoadCombo(cboInstitutionOrSchoolName, "tblSchools", "Name", "SchoolID")
                'End If

        End Select


    End Sub


    Protected Sub radBenListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radBenListing.NeedDataSource
        radBenListing.DataSource = ViewState("Beneficiaries")
        'radBenListing.DataBind()
    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click
        Clear()
    End Sub
End Class


