Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class DespatchedCommoditiesView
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
            loadDispatchedCommodities()

        End If

    End Sub


    Private Sub loadDispatchedCommodities()
        Dim qry As String = ""

        '        SELECT        dbo.tblWarehouseStocksDespatchCommodities.DespatchId, dbo.tblWarehouseStocksDespatchCommodities.entryId, dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, 
        '                         dbo.tblWarehouseStocksDespatchCommodities.Description, dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched
        'FROM            dbo.tblWarehouseStocksDespatchCommodities INNER JOIN
        '                         dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN
        '                         dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID

        qry = "SELECT dbo.tblWarehouseStocksDespatchCommodities.entryId, dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit," & _
              " dbo.tblWarehouseStocksDespatchCommodities.Description, " & _
              " dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched FROM   dbo.tblWarehouseStocksDespatchCommodities INNER JOIN " & _
              " dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
              " dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID "

        '  
        qry = " SELECT        dbo.tblWarehouseStocksDespatch.DespatchId, dbo.tblWarehouses.warehouseName AS DespatchingWarehouse,CONVERT(VARCHAR(10), dbo.tblWarehouseStocksDespatch.DespatchDate, 10) AS DespatchDate , " & _
            " dbo.tblWarehouseStocksDespatch.Transporter, dbo.tblWarehouseStocksDespatch.TransporterContactNo, dbo.tblWarehouseStocksDespatch.Driver,    " & _
            " dbo.tblWarehouseStocksDespatch.DriverContactNo, dbo.tblWarehouseStocksDespatch.DestinationType, tblWarehouses_1.warehouseName AS Destination " & _
            " FROM            dbo.tblWarehouseStocksDespatch INNER JOIN  dbo.tblWarehouses ON dbo.tblWarehouseStocksDespatch.WarehouseId = dbo.tblWarehouses.wareHouseId INNER JOIN " & _
            " dbo.tblWarehouses AS tblWarehouses_1 ON dbo.tblWarehouseStocksDespatch.DestinationId = tblWarehouses_1.wareHouseId " & _
            " WHERE        (dbo.tblWarehouseStocksDespatch.DestinationType = 'Warehouse') " & _
            " UNION " & _
            " SELECT        dbo.tblWarehouseStocksDespatch.DespatchId, dbo.tblWarehouses.warehouseName AS DespatchingWarehouse, dbo.tblWarehouseStocksDespatch.DespatchDate, " & _
            " dbo.tblWarehouseStocksDespatch.Transporter, " & _
            "                          dbo.tblWarehouseStocksDespatch.TransporterContactNo, dbo.tblWarehouseStocksDespatch.Driver, dbo.tblWarehouseStocksDespatch.DriverContactNo, " & _
            " dbo.tblWarehouseStocksDespatch.DestinationType, " & _
            "                          dbo.tblSchools.Name AS Destination " & _
            " FROM            dbo.tblSchools INNER JOIN " & _
            "                          dbo.tblWarehouseStocksDespatch ON dbo.tblSchools.SchoolID = dbo.tblWarehouseStocksDespatch.DestinationId INNER JOIN " & _
            "                          dbo.tblWarehouses ON dbo.tblWarehouseStocksDespatch.WarehouseId = dbo.tblWarehouses.wareHouseId " & _
            " WHERE        (dbo.tblWarehouseStocksDespatch.DestinationType = 'School') "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radDespatchCommodities
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Private Sub radDespatchCommodities_DetailTableDataBind(sender As Object, e As GridDetailTableDataBindEventArgs) Handles radDespatchCommodities.DetailTableDataBind
        Try
            Dim dataItem As Telerik.Web.UI.GridDataItem = CType(e.DetailTableView.ParentItem, Telerik.Web.UI.GridDataItem)

            If e.DetailTableView.Name = "dsDetails" Then

                e.DetailTableView.DataSource = DespatchDetails(dataItem.GetDataKeyValue("DespatchId"))
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Function DespatchDetails(ByVal despatchId As Long) As DataSet

        Dim sql As String = "SELECT  dbo.tblWarehouseStocksDespatchCommodities.DespatchId, dbo.tblWarehouseStocksDespatchCommodities.entryId, " & _
            " dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, " & _
            " dbo.tblWarehouseStocksDespatchCommodities.Description, dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched " & _
            " FROM            dbo.tblWarehouseStocksDespatchCommodities INNER JOIN dbo.luCommodities ON " & _
            " dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
            " dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID " & _
            "  WHERE(dbo.tblWarehouseStocksDespatchCommodities.DespatchId = " & despatchId & ") "

        obj.ConnectionString = con

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(sql)
            If ds.Tables(0).Rows.Count > 0 Then
                DespatchDetails = ds
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Private Sub radDespatchCommodities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radDespatchCommodities.ItemCommand

        'If e.CommandName = "Receive" Then

        '    If TypeOf (e.Item) Is GridDataItem Then

        '        'Dim item As GridDataItem = e.Item

        '        'If item.OwnerTableView.Name = "dsDetails" Then
        '        '    Dim DespatchId As String = item("DespatchId").Text
        '        '    'Dim commodity As String = item("DespatchId")
        '        '    'Dim unit As String = item("DespatchId")
        '        '    loadSelectedCommoditiesInTransit(DespatchId)

        '        'End If


        '        Response.Redirect("~/WarehouseReceiveStocks.aspx")

        '    End If

        'End If

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radDespatchCommodities.Items(index)

            Select Case e.CommandName

                Case "Receive"
                    Dim dispatchId As String = item("DespatchId").Text

                    If item.OwnerTableView.Name = "dsDetails" Then
                        '        '    Dim DespatchId As String = item("DespatchId").Text
                        '        '    'Dim commodity As String = item("DespatchId")
                        '        '    'Dim unit As String = item("DespatchId")
                        '        '    loadSelectedCommoditiesInTransit(DespatchId)

                        '        'End If

                        'Dim parentItem As GridDataItem = DirectCast(e.Item.OwnerTableView.ParentItem, GridDataItem)
                        'dispatchId = parentItem.OwnerTableView.DataKeyValues(parentItem.ItemIndex)("DespatchId").ToString()


                        'Select Case e.Item.OwnerTableView.Name
                        '    Case "Orders"
                        '        Dim parentItem As GridDataItem = DirectCast(e.Item.OwnerTableView.ParentItem, GridDataItem)
                        '        SqlDataSource2.InsertParameters("CustomerID").DefaultValue = parentItem.OwnerTableView.DataKeyValues(parentItem.ItemIndex)("CustomerID").ToString()
                        '    Case "Details"
                        '        Dim parentItem As GridDataItem = DirectCast(e.Item.OwnerTableView.ParentItem, GridDataItem)
                        '        SqlDataSource3.InsertParameters("OrderID").DefaultValue = parentItem.OwnerTableView.DataKeyValues(parentItem.ItemIndex)("OrderID").ToString()
                        'End Select

                        'Dim dataItem As GridDataItem = CType(e.DetailTableView.ParentItem, GridDataItem)

                        'Dim dt As DataTable = (dataItem.OwnerTableView.DataKeyValues(dataItem.ItemIndex)("DespatchId"))                     



                        '  Response.Redirect("~/WarehouseReceiveStocks.aspx?id=" & objUrlEncoder.Encrypt(item("DespatchId").Text))
                    End If

                    ' Response.Redirect("~/WarehouseReceiveStocks.aspx?id=" & objUrlEncoder.Encrypt(item("DespatchId").Text))

                Case ""

            End Select
        End If



    End Sub
    Private Sub loadSelectedCommoditiesInTransit(ByVal despatchId As Long)


        For Each gridRow As GridDataItem In radDespatchCommodities.SelectedItems
            Dim commodity As String = gridRow("Commodity").Text
        Next

        Dim qry As String = "SELECT  dbo.tblWarehouseStocksDespatchCommodities.DespatchId, dbo.tblWarehouseStocksDespatchCommodities.entryId, " & _
            " dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, " & _
      "  dbo.tblWarehouseStocksDespatchCommodities.Description, dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched, " & _
      " dbo.tblWarehouseStocksDespatch.DespatchDate," & _
      " dbo.tblWarehouseStocksDespatch.WarehouseId, dbo.tblWarehouseStocksDespatch.Transporter, dbo.tblWarehouseStocksDespatch.TransporterContactNo, " & _
      " dbo.tblWarehouseStocksDespatch.Driver, " & _
      "   dbo.tblWarehouseStocksDespatch.DriverContactNo, dbo.tblWarehouseStocksDespatch.DestinationType, dbo.tblWarehouseStocksDespatch.DestinationId " & _
        " FROM            dbo.tblWarehouseStocksDespatchCommodities INNER JOIN " & _
     "                    dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
     "                     dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID INNER JOIN " & _
       "                  dbo.tblWarehouseStocksDespatch ON dbo.tblWarehouseStocksDespatchCommodities.DespatchId = dbo.tblWarehouseStocksDespatch.DespatchId " & _
       " WHERE(dbo.tblWarehouseStocksDespatchCommodities.DespatchId = " & despatchId & ")"

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                '  txtWarehouseName.Text = .Item("DespatchingWarehouse").Text
                ' txtComments.Text = item("DespatchId").Text
                txtCommodity.Text = .Item("Commodity")
                '  txtCountry.Text = item("DespatchId").Text
                txtDescription.Text = .Item("Description")
                ' txtDestination.Text = .Item("Destination").Text
                txtDestinationType.Text = .Item("DestinationType")
                txtDispatchId.Text = .Item("DespatchId")
                '  txtDistrict.Text = item("DespatchId").Text
                txtDriver.Text = .Item("Driver")
                txtDriverContactNum.Text = .Item("DriverContactNo")

                '  txtQtyReceived.Text = item("DespatchId").Text
                txtQuantitySent.Text = .Item("QuantityDispatched")
                txtTransContactNumber.Text = .Item("TransporterContactNo")
                txtTransporter.Text = .Item("Transporter")
                txtUnit.Text = .Item("Unit")
                '     txtWarehouseId.Text = item("DespatchId").Text
            End With
        Else

        End If

    End Sub

    Protected Sub radDespatchCommodities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radDespatchCommodities.NeedDataSource
        Dim qry As String = ""

        '        SELECT        dbo.tblWarehouseStocksDespatchCommodities.DespatchId, dbo.tblWarehouseStocksDespatchCommodities.entryId, dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, 
        '                         dbo.tblWarehouseStocksDespatchCommodities.Description, dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched
        'FROM            dbo.tblWarehouseStocksDespatchCommodities INNER JOIN
        '                         dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN
        '                         dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID

        qry = "SELECT dbo.tblWarehouseStocksDespatchCommodities.entryId, dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit," & _
              " dbo.tblWarehouseStocksDespatchCommodities.Description, " & _
              " dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched FROM   dbo.tblWarehouseStocksDespatchCommodities INNER JOIN " & _
              " dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
              " dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID "

        '  
        qry = " SELECT        dbo.tblWarehouseStocksDespatch.DespatchId, dbo.tblWarehouses.warehouseName AS DespatchingWarehouse,CONVERT(VARCHAR(10), dbo.tblWarehouseStocksDespatch.DespatchDate, 10) AS DespatchDate , " & _
            " dbo.tblWarehouseStocksDespatch.Transporter, dbo.tblWarehouseStocksDespatch.TransporterContactNo, dbo.tblWarehouseStocksDespatch.Driver,    " & _
            " dbo.tblWarehouseStocksDespatch.DriverContactNo, dbo.tblWarehouseStocksDespatch.DestinationType, tblWarehouses_1.warehouseName AS Destination " & _
            " FROM            dbo.tblWarehouseStocksDespatch INNER JOIN  dbo.tblWarehouses ON dbo.tblWarehouseStocksDespatch.WarehouseId = dbo.tblWarehouses.wareHouseId INNER JOIN " & _
            " dbo.tblWarehouses AS tblWarehouses_1 ON dbo.tblWarehouseStocksDespatch.DestinationId = tblWarehouses_1.wareHouseId " & _
            " WHERE        (dbo.tblWarehouseStocksDespatch.DestinationType = 'Warehouse') " & _
            " UNION " & _
            " SELECT        dbo.tblWarehouseStocksDespatch.DespatchId, dbo.tblWarehouses.warehouseName AS DespatchingWarehouse, dbo.tblWarehouseStocksDespatch.DespatchDate, " & _
            " dbo.tblWarehouseStocksDespatch.Transporter, " & _
            "                          dbo.tblWarehouseStocksDespatch.TransporterContactNo, dbo.tblWarehouseStocksDespatch.Driver, dbo.tblWarehouseStocksDespatch.DriverContactNo, " & _
            " dbo.tblWarehouseStocksDespatch.DestinationType, " & _
            "                          dbo.tblSchools.Name AS Destination " & _
            " FROM            dbo.tblSchools INNER JOIN " & _
            "                          dbo.tblWarehouseStocksDespatch ON dbo.tblSchools.SchoolID = dbo.tblWarehouseStocksDespatch.DestinationId INNER JOIN " & _
            "                          dbo.tblWarehouses ON dbo.tblWarehouseStocksDespatch.WarehouseId = dbo.tblWarehouses.wareHouseId " & _
            " WHERE        (dbo.tblWarehouseStocksDespatch.DestinationType = 'School') "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radDespatchCommodities
            .DataSource = ds
            '  .DataBind()
        End With

    End Sub
End Class