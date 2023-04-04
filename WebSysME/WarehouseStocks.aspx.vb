
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class WarehouseStocks
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadWarehouseStocks()
        End If
    End Sub

    Private Sub loadWarehouseStocks()
        Dim qry As String = "SELECT  dbo.luCountries.CountryName AS Country, dbo.tblDistricts.Name AS District, " & _
                            " dbo.tblWarehouseStoresStocks.warehouseId, dbo.tblWarehouses.warehouseName AS Warehouse, " & _
                            " dbo.tblWarehouses.warehouseLocation AS Location, dbo.tblWarehouses.warehouseSize AS WarehouseSize, " & _
                            " dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, " & _
                            " dbo.tblWarehouseStoresStocks.QuantityInStock, dbo.tblWarehouseStoresStocks.RestockingQuantity " & _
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

    Protected Sub cmdExportToExcel_Click(sender As Object, e As EventArgs) Handles cmdExportToExcel.Click
        radWarehousesListing.ExportSettings.Excel.Format = GridExcelExportFormat.ExcelML
        radWarehousesListing.ExportSettings.IgnorePaging = True
        radWarehousesListing.ExportSettings.ExportOnlyData = True
        radWarehousesListing.ExportSettings.OpenInNewWindow = True
        radWarehousesListing.MasterTableView.ExportToExcel()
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
        loadWarehouseStocks()
    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/WarehousesList.aspx")
    End Sub

End Class