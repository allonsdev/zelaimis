
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Public Class CaseManagementDetails
    Inherits System.Web.UI.Page

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Private PermissionMsg As String = "?"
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsNothing(Request.QueryString("id")) And Not IsPostBack Then

            loadBeneficiaryDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
            obj.loadComboBox(cboCaseType, "SELECT [CaseTypeID], [CaseType] FROM [dbo].[luCaseTypes] ORDER BY [CaseType]", "CaseTypeID", "CaseType")

        End If

    End Sub

    Private Sub loadBeneficiaryDetails(ByVal benId As Long)

        Dim sql As String = "Select  dbo.tblBeneficiaries.BeneficiaryID, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, " &
                             " dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.DateOfBirth, dbo.tblBeneficiaries.NationlIDNo, " &
                             " dbo.tblBeneficiaries.ContactNo, dbo.tblSchools.Name, dbo.luCountries.CountryName FROM  " &
                             " dbo.tblBeneficiaries LEFT OUTER JOIN dbo.luCountries On dbo.tblBeneficiaries.CountryOfOriginID = " &
                             " dbo.luCountries.CountryID LEFT OUTER JOIN dbo.tblSchools On dbo.tblBeneficiaries.SchoolId = dbo.tblSchools.SchoolID " &
                             " WHERE(dbo.tblBeneficiaries.BeneficiaryID = " & benId & ")"

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(sql)

            If ds.Tables(0).Rows.Count > 0 Then
                txtFirstName.Text = ds.Tables(0).Rows(0).Item("FirstName")
                txtSurname.Text = ds.Tables(0).Rows(0).Item("Surname")
                txtDOB.Text = ds.Tables(0).Rows(0).Item("DateOfBirth")
                txtSex.Text = ds.Tables(0).Rows(0).Item("Sex")
                txtCountryOfOrigin.Text = ds.Tables(0).Rows(0).Item("CountryName")
                txtNationalIDNo.Text = ds.Tables(0).Rows(0).Item("NationlIDNo")
                ' txtDistrict.Text = ds.Tables(0).Rows(0).Item("School")
                '  txtWard.Text = ds.Tables(0).Rows(0).Item("School")
                txtSection.Text = ds.Tables(0).Rows(0).Item("SectionName")
                txtSchool.Text = ds.Tables(0).Rows(0).Item("School")
            End If
        Catch ex As Exception
            '  ShowMessage("Error While loading School details.", MessageTypeEnum.Error)
        End Try
    End Sub

    Protected Sub btnSaveHeader_Click(sender As Object, e As EventArgs) Handles btnSaveHeader.Click

        Dim qry As String = " INSERT tbl_CaseMgtCaseDetails (beneficiaryId,dateFirstReported,caseTypeId,caseDetails) " &
                            " VALUES (" & Request.QueryString("id") & ",'" & rdDateFirstReported.SelectedDate & "'," & cboCaseType.SelectedValue & ",'" & txtCaseDetails.Text & "') "

        Try
            obj.ConnectionString = con
            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Case Management details successfully saved.", MessageTypeEnum.Error)
                'Proceed to lock controls
            Else
                ShowMessage("Error While saving Case Management details.", MessageTypeEnum.Error)
            End If

        Catch ex As Exception
            ShowMessage("Error While saving Case Management details.", MessageTypeEnum.Error)
        End Try

    End Sub








End Class