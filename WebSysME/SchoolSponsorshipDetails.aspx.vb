
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SchoolSponsorshipDetails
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
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

                obj.loadComboBox(cboProject, "SELECT [Name], [Project] FROM [dbo].[tblProjects]", "Name", "Project")
                '     obj.loadComboBox(cboQualification, "SELECT SchoolStaffQualificationID, [Description] FROM luSchoolStaffQualifications ORDER BY [Description]", "Description", "SchoolStaffQualificationID")
                radList.DataSource = String.Empty
                radList.DataBind()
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

End Class