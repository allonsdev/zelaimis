Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class tertiaryInstitutionsControl
    Inherits System.Web.UI.UserControl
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

            With cboProvince

                .DataSource = objLookup.Lookup("tblProvinces", "ProvinceID", "Name").Tables(0)
                .DataValueField = "ProvinceID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboSchoolType

                .DataSource = objLookup.Lookup("luTertiaryInstitutionTypes", "TertiaryInstitutionTypeID", "Description").Tables(0)
                .DataValueField = "TertiaryInstitutionTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboOrganizationType

                .DataSource = objLookup.Lookup("luOrganizationTypes", "OrganizationTypeID", "Description").Tables(0)
                .DataValueField = "OrganizationTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then

                ' LoadSchools(objUrlEncoder.Decrypt(Request.QueryString("id")))
                LoadInstitutions(objUrlEncoder.Decrypt(Request.QueryString("id")))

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

    Public Function Save() As Boolean

        Try

            Dim objInstitution As New TertiaryInstitution(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objInstitution
                Dim instID As String = txtSchoolID.Text
                .InstitutionID = IIf(IsNumeric(txtSchoolID.Text), txtSchoolID.Text, 0)
                If cboWard.SelectedIndex > -1 Then .WardID = cboWard.SelectedValue
                If cboSchoolType.SelectedIndex > -1 Then .InstitutionTypeID = cboSchoolType.SelectedValue
                .StaffCompliment = IIf(IsNumeric(txtStaffCompliment.Text), txtStaffCompliment.Text, 0)
                .NoOfMaleStudents = IIf(IsNumeric(txtNoOfMaleStudents.Text), txtNoOfMaleStudents.Text, 0)
                .NoOfFemaleStudents = IIf(IsNumeric(txtNoOfFemaleStudents.Text), txtNoOfFemaleStudents.Text, 0)
                .TotalEnrollment = IIf(IsNumeric(txtTotalEnrollment.Text), txtTotalEnrollment.Text, 0)
                .Longitude = IIf(IsNumeric(txtLongitude.Text), txtLongitude.Text, 0)
                .Latitude = IIf(IsNumeric(txtLatitude.Text), txtLatitude.Text, 0)
                .Name = txtName.Text
                .ContactPerson = txtContactPerson.Text
                .ContactDesignation = txtDesignation.Text
                .ContactNumber = txtContactNumber.Text
                .ContactEmail = txtEmailAddress.Text

                If .Save Then

                    If Not IsNumeric(txtSchoolID.Text) OrElse Trim(txtSchoolID.Text) = 0 Then txtSchoolID.Text = .InstitutionID
                    ShowMessage("Institution saved successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Error saving institution details", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        Save()
    End Sub


    Public Function LoadInstitutions(ByVal InstitutionID As Long) As Boolean

        Try

            Dim objInstitution As New TertiaryInstitution(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objInstitution

                If .Retrieve(InstitutionID) Then

                    LoadCombo()

                    'txtSchoolID.Text = .InstitutionID
                    txtSchoolID.Text = InstitutionID
                    If Not IsNothing(cboProvince.Items.FindByValue(.ProvinceID)) Then cboProvince.SelectedValue = .ProvinceID
                    If Not IsNothing(cboDistrict.Items.FindByValue(.DistrictID)) Then cboDistrict.SelectedValue = .DistrictID
                    If Not IsNothing(cboWard.Items.FindByValue(.WardID)) Then cboWard.SelectedValue = .WardID
                    If Not IsNothing(cboSchoolType.Items.FindByValue(.InstitutionTypeID)) Then cboSchoolType.SelectedValue = .InstitutionTypeID
                    txtStaffCompliment.Text = .StaffCompliment
                    txtNoOfMaleStudents.Text = .NoOfMaleStudents
                    txtNoOfFemaleStudents.Text = .NoOfFemaleStudents
                    txtTotalEnrollment.Text = .TotalEnrollment
                    txtLongitude.Text = .Longitude
                    txtLatitude.Text = .Latitude
                    txtName.Text = .Name
                    txtContactPerson.Text = .ContactPerson
                    txtDesignation.Text = .ContactDesignation
                    txtContactNumber.Text = .ContactNumber
                    txtEmailAddress.Text = .ContactEmail
                    ShowMessage("Tertiary Institutions loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to load Tertiary Institutions", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

   


    Protected Sub cboOrganizationType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOrganizationType.SelectedIndexChanged

        Dim qry As String = "SELECT [Name], [OrganizationID] FROM [dbo].[tblOrganization] WHERE [OrganizationTypeID] = " & cboOrganizationType.SelectedValue & "   ORDER BY [Name] "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With cboOrganizationName

            .DataSource = ds
            .DataValueField = "OrganizationID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub btnMap_Click(sender As Object, e As EventArgs) Handles btnMap.Click

        If txtSchoolID.Text = "" Then
            lblError.Text = "The Institution ID has not been identified."
        ElseIf cboOrganizationName.Text = "" Then
            lblError.Text = "Specify the name of organization to map the Institution to."
        End If

        Dim qry As String = "INSERT tblTertiaryInstitutionOrganization (InstitutionId,OrganizationID) VALUES (" & txtSchoolID.Text & "," & cboOrganizationName.SelectedValue & ") "

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("Institution mapped successfully...", MessageTypeEnum.Information)
        Else
            ShowMessage("Error while mapping Institution.", MessageTypeEnum.Error)
        End If

    End Sub

    Protected Sub lnkStudentsList_Click(sender As Object, e As EventArgs) Handles lnkStudentsList.Click
        Response.Redirect("~/TertiaryInstituteStudentsList.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))

        'TertiaryInstitutionStaffList
    End Sub

    Protected Sub lnkStaffMemersList_Click(sender As Object, e As EventArgs) Handles lnkStaffMemersList.Click
        Response.Redirect("~/TertiaryInstitutionStaffList.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub
End Class