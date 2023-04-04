Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Public Class StockDispatch
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Microsoft.Practices.EnterpriseLibrary.Data.Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageType As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageType)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageType)


        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

    End Sub

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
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


                Dim qry As String = "SELECT TransporterName,contactNumber FROM tblTransporters WHERE CountryId IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

                With cboTransporters
                    .DataSource = obj.ExecuteDsQRY(qry)
                    .DataValueField = "TransporterName"
                    .DataTextField = "contactNumber"
                    .DataBind()

                    '.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    '.SelectedIndex = 0

                End With



                With cboTransporters

                    .DataSource = objLookup.Lookup("tblTransporters", "transporterId", "TransporterName").Tables(0)
                    .DataValueField = "transporterId"
                    .DataTextField = "TransporterName"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With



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
                '  loadCommodityStocks()
            End If
        End If

    End Sub
    Protected Sub cboDestinationType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDestinationType.SelectedIndexChanged
        Select Case cboDestinationType.SelectedValue
            Case "--Select--"
            Case "Warehouse"
                loadWarehouses()
            Case "School"
                loadSchools()
            Case "Other"
                loadOtherRecipients()
        End Select
    End Sub

    Private Sub loadOtherRecipients()
        Dim qry As String = " SELECT [CommodityStockDestinationID] as ObjectId, [Description] as ObjectName FROM  luOtherCommodityStockDestinations "
        With cboDestination
            .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
            .DataTextField = "ObjectName"
            .DataValueField = "ObjectId"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0
        End With

    End Sub

    Private Sub loadWarehouses()

        Dim qry As String = "SELECT  dbo.tblWarehouses.wareHouseId as ObjectId, dbo.tblWarehouses.warehouseName as ObjectName FROM dbo.tblProvinces INNER JOIN " & _
                            " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID INNER JOIN " & _
                            " dbo.tblWarehouses ON dbo.tblDistricts.DistrictID = dbo.tblWarehouses.districtId " & _
                            " WHERE dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboDestination
            .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
            .DataTextField = "ObjectName"
            .DataValueField = "ObjectId"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub loadSchools()

        Dim qry As String = "SELECT dbo.tblSchools.SchoolID as ObjectId, dbo.tblSchools.Name as ObjectName FROM  dbo.tblWards INNER JOIN " & _
              " dbo.tblSchools ON dbo.tblWards.WardID = dbo.tblSchools.WardID INNER JOIN  dbo.tblProvinces INNER JOIN " & _
              " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID " & _
               " WHERE dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboDestination
            .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
            .DataTextField = "ObjectName"
            .DataValueField = "ObjectId"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub cboCommodity_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCommodity.SelectedIndexChanged
        getCommodityStockQuantity()
    End Sub

    Private Function getCommodityStockQuantity() As Long

        Dim qry As String = "SELECT QuantityInStock, RestockingQuantity FROM tblWarehouseStoresStocks WHERE warehouseId = " & txtWarehouseId.Text & " AND commodityId = " & cboCommodity.SelectedValue & _
            " AND UnitId =" & cboUnit.SelectedValue

        obj.ConnectionString = con

        txtQuantityInStock.Text = ""
        '  txtRestockQty.Text = ""

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtQuantityInStock.Text = ds.Tables(0).Rows(0).Item("QuantityInStock")
                ' txtRestockQty.Text = ds.Tables(0).Rows(0).Item("RestockingQuantity")
            End If

        Catch ex As Exception

        End Try

    End Function

    Protected Sub cboUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUnit.SelectedIndexChanged
        getCommodityStockQuantity()
    End Sub

    Protected Sub cmdSaveDispatch_Click(sender As Object, e As EventArgs) Handles cmdSaveDispatch.Click


        If txtTransporter.Text = "" Then
            ShowMessage("Please select the transporter.", MessageTypeEnum.Error)
            Exit Sub
            'cboDestination
        ElseIf IsNothing(radDate.SelectedDate) Then
            ShowMessage("Please select the date, it cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboDestinationType.Text = "--Select--" Then
            ShowMessage("Please select the detination type.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboDestination.Text = "" Then
            ShowMessage("Please select the detination type.", MessageTypeEnum.Error)
            Exit Sub
        End If



        Dim qry As String = "INSERT tblWarehouseStocksDespatch(DespatchDate, WarehouseId, Transporter, TransporterContactNo," & _
                            " Driver, DriverContactNo, DestinationType, DestinationId,[CreatedBy],[CreatedDate])" & _
            "VALUES ('" & radDate.SelectedDate & "'," & txtWarehouseId.Text & ",'" & txtTransporter.Text & "','" & txtTransContactNumber.Text & "','" & _
            txtDriver.Text & "','" & txtDriverContactNum.Text & "','" & cboDestinationType.Text & "'," & Val(cboDestination.SelectedValue) & _
            "," & CookiesWrapper.thisUserID & ",'" & Now & "')"

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("Despatch details saved successfully.", MessageTypeEnum.Information)
            getDespatchId()
            cmdSaveDispatch.Enabled = False
            lockDepatchControls()
            unlockDispatchControls()
        Else
            ShowMessage("ERROR. Could not save Despatch details.", MessageTypeEnum.Error)
        End If

    End Sub

    Private Sub lockDepatchControls()

        radDate.Enabled = False
        txtTransporter.Enabled = False
        txtTransContactNumber.Enabled = False
        txtDriver.Enabled = False
        txtDriverContactNum.Enabled = False
        cboDestinationType.Enabled = False
        cboDestination.Enabled = False
        cboTransporters.Enabled = False
        cmdSaveStockDispatch.Enabled = False

    End Sub

    Private Sub unlockDispatchControls()

        radDate.Enabled = True
        txtTransporter.Enabled = True
        txtTransContactNumber.Enabled = True
        txtDriver.Enabled = True
        txtDriverContactNum.Enabled = True
        cboDestinationType.Enabled = True
        cboDestination.Enabled = True

        cmdSaveStockDispatch.Enabled = True



    End Sub


    Private Sub getDespatchId()

        Dim qry As String = "SELECT TOP 1 [DespatchId] FROM [tblWarehouseStocksDespatch] ORDER BY DespatchId DESC"

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            txtDispatchId.Text = ds.Tables(0).Rows(0).Item("DespatchId")
        Else
            ShowMessage("ERROR! System could not generate Despatch ID", MessageTypeEnum.Error)
            unlockDispatchControls()
        End If

    End Sub

    Protected Sub cmdSaveStockDispatch_Click(sender As Object, e As EventArgs) Handles cmdSaveStockDispatch.Click

        If txtDispatchId.Text = "" Then
            ShowMessage("Invalid Despatch ID. Please first save despatch details above.", MessageTypeEnum.Error)
            Exit Sub
        End If

        If cboCommodity.Text = "" Then
            ShowMessage("Please specify the Commodity.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboUnit.Text = "" Then
            ShowMessage("Please specify the Commodity Unit.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtQuantityInStock.Text = "" Then
            ShowMessage("Invalid quantity in stock.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf Val(txtQuantityInStock.Text) = 0 Then
            ShowMessage("Invalid Quantity in Stock.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtUpdateQuantity.Text = "" Then
            ShowMessage("Please specify the quantity to Dispatch.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf Val(txtUpdateQuantity.Text) = 0 Then
            ShowMessage("Invalid quantity to Dispatch.", MessageTypeEnum.Error)
            Exit Sub
        End If


        Dim qry As String = "INSERT tblWarehouseStocksDespatchCommodities (DespatchId, commodityId,UnitId,[Description],QuantityDispatched)" & _
            " VALUES (" & txtDispatchId.Text & "," & cboCommodity.SelectedValue & "," & cboUnit.SelectedValue & ",'" & txtDescription.Text & "'," & txtUpdateQuantity.Text & ") "

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("Details of commodities to be dispatched have been saved successfully.", MessageTypeEnum.Information)

            qry = "UPDATE tblWarehouseStoresStocks SET QuantityInStock = " & Val(txtQuantityInStock.Text) - Val(txtUpdateQuantity.Text) & _
          " , UpdatedBy =" & CookiesWrapper.thisUserID & ",UpdatedDate = '" & Now & "' " &
          " WHERE warehouseId = " & txtWarehouseId.Text & "  AND commodityId = " & cboCommodity.SelectedValue & _
         " AND UnitId = " & cboUnit.SelectedValue

            obj.ExecuteNonQRY(qry)
            insertWarehouseStockHistory(Val(txtQuantityInStock.Text) - Val(txtUpdateQuantity.Text))
            getCommodityStockQuantity()
            loadCommodityDepatchDetails(txtDispatchId.Text)

        Else
            ShowMessage("Error saving commodity depatch details", MessageTypeEnum.Error)
            Exit Sub
        End If

    End Sub

    Private Sub insertWarehouseStockHistory(ByVal newQuantity As Long)

        Try
            Dim qry As String = "INSERT [tblWarehouseStockingHistory] ([warehouseId],[dDate] ,[CommodityId],[UnitId], [description],[entryType], " & _
                                " [qtyChangeMode], [quantityMoved], [oldQty],[newQty], [narration],[transporter], [driver], [transporterContactNo]," & _
                                " [CreatedBy],[CreatedDate]  ) " & _
                                " VALUES (" & txtWarehouseId.Text & ", '" & radDate.SelectedDate & "', '" & cboCommodity.SelectedValue & "', '" & cboUnit.SelectedValue & "', " & _
                                "'" & txtDescription.Text & "','Stock Despatch', 'Decrease Stock', '" & Val(txtUpdateQuantity.Text) & "'," & _
                                Val(txtQuantityInStock.Text) & ", " & newQuantity & ", '" & txtDescription.Text & "', '', ''," & _
                                " ''," & CookiesWrapper.thisUserID & ", '" & Now & "') "

            obj.ConnectionString = con

            If obj.ExecuteNonQRY(qry) = 1 Then

            Else

            End If

        Catch ex As Exception

        End Try

    End Sub
    Private Sub loadCommodityDepatchDetails(ByVal depatchId As Long)

        Dim qry As String = ""

        qry = "SELECT dbo.tblWarehouseStocksDespatchCommodities.entryId, dbo.luCommodities.Description AS Commodity, dbo.luCommodityUnits.Description AS Unit," & _
              " dbo.tblWarehouseStocksDespatchCommodities.Description, " & _
              " dbo.tblWarehouseStocksDespatchCommodities.QuantityDispatched FROM   dbo.tblWarehouseStocksDespatchCommodities INNER JOIN " & _
              " dbo.luCommodities ON dbo.tblWarehouseStocksDespatchCommodities.commodityId = dbo.luCommodities.CommodityID INNER JOIN " & _
              " dbo.luCommodityUnits ON dbo.tblWarehouseStocksDespatchCommodities.UnitId = dbo.luCommodityUnits.CommodityUnitID " & _
              " WHERE(dbo.tblWarehouseStocksDespatchCommodities.DespatchId =  " & depatchId & ")"

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With radDespatchCommodities
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Protected Sub radDespatchCommodities_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radDespatchCommodities.NeedDataSource
        'If txtDispatchId.Text = "" Then Exit Sub
        'loadCommodityDepatchDetails(txtDispatchId.Text)
    End Sub

    Protected Sub cboTransporters_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTransporters.SelectedIndexChanged

        Try
            Dim qry As String = "SELECT * FROM tbltransporters WHERE TransporterId = " & cboTransporters.SelectedValue

            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtTransContactNumber.Text = ds.Tables(0).Rows(0).Item("ContactNumber")
                txtTransporter.Text = ds.Tables(0).Rows(0).Item("TransporterName")
            End If
        Catch
        End Try

    End Sub

    Protected Sub cmdPrint_Click(sender As Object, e As EventArgs) Handles cmdPrint.Click

        If txtDispatchId.Text = "" Then
            ShowMessage("Invalid Dispatch ID.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim wordExportFormatOptions As New CrystalDecisions.Shared.PdfRtfWordFormatOptions
        ExportDespatchLetter("", wordExportFormatOptions, CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, txtDispatchId.Text)

    End Sub

    Public Sub ExportDespatchLetter(ByVal fileName As String, ByVal mExportFormatOptions As ExportFormatOptions, ByVal ExportFormat As ExportFormatType, ByVal DispatchID As String)

        Try

            Dim con As String = ConfigurationManager.ConnectionStrings(CookiesWrapper.thisConnectionName).ConnectionString
            Dim db As Microsoft.Practices.EnterpriseLibrary.Data.Database = New Microsoft.Practices.EnterpriseLibrary.Data.DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
            Dim builder As New SqlClient.SqlConnectionStringBuilder(GetConnectionString())

            builder.ConnectionString = con
            builder.AsynchronousProcessing = True

            HttpContext.Current.Response.Clear()

            HttpContext.Current.Response.Charset = "utf-8"
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250")


            Dim MemberName As String = Now.ToString("yyyy-MM-dd HH:mm")
            'RFC 2231 - Filenames in quotes can allow extended characters. Mozilla issue only. IE does not suffer from this. http://kb.mozillazine.org/Filenames_with_spaces_are_truncated_upon_download
            fileName = "GoodsDespatchedNote_" & MemberName.Replace("-", "_").Replace(" ", "_").Replace(":", "_")
            If fileName.Contains(" ") Then fileName = """" & fileName & """"

            'HttpContext.Current.Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", fileName))

            'Dim report As New ReportDocument()
            Dim exportOptions As New ExportOptions()
            Dim pdfExportFormatOptions As New PdfRtfWordFormatOptions()
            Dim diskDestinationOptions As New DiskFileDestinationOptions()

            ' Set the export format and format options
            exportOptions.ExportFormatType = ExportFormat
            pdfExportFormatOptions.UsePageRange = False
            exportOptions.ExportFormatOptions = mExportFormatOptions

            Dim reportPath As String = Server.MapPath("~/Settings/" & CookiesWrapper.thisConnectionName & "/Demo/rptDispatchedGoodsNote.rpt")

            If Not System.IO.File.Exists(reportPath) Then

                Exit Sub

            End If

            Dim loConnInfo As New CrystalDecisions.Shared.ConnectionInfo

            With loConnInfo

                .ServerName = builder.DataSource
                .DatabaseName = builder.InitialCatalog
                .UserID = builder.UserID
                .Password = builder.Password

            End With

            Dim crsReports As New ReportDocument()

            With crsReports
                .Load(reportPath)
                .SummaryInfo.ReportAuthor = CookiesWrapper.thisUserFullName
            End With

            crsReports.RecordSelectionFormula = IIf(crsReports.RecordSelectionFormula = "", "", crsReports.RecordSelectionFormula & " AND ") & "{vwDispatchDetails.DespatchId} = " & DispatchID

            '[vwEnrolmentHistory][tStream]

            SetCrystalLogon(crsReports, loConnInfo, builder.UserID, builder.Password, builder.DataSource, builder.InitialCatalog)

            'report.Refresh()
            ''crsReports.ReportDocument.SummaryInfo.ReportComments = AccountName & " Statement for period " & IIf(IsDate(dtpPeriodStart.SelectedDate), DateManagement.Convertmdy(dtpPeriodStart.SelectedDate, False), Now.AddMonths(-1).ToString("dd/MMM/yyyy")) & " to " & IIf(IsDate(dtpPeriodEnd.SelectedDate), dtpPeriodEnd.SelectedDate, Now.ToString("dd/MMM/yyyy"))
            crsReports.ExportToHttpResponse(exportOptions, Response, True, fileName)
            crsReports.Close()
            crsReports.Dispose()

            lockCommodityDispatchControls()


        Catch ex As Exception


        End Try

    End Sub

    Private Sub lockCommodityDispatchControls()
        cmdSaveStockDispatch.Enabled = False
        cboCommodity.Enabled = False
        cboUnit.Enabled = False
        txtUpdateQuantity.Enabled = False
    End Sub

    Private Sub unlockCommodityDispatchControls()
        cmdSaveStockDispatch.Enabled = False
        cboCommodity.Enabled = False
        cboUnit.Enabled = False
        txtUpdateQuantity.Enabled = False
    End Sub


    Private Sub SetCrystalLogon(ByRef crReportDocument As CrystalDecisions.CrystalReports.Engine.ReportDocument,
                    ByRef a As CrystalDecisions.Shared.ConnectionInfo,
                    ByVal dbUser As String,
                    ByVal dbPassword As String,
                    ByVal dbServerName As String,
                    ByVal dbDB As String)

        crReportDocument.SetDatabaseLogon(dbPassword, dbPassword, dbServerName, dbDB)

        Dim myTables = crReportDocument.Database().Tables()

        For Each myTable As CrystalDecisions.CrystalReports.Engine.Table In myTables

            Dim myTableLogonInfo As CrystalDecisions.Shared.TableLogOnInfo = myTable.LogOnInfo

            myTableLogonInfo.ConnectionInfo = a

            myTable.ApplyLogOnInfo(myTableLogonInfo)

            'If txtHasParameters.Text = True Then
            myTable.Location = "[" & a.DatabaseName & "].dbo." & myTable.Location.Substring(myTable.Location.LastIndexOf(".") + 1)

            ' End If
        Next

        For i As Integer = 0 To crReportDocument.DataSourceConnections.Count - 1
            crReportDocument.DataSourceConnections(i).SetConnection(dbServerName, dbDB, dbUser, dbPassword)
        Next

        For Each subrpt As ReportDocument In crReportDocument.Subreports

            subrpt.SetDatabaseLogon(dbUser, dbPassword, dbServerName, dbDB)

            For Each tbl As CrystalDecisions.CrystalReports.Engine.Table In subrpt.Database.Tables

                Dim myTableLogonInfo As CrystalDecisions.Shared.TableLogOnInfo = tbl.LogOnInfo

                myTableLogonInfo.ConnectionInfo = a
                'Debug.WriteLine(String.Format("Subreport: {0}, database: {1}, table: {2}, location: {3}", subrpt.Name, subrpt.Database, tbl.Name, tbl.Location))
                tbl.LogOnInfo.ConnectionInfo = a

                tbl.Location = "[" & a.DatabaseName & "].dbo." & tbl.Location.Substring(tbl.Location.LastIndexOf(".") + 1)
                tbl.ApplyLogOnInfo(myTableLogonInfo)

            Next

        Next

    End Sub


    Private Function GetConnectionString() As String

        Return ConfigurationManager.ConnectionStrings(CookiesWrapper.thisConnectionName).ConnectionString

    End Function

End Class