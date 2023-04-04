Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SchoolInfrastructure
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
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
                Dim qry As String = "SELECT [SchoolInfrastructureCategorID], [Description] FROM luSchoolInfrastructureCategories ORDER BY [Description]"
                obj.loadComboBox(cboCategory, qry, "Description", "Description")
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadInfrastructureList(objUrlEncoder.Decrypt(Request.QueryString("id")))
            End If
        End If
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If cboCategory.Text = "" Then
            ShowMessage("Please select the Infrustructure Category.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboCategory.Text = "--Select--" Then
            ShowMessage("Please specify the Infrustructure Category.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtDesc.Text = "" Then
            ShowMessage("Error While saving infrastructure details.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim qry As String = ""

        If txtInfraID.Text = "" Then
            qry = "INSERT tblSchoolInfrastructure (schoolId,category, [Description], [Status], [statusDate]) VALUES (" &
               txtSchoolID.Text & ",'" & cboCategory.Text & "','" & txtDesc.Text & "','" & txtStatus.Text & "','" & radStatusDate.SelectedDate & "')"
        Else
            qry = "UPDATE tblSchoolInfrastructure SET category = '" & cboCategory.Text & "', Description = '" & txtDesc.Text & _
                "',Status = '" & txtStatus.Text & "', statusDate='" & radStatusDate.SelectedDate & "' WHERE SchoolInfrastructureId = " & txtInfraID.Text
        End If

        Try
           
            obj.ConnectionString = con

            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Infrastructure details saved successfully...", MessageTypeEnum.Information)
                loadInfrastructureList(objUrlEncoder.Decrypt(Request.QueryString("id")))
                clearControls()

            Else
                ShowMessage("Error While saving infrastructure details.", MessageTypeEnum.Error)
            End If
        Catch ex As Exception
            ShowMessage("Error While saving infrastructure details.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub clearControls()

        cboCategory.ClearSelection()
        txtDesc.Text = ""
        txtStatus.Text = ""
        radStatusDate.Clear()
        txtInfraID.Text = ""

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


    End Sub

    Private Sub loadInfrastructureList(ByVal SchoolId As Long)

        Dim qry As String = "Select SchoolInfrastructureId, category, [Description], [Status], [statusDate] FROM tblSchoolInfrastructure WHERE schoolId =" & SchoolId

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radSchoolListing
            .DataSource = ds
            .DataBind()
        End With


        'If obj.ExecuteNonQRY(qry) = 1 Then
        '    ShowMessage("Institution mapped successfully...", MessageTypeEnum.Information)
        'Else
        '    ShowMessage("Error While mapping Institution.", MessageTypeEnum.Error)
        'End If


    End Sub

    Protected Sub cboCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCategory.SelectedIndexChanged

    End Sub

    Private Sub radSchoolListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSchoolListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radSchoolListing.Items(index)
            Dim ID As Long = item("SchoolInfrastructureId").Text

            If e.CommandName = "View" Then

                loadInfrustructureDetailsToEdit(ID)

            ElseIf e.CommandName = "Delete" Then

                Dim qry As String = "DELETE FROM tblSchoolInfrastructure WHERE SchoolInfrastructureId =  " & Val(ID)

                obj.ConnectionString = con
                obj.ExecuteNonQRY(qry)

                loadInfrastructureList(objUrlEncoder.Decrypt(Request.QueryString("id")))

            ElseIf e.CommandName = "LinkedFiles" Then
                Response.Redirect("~/SchoolInfrustructureFiles.aspx?id=" & objUrlEncoder.Encrypt(ID))
            End If

        End If
    End Sub

    Private Sub loadInfrustructureDetailsToEdit(ByVal infraID As Long)

        Dim qry As String = "SELECT   SI.SchoolInfrastructureId, SI.category, SI.Description, SI.Status, SI.statusDate, SI.schoolId, " & _
                            " SIC.SchoolInfrastructureCategorID FROM  dbo.tblSchoolInfrastructure AS SI INNER JOIN " & _
                            " dbo.luSchoolInfrastructureCategories AS SIC ON SI.category = SIC.Description " & _
                            " WHERE  (SI.SchoolInfrastructureId = " & infraID & " ) "


        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                cboCategory.Text = .Item("category")
                txtDesc.Text = .Item("category")
                txtStatus.Text = .Item("Status")
                radStatusDate.SelectedDate = .Item("statusDate")
                txtInfraID.Text = .Item("SchoolInfrastructureId")
            End With

        End If

    End Sub

    Protected Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click
        clearControls()
    End Sub

    Protected Sub radSchoolListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSchoolListing.NeedDataSource

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/SchoolManagement.aspx?id=" & objUrlEncoder.Encrypt(txtSchoolID.Text))
    End Sub
End Class