Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ExDirectoryVendors
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet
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

        If Not IsPostBack Then
            loadExDirectoryVendors()
        End If

    End Sub

    Private Sub loadExDirectoryVendors()

        Dim qry As String = "SELECT TOP (100) PERCENT SupplierId, Supplier, physicalAddress, contactNo1, contactNo2, contactPerson, emailAddress, yYearEstablished, licenseRegNo, VATNum
                             FROM     dbo.tblSuppliers   WHERE  (ExDirectory = 1)   ORDER BY Supplier"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        radSuppliersListing.DataSource = ds
        '   Session("Suppliers") = ds
        radSuppliersListing.DataBind()

    End Sub

    Protected Sub cmdSaveFile_Click(sender As Object, e As EventArgs) Handles cmdSaveFile.Click

        If txtSupplierName.Text = "" Then
            ShowMessage("Please enter the supplier's name, it cannot be empty", MessageTypeEnum.Error)
            Exit Sub
        End If

        If VendorExists() Then
            ShowMessage("There already exists on the Suppliers lsit a vendor with a similar name.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Try

            Dim qry As String = "INSERT  tblSuppliers   (Supplier,physicalAddress, contactNo1, contactPerson,emailAddress, ExDirectory,licenseRegNo, VATNum  )
                           VALUES  ('" & txtSupplierName.Text & "','" & txtSupplierAddress.Text & "', '" & txtContactNumber.Text &
                           "', '" & txtContactPerson.Text & "','" & txtEmailAddress.Text & "', 1,'" & txtLicenseRegNo.Text & "', '" & txtVATNum.Text & "')"

            db.ExecuteNonQuery(CommandType.Text, qry)

            loadExDirectoryVendors()

            ShowMessage("ExDirectory Supplier/Vendor added successfully.", MessageTypeEnum.Information)

        Catch ex As Exception

            ShowMessage("Error while save ExDirectory Supplier/Vendor.", MessageTypeEnum.Error)

        End Try

    End Sub

    Private Function VendorExists() As Boolean

        Try

            Dim qry As String = "SELECT * FROM tblSuppliers WHERE  Supplier ='" & txtSupplierName.Text & "'"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            Return False
        End Try

    End Function

End Class