
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class WarehousesStockingHistory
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

            LoadWarehouseStockingHistory()

        End If
    End Sub

    Private Sub LoadWarehouseStockingHistory()

        Dim qry As String = "SELECT  TOP (100) PERCENT WSH.entryId, dbo.luCountries.CountryName AS Country, dbo.tblWarehouses.warehouseName " & _
            "AS Warehouse, WSH.dDate AS EnteredDate, WSH.CreatedDate AS SystemDate, C.Description AS Commodity, " & _
            " CU.Description AS Unit, WSH.description AS Description, WSH.entryType AS EntryType, WSH.qtyChangeMode AS ChangeMode, " & _
            " WSH.quantityMoved AS [Qty Moved], WSH.oldQty AS [Old Qty], WSH.newQty AS [New Qty], " & _
            " WSH.narration AS Narration, WSH.transporter AS Transporter, WSH.driver AS DriverName, WSH.transporterContactNo AS TransporterContactNo " & _
            " FROM            dbo.tblProvinces INNER JOIN  dbo.luCountries ON dbo.tblProvinces.CountryID = dbo.luCountries.CountryID INNER JOIN " & _
            " dbo.tblWarehouseStockingHistory AS WSH INNER JOIN  dbo.luCommodities AS C ON WSH.UnitId = C.CommodityID INNER JOIN " & _
            " dbo.luCommodityUnits AS CU ON WSH.UnitId = CU.CommodityUnitID INNER JOIN dbo.tblWarehouses ON WSH.warehouseId = dbo.tblWarehouses.wareHouseId " & _
            " INNER JOIN  dbo.tblDistricts ON dbo.tblWarehouses.districtId = dbo.tblDistricts.DistrictID ON dbo.tblProvinces.ProvinceID = " & _
            " dbo.tblDistricts.ProvinceID  ORDER BY EnteredDate DESC "

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                radFileListing.DataSource = ds
                radFileListing.DataBind()
            Else
                ShowMessage("Warehouse Stocking Details History not Found.", MessageTypeEnum.Error)
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/WarehousesList.aspx")
    End Sub

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource
        Dim qry As String = "SELECT  TOP (100) PERCENT WSH.entryId, dbo.luCountries.CountryName AS Country, dbo.tblWarehouses.warehouseName " & _
           "AS Warehouse, WSH.dDate AS EnteredDate, WSH.CreatedDate AS SystemDate, C.Description AS Commodity, " & _
           " CU.Description AS Unit, WSH.description AS Description, WSH.entryType AS EntryType, WSH.qtyChangeMode AS ChangeMode, " & _
           " WSH.quantityMoved AS [Qty Moved], WSH.oldQty AS [Old Qty], WSH.newQty AS [New Qty], " & _
           " WSH.narration AS Narration, WSH.transporter AS Transporter, WSH.driver AS DriverName, WSH.transporterContactNo AS TransporterContactNo " & _
           " FROM            dbo.tblProvinces INNER JOIN  dbo.luCountries ON dbo.tblProvinces.CountryID = dbo.luCountries.CountryID INNER JOIN " & _
           " dbo.tblWarehouseStockingHistory AS WSH INNER JOIN  dbo.luCommodities AS C ON WSH.UnitId = C.CommodityID INNER JOIN " & _
           " dbo.luCommodityUnits AS CU ON WSH.UnitId = CU.CommodityUnitID INNER JOIN dbo.tblWarehouses ON WSH.warehouseId = dbo.tblWarehouses.wareHouseId " & _
           " INNER JOIN  dbo.tblDistricts ON dbo.tblWarehouses.districtId = dbo.tblDistricts.DistrictID ON dbo.tblProvinces.ProvinceID = " & _
           " dbo.tblDistricts.ProvinceID  ORDER BY EnteredDate DESC "

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                radFileListing.DataSource = ds

            Else
                '  ShowMessage("Warehouse Stocking Details History not Found.", MessageTypeEnum.Error)
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class