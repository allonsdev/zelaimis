Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class WarehouseReceiveStocks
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
            loadDespatchedCommodities(objUrlEncoder.Decrypt(Request.QueryString("id")))
            '  LoadGroups(objUrlEncoder.Decrypt(Request.QueryString("id")))
            loadDispatchedDetails(objUrlEncoder.Decrypt(Request.QueryString("id")))
        End If

    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try

            For Each gridRow As GridDataItem In radWarehousesListing.Items

                Dim txtNewStockQty As TextBox = gridRow.FindControl("NewStockQty")
                Dim txtNarration As TextBox = gridRow.FindControl("Narration")
                Dim cMode As String = ""
                Dim qry As String = ""

                If txtNewStockQty.Text <> "" And Val(txtNewStockQty.Text) <> 0 Then

                    cMode = "Increase Stock"
                 
                    qry = "UPDATE tblWarehouseStoresStocks SET QuantityInStock = " & Val(gridRow("QuantityInStock").Text) + Val(txtNewStockQty.Text) & _
                   " , UpdatedBy =" & CookiesWrapper.thisUserID & ",UpdatedDate = '" & Now & "' " &
                   " WHERE warehouseId = " & gridRow("WarehouseId").Text & "  AND commodityId = " & gridRow("CommodityId").Text & _
                  " AND UnitId = " & gridRow("CommodityUnitID").Text & " "

                    obj.ConnectionString = con

                    obj.ExecuteNonQRY(qry)

                    insertWarehouseStockHistory(Val(gridRow("QuantityInStock").Text) + Val(txtNewStockQty.Text), gridRow("WarehouseId").Text, Now, gridRow("CommodityId").Text, gridRow("CommodityUnitID").Text, cMode, Val(txtNewStockQty.Text), Val(gridRow("QuantityInStock").Text), Val(txtNewStockQty.Text) + Val(gridRow("QuantityInStock").Text), txtNarration.Text)

                End If
            Next

            '  loadDispatchedCommodities()

            radWarehousesListing.MasterTableView.GetColumn("NewStockQty").Display = False
            radWarehousesListing.MasterTableView.GetColumn("Narration").Display = False

            SaveDeliveryNote()

        Catch
            ShowMessage("Error while updating stocks.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub SaveDeliveryNote()

        If IsNumeric(objUrlEncoder.Decrypt(Request.QueryString("id"))) Then

            If fuTraining.HasFile Then

                Dim ObjectTypeID As Integer = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 ObjectTypeID FROM luObjectTypes WHERE Description = 'Delivery Note'")

                Try

                    Dim FilePath As String = IO.Path.GetFileName(fuTraining.FileName)
                    Dim Ext As String = IO.Path.GetExtension(FilePath)

                    fuTraining.SaveAs(Server.MapPath("~/FileUploads/") & FilePath)

                    Save(FilePath, Ext, ObjectTypeID)

                Catch ex As Exception

                    '   log.Error(ex)
                    '  ShowMessage("Record saved but Error encountered while uploading Delivery Note...", MessageTypeEnum.Information)

                End Try

            Else

                ' ShowMessage("No file selected...", MessageTypeEnum.Error)

            End If

        Else

            '  ShowMessage("No staff member has been selected/saved yet!...", MessageTypeEnum.Warning)

        End If

    End Sub

    Private Sub Save(ByVal FilePath As String, ByVal Ext As String, ByVal ObjectTypeID As Long)

        Dim FileType As Long = db.ExecuteScalar(CommandType.Text, "SELECT TOP 1 FileTypeID FROM luFileTypes where Description = 'Delivery Note'")

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objFiles

            .FileID = 0
            .FileDate = Now
            .FileTypeID = FileType
            .Title = "Stocks Delivery Note - " & " From: " & txtWarehouseName.Text
            .Author = CookiesWrapper.thisUserFullName
            .Description = "Stocks Delivery Note - " & " From: " & txtWarehouseName.Text & " to " & txtDestinationName.Text & " on " & Now
            .FilePath = FilePath
            .FileExtension = Ext

            If .Save() Then

                Dim objObjects As New BusinessLogic.DocumentObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                With objObjects

                    .ObjectTypeID = ObjectTypeID
                    .ObjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                    .DocumentID = objFiles.FileID

                    If .Save() Then

                        '  ShowMessage("File uploaded successfully...", MessageTypeEnum.Information)


                    Else

                        ' ShowMessage("File upload failed...", MessageTypeEnum.Error)

                    End If

                End With

            Else

                ShowMessage("Operation failed!...", MessageTypeEnum.Error)

            End If

        End With

    End Sub



    Private Sub loadDispatchedDetails(ByVal DespatchID As Long)

        Dim qry As String = "SELECT  dbo.tblWarehouses.warehouseName, WSD.DespatchId, WSD.DespatchDate, WSD.WarehouseId, " & _
                            " WSD.Transporter, WSD.TransporterContactNo, WSD.Driver, WSD.DriverContactNo, WSD.DestinationType, " & _
                            " WSD.DestinationId FROM   dbo.tblWarehouseStocksDespatch AS WSD INNER JOIN " & _
                            " dbo.tblWarehouses ON WSD.WarehouseId = dbo.tblWarehouses.wareHouseId " & _
                            " WHERE WSD.DespatchId = " & DespatchID

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                txtDespatchDate.Text = .Item("DespatchDate")
                txtDestination.Text = .Item("DestinationId")
                txtDestinationType.Text = .Item("DestinationType")
                txtDriver.Text = .Item("Driver")
                txtDriverContactNum.Text = .Item("DriverContactNo")
                txtTransContactNumber.Text = .Item("TransporterContactNo")
                txtTransporter.Text = .Item("Transporter")
                txtWarehouseName.Text = .Item("warehouseName")





            End With
        End If


        qry = ""
        Select Case txtDestinationType.Text
            Case "Warehouse"
                qry = "SELECT [warehouseName] as Destination FROM [dbo].[tblWarehouses] WHERE [wareHouseId] = " & txtDestination.Text
            Case "School"
                qry = "SELECT [Name] AS Destination FROM [dbo].[tblSchools] WHERE [SchoolID] =" & txtDestination.Text
            Case "Other"
                qry = "SELECT [Description] AS Destination FROM [luOtherCommodityStockDestinations] WHERE [CommodityStockDestinationID] = " & txtDestination.Text
        End Select

       
        If qry <> "" Then
            obj.ConnectionString = con
            Try
                Dim dst As DataSet = obj.ExecuteDsQRY(qry)
                If dst.Tables(0).Rows.Count > 0 Then
                    txtDestinationName.Text = dst.Tables(0).Rows(0).Item("Destination")
                End If
            Catch ex As Exception

            End Try

        End If

    End Sub

    Private Sub loadDespatchedCommodities(despatchId As Long)

        Dim sql As String = "SELECT  dbo.tblWarehouseStocksDespatchCommodities.DespatchId, dbo.tblWarehouseStocksDespatchCommodities.entryId, " & _
          " dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit, " & _
          " dbo.tblWarehouseStocksDespatchCommodities.Description, dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched " & _
          " FROM            dbo.tblWarehouseStocksDespatchCommodities INNER JOIN dbo.luCommodities ON " & _
          " dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
          " dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID " & _
          "  WHERE(dbo.tblWarehouseStocksDespatchCommodities.DespatchId = " & despatchId & ") "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(sql)

        With radWarehousesListing
            .DataSource = ds
            .DataBind()
        End With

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

End Class