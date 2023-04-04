Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class WarehouseStockingHistory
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

        If Not IsNothing(Request.QueryString("id")) Then

            LoadWarehouseDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))

        End If

    End Sub

    Private Sub LoadWarehouseStockingHistory(ByVal warehouseId As Long)
        
        Dim qry As String = "SELECT  TOP (100) PERCENT WSH.entryId, WSH.dDate AS EnteredDate, WSH.CreatedDate AS SystemDate, C.Description AS Commodity, CU.Description AS Unit, WSH.description AS Description," & _
                            " WSH.entryType AS EntryType, WSH.qtyChangeMode AS ChangeMode, WSH.quantityMoved AS [Qty Moved], WSH.oldQty AS [Old Qty], " & _
                            " WSH.newQty AS [New Qty], WSH.narration AS Narration, WSH.transporter AS Transporter, WSH.driver AS DriverName, " & _
                            " WSH.transporterContactNo AS TransporterContactNo " & _
                            " FROM   dbo.tblWarehouseStockingHistory AS WSH INNER JOIN  dbo.luCommodities AS C ON WSH.UnitId = C.CommodityID INNER JOIN " & _
                            " dbo.luCommodityUnits AS CU ON WSH.UnitId = CU.CommodityUnitID " & _
                        "  WHERE (WSH.warehouseId = " & warehouseId & ") ORDER BY WSH.entryId DESC   "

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

            LoadWarehouseStockingHistory(warehouseId)

        End If

    End Sub

End Class