Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class WarehouseStocksUpdate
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


            With cboCommodity

                .DataSource = objLookup.Lookup("luCommodities", "CommodityID", "Description").Tables(0)
                .DataValueField = "CommodityID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboUnit

                .DataSource = objLookup.Lookup("luCommodityUnits", "CommodityUnitID", "Description").Tables(0)
                .DataValueField = "CommodityUnitID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then

                LoadWarehouseDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

            End If

        End If
    End Sub
    Private Sub LoadWarehouseDetails(warehouseId As Long)
        Dim qry As String = ""

        obj.ConnectionString = con

        qry = "SELECT  W.districtId, W.warehouseName, W.warehouseLocation, W.warehouseSize, W.warehouseDescription, W.contactNumber, " & _
              " W.contactPerson, P.CountryID, C.CountryName, D.Name AS DistrictName FROM  dbo.tblWarehouses AS W INNER JOIN dbo.tblDistricts AS D ON " & _
              " W.districtId = D.DistrictID INNER JOIN  dbo.tblProvinces AS P ON D.ProvinceID = P.ProvinceID INNER JOIN " & _
              " dbo.luCountries AS C ON P.CountryID = C.CountryID WHERE W.wareHouseId = " & warehouseId

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                txtWarehouseId.Text = warehouseId
                txtWarehouseName.Text = .Item("warehouseName")
                txtCountry.Text = .Item("CountryName")
                txtDistrict.Text = .Item("DistrictName")
            End With

            If txtWarehouseId.Text <> "" Then
                loadCommodityStocks()
            End If
        End If

    End Sub

    Protected Sub cmdUpdateStock_Click(sender As Object, e As EventArgs) Handles cmdUpdateStock.Click

        Dim qry As String = ""
        Dim newQty As Long

        If Val(txtUpdateQuantity.Text) = 0 Then
            ShowMessage("Invalid Update Quantity.", MessageTypeEnum.Error)
            Exit Sub
        End If

        If cboMode.Text = "Increase Stock" Then

            newQty = Val(txtQuantityInStock.Text) + Val(txtUpdateQuantity.Text)

        ElseIf cboMode.Text = "Decrease Stock" Then

            newQty = Val(txtQuantityInStock.Text) - Val(txtUpdateQuantity.Text)

            If newQty < 0 Then

                ShowMessage("Error..! The available quantity is insufficient to subtract the requested quantity.", MessageTypeEnum.Error)

                Exit Sub
            End If
        Else
            ShowMessage("Please specify the Mode.", MessageTypeEnum.Error)
            Exit Sub
        End If

        obj.ConnectionString = con

        qry = "SELECT * FROM tblWarehouseStoresStocks WHERE warehouseId = " & txtWarehouseId.Text & " AND commodityId = " & cboCommodity.SelectedValue & _
            " AND UnitId = " & cboUnit.SelectedValue

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            qry = "UPDATE tblWarehouseStoresStocks SET QuantityInStock = " & newQty &
            " , RestockingQuantity = " & Val(txtRestockQty.Text) & ", UpdatedBy =" & CookiesWrapper.thisUserID & ",UpdatedDate = '" & Now & "' " &
            " WHERE warehouseId = " & txtWarehouseId.Text & "  AND commodityId = " & cboCommodity.SelectedValue &
           " AND UnitId = " & cboUnit.SelectedValue

            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Commodity stock quantities successfully updated.", MessageTypeEnum.Information)
                insertWarehouseStockHistory(newQty)
                loadCommodityStocks()
            Else
                ShowMessage("Error while updating commodity stocks.", MessageTypeEnum.Error)
            End If

        Else
            qry = "INSERT tblWarehouseStoresStocks(warehouseId, commodityId, UnitId, QuantityInStock, UpdatedBy, UpdatedDate, RestockingQuantity) " & _
                           " VALUES (" & txtWarehouseId.Text & "," & cboCommodity.SelectedValue & "," & cboUnit.SelectedValue & "," & _
                           newQty & "," & CookiesWrapper.thisUserID & ",'" & Now & "'," & Val(txtRestockQty.Text) & ")"

            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Commodity stock quantities successfully updated.", MessageTypeEnum.Information)
                insertWarehouseStockHistory(newQty)
                loadCommodityStocks()
            Else
                ShowMessage("Error while updating commodity stocks.", MessageTypeEnum.Error)
            End If
        End If

    End Sub

    Private Sub insertWarehouseStockHistory(ByVal newQuantity As Long)

        Try
            Dim qry As String = "INSERT [tblWarehouseStockingHistory] ([warehouseId],[dDate] ,[CommodityId],[UnitId], [description],[entryType], " & _
                                " [qtyChangeMode], [quantityMoved], [oldQty],[newQty], [narration],[transporter], [driver], [transporterContactNo]," & _
                                " [CreatedBy],[CreatedDate]  ) " & _
                                " VALUES (" & txtWarehouseId.Text & ", '" & radDate.SelectedDate & "', '" & cboCommodity.SelectedValue & "', '" & cboUnit.SelectedValue & "', " & _
                                "'" & txtDescription.Text & "','Stock Update', '" & cboMode.Text & "', '" & Val(txtUpdateQuantity.Text) & "'," & _
                                Val(txtQuantityInStock.Text) & ", " & newQuantity & ", '" & txtNarration.Text & "', '', ''," & _
                                " ''," & CookiesWrapper.thisUserID & ", '" & Now & "') "

            obj.ConnectionString = con

            If obj.ExecuteNonQRY(qry) = 1 Then

            Else

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Function getCommodityStockQuantity() As Long

        Dim qry As String = "SELECT QuantityInStock, RestockingQuantity FROM tblWarehouseStoresStocks WHERE warehouseId = " & txtWarehouseId.Text & " AND commodityId = " & cboCommodity.SelectedValue & _
            " AND UnitId =" & cboUnit.SelectedValue

        obj.ConnectionString = con

        txtQuantityInStock.Text = ""
        txtRestockQty.Text = ""

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtQuantityInStock.Text = ds.Tables(0).Rows(0).Item("QuantityInStock")
                txtRestockQty.Text = ds.Tables(0).Rows(0).Item("RestockingQuantity")
            End If

        Catch ex As Exception

        End Try

    End Function

    Protected Sub cboUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUnit.SelectedIndexChanged
        getCommodityStockQuantity()
    End Sub

    Protected Sub cboCommodity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCommodity.SelectedIndexChanged
        getCommodityStockQuantity()
    End Sub


    Private Sub loadCommodityStocks()

        Dim qry As String = "SELECT TOP (100) PERCENT dbo.tblWarehouseStoresStocks.warehouseId, dbo.tblWarehouseStoresStocks.UnitId, " & _
                            " dbo.tblWarehouseStoresStocks.commodityId, dbo.luCommodities.Description AS Commodity, " & _
                            " dbo.luCommodityUnits.Description AS Unit, dbo.tblWarehouseStoresStocks.QuantityInStock, " & _
                            " dbo.tblWarehouseStoresStocks.RestockingQuantity FROM            dbo.tblWarehouseStoresStocks INNER JOIN " & _
                            " dbo.luCommodityUnits ON dbo.tblWarehouseStoresStocks.UnitId = dbo.luCommodityUnits.CommodityUnitID INNER JOIN " & _
                            " dbo.luCommodities ON dbo.tblWarehouseStoresStocks.commodityId = dbo.luCommodities.CommodityID " & _
                            " WHERE(dbo.tblWarehouseStoresStocks.warehouseId = " & txtWarehouseId.Text & ")"

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                radFileListing.DataSource = ds
                radFileListing.DataBind()
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cboMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMode.SelectedIndexChanged

        If cboMode.Text = "--Select--" Then
            lblStockQuantity.Text = ""
            txtUpdateQuantity.Enabled = False
            txtUpdateQuantity.Text = ""
        Else
            txtUpdateQuantity.Enabled = True
            lblStockQuantity.Text = cboMode.Text
        End If

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/WarehouseDetails.aspx?WrHseID=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))
    End Sub

End Class