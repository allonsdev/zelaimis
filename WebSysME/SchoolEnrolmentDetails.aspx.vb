Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SchoolEnrolmentDetails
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

        For ctr = 2017 To 2025
            cboYear.Items.Add(ctr)
        Next

        If Not IsNothing(Request.QueryString("id")) Then
            If Not IsPostBack Then
                '  loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

                '   obj.loadComboBox(cboPosition, "SELECT SchoolStaffRoleID, [Description] FROM luSchoolStaffRoles ORDER BY [Description]", "Description", "SchoolStaffRoleID")
                '     obj.loadComboBox(cboQualification, "SELECT SchoolStaffQualificationID, [Description] FROM luSchoolStaffQualifications ORDER BY [Description]", "Description", "SchoolStaffQualificationID")
                radEnrolment.DataSource = String.Empty
                radEnrolment.DataBind()

                loadEnrolmentGrid()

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


        Dim qry As String = ""
        obj.ConnectionString = con

        'qry = "SELECT * FROM tblSchoolEnrolmentDetails WHERE schoolId =" & objUrlEncoder.Decrypt(Request.QueryString("id")) & _
        '    " AND yYear =" & cboYear.Text & " AND tTerm = '" & txtTerm.Text & "' AND tStream = '" & txtStream.Text & "'"


        qry = "DELETE FROM tblSchoolEnrolmentDetails  WHERE schoolId =" & objUrlEncoder.Decrypt(Request.QueryString("id")) & _
        " AND yYear =" & cboYear.Text & " AND tTerm = '" & txtTerm.Text & "' AND tStream = '" & txtStream.Text & "'"

        obj.ExecuteNonQRY(qry)


        qry = "INSERT tblSchoolEnrolmentDetails (schoolId,yYear,tTerm,tStream,totBoys,totGirls,boysDropOuts,boysDropOutCause," & _
                        " girlsDropOuts,girlsDropOutCause,totPrjBoys,totPrjGirls,dateCaptured,capturedBy) VALUES (" & objUrlEncoder.Decrypt(Request.QueryString("id")) & ", " & _
                          Val(cboYear.Text) & " ,'" & txtTerm.Text & "','" & txtStream.Text & "'," & Val(txtTotBoys.Text) & "," & Val(txtTotalGirls.Text) & "," & _
                         Val(txtBoysDO.Text) & ",'" & txtBoysDOCause.Text & "'," & Val(txtGirlsDO.Text) & ",'" & txtGirlsDOCause.Text & "'," & _
                         Val(txtProjectBoys.Text) & "," & Val(txtProjectGirls.Text) & ",'" & Now & "'," & CookiesWrapper.thisUserID & ")"

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("School Enrolment details saved successfully.", MessageTypeEnum.Information)
            loadEnrolmentGrid()

            clearControls()

        Else
            ShowMessage("Error While saving Enrolment details.", MessageTypeEnum.Error)
        End If

    End Sub

    Private Sub clearControls()
        txtTerm.Text = ""
        txtStream.Text = ""
        txtTotBoys.Text = ""
        txtTotalGirls.Text = ""
        txtBoysDO.Text = ""
        txtBoysDOCause.Text = ""
        txtGirlsDO.Text = ""
        txtGirlsDOCause.Text = ""
        txtProjectBoys.Text = ""
        txtProjectGirls.Text = ""
    End Sub

    Private Sub loadEnrolmentGrid()

        Dim qry As String = "SELECT [entryNumber], [yYear], [tTerm], [tStream], [totBoys], [totGirls], [boysDropOuts], [girlsDropOuts]," & _
                            " [totPrjBoys], [totPrjGirls] FROM tblSchoolEnrolmentDetails WHERE [schoolId] = " & objUrlEncoder.Decrypt(Request.QueryString("id"))


        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radEnrolment
            .DataSource = ds
            .DataBind()
        End With

    End Sub


    Protected Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click
        clearControls()
    End Sub

    Private Sub radEnrolment_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radEnrolment.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then

                'Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                'Dim item As GridDataItem = radEnrolment.Items(index)

                'Dim ID As Long = item("entryNumber").Text

                'showEnrolmentDetailsForEdit(ID)

            ElseIf e.CommandName = "Delete" Then
                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radEnrolment.Items(index)

                Dim ID As Long = item("entryNumber").Text

                Dim qry As String = "DELETE FROM tblSchoolEnrolmentDetails WHERE entryNumber =  " & Val(ID)

                obj.ConnectionString = con
                obj.ExecuteNonQRY(qry)

                loadEnrolmentGrid()

            End If

        End If
    End Sub

    Private Sub showEnrolmentDetailsForEdit(EnrolmentId As Long)
        Dim qry As String = "SELECT [entryNumber], [yYear], [tTerm], [tStream], [totBoys], [totGirls], [boysDropOuts], [girlsDropOuts]," & _
                           " [totPrjBoys], [totPrjGirls] FROM tblSchoolEnrolmentDetails WHERE [schoolId] = " & objUrlEncoder.Decrypt(Request.QueryString("id"))


        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            '  txtTerm




        End If


    End Sub
    Protected Sub radEnrolment_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radEnrolment.NeedDataSource

    End Sub
End Class