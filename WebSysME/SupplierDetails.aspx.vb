
Imports BusinessLogic
Imports System.IO
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class SupplierDetails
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
        If Not IsPostBack Then
            loadQueries()
            obj.loadComboBox(cboTypeOfBusiness, "SELECT [TypeOfBusinessID], [Description] FROM [luTypeOfBusiness]", "Description", "TypeOfBusinessID")
            obj.loadComboBox(cboTechDocsLanguages, "SELECT [LanguageID], [Description] FROM [luLanguages]", "Description", "LanguageID")
            obj.loadComboBox(cboWorkingLanguage, "SELECT [LanguageID], [Description] FROM [luLanguages]", "Description", "LanguageID")

            If Not IsNothing(Request.QueryString("SuppId")) Then
                '    loadSchoolDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
                loadExistingSupplierDetails(objUrlEncoder.Decrypt(Request.QueryString("SuppId")))


            End If
        End If
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = ""

        If txtSupplierID.Text = "" Then
            'qry = "INSERT tblSuppliers (Supplier,physicalAddress,contactNo1,contactNo2,contactPerson,emailAddress)" & _
            '              " VALUES('" & txtName.Text & "','" & txtAddress.Text & "','" & txtPhoneNo1.Text & _
            '              "','" & txtPhoneNo2.Text & "','" & txtContactPerson.Text & "','" & txtEmail.Text & "')"

            qry = "INSERT [tblSuppliers] ([Supplier] ,	[physicalAddress] ,	[contactNo1] ,	[contactNo2] ,	[contactPerson] ," & _
                    " [emailAddress],	TypeOfBusinessID ,	yYearEstablished ,	numOfPermEmployees ,licenseRegNo , " & _
                    " VATNum ,techDocsLanguagesID ,workingLanguageID ,annualValue ,bankName ,	swift ,	accountName , " & _
                    " accountNumber ,	branchName ,branchAddress ,	accountCurrency ,recentIntContracts ,recentDisputes , " & _
                    " profMembership) VALUES " &
                    " ('" & txtName.Text & "' ,	'" & txtAddress.Text & "' ,	'" & txtPhoneNo1.Text & "',	'" & txtPhoneNo2.Text & _
                    "' ,'" & txtContactPerson.Text & "' , '" & txtEmail.Text & "',	" & cboTypeOfBusiness.SelectedValue & _
                    " ,	" & Val(txtYearEstablished.Text) & " ," & Val(txtNoOfFulltimeEmployees.Text) & " ,'" & txtRegNo.Text & "' ,'" & _
                    txtVATNo.Text & "'," & cboTechDocsLanguages.SelectedValue & "," & cboWorkingLanguage.SelectedValue & _
                    " ,'" & Val(txtAnnualReturns.Text) & "','" & txtBankName.Text & "','" & txtSwift.Text & "','" & txtAccountName.Text & _
                    "','" & txtAccountNumber.Text & "','" & txtBranchName.Text & "','" & txtBranchAddress.Text & "','" & txtAccountCurrency.Text & _
                    "','" & txtExperience.Text & "','" & txtDisputes.Text & "' ,'" & txtMembership.Text & "')"


        Else
            qry = "UPDATE tblSuppliers SET Supplier ='" & txtName.Text & "' ,physicalAddress='" & txtAddress.Text & "',contactNo1='" & txtPhoneNo1.Text & _
                   "',contactNo2='" & txtPhoneNo2.Text & "',contactPerson='" & txtContactPerson.Text & "',emailAddress='" & txtAddress.Text & "'," & _
                    "TypeOfBusinessID = " & cboTypeOfBusiness.SelectedValue & ", yYearEstablished = " & Val(txtYearEstablished.Text) & _
                    ", numOfPermEmployees = " & Val(txtNoOfFulltimeEmployees.Text) & ", licenseRegNo = '" & txtRegNo.Text & "', " & _
                    " VATNum = '" & txtVATNo.Text & "' ,techDocsLanguagesID = " & cboTechDocsLanguages.SelectedValue & _
                    " ,workingLanguageID = " & cboWorkingLanguage.SelectedValue & " ,annualValue ='" & Val(txtAnnualReturns.Text) & _
                    "' ,bankName = '" & txtBankName.Text & "',	swift = '" & txtSwift.Text & "',	accountName = '" & txtAccountName.Text & _
                    "', accountNumber = '" & txtAccountNumber.Text & "',	branchName = '" & txtBranchName.Text & "' ,branchAddress = '" & txtBranchAddress.Text & _
                    "' ,	accountCurrency = '" & txtAccountCurrency.Text & "',recentIntContracts = '" & txtExperience.Text & _
                    "' ,recentDisputes = '" & txtDisputes.Text & "' , profMembership = '" & txtMembership.Text & "' " & _
                  " WHERE supplierId =  " & Val(txtSupplierID.Text)
        End If

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            insertSupplierCategories()
            If txtSupplierID.Text = "" Then
                ' txtSupplierID.Text = supplierId
                Dim x As Long = getSupplierId()
                If x <> 0 Then
                    txtSupplierID.Text = x
                    ShowMessage("Supplier details successfully saved.", MessageTypeEnum.Information)
                    '  Request.QueryString("SuppId") = objUrlEncoder.Encrypt(txtSupplierID.Text)
                Else
                    ShowMessage("Supplier details successfully saved, but the application has failed to long the Supplier ID.", MessageTypeEnum.Information)
                End If
            Else
                ShowMessage("Supplier details successfully saved.", MessageTypeEnum.Information)
                '  Request.QueryString("SuppId") = objUrlEncoder.Encrypt(txtSupplierID.Text)
            End If
        Else
            ShowMessage("Error while saving supplier details.", MessageTypeEnum.Error)
        End If

    End Sub

    Private Function getSupplierId() As Long

        Dim qry As String = "SELECT TOP 1 supplierId FROM tblSuppliers WHERE Supplier = '" & txtName.Text & "'"

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)
            If ds.Tables(0).Rows.Count > 0 Then
                getSupplierId = ds.Tables(0).Rows(0).Item("supplierId")
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try

    End Function

    Private Sub loadExistingSupplierDetails(ByVal supplierId As Long)

        Dim qry As String = "SELECT * FROM tblSuppliers WHERE supplierId = " & supplierId

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtSupplierID.Text = supplierId
                txtName.Text = ds.Tables(0).Rows(0).Item("Supplier")
                txtContactPerson.Text = ds.Tables(0).Rows(0).Item("contactPerson")
                txtAddress.Text = ds.Tables(0).Rows(0).Item("physicalAddress")
                txtEmail.Text = ds.Tables(0).Rows(0).Item("emailAddress")
                txtPhoneNo1.Text = ds.Tables(0).Rows(0).Item("contactNo1")
                txtPhoneNo2.Text = ds.Tables(0).Rows(0).Item("contactNo2")
                cboTypeOfBusiness.SelectedValue = ds.Tables(0).Rows(0).Item("TypeOfBusinessID")
                txtYearEstablished.Text = ds.Tables(0).Rows(0).Item("yYearEstablished")
                txtNoOfFulltimeEmployees.Text = ds.Tables(0).Rows(0).Item("numOfPermEmployees")
                txtRegNo.Text = ds.Tables(0).Rows(0).Item("licenseRegNo")
                txtVATNo.Text = ds.Tables(0).Rows(0).Item("VATNum")
                cboTechDocsLanguages.SelectedValue = ds.Tables(0).Rows(0).Item("techDocsLanguagesID")
                cboWorkingLanguage.SelectedValue = ds.Tables(0).Rows(0).Item("workingLanguageID")
                txtAnnualReturns.Text = ds.Tables(0).Rows(0).Item("annualValue")
                txtBankName.Text = ds.Tables(0).Rows(0).Item("bankName")
                txtSwift.Text = ds.Tables(0).Rows(0).Item("swift")
                txtAccountName.Text = ds.Tables(0).Rows(0).Item("accountName")
                txtAccountNumber.Text = ds.Tables(0).Rows(0).Item("accountNumber")
                txtBranchName.Text = ds.Tables(0).Rows(0).Item("branchName")
                txtBranchAddress.Text = ds.Tables(0).Rows(0).Item("branchAddress")
                txtAccountCurrency.Text = ds.Tables(0).Rows(0).Item("accountCurrency")
                txtExperience.Text = ds.Tables(0).Rows(0).Item("recentIntContracts")
                txtDisputes.Text = ds.Tables(0).Rows(0).Item("recentDisputes")
                txtMembership.Text = ds.Tables(0).Rows(0).Item("profMembership")

                loadSelectedSupplierCategories()
                loadSupplierFiles(supplierId)

            End If
        Catch ex As Exception
            ShowMessage("Error while loading supplier details.", MessageTypeEnum.Error)
        End Try
    End Sub

    Private Sub insertSupplierCategories()
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM tblSupplierSupplierCategories WHERE supplierId ='" & txtSupplierID.Text & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwSupplierCategories.Items
                If gridRow.Selected Then
                    sqlQry = "INSERT tblSupplierSupplierCategories (supplierId, supplierCategoryId) VALUES ('" & txtSupplierID.Text & "'," & gridRow("SupplierCategoryId").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub

    Private Sub loadSelectedSupplierCategories()
        Dim sqlQry As String = ""
        On Error Resume Next
        For Each gridRow As GridDataItem In gwSupplierCategories.Items
            gridRow.Selected = False
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tblSupplierSupplierCategories WHERE supplierId ='" & txtSupplierID.Text & "' AND supplierCategoryId =" & gridRow("SupplierCategoryId").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub


    Private Sub loadQueries()

        Dim qry As String = "SELECT 0 AS [Select], [SupplierCategoryID] AS SupplierCategoryID, [Description] AS SupplierCategory FROM [dbo].[luSupplierCategory] "

        loadGrids(qry, gwSupplierCategories)

    End Sub

    Private Sub loadGrids(ByVal qry As String, gwList As RadGrid)

        obj.ConnectionString = con

        With gwList
            Try
                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
                .DataSource = ds
                .DataBind()
            Catch ex As Exception
                'log.Error(ex.Message)
            End Try
        End With

    End Sub

    Protected Sub cmdAttach_Click(sender As Object, e As EventArgs) Handles cmdAttach.Click

        ' If IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("SuppId"))) Then

        If txtSupplierID.Text = "" Then
            ShowMessage("ERROR!.. Could not find the Supplier Id.", MessageTypeEnum.Error)
            Exit Sub
        End If

        If IsNumeric(Val(txtSupplierID.Text)) Then

            If fuUpload.HasFile Then

                Dim ObjectTypeID As Integer = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 ObjectTypeID FROM luObjectTypes WHERE Description = 'Supplier File'")

                Try

                    Dim FilePath As String = IO.Path.GetFileName(fuUpload.FileName)
                    Dim Ext As String = IO.Path.GetExtension(FilePath)

                    fuUpload.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext, ObjectTypeID)

                Catch ex As Exception

                    '  log.Error(ex)
                    ShowMessage("Error while uplading file...", MessageTypeEnum.Error)

                End Try

            Else

                ShowMessage("No file selected...", MessageTypeEnum.Error)

            End If

        Else

            ShowMessage("The application could not establish the Supplier ID!...", MessageTypeEnum.Warning)

        End If



    End Sub

    Private Sub Save(ByVal FilePath As String, ByVal Ext As String, ByVal ObjectTypeID As Long)

        Dim FileType As Long = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 FileTypeID FROM luFileTypes where Description = 'Supplier File'")

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objFiles

            .FileID = 0
            .FileDate = Now
            .FileTypeID = FileType
            .Title = txtTitle.Text
            .Author = CookiesWrapper.thisUserName
            .Description = txtFileDescription.Text
            .FilePath = FilePath
            .FileExtension = Ext
            .AuthorOrganization = ""

            If .Save() Then

                Dim objObjects As New BusinessLogic.DocumentObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjects

                    .ObjectTypeID = ObjectTypeID
                    ' .ObjectID = objUrlEncoder.Decrypt(Request.QueryString("SuppId"))
                    .ObjectID = txtSupplierID.Text
                    .DocumentID = objFiles.FileID

                    If .Save() Then

                        ShowMessage("File uploaded successfully...", MessageTypeEnum.Information)
                        loadSupplierFiles(txtSupplierID.Text)

                    Else

                        ShowMessage("File upload failed...", MessageTypeEnum.Error)

                    End If

                End With

            Else

                ShowMessage("Operation failed!...", MessageTypeEnum.Error)

            End If

        End With

    End Sub

    Private Sub loadSupplierFiles(ByVal SupplierID As Long)

        Dim qry As String = "SELECT  dbo.tblFiles.FileID, dbo.tblFiles.FilePath, dbo.tblFiles.Title, dbo.tblFiles.Author, " & _
                            " dbo.tblFiles.Description, dbo.tblFiles.CreatedDate  FROM   dbo.tblDocumentObjects INNER JOIN " & _
                       "  dbo.luObjectTypes ON dbo.tblDocumentObjects.ObjectTypeID = dbo.luObjectTypes.ObjectTypeID INNER JOIN " & _
                       "  dbo.tblSuppliers ON dbo.tblDocumentObjects.ObjectID = dbo.tblSuppliers.SupplierId INNER JOIN " & _
                     "    dbo.tblFiles ON dbo.tblDocumentObjects.DocumentID = dbo.tblFiles.FileID " & _
                    " WHERE        (dbo.luObjectTypes.Description = 'Supplier File') AND (dbo.tblSuppliers.SupplierId = " & SupplierID & ") "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        radFileListing.DataSource = ds
        radFileListing.DataBind()

    End Sub

    Private Sub radFileListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radFileListing.ItemCommand

        If e.CommandName = "Download" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radFileListing.Items(index)
            Dim FilePath As String

            FilePath = Server.HtmlDecode(item("FilePath").Text)

            With Response

                .Clear()
                .ClearContent()
                .ClearHeaders()
                .BufferOutput = True

            End With

            If File.Exists(Request.PhysicalApplicationPath & FilePath) Or File.Exists(Server.MapPath("~/FileUploads/" & FilePath)) Then

                Dim oFileStream As FileStream
                Dim fileLen As Long

                Try

                    oFileStream = File.Open(Server.MapPath("~/FileUploads/" & FilePath), FileMode.Open, FileAccess.Read, FileShare.None)
                    fileLen = oFileStream.Length

                    Dim ByteFile(fileLen - 1) As Byte

                    If fileLen > 0 Then
                        oFileStream.Read(ByteFile, 0, oFileStream.Length - 1)
                        oFileStream.Close()

                        With Response

                            .AddHeader("Content-Disposition", "attachment; filename=" & FilePath.Replace(" ", "_"))
                            .ContentType = "application/octet-stream"
                            .BinaryWrite(ByteFile)
                            '.WriteFile(Server.MapPath("~/FileUploads/" & FilePath))
                            .End()
                            HttpContext.Current.ApplicationInstance.CompleteRequest()

                        End With

                    Else
                        '  log.Error("Empty File...")
                    End If

                Catch ex As Exception

                End Try

            Else

                ShowMessage("Error: File not found!!!", MessageTypeEnum.Error)

            End If
        End If

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)
            Dim FileID As Integer

            FileID = Server.HtmlDecode(item1("FileID").Text)

            'loadSupplierFiles(FileID)

        End If
    End Sub

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

    End Sub
End Class