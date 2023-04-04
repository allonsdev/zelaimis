
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class WarehouseDetails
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

            With cboCountry

                .DataSource = objLookup.Lookup("luCountries", "CountryID", "CountryName").Tables(0)
                .DataValueField = "CountryID"
                .DataTextField = "CountryName"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '.SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("WrHseID")) Then

                loadWarehouseDetails()

                If txtWarehouseId.Text <> "" Then
                    loadCommodityStocks()

                    radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
                    radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False

                End If
            End If

        End If

    End Sub


    Private Sub loadWarehouseDetails()

        Dim qry As String = "SELECT W.districtId, W.warehouseName, W.warehouseLocation, W.warehouseSize, W.warehouseDescription, W.contactNumber, " & _
              " W.contactPerson, P.CountryID FROM dbo.tblWarehouses AS W INNER JOIN dbo.tblDistricts AS D ON W.districtId = " & _
              " D.DistrictID INNER JOIN  dbo.tblProvinces AS P ON D.ProvinceID = P.ProvinceID WHERE W.warehouseId = " & objUrlEncoder.Decrypt(Request.QueryString("WrHseID"))


        Try
            obj.ConnectionString = con
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    txtWarehouseId.Text = objUrlEncoder.Decrypt(Request.QueryString("WrHseID"))
                    cboCountry.SelectedValue = .Item("CountryID")
                    loadCountryDistricts()
                    cboDistrict.SelectedValue = .Item("districtId")
                    txtWarehouseName.Text = .Item("warehouseName")
                    txtLocation.Text = .Item("warehouseLocation")
                    txtWarehouseSize.Text = .Item("warehouseSize")
                    txtDescriptionComments.Text = .Item("warehouseDescription")
                    txtContactNumber.Text = .Item("contactNumber")
                    txtContactPerson.Text = .Item("contactPerson")
                End With



                ShowMessage("Warehouse details successfully loaded.", MessageTypeEnum.Information)

            End If
        Catch ex As Exception
            ShowMessage("Error while loading Warehouse details.", MessageTypeEnum.Error)
        End Try

    End Sub
    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = ""
        If IsNothing(Request.QueryString("WrHseID")) Then
            qry = "INSERT tblWarehouses (districtId,warehouseName,warehouseLocation,warehouseSize,warehouseDescription,contactNumber,contactPerson)" & _
                                " VALUES(" & cboDistrict.SelectedValue & ",'" & txtWarehouseName.Text & "','" & txtLocation.Text & "','" & txtWarehouseSize.Text & _
                                "','" & txtDescriptionComments.Text & "','" & txtContactNumber.Text & "','" & txtContactPerson.Text & "')"

        Else
            qry = "UPDATE tblWarehouses SET districtId =" & cboDistrict.SelectedValue & ",warehouseName ='" & txtWarehouseName.Text & "',warehouseLocation ='" & txtLocation.Text & "'," & _
                " warehouseSize ='" & txtWarehouseSize.Text & "',warehouseDescription ='" & txtDescriptionComments.Text & "',contactNumber ='" & txtContactNumber.Text & "',contactPerson = '" & txtContactPerson.Text & "' " & _
            " WHERE [wareHouseId] = " & (objUrlEncoder.Decrypt(Request.QueryString("WrHseID")))

        End If

        obj.ConnectionString = con

        Try
            If obj.ExecuteNonQRY(qry) = 1 Then
                ShowMessage("Warehouse details successfully saved.", MessageTypeEnum.Information)
                Dim x As Long = getWarehouseId()
                If x <> 0 Then
                    txtWarehouseId.Text = x
                End If
            Else
                ShowMessage("Error while trying to save Warehouse details.", MessageTypeEnum.Error)
            End If
        Catch ex As Exception
            ShowMessage("Error while trying to save Warehouse details.", MessageTypeEnum.Error)
        End Try


    End Sub


    Private Function getWarehouseId() As Long

        Dim qry As String = "SELECT TOP 1 wareHouseId FROM tblWarehouses ORDER BY wareHouseId DESC"
        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("wareHouseId")
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try

    End Function


   
    Protected Sub cboCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCountry.SelectedIndexChanged
        loadCountryDistricts()
    End Sub

    Private Sub loadCountryDistricts()
        With cboDistrict
            Dim sql As String = "SELECT D.DistrictID, D.Name FROM dbo.luCountries INNER JOIN dbo.tblProvinces ON " & _
                                " dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
                                " dbo.tblDistricts AS D ON dbo.tblProvinces.ProvinceID = D.ProvinceID " & _
                                " WHERE luCountries.CountryID = " & cboCountry.SelectedValue & "   ORDER BY D.Name"

            .DataSource = db.ExecuteDataSet(CommandType.Text, sql)
            .DataValueField = "DistrictID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With
    End Sub

    Private Sub loadCommodityStocks()

        Dim qry As String = "SELECT  dbo.luCountries.CountryName AS Country, dbo.tblDistricts.Name AS District, " & _
                            " dbo.tblWarehouseStoresStocks.warehouseId, dbo.tblWarehouses.warehouseName AS Warehouse, " & _
                            " dbo.tblWarehouses.warehouseLocation AS Location, dbo.tblWarehouses.warehouseSize AS WarehouseSize, " & _
                            " dbo.luCommodities.Description AS Commodity, dbo.luCommodities.CommodityId, dbo.luCommodityUnits.Description AS Unit, " & _
                            " dbo.luCommodityUnits.CommodityUnitID,   dbo.tblWarehouseStoresStocks.QuantityInStock, dbo.tblWarehouseStoresStocks.RestockingQuantity " & _
                            " FROM            dbo.luCountries INNER JOIN " & _
                         "  dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN  " & _
                          " dbo.tblWarehouseStoresStocks INNER JOIN  " & _
                         "  dbo.tblWarehouses ON dbo.tblWarehouseStoresStocks.warehouseId = dbo.tblWarehouses.wareHouseId INNER JOIN  " & _
                         "  dbo.tblDistricts ON dbo.tblWarehouses.districtId = dbo.tblDistricts.DistrictID ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID INNER JOIN  " & _
                         "  dbo.luCommodityUnits ON dbo.tblWarehouseStoresStocks.UnitId = dbo.luCommodityUnits.CommodityUnitID INNER JOIN  " & _
                         "  dbo.luCommodities ON dbo.tblWarehouseStoresStocks.commodityId = dbo.luCommodities.CommodityID INNER JOIN  " & _
                         "  dbo.tblStaffMemberCountries ON dbo.luCountries.CountryID = dbo.tblStaffMemberCountries.CountryId  " & _
                          " WHERE        (dbo.tblStaffMemberCountries.UserId = " & CookiesWrapper.thisUserID & ") AND dbo.tblWarehouseStoresStocks.warehouseId = " & Val(txtWarehouseId.Text)

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count Then
                radWarehousesListing.DataSource = ds
                radWarehousesListing.DataBind()
            Else
                radWarehousesListing.DataSource = String.Empty
                radWarehousesListing.DataBind()
            End If

            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = True
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = True

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub lnkUpdateStocks_Click(sender As Object, e As EventArgs) Handles lnkUpdateStocks.Click

        If IsNumeric(txtWarehouseId.Text) Then
            '  Response.Redirect("~/WarehouseStocksUpdate.aspx?id=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))
            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = True
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = True

        End If

    End Sub

    Protected Sub lnkStockingHistory_Click(sender As Object, e As EventArgs) Handles lnkStockingHistory.Click

        If IsNumeric(txtWarehouseId.Text) Then

            Response.Redirect("~/WarehouseStockingHistory.aspx?id=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))

        End If
    End Sub

    Protected Sub lnkDispatchStocks_Click(sender As Object, e As EventArgs) Handles lnkDispatchStocks.Click

        If IsNumeric(txtWarehouseId.Text) Then

            Response.Redirect("~/StockDispatch.aspx?id=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))

        End If

    End Sub

    Protected Sub lnkReceiveStocks_Click(sender As Object, e As EventArgs) Handles lnkReceiveStocks.Click
        If IsNumeric(txtWarehouseId.Text) Then

            Response.Redirect("~/DispatchedCommodities.aspx?id=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))

        End If
    End Sub

    Protected Sub cmdUpdateStocks_Click(sender As Object, e As EventArgs) Handles cmdUpdateStocks.Click


        If txtWarehouseId.Text = "" Then
            ShowMessage("Invalid WarehouseID.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Try

            For Each gridRow As GridDataItem In radWarehousesListing.Items

                Dim txtNewStockQty As TextBox = gridRow.FindControl("NewStockQty")
                Dim txtNarration As TextBox = gridRow.FindControl("Narration")
                Dim cMode As String = ""
                Dim qry As String = ""

                If txtNewStockQty.Text <> "" And Val(txtNewStockQty.Text) >= 0 Then
                    If Val(txtNewStockQty.Text) <> Val(gridRow("QuantityInStock").Text) Then
                        Dim x As Long = Val(txtNewStockQty.Text) - Val(gridRow("QuantityInStock").Text)
                        If x > 0 Then
                            cMode = "Increase Stock"
                        ElseIf x < 0 Then
                            cMode = "Decrease Stock"
                        End If

                        qry = "UPDATE tblWarehouseStoresStocks SET QuantityInStock = " & Val(txtNewStockQty.Text) & _
                       " , UpdatedBy =" & CookiesWrapper.thisUserID & ",UpdatedDate = '" & Now & "' " &
                       " WHERE warehouseId = " & gridRow("WarehouseId").Text & "  AND commodityId = " & gridRow("CommodityId").Text & _
                      " AND UnitId = " & gridRow("CommodityUnitID").Text & " "

                        obj.ConnectionString = con

                        obj.ExecuteNonQRY(qry)

                        insertWarehouseStockHistory(Val(txtNewStockQty.Text), gridRow("WarehouseId").Text, Now, gridRow("CommodityId").Text, gridRow("CommodityUnitID").Text, cMode, Val(txtNewStockQty.Text) - Val(gridRow("QuantityInStock").Text), Val(gridRow("QuantityInStock").Text), Val(gridRow("QuantityInStock").Text), txtNarration.Text)

                    End If
                End If
            Next

            loadCommodityStocks()

            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False

        Catch
            ShowMessage("Error while updating stocks.", MessageTypeEnum.Error)
        End Try
    End Sub

    Private Sub insertWarehouseStockHistory(ByVal newQuantity As Long, warehouseId As Long, dtDate As Date, commodity As String, unit As String, updateMode As String, qty As Long, oldQty As Long, newQty As Long, narration As String)

        Try
            Dim qry As String = "INSERT [tblWarehouseStockingHistory] ([warehouseId],[dDate] ,[CommodityId],[UnitId], [description],[entryType], " & _
                                " [qtyChangeMode], [quantityMoved], [oldQty],[newQty], [narration],[transporter], [driver], [transporterContactNo]," & _
                                " [CreatedBy],[CreatedDate]  ) " & _
                                " VALUES (" & warehouseId & ", '" & dtDate & "', '" & commodity & "', '" & unit & "', " & _
                                "'','Stock Update', '" & updateMode & "', '" & Val(qty) & "'," & _
                                Val(oldQty) & ", " & newQty & ", '" & narration & "', '', ''," & _
                                " ''," & CookiesWrapper.thisUserID & ", '" & Now & "') "

            obj.ConnectionString = con

            If obj.ExecuteNonQRY(qry) = 1 Then

            Else

            End If
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cmdHideColumns_Click(sender As Object, e As EventArgs) Handles cmdHideColumns.Click
        radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
        radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False
    End Sub

    Private Sub radWarehousesListing_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radWarehousesListing.ItemDataBound
        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item
            If Val(gridItem("RestockingQuantity").Text) <> 0 Then
                If Val(gridItem("RestockingQuantity").Text) > Val(gridItem("QuantityInStock").Text) Then
                    gridItem.BackColor = Drawing.Color.Red
                Else
                    If Val(gridItem("QuantityInStock").Text) / Val(gridItem("RestockingQuantity").Text) <= 1.5 Then
                        gridItem.BackColor = Drawing.Color.Orange
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub radWarehousesListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radWarehousesListing.NeedDataSource

    End Sub

    Protected Sub lnkNewStocks_Click(sender As Object, e As EventArgs) Handles lnkNewStocks.Click
        If IsNumeric(txtWarehouseId.Text) Then
            Response.Redirect("~/WarehouseStocksUpdate.aspx?id=" & objUrlEncoder.Encrypt(txtWarehouseId.Text))
        End If
    End Sub


    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/WarehousesList.aspx")
    End Sub



End Class