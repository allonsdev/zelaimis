Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class SuppliersListing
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


            Dim objLookup As New BusinessLogic.CommonFunctions
            ' Dim qry As String = "SELECT 0 AS [Select], [SupplierCategoryID] AS SupplierCategoryID, [Description] AS SupplierCategory FROM [dbo].[luSupplierCategory] "

            With cboSupplierCategory

                .DataSource = objLookup.Lookup("luSupplierCategory", "SupplierCategoryID", "Description").Tables(0)
                .DataValueField = "SupplierCategoryID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            manageAddNewControl()

            loadSuppliersList()

        End If


        '  Dim qry As String = "SELECT 0 AS [Select], [SupplierCategoryID] AS SupplierCategoryID, [Description] AS SupplierCategory FROM [dbo].[luSupplierCategory] "

    End Sub

    Private Sub manageAddNewControl()
        '  Dim objFunctionality As New 
        '  Dim objFunctionality As New BusinessLogic.MyFunctionality(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        '   cmdNew.Visible = objFunctionality.allowedThroughGroupRole(CookiesWrapper.thisUserID, CookiesWrapper.StaffRoleID, objFunctionality.getFunctionalityIDFromName("Proc_CanAddNewSuppliersVendors"))

    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/SupplierDetails.aspx")

    End Sub

    Private Sub loadSuppliersList()

        Dim qry As String = "SELECT TOP (100) PERCENT dbo.tblSuppliers.SupplierId, dbo.tblSuppliers.Supplier, dbo.luSupplierRegistrationStatus.RegStatus AS RegistrationStatus, dbo.tblSuppliers.physicalAddress, dbo.tblSuppliers.contactNo1, dbo.tblSuppliers.contactNo2, 
                  dbo.tblSuppliers.contactPerson, dbo.tblSuppliers.emailAddress, dbo.luTypeOfBusiness.Description AS TypeOfBusiness, dbo.tblSuppliers.yYearEstablished, dbo.tblSuppliers.licenseRegNo, dbo.tblSuppliers.VATNum
FROM     dbo.luSupplierRegistrationStatus LEFT OUTER JOIN
                  dbo.tblSupplierRegistrationStatuses ON dbo.luSupplierRegistrationStatus.StatusID = dbo.tblSupplierRegistrationStatuses.RegistrationStatusID RIGHT OUTER JOIN
                  dbo.tblSuppliers INNER JOIN
                  dbo.luTypeOfBusiness ON dbo.tblSuppliers.TypeOfBusinessID = dbo.luTypeOfBusiness.TypeOfBusinessID ON dbo.tblSupplierRegistrationStatuses.SupplierID = dbo.tblSuppliers.SupplierId
ORDER BY dbo.tblSuppliers.Supplier"

        'tblSupplierRegistrationStatuses
        If chkFilterBySupplierCategory.Checked = True Then

            If cboSupplierCategory.SelectedValue > 0 Then

                qry = "Select dbo.tblSuppliers.SupplierId, dbo.tblSuppliers.Supplier, dbo.tblSuppliers.physicalAddress," &
                                " dbo.tblSuppliers.contactNo1, dbo.tblSuppliers.contactNo2, dbo.tblSuppliers.contactPerson, " &
                             " dbo.tblSuppliers.emailAddress, dbo.luTypeOfBusiness.Description As TypeOfBusiness, " &
                             " dbo.tblSuppliers.yYearEstablished, dbo.tblSuppliers.licenseRegNo, dbo.tblSuppliers.VATNum " &
                            " FROM            dbo.tblSuppliers INNER JOIN " &
                            " dbo.luTypeOfBusiness On dbo.tblSuppliers.TypeOfBusinessID = dbo.luTypeOfBusiness.TypeOfBusinessID " &
                            "  WHERE  SupplierId In   ( Select supplierId FROM  tblSupplierSupplierCategories WHERE supplierCategoryId = " & cboSupplierCategory.SelectedValue & " )        " &
                            " ORDER BY dbo.tblSuppliers.Supplier "


                qry = "SELECT TOP (100) PERCENT dbo.tblSuppliers.SupplierId, dbo.tblSuppliers.Supplier, dbo.luSupplierRegistrationStatus.RegStatus AS RegistrationStatus, dbo.tblSuppliers.physicalAddress, dbo.tblSuppliers.contactNo1, dbo.tblSuppliers.contactNo2, 
                    dbo.tblSuppliers.contactPerson, dbo.tblSuppliers.emailAddress, dbo.luTypeOfBusiness.Description AS TypeOfBusiness, dbo.tblSuppliers.yYearEstablished, dbo.tblSuppliers.licenseRegNo, dbo.tblSuppliers.VATNum
                    FROM     dbo.luSupplierRegistrationStatus LEFT OUTER JOIN
                    dbo.tblSupplierRegistrationStatuses ON dbo.luSupplierRegistrationStatus.StatusID = dbo.tblSupplierRegistrationStatuses.RegistrationStatusID RIGHT OUTER JOIN
                    dbo.tblSuppliers INNER JOIN
                    dbo.luTypeOfBusiness ON dbo.tblSuppliers.TypeOfBusinessID = dbo.luTypeOfBusiness.TypeOfBusinessID ON dbo.tblSupplierRegistrationStatuses.SupplierID = dbo.tblSuppliers.SupplierId
                    WHERE  tblSuppliers.SupplierId In   ( Select supplierId FROM  tblSupplierSupplierCategories WHERE supplierCategoryId = " & cboSupplierCategory.SelectedValue & " )        " &
                    " ORDER BY dbo.tblSuppliers.Supplier"

            Else
                ShowMessage("Please specify a valid Supplier Category.", MessageTypeEnum.Information)
                Exit Sub
            End If


        End If

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        radSuppliersListing.DataSource = ds
        Session("Suppliers") = ds
        radSuppliersListing.DataBind()


    End Sub

    Private Sub radSuppliersListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radSuppliersListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then
                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radSuppliersListing.Items(index)

                Dim SupplierID As Long = Server.HtmlDecode(item("SupplierID").Text)


                Response.Redirect("~/SupplierDetails.aspx?SuppId=" & objUrlEncoder.Encrypt(SupplierID))
            ElseIf e.CommandName = "ReviewRegStatus" Then
                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radSuppliersListing.Items(index)

                Dim SupplierID As Long = Server.HtmlDecode(item("SupplierID").Text)

                '        Dim objFunctionality As New BusinessLogic.MyFunctionality(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                '    If objFunctionality.allowedThroughGroupRole(CookiesWrapper.thisUserID, CookiesWrapper.StaffRoleID, objFunctionality.getFunctionalityIDFromName("Proc_CanAddNewSuppliersVendors")) Then

                Response.Redirect("~/VendorRegistrationStatusReview.aspx?id=" & objUrlEncoder.Encrypt(SupplierID))

                '  Else

                '  ShowMessage("You do not have permissions to review Suppliers/Vendors Registration Status.", MessageTypeEnum.Warning)

                'End If

            End If

            End If
    End Sub

    Protected Sub radSuppliersListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radSuppliersListing.NeedDataSource
        radSuppliersListing.DataSource = Session("Suppliers")
    End Sub

    Protected Sub chkFilterBySupplierCategory_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterBySupplierCategory.CheckedChanged

        If chkFilterBySupplierCategory.Checked = True Then
            cboSupplierCategory.Enabled = True
            If cboSupplierCategory.Text = "" Then Exit Sub
        Else
            cboSupplierCategory.ClearSelection()
            cboSupplierCategory.Enabled = False

        End If



        loadSuppliersList()

    End Sub

    Protected Sub cboSupplierCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSupplierCategory.SelectedIndexChanged

        loadSuppliersList()

    End Sub


End Class