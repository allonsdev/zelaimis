Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SchoolStudentsList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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
                '  loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadSchoolStudentsList()
                '   obj.loadComboBox(cboPosition, "SELECT SchoolStaffRoleID, [Description] FROM luSchoolStaffRoles ORDER BY [Description]", "Description", "SchoolStaffRoleID")
                '     obj.loadComboBox(cboQualification, "SELECT SchoolStaffQualificationID, [Description] FROM luSchoolStaffQualifications ORDER BY [Description]", "Description", "SchoolStaffQualificationID")

            End If
        End If
    End Sub

    Private Sub loadSchoolStudentsList()

        Dim qry As String = "SELECT dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
                            "dbo.tblBeneficiaries.DateOfBirth, dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, " &
                            "dbo.tblBeneficiaries.SectionName, dbo.tblHealthStatus.Description AS HealthStatus, dbo.tblDisabilityStatus.Description " &
                            " AS DisabilityStatus, dbo.tblOrphanhood.Description AS OrphanhoodStatus FROM            dbo.tblBeneficiaries INNER JOIN " &
                       "  dbo.tblHealthStatus ON dbo.tblBeneficiaries.HealthStatus = dbo.tblHealthStatus.ObjectID INNER JOIN " &
                       "  dbo.tblDisabilityStatus ON dbo.tblBeneficiaries.DisabilityStatus = dbo.tblDisabilityStatus.ObjectID INNER JOIN " &
                       "  dbo.tblOrphanhood ON dbo.tblBeneficiaries.Opharnhood = dbo.tblOrphanhood.ObjectID " &
                        " WHERE(dbo.tblBeneficiaries.SchoolId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")   ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname"

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            With radSchoolListing
                .DataSource = ds
                .DataBind()
            End With

        Catch ex As Exception
            ShowMessage("Error While loading School students list.", MessageTypeEnum.Error)
        End Try



    End Sub


    Protected Sub radSchoolListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSchoolListing.NeedDataSource

        Dim qry As String = "SELECT dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
                           "dbo.tblBeneficiaries.DateOfBirth, dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, " &
                           "dbo.tblBeneficiaries.SectionName, dbo.tblHealthStatus.Description AS HealthStatus, dbo.tblDisabilityStatus.Description " &
                           " AS DisabilityStatus, dbo.tblOrphanhood.Description AS OrphanhoodStatus FROM            dbo.tblBeneficiaries INNER JOIN " &
                      "  dbo.tblHealthStatus ON dbo.tblBeneficiaries.HealthStatus = dbo.tblHealthStatus.ObjectID INNER JOIN " &
                      "  dbo.tblDisabilityStatus ON dbo.tblBeneficiaries.DisabilityStatus = dbo.tblDisabilityStatus.ObjectID INNER JOIN " &
                      "  dbo.tblOrphanhood ON dbo.tblBeneficiaries.Opharnhood = dbo.tblOrphanhood.ObjectID " &
                       " WHERE(dbo.tblBeneficiaries.SchoolId = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")   ORDER BY dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname"

        Try
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            With radSchoolListing
                .DataSource = ds

            End With

        Catch ex As Exception
            ShowMessage("Error While loading School students list.", MessageTypeEnum.Error)
        End Try
    End Sub

End Class