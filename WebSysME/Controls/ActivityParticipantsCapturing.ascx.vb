Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class ActivityParticipantsCapturing
    Inherits System.Web.UI.UserControl
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    'Dim audit As New UserAudit(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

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

        If Not IsPostBack Then
            Dim objLookup As New BusinessLogic.CommonFunctions
            Dim qry As String = "SELECT [Name],DistrictID FROM tblDistricts  WHERE districtID IN (select [DistrictId] FROM [dbo].[tblCountryProjectDistricts] WHERE [countryProjectId] = " & objUrlEncoder.Decrypt(Request.QueryString("id")) &
            ")  
                  ORDER BY tblDistricts.[Name] "

            With cboDistrict

                .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
                .DataValueField = "DistrictID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            For ctr = 1930 To 2015
                cboYearOfBirth.Items.Add(ctr)
            Next
        End If

    End Sub
    Private Sub saveProjectObject(ByVal projectID As Long, ByVal ObjectTypeID As Long, ByVal ObjectID As Long)

        Dim qry As String = "DELETE FROM tblProjectObjects WHERE ProjectID = " & projectID & " AND  ObjectID = " & ObjectID & " AND ObjectTypeID =  9"

        db.ExecuteNonQuery(CommandType.Text, qry)

        qry = "INSERT tblProjectObjects (ProjectID,ObjectID,ObjectTypeID )   VALUES  (" & projectID & "," & ObjectID & ", 9 )"

        db.ExecuteNonQuery(CommandType.Text, qry)

    End Sub

    Private Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click
        If validSave() = False Then Exit Sub

        If ClientExists(txtNationalIDNo.Text) = True Then
            updateExistingBeneficiary()
        Else
            insertNewBeneficiary()
        End If

        loadParticipants()
    End Sub

    Private Function validSave() As Boolean

        validSave = False


        If cboWard.Text = "" Then
            ShowMessage("Please enter the Ward. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtFirstName.Text = "" Then
            ShowMessage("Please enter the First Name. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtSurname.Text = "" Then
            ShowMessage("Please enter the Surname. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboGender.Text = "" Then
            ShowMessage("Please specify the Gender. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboGender.Text = "--Select--" Then
            ShowMessage("Please specify valid Gender.", MessageTypeEnum.Error)
            Exit Function
        ElseIf cboAgeCategory.SelectedValue = "" Then
            ShowMessage("Please enter the Age Category. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtHouseholdID.Text = "" Then
            ShowMessage("Please enter the Household ID. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf txtNationalIDNo.Text = "" Then
            ShowMessage("Please enter the National ID Number. It cannot be empty.", MessageTypeEnum.Error)
            Exit Function
        ElseIf Len(txtNationalIDNo.Text) < 12 Then
            ShowMessage("Invalid National ID NUmber.", MessageTypeEnum.Error)
            Exit Function
        End If

        validSave = True

    End Function

    Private Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged
        Dim qry As String = "SELECT [Name],WardID FROM tblWards  WHERE districtID = " & cboDistrict.SelectedValue

        With cboWard

            .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
            .DataValueField = "WardID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With
    End Sub
    Private Sub ClearControls()

        txtFirstName.Text = ""
        txtSurname.Text = ""
        cboGender.SelectedIndex = -1
        cboYearOfBirth.SelectedIndex = -1
        txtHouseholdID.Text = ""
        txtNationalIDNo.Text = ""
        txtContactNo.Text = ""

    End Sub


    Private Sub updateExistingBeneficiary()

        Try
            If InsertBeneficiaryParticipation(beneficiaryIDFromNationalID(txtNationalIDNo.Text), 2) = True Then

                saveProjectObject(Val(objUrlEncoder.Decrypt(Request.QueryString("id"))), 9, beneficiaryIDFromNationalID(txtNationalIDNo.Text))
                'Dim name As String = txtFirstName.Text & " " & txtSurname.Text
                'audit.insertAuditEntry(Today(), CookiesWrapper.thisUserID, "Participants Capturing", " Pre-exiting participant participation")
                ShowMessage("Beneficiary pre-existed! Participation record added successfully.", MessageTypeEnum.Information)
                ClearControls()
            Else
                ShowMessage("ERROR while adding Beneficiary Participation Record.", MessageTypeEnum.Error)
            End If

        Catch ex As Exception
            ShowMessage("ERROR while saving Beneficiary details.", MessageTypeEnum.Error)
        End Try

    End Sub


    Private Sub insertNewBeneficiary()

        Dim beneficiaryID As Long = 0
        Dim qry As String = "  INSERT tblBeneficiaries  ([FirstName],[Surname], [Sex],[DateOfBirth] , [NationlIDNo], [ContactNo],[wardID],[AgeCategory])
                             VALUES ('" & txtFirstName.Text & "','" & txtSurname.Text & "','" & cboGender.Text & "','" & cboYearOfBirth.Text &
                             "' , '" & txtNationalIDNo.Text & "','" & txtContactNo.Text & "'," & cboWard.SelectedValue & ",'" & cboAgeCategory.SelectedValue & "'); Select Scope_Identity() "

        beneficiaryID = db.ExecuteScalar(CommandType.Text, qry)

        saveProjectObject(Val(objUrlEncoder.Decrypt(Request.QueryString("id"))), 9, beneficiaryID)
        Try
            If InsertBeneficiaryParticipation(beneficiaryIDFromNationalID(txtNationalIDNo.Text), 2) = True Then
                'audit.insertAuditEntry(Today(), CookiesWrapper.thisUserID, "Participants Upload", "Added pareticipant " & txtFirstName.Text & " " & txtSurname.Text & " (" & txtNationalIDNo.Text & ") ")
                ShowMessage("Participant and Participation Added successfully.", MessageTypeEnum.Information)
                ClearControls()
            Else
                ShowMessage("ERROR while adding Beneficiary Participation Record.", MessageTypeEnum.Error)
            End If

        Catch ex As Exception
            ShowMessage("ERROR while saving Beneficiary details.", MessageTypeEnum.Error)
        End Try

    End Sub


    Private Function InsertBeneficiaryParticipation(ByVal BeneficiaryID As Long, ByVal AttendantTypeID As Long) As Boolean


        Dim qry As String = "DELETE FROM tblGeneralActivityAttendants WHERE GeneralActivityID = " & CookiesWrapper.GeneralActivityID &
            " AND AttendantTypeID = " & AttendantTypeID & " AND AttendantID = " & BeneficiaryID
        Try
            db.ExecuteNonQuery(CommandType.Text, qry)

            qry = "INSERT tblGeneralActivityAttendants ([GeneralActivityID],[AttendantTypeID],[AttendantID]) 
                             VALUES (" & CookiesWrapper.GeneralActivityID & "," & AttendantTypeID & "," & BeneficiaryID & ")"

            db.ExecuteNonQuery(CommandType.Text, qry)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Private Function beneficiaryIDFromNationalID(ByVal nationalID As String) As Long

        Dim qry As String = "Select [BeneficiaryID] FROM tblBeneficiaries WHERE NationlIDNo = '" & nationalID & "' "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("BeneficiaryID")
        Else
            Return 0
        End If

    End Function
    Private Function ClientExists(ByVal nationalIDNo As String) As Boolean

        Dim qry As String = "SELECT * FROM  tblBeneficiaries   WHERE NationlIDNo = '" & nationalIDNo & "'"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub loadParticipants()

        Dim sql As String = "SELECT DISTINCT TOP (100) PERCENT dbo.Appointments.ActivityID, dbo.Appointments.ID AS ObjectID, " &
            " dbo.Appointments.ActivitySite AS Location, dbo.Appointments.Start AS StartDate, dbo.Appointments.[End] AS EndDate, " &
            "dbo.Appointments.Subject, dbo.Appointments.Description AS Activity, dbo.luActivityStatus.Description AS ActivityStatus, " &
            " dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.ContactNo, " &
            " dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.AgeCategory, dbo.tblBeneficiaries.BeneficiaryID  FROM     dbo.Appointments INNER JOIN " &
            " dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID INNER JOIN " &
            " dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
            " dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID " &
            " WHERE  (dbo.Appointments.ID = " & CookiesWrapper.GeneralActivityID & ") ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "


        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        Session("Participants") = ds

        With radParticipants
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Private Sub radParticipants_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radParticipants.NeedDataSource
        radParticipants.DataSource = Session("Participants")
    End Sub
End Class
