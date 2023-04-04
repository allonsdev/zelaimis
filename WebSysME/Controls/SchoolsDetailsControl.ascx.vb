Imports BusinessLogic
Imports Microsoft.Practices.EnterpriseLibrary.Data

Partial Class SchoolsDetailsControl
    Inherits System.Web.UI.UserControl

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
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

            Dim objLookup As New BusinessLogic.CommonFunctions

            Dim qry As String = "SELECT  CountryID , [CountryName] AS Name FROM luCountries WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"
            With cboCountry
                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "CountryID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboSchoolType

                .DataSource = objLookup.Lookup("luSchoolTypes", "SchoolTypeID", "Description").Tables(0)
                .DataValueField = "SchoolTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With
            If Not IsNothing(Request.QueryString("id")) Then

                LoadSchools(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadStudents(objUrlEncoder.Decrypt(Request.QueryString("id")))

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

    Public Function LoadSchools(ByVal SchoolID As Long) As Boolean

        Try

            Dim objSchools As New Schools(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objSchools

                If .Retrieve(SchoolID) Then

                    LoadCombo()

                    txtSchoolID.Text = .SchoolID
                    'CountryID
                    If Not IsNothing(cboCountry.Items.FindByValue(.CountryID)) Then cboCountry.SelectedValue = .CountryID

                    loadCountryProvinces()

                    If Not IsNothing(cboProvince.Items.FindByValue(.ProvinceID)) Then cboProvince.SelectedValue = .ProvinceID

                    loadProvinceDistricts()

                    If Not IsNothing(cboDistrict.Items.FindByValue(.DistrictID)) Then cboDistrict.SelectedValue = .DistrictID

                    loadDistrictWards()

                    If Not IsNothing(cboWard.Items.FindByValue(.WardID)) Then cboWard.SelectedValue = .WardID

                    If Not IsNothing(cboSchoolType.Items.FindByValue(.SchoolTypeID)) Then cboSchoolType.SelectedValue = .SchoolTypeID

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

                    ShowMessage("Schools loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to load Schools", MessageTypeEnum.Error)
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

            Dim objSchools As New Schools(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objSchools

                .SchoolID = IIf(IsNumeric(txtSchoolID.Text), txtSchoolID.Text, 0)
                If cboWard.SelectedIndex > -1 Then .WardID = cboWard.SelectedValue
                If cboSchoolType.SelectedIndex > -1 Then .SchoolTypeID = cboSchoolType.SelectedValue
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

                    If Not IsNumeric(txtSchoolID.Text) OrElse Trim(txtSchoolID.Text) = 0 Then txtSchoolID.Text = .SchoolID
                    ShowMessage("Schools saved successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Error saving details", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Sub Clear()

        txtSchoolID.Text = ""
        If Not IsNothing(cboWard.Items.FindByValue("")) Then
            cboWard.SelectedValue = ""
        ElseIf Not IsNothing(cboWard.Items.FindByValue(0)) Then
            cboWard.SelectedValue = 0
        Else
            cboWard.SelectedIndex = -1
        End If
        If Not IsNothing(cboSchoolType.Items.FindByValue("")) Then
            cboSchoolType.SelectedValue = ""
        ElseIf Not IsNothing(cboSchoolType.Items.FindByValue(0)) Then
            cboSchoolType.SelectedValue = 0
        Else
            cboSchoolType.SelectedIndex = -1
        End If
        txtStaffCompliment.Text = 0
        txtNoOfMaleStudents.Text = 0
        txtNoOfFemaleStudents.Text = 0
        txtTotalEnrollment.Text = 0
        txtLongitude.Text = 0.0
        txtLatitude.Text = 0.0
        txtName.Text = ""

    End Sub

    Private Sub cboProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProvince.SelectedIndexChanged
        loadProvinceDistricts()
    End Sub

    Private Sub loadProvinceDistricts()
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

        loadDistrictWards()

    End Sub

    Private Sub loadDistrictWards()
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
    Private Sub loadStudents(ByVal SchoolID As Long)
        'RetrieveStudents
        ' Dim objSchools As New BusinessLogic.Schools(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim objSchoolStudents As New BusinessLogic.Schools(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        With radSchoolListing
            .DataSource = objSchoolStudents.RetrieveStudents(SchoolID).Tables(0)
            .DataBind()
            ' ViewState("SchoolsList") = .DataSource
        End With
    End Sub

    Protected Sub lnkStaffList_Click(sender As Object, e As EventArgs) Handles lnkStaffList.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolStaffMemberDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub lnkSponsorship_Click(sender As Object, e As EventArgs) Handles lnkSponsorship.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolSponsorshipDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub lnkSoftware_Click(sender As Object, e As EventArgs) Handles lnkSoftware.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolBasedProjectActivityDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub lnkEnrollmentHistory_Click(sender As Object, e As EventArgs) Handles lnkEnrollmentHistory.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolEnrolmentDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub lnkInfrustructure_Click(sender As Object, e As EventArgs) Handles lnkInfrustructure.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolInfrastructure.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
        ' Response.Redirect("~/TertiaryInstitutionStaffList.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        Save()
    End Sub

    Protected Sub cboCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCountry.SelectedIndexChanged
        loadCountryProvinces()
    End Sub
    Private Sub loadCountryProvinces()
        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboCountry.SelectedIndex > 0 Then

            With cboProvince

                .DataSource = objLookup.Lookup("tblProvinces", "ProvinceID", "Name", , "CountryID = " & cboCountry.SelectedValue).Tables(0)
                .DataValueField = "ProvinceID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If
    End Sub
    Protected Sub lnkStudentsList_Click(sender As Object, e As EventArgs) Handles lnkStudentsList.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/SchoolStudentsList.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))

       
    End Sub


    Protected Sub lnkSchoolWarehouse_Click(sender As Object, e As EventArgs) Handles lnkSchoolWarehouse.Click
        If txtSchoolID.Text = "" Then Exit Sub
        Response.Redirect("~/WarehouseDetails.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Protected Sub cmdPickCoordinates_Click(sender As Object, e As EventArgs) Handles cmdPickCoordinates.Click
        Response.Redirect("~/CoordinatePicker.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub
End Class


