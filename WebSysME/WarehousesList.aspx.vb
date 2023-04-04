Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class WarehousesList
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Microsoft.Practices.EnterpriseLibrary.Data.Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            loadWarehousesList()
        End If
    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/WarehouseDetails.aspx")
    End Sub

    Private Sub loadWarehousesList()

        Dim qry As String = "SELECT dbo.luCountries.CountryName, dbo.tblDistricts.Name AS District, dbo.tblWarehouses.wareHouseId, " & _
                            " dbo.tblWarehouses.warehouseName, dbo.tblWarehouses.warehouseLocation, " & _
                            "  dbo.tblWarehouses.contactPerson, dbo.tblWarehouses.contactNumber, dbo.tblWarehouses.warehouseSize, " & _
                            " dbo.tblWarehouses.warehouseDescription FROM            dbo.tblStaffMemberCountries INNER JOIN " & _
                            " dbo.tblProvinces ON dbo.tblStaffMemberCountries.CountryId = dbo.tblProvinces.CountryID INNER JOIN " & _
                            " dbo.tblWarehouses INNER JOIN dbo.tblDistricts ON dbo.tblWarehouses.districtId = " & _
                            " dbo.tblDistricts.DistrictID ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID INNER JOIN " & _
                            " dbo.luCountries ON dbo.tblStaffMemberCountries.CountryId = dbo.luCountries.CountryID " & _
                            " WHERE        (dbo.tblStaffMemberCountries.UserId = " & CookiesWrapper.thisUserID & ") ORDER BY dbo.luCountries.CountryName, District "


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

    Private Sub radWarehousesListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radWarehousesListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radWarehousesListing.Items(index)

                Dim WrHseID As Long = Server.HtmlDecode(item("wareHouseId").Text)

                Response.Redirect("~/WarehouseDetails.aspx?WrHseID=" & objUrlEncoder.Encrypt(WrHseID))

            End If

        End If
    End Sub

    Protected Sub cmdStocks_Click(sender As Object, e As EventArgs) Handles cmdStocks.Click
        Response.Redirect("~/WarehouseStocks.aspx")
    End Sub

    Protected Sub cmdExportToExcel_Click(sender As Object, e As EventArgs) Handles cmdExportToExcel.Click
        radWarehousesListing.ExportSettings.Excel.Format = GridExcelExportFormat.ExcelML
        radWarehousesListing.ExportSettings.IgnorePaging = True
        radWarehousesListing.ExportSettings.ExportOnlyData = True
        radWarehousesListing.ExportSettings.OpenInNewWindow = True
        radWarehousesListing.MasterTableView.ExportToExcel()
    End Sub

    Protected Sub radWarehousesListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radWarehousesListing.NeedDataSource
        loadWarehousesList()
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Response.Redirect("~/StockUpdates.aspx")
    End Sub

    Protected Sub cmdViewStocksHistory_Click(sender As Object, e As EventArgs) Handles cmdViewStocksHistory.Click
        Response.Redirect("~/WarehousesStockingHistory.aspx")
    End Sub
   
  
    Protected Sub cmdCommoditiesInTransit_Click(sender As Object, e As EventArgs) Handles cmdCommoditiesInTransit.Click
        Response.Redirect("~/DespatchedCommoditiesView.aspx")
    End Sub

    Protected Sub cmdTests_Click(sender As Object, e As EventArgs) Handles cmdTests.Click
        Response.Redirect("~/HtmlPage1.html")
    End Sub

End Class