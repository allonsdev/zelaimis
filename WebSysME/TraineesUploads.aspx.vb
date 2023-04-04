Imports System.Data.OleDb
Imports System.IO

Public Class TraineesUploads
    Inherits System.Web.UI.Page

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

            With cboHealthCenters

                .DataSource = objLookup.Lookup("tblHealthCenters", "HealthCenterID", "Name")
                .DataValueField = "HealthCenterID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboTraining

                .DataSource = objLookup.Lookup("tblTrainings", "TrainingID", "Name")
                .DataValueField = "TrainingID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click

        Dim dt As DataTable = DirectCast(Session("dt"), DataTable)
        Dim HealthCenter As Long = IIf(cboHealthCenters.SelectedIndex > 0, cboHealthCenters.SelectedValue, 0)
        Dim Training As Long = IIf(cboTraining.SelectedIndex > 0, cboTraining.SelectedValue, 0)

        If HealthCenter > 0 And Training > 0 Then

            'First add new records into the system
            For Each row As DataRow In dt.Rows

                If row("RecordStatus") = "New record" Then

                    Dim StaffID = AddNewRecord(row, HealthCenter)

                    If StaffID > 0 Then

                        row("HealthCenterStaffID") = StaffID
                        row("RecordStatus") = "OK"

                    End If

                End If

            Next

            dt.AcceptChanges()

            'then add the attendants into training

            For Each record As DataRow In dt.Rows

                If AddToTraining(record, HealthCenter, Training) Then

                    record("RecordStatus") = "Success"

                Else

                    record("RecordStatus") = "Failed"

                End If

            Next

            dt.AcceptChanges()

            With radTraining

                .DataSource = dt
                .DataBind()

            End With

        Else

            ShowMessage("Please supply HealthCenter for new records and Training for listed Attendants!", MessageTypeEnum.Error)

        End If

    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        If fUpload.HasFile Then
            Dim FileName As String = Path.GetFileName(fUpload.PostedFile.FileName)
            Dim Extension As String = Path.GetExtension(fUpload.PostedFile.FileName)
            Dim FolderPath As String = "Temp/"

            Dim FilePath As String = Server.MapPath(FolderPath + FileName)
            fUpload.SaveAs(FilePath)
            ImportExcelToGrid(FilePath, Extension)
        End If

    End Sub

    Private Sub ImportExcelToGrid(ByVal FilePath As String, ByVal Extension As String)
        Dim conStr As String = ""
        Select Case Extension
            Case ".xls"
                'Excel 97-03 
                conStr = ConfigurationManager.ConnectionStrings("Excel03ConString").ConnectionString
                Exit Select
            Case ".xlsx"
                'Excel 07 
                conStr = ConfigurationManager.ConnectionStrings("Excel07ConString").ConnectionString
                Exit Select
        End Select

        conStr = String.Format(conStr, FilePath)

        Dim connExcel As New OleDbConnection(conStr)
        Dim cmdExcel As New OleDbCommand()
        Dim oda As New OleDbDataAdapter()
        Dim dt As New DataTable()
        Dim err As Int16 = 0

        cmdExcel.Connection = connExcel

        'Get the name of First Sheet 
        connExcel.Open()
        Dim dtExcelSchema As DataTable
        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
        Dim SheetName As String = dtExcelSchema.Rows(0)("TABLE_NAME").ToString()
        connExcel.Close()

        'Read Data from First Sheet 
        connExcel.Open()
        cmdExcel.CommandText = "SELECT * From [" & SheetName & "]"
        oda.SelectCommand = cmdExcel
        oda.Fill(dt)
        connExcel.Close()

        'Sift through the data to dertemine record status

        Dim dtColumn As New DataColumn("RecordStatus", GetType(String))
        Dim dtColumn1 As New DataColumn("HealthCenterStaffID", GetType(Long))
        dt.Columns.Add(dtColumn)
        dt.Columns.Add(dtColumn1)

        For Each row As DataRow In dt.Rows

            If IsNothing(row("IDNumber")) Then

                err = 1
                ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)
                Exit For

            End If

            Dim record As DataSet = IsNewRecord(row("IDNumber"))
            If Not IsNothing(record) AndAlso record.Tables.Count > 0 AndAlso record.Tables(0).Rows.Count > 0 Then

                row("HealthCenterStaffID") = record.Tables(0).Rows(0)("HealthCenterStaffID")
                row("RecordStatus") = "OK"

            Else

                row("RecordStatus") = "New record"

            End If

            dt.AcceptChanges()

        Next

        'Bind Data to GridView 

        If err = 0 Then

            With radTraining

                .DataSource = dt
                .DataBind()

                Session("dt") = .DataSource

                pnlRecords.Visible = True

            End With

        End If

    End Sub

    Private Function IsNewRecord(ByVal IDNumber As String) As DataSet

        Dim objHealthStaff As New BusinessLogic.HealthCenterStaff(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Return objHealthStaff.RetriveRecordByID(IDNumber)

    End Function

    Private Function AddNewRecord(ByVal row As DataRow, ByVal HealthCenterID As Long) As Long

        Dim objHealthCenter As New BusinessLogic.HealthCenterStaff(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objHealthCenter

            .HealthCenterStaffID = 0
            .HealthCenterID = HealthCenterID
            .FirstName = row("Firstname")
            .Surname = row("Surname")
            .Sex = row("Sex")
            .DOB = row("DOB")
            .Title = row("Title")
            .IDNumber = row("IDNumber")
            .ContactNo = row("ContactNo")

            If .Save Then

                Return .HealthCenterStaffID

            End If

        End With

        Return 0

    End Function

    Private Function AddToTraining(ByVal row As DataRow, ByVal HealthCenterID As Long, ByVal TrainingID As Long) As Boolean

        If row("RecordStatus").ToString = "OK" Then

            Dim objTrainingAttendants As New BusinessLogic.TrainingAttendants(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objTrainingAttendants

                Dim BeneficiaryTypeID As Long = .GetBeneficiaryTypeIDByName("HealthCenter")

                If Not .CheckAttendantExistence(row("HealthCenterStaffID"), TrainingID, BeneficiaryTypeID) Then

                    .TrainingID = TrainingID
                    .BeneficiaryTypeID = BeneficiaryTypeID
                    .BeneficiaryID = row("HealthCenterStaffID")

                    If .Save Then

                        Return True

                    End If

                Else

                    Return True

                End If

            End With

        End If

        Return False

    End Function
End Class