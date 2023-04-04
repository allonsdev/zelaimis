
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class WebForm3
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
            loadWarehouseStocks()

            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False
        End If

    End Sub

    Protected Sub cmdShow_Click(sender As Object, e As EventArgs) Handles cmdShow.Click

        radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = True
        radWarehousesListing.MasterTableView.GetColumn("Narration").Display = True
        'Narration
    End Sub

    Protected Sub cmdHide_Click(sender As Object, e As EventArgs) Handles cmdHide.Click
        radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
        radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try

            For Each gridRow As GridDataItem In radWarehousesListing.Items

                Dim txtNewStockQty As TextBox = gridRow.FindControl("NewStockQty")
                Dim txtNarration As TextBox = gridRow.FindControl("Narration")
                Dim cMode As String = ""
                Dim qry As String = ""

                If txtNewStockQty.Text <> "" Then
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

            loadWarehouseStocks()

            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False

        Catch
            ShowMessage("Error while updating stocks.", MessageTypeEnum.Error)
        End Try


        '        ShowMessage("Please specify the Mode.", MessageTypeEnum.Error)
        '        Exit Sub
        '    End If

        '    obj.ConnectionString = con

        '    qry = "SELECT * FROM tblWarehouseStoresStocks WHERE warehouseId = " & txtWarehouseId.Text & " AND commodityId = " & cboCommodity.SelectedValue & _
        '        " AND UnitId = " & cboUnit.SelectedValue

        '    Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        '    If ds.Tables(0).Rows.Count > 0 Then
        '        qry = "UPDATE tblWarehouseStoresStocks SET QuantityInStock = " & newQty & _
        '        " , RestockingQuantity = " & Val(txtRestockQty.Text) & ", UpdatedBy =" & CookiesWrapper.thisUserID & ",UpdatedDate = '" & Now & "' " &
        '        " WHERE warehouseId = " & txtWarehouseId.Text & "  AND commodityId = " & cboCommodity.SelectedValue & _
        '       " AND UnitId = " & cboUnit.SelectedValue & " "

        '        If obj.ExecuteNonQRY(qry) = 1 Then
        '            ShowMessage("Commodity stock quantities successfully updated.", MessageTypeEnum.Information)
        '            insertWarehouseStockHistory(newQty)
        '            loadCommodityStocks()
        '        Else
        '            ShowMessage("Error while updating commodity stocks.", MessageTypeEnum.Error)
        '        End If

        '    Else
        '        qry = "INSERT tblWarehouseStoresStocks(warehouseId, commodityId, UnitId, QuantityInStock, UpdatedBy, UpdatedDate, RestockingQuantity) " & _
        '                       " VALUES (" & txtWarehouseId.Text & "," & cboCommodity.SelectedValue & "," & cboUnit.SelectedValue & "," & _
        '                       newQty & "," & CookiesWrapper.thisUserID & ",'" & Now & "'," & Val(txtRestockQty.Text) & ")"

        '        If obj.ExecuteNonQRY(qry) = 1 Then
        '            ShowMessage("Commodity stock quantities successfully updated.", MessageTypeEnum.Information)
        '            insertWarehouseStockHistory(newQty)
        '            loadCommodityStocks()
        '        Else
        '            ShowMessage("Error while updating commodity stocks.", MessageTypeEnum.Error)
        '        End If
        '    End If
    End Sub

    Private Sub loadWarehouseStocks()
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
                          " WHERE        (dbo.tblStaffMemberCountries.UserId = " & CookiesWrapper.thisUserID & ")"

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

        Catch ex As Exception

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

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/WarehousesList.aspx")
    End Sub

End Class