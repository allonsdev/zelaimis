Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SchoolStaffMemberDetails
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
        If Not IsNothing(Request.QueryString("id")) Then
            If Not IsPostBack Then
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadSchoolStaffList()
                ' loadInfrastructureList(objUrlEncoder.Decrypt(Request.QueryString("id")))

                '[luSchoolStaffQualifications]
                '[luSchoolStaffRoles]
                'SchoolStaffQualificationID
                '[Description]
                obj.loadComboBox(cboPosition, "SELECT SchoolStaffRoleID, [Description] FROM luSchoolStaffRoles ORDER BY [Description]", "Description", "SchoolStaffRoleID")
                obj.loadComboBox(cboQualification, "SELECT SchoolStaffQualificationID, [Description] FROM luSchoolStaffQualifications ORDER BY [Description]", "Description", "SchoolStaffQualificationID")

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

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click


        If txtFirstName.Text = "" Then
            ShowMessage("Please enter the Firstname.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtSurname.Text = "" Then
            ShowMessage("Please enter the Surname.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboSex.Text = "" Or cboSex.Text = "--Select--" Then
            ShowMessage("Please specify the Sex.", MessageTypeEnum.Error)
            Exit Sub
        End If



        Dim qry As String = ""
        If txtStaffMemberID.Text = "" Then
            qry = "INSERT [tblSchoolStaff] ([SchoolID], [SchoolStaffRoleID], [FirstName], [Surname], [NationalIDNo], [Sex], [SchoolStaffQualificationId],contactNumber) " &
                                "VALUES(" & objUrlEncoder.Decrypt(Request.QueryString("id")) & ", " & cboPosition.SelectedValue & ", '" & txtFirstName.Text & "', '" & txtSurname.Text & _
                                "', '" & txtNationalIdNo.Text & "', '" & cboSex.Text & "', " & cboQualification.SelectedValue & ",'" & txtContactNo.Text & "')"
        Else
            qry = "UPDATE tblSchoolStaff SET SchoolStaffRoleID = '" & cboPosition.SelectedValue & "',  FirstName = '" & txtFirstName.Text & _
                "', Surname = '" & txtSurname.Text & "',NationalIDNo = '" & txtNationalIdNo.Text & "', " & _
                "Sex = '" & cboSex.Text & "', SchoolStaffQualificationId = " & cboQualification.SelectedValue & ", contactNumber = '" & txtContactNo.Text & "'   WHERE [SchoolStaffID] = " & txtStaffMemberID.Text
        End If

        Try
            obj.ConnectionString = con
            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("School teacher details saved successfully...", MessageTypeEnum.Information)
                loadSchoolStaffList()

                clearControls()

            Else
                ShowMessage("Error While saving School teacher details.", MessageTypeEnum.Error)
            End If
        Catch ex As Exception
            ShowMessage("Error While saving School teacher details.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub clearControls()

        cboPosition.ClearSelection()
        txtFirstName.Text = ""
        txtSurname.Text = ""
        txtNationalIdNo.Text = ""
        cboSex.ClearSelection()
        cboQualification.ClearSelection()
        txtEmailAddress.Text = ""
        cboQualification.ClearSelection()
        txtAddress.Text = ""
        txtStaffID.Text = ""
        txtStaffMemberID.Text = ""
        txtContactNo.Text = ""

    End Sub
    Private Sub loadSchoolStaffList()
        Dim qry As String = "SELECT dbo.tblSchoolStaff.SchoolStaffID, dbo.luSchoolStaffRoles.Description AS Position, dbo.tblSchoolStaff.FirstName, " &
                            " dbo.tblSchoolStaff.Surname, dbo.tblSchoolStaff.NationalIDNo, dbo.tblSchoolStaff.Sex, dbo.luSchoolStaffQualifications.Description " &
                            " AS Qualification FROM dbo.tblSchoolStaff INNER JOIN  dbo.luSchoolStaffQualifications ON " &
                            " dbo.tblSchoolStaff.SchoolStaffQualificationId = dbo.luSchoolStaffQualifications.SchoolStaffQualificationID INNER JOIN " &
                            " dbo.luSchoolStaffRoles ON dbo.tblSchoolStaff.SchoolStaffRoleID = dbo.luSchoolStaffRoles.SchoolStaffRoleID " &
                            " WHERE (dbo.tblSchoolStaff.SchoolID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")"
        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            With radSchoolListing
                .DataSource = ds
                .DataBind()
            End With

        Catch ex As Exception
            ShowMessage("Error While loading School staff list.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub radSchoolListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSchoolListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radSchoolListing.Items(index)

                Dim ID As Long = item("SchoolStaffId").Text

                loadStaffDetailsToEdit(ID)

            ElseIf e.CommandName = "Delete" Then
                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radSchoolListing.Items(index)

                Dim ID As Long = item("SchoolStaffID").Text

                Dim qry As String = "DELETE FROM tblSchoolStaff WHERE SchoolStaffID =  " & Val(ID)

                obj.ConnectionString = con
                obj.ExecuteNonQRY(qry)

                loadSchoolStaffList()

                clearControls()

            End If

        End If
    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/SchoolManagement.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub

    Private Sub loadStaffDetailsToEdit(ByVal StaffID As Long)

        Dim qry As String = "SELECT        SchoolStaffID, SchoolID, SchoolStaffRoleID, FirstName, Surname, NationalIDNo, " & _
                            " Sex, SchoolStaffQualificationId, contactNumber FROM dbo.tblSchoolStaff " & _
                            " WHERE        (SchoolStaffID = " & StaffID & " ) "


        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                On Error Resume Next
                cboPosition.SelectedValue = .Item("SchoolStaffRoleID")
                txtFirstName.Text = .Item("FirstName")
                txtSurname.Text = .Item("Surname")
                txtNationalIdNo.Text = .Item("NationalIDNo")
                cboSex.Text = .Item("Sex")

                ' txtEmailAddress.Text = .Item("category")
                cboQualification.SelectedValue = .Item("SchoolStaffQualificationId")
                ' txtAddress.Text = .Item("category")
                txtStaffID.Text = .Item("SchoolStaffID")
                txtStaffMemberID.Text = .Item("SchoolStaffID")
                txtContactNo.Text = .Item("contactNumber")

            End With

        End If

    End Sub

    
    Protected Sub radSchoolListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSchoolListing.NeedDataSource

    End Sub

    Protected Sub cmdClearCancel_Click(sender As Object, e As EventArgs) Handles cmdClearCancel.Click
        clearControls()
    End Sub
End Class


