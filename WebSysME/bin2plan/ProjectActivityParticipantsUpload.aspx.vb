
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports System.Data.OleDb
Imports System.IO
Imports Universal.CommonFunctions

Public Class ProjectActivityParticipantsUpload
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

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

        If Not Page.IsPostBack Then

            If Not IsNothing(Request.QueryString("id")) Then

                Dim objLookup As New BusinessLogic.CommonFunctions

                With cboActivity

                    .DataSource = objLookup.Lookup("Appointments", "ID", "Subject", , "ID = " & objUrlEncoder.Decrypt(Request.QueryString("id"))).Tables(0)
                    .DataValueField = "ID"
                    .DataTextField = "Subject"
                    .DataBind()
                    cboActivity.Enabled = False
                End With

                With cboBeneficiaryType

                    .DataSource = objLookup.Lookup("luBeneficiaryType", "BeneficiaryTypeID", "Description").Tables(0)
                    .DataValueField = "BeneficiaryTypeID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                loadGeneralActivityDetails()

            End If





        End If

    End Sub

    Private Sub loadGeneralActivityDetails()

        Dim sql As String = "SELECT A.ID, dbo.tblProjects.Name AS Project, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], " &
            " dbo.luActivityStatus.Description AS ActivityStatus FROM   dbo.Appointments AS A INNER JOIN " &
            " dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID INNER JOIN " &
            " dbo.tblOutputActivities ON AT.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " &
           "  dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID INNER JOIN " &
           "  dbo.tblProjectObjectives ON dbo.tblObjectiveOutputs.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
           "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project INNER JOIN " &
           "  dbo.luActivityStatus ON A.ActivityStatusID = dbo.luActivityStatus.ActivityStatusID WHERE (A.ID = " & objUrlEncoder.Decrypt(Request.QueryString("id")) & ")  "

        Try
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    'txtCountry.Text = .Item("CountryName")
                    'txtOrganization.Text = .Item("Organization")
                    txtProject.Text = .Item("Project")
                    txtActivitySite.Text = .Item("ActivitySite")
                    txtFromDate.Text = .Item("Start")
                    txtToDate.Text = .Item("End")
                    txtActivityStatus.Text = .Item("ActivityStatus")

                    cboActivity.SelectedValue = objUrlEncoder.Decrypt(Request.QueryString("id"))

                End With
            End If
        Catch

        End Try
    End Sub

    Private Function UniqueIdentifier(ByVal firstname As String, ByVal surname As String, ByVal DOB As DateTime, ByVal sex As String, ByVal district As String) As String

        '   If Catchnull(row("FirstName"), "", True) = "" Or Catchnull(row("Surname"), "", True) = "" Or IsNothing(row("DateOfBirth")) Or row("Sex") = "" Or Catchnull(row("IDnumber"), "") = "" Then

        Dim UID As String = ""
        Dim dDay As String = CStr(DatePart("d", DOB))
        Dim mMonth As String = CStr(DatePart("m", DOB))
        Dim yYear As String = CStr(DatePart("yyyy", DOB))


        If Len(dDay) < 2 Then
            dDay = "0" & dDay
        End If

        If Len(mMonth) < 2 Then
            mMonth = "0" & mMonth
        End If

        Select Case sex

            Case "Male", "M"
                sex = "M"
            Case "Female", "F"
                sex = "F"
            Case Else
                sex = "X"
        End Select

        UID = UCase(firstname.Substring(0, 2)) & UCase(surname.Substring(0, 2)) & dDay & mMonth & yYear & UCase(sex) & UCase(district.Substring(0, 2))

        Return UID


    End Function

    Private Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click

        Try

            Dim dt As DataTable = DirectCast(Session("dt"), DataTable)

            '   PopulateLookupDatasets()
            Dim count As Long = 0
            Dim errCount As Long = 0

            'First add new records into the system
            For Each row As DataRow In dt.Rows

                If Catchnull(row("RecordStatus"), "", True) = "New record" Then

                    Try

                        If Catchnull(row("FirstName"), "", True) = "" Or Catchnull(row("Surname"), "", True) = "" Or IsNothing(row("DateOfBirth")) Or Catchnull(row("Gender"), "", True) = "" Then
                            'If Catchnull(row("FirstName"), "", True) = "" Or Catchnull(row("Surname"), "", True) = "" Then

                            row("RecordStatus") = "Missing Or invalid critical fields data (Firstname, Surname, DateOfBirth, Gender Or ID Number). Please revise record!"
                            errCount += 1
                            Continue For

                        Else





                            Dim beneficiaryId As Long = AddNewRecord(row)

                            If beneficiaryId > 0 Then

                                row("BeneficiaryID") = beneficiaryId
                                row("RecordStatus") = "Success"

                                count += 1

                            Else

                                row("RecordStatus") = "Not saved"
                                errCount += 1

                            End If

                        End If

                    Catch ex As Exception

                        row("RecordStatus") = "Not saved.  " & ex.Message
                        errCount += 1

                    End Try

                ElseIf catchnull(row("RecordStatus"), "", True) = "Record Exists" Or catchnull(row("RecordStatus"), "", True) = "Not added - Already exists In system" Or catchnull(row("RecordStatus"), "", True) = "Success" Then

                    Try
                        Dim Sql = "DELETE FROM tblGeneralActivityAttendants WHERE  AttendantID = " & Catchnull(row("BeneficiaryID"), "", True) & " AND [GeneralActivityID] = " & objUrlEncoder.Decrypt(Request.QueryString("id"))

                        db.ExecuteNonQuery(CommandType.Text, Sql)


                        Sql = "INSERT [tblGeneralActivityAttendants] ([GeneralActivityID], [AttendantTypeID],[AttendantID],[CreatedBy],[CreatedDate]) " &
                            " VALUES (" & objUrlEncoder.Decrypt(Request.QueryString("id")) &
                                    ", 2," & Catchnull(row("BeneficiaryID"), "", True) & "," & CookiesWrapper.thisUserID & ",'" & Today & "') "

                        db.ExecuteNonQuery(CommandType.Text, Sql)

                        row("RecordStatus") = "Record Already Existed, Attendance Updated"
                        'Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
                        'Dim dsGroups As DataSet = objBeneficiary.GetBeneficiary("Select * FROM tblGroups")
                        'Dim GroupId As Long = 0
                        'Dim beneficiaryId As Long = Catchnull(row("BeneficiaryID"), 0)

                        'If dsGroups.Tables(0).Select("GroupName = '" & row("Group") & "'").Length > 0 Then
                        '    GroupId = Catchnull(dsGroups.Tables(0).Select("GroupName = '" & row("Group") & "'")(0).Item("GroupID"), 0)
                        'End If

                        'AddToGroup(beneficiaryId, GroupId)
                        ' AddToActivity(Catchnull(row("Activity"), ""), Catchnull(row("Staff"), ""), Catchnull(row("Subject"), ""), Catchnull(row("Description"), ""), Catchnull(row("StartDate"), ""), Catchnull(row("EndDate"), ""), beneficiaryId)
                        'row("RecordStatus") = "Not added - Already exists in system but attempt was made to update new or missing information."

                    Catch ex As Exception
                        row("RecordStatus") = "Not saved.  " & ex.Message
                        errCount += 1
                    End Try

                End If

            Next

            dt.AcceptChanges()

            With radIndividuals

                .DataSource = dt
                .DataBind()

            End With



            If count > 0 And errCount = 0 Then

                ShowMessage("Uploaded file processed successfully: " & count & " records added", MessageTypeEnum.Information)

            ElseIf count > 0 And errCount > 0 Then
                ShowMessage("Uploaded file processed successfully: " & count & " records added...But some records could not be added", MessageTypeEnum.Information)
            ElseIf count = 0 And errCount > 0 Then
                ShowMessage("Could not save. An error occured...", MessageTypeEnum.Error)
            Else
                ShowMessage("File processed successfully...", MessageTypeEnum.Information)
            End If

        Catch ex As Exception

            ShowMessage("A fatal error occured! Please contact your administrator...", MessageTypeEnum.Error)

        End Try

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
        Dim dtTraining As New DataTable()
        Dim dtPeriod As New DataTable
        Dim dtBlock As New DataTable
        Dim err As Int16 = 0

        Try
            cmdExcel.Connection = connExcel

            'Get the name of First Sheet 
            connExcel.Open()
            Dim dtExcelSchema As DataTable
            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
            Dim SheetName As String = dtExcelSchema.Rows(0)("TABLE_NAME").ToString()
            connExcel.Close()

            'Read Data from First Sheet 
            connExcel.Open()
            ' cmdExcel.CommandText = "SELECT * From [Anthropometric$A2:Q17];"

            cmdExcel.CommandText = "SELECT * From [IndividualParticipantDetails$] WHERE [FirstName] <> '';"

            ' cmdExcel.CommandText = "SELECT * From [Anhtropometric$] WHERE [Firstname] <> ''"
            oda.SelectCommand = cmdExcel
            oda.Fill(dt)
            connExcel.Close()

            'Sift through the data to dertemine record status

            Dim dtColumn As New DataColumn("RecordStatus", GetType(String))
            Dim dtColumn1 As New DataColumn("BeneficiaryID", GetType(Long))
            Dim dtColumn2 As New DataColumn("UniqIdentifier", GetType(String))

            dt.Columns.Add(dtColumn)
            dt.Columns.Add(dtColumn1)
            dt.Columns.Add(dtColumn2)


            For Each row As DataRow In dt.Rows
                Try


                    If IsNothing(row("IDNumber")) Then

                    err = 1
                    ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)

                    Exit For

                End If

                Dim record As DataSet = IsNewRecord(Catchnull(row("IDNumber"), 0, True))
                If Not IsNothing(record) AndAlso record.Tables.Count > 0 AndAlso record.Tables(0).Rows.Count > 0 Then

                    row("BeneficiaryID") = record.Tables(0).Rows(0)("BeneficiaryID")
                    row("RecordStatus") = "Record Exists"

                Else

                    'If row("Firstname") = "" Then
                    '    row("RecordStatus") = "Record Exists"
                    'ElseIf row("Surname") = "" Then
                    '    err = 1
                    '    ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)
                    'ElseIf row("DateOfBirth") = "" Then
                    '    err = 1
                    '    ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)
                    'ElseIf row("Gender")
                    '    err = 1
                    '    ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)
                    'ElseIf row("District")
                    '    err = 1
                    '    ShowMessage("IDNumber column does not exist from uploaded file!!", MessageTypeEnum.Error)
                    'End If


                    row("UniqIdentifier") = UniqueIdentifier(row("Firstname"), row("Surname"), row("DateOfBirth"), row("Gender"), row("District"))


                    row("RecordStatus") = "New record"

                End If

                'row("RecordStatus") = "New record"

                dt.AcceptChanges()
                 Catch ex As Exception

        End Try

        Next

            'Bind Data to GridView 

            If err = 0 Then

                With radIndividuals

                    .DataSource = dt
                    .DataBind()

                    Session("dt") = .DataSource

                    pnlRecords.Visible = True

                End With

            End If

        Catch ex As Exception

            connExcel.Close()

            ShowMessage("The excel file uploaded is incorrect. Please make sure you use the template provided!", MessageTypeEnum.Error)

        End Try


    End Sub

    Private Function IsNewRecord(ByVal nationalId As String) As DataSet

        Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Return objBeneficiary.RetriveRecordByID(nationalId)

    End Function

    Private Function AddNewRecord(ByVal row As DataRow) As Long
        Dim sql As String
        Dim objBeneficiary As New BusinessLogic.Beneficiary(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim objAddress As New BusinessLogic.Address(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Dim dsDistrict As DataSet = objBeneficiary.GetDataset("SELECT * FROM tblDistricts")
        Dim dsWards As DataSet = objBeneficiary.GetDataset("SELECT W.WardID, W.Name, W.DistrictID, D.Name as District FROM tblWards W inner join tblDistricts D on D.DistrictID = W.DistrictID")
        '  Dim dsVillages As DataSet = objBeneficiary.GetDataset("SELECT * FROM tblVillages")
        '  Dim dsGroups As DataSet = objBeneficiary.GetDataset("SELECT * FROM tblGroups")
        Dim dsCountries As DataSet = objBeneficiary.GetDataset("SELECT * FROM luCountries")
        Dim dsMaritalStatus As DataSet = objBeneficiary.GetDataset("SELECT * FROM luMaritalStatus")

        Dim CountryOfOrigin As Long = 0
        Dim District As Long = 0
        Dim Ward As Long = 0
        Dim Village As Long = 0
        Dim GroupID As Long = 0
        Dim tmpModel As New TemplateModel
        Dim MaritalStatus As Long = 0

        'If dsCountries.Tables(0).Select($"CountryName = '{row("CountryOfOrigin").ToString().Replace("'", "''")}'").Length > 0 Then
        '    CountryOfOrigin = Catchnull(dsCountries.Tables(0).Select($"CountryName = '{row("CountryOfOrigin").ToString().Replace("'", "''")}'")(0).Item("CountryID"), 0)
        'End If

        If dsDistrict.Tables(0).Select($"Name = '{row("District").ToString().Replace("'", "''")}'").Length > 0 Then
            District = Catchnull(dsDistrict.Tables(0).Select($"Name = '{row("District").ToString().Replace("'", "''")}'")(0).Item("DistrictID"), 0)
        End If
        If dsWards.Tables(0).Select($"Name = '{ row("WardNumber")}' AND District = '{row("District").ToString().Replace("'", "''")}'").Length > 0 Then
            Ward = Catchnull(dsWards.Tables(0).Select($"Name = '{ row("WardNumber")}' AND District = '{row("District").ToString().Replace("'", "''")}'")(0).Item("WardID"), 0)
        End If


        If dsMaritalStatus.Tables(0).Select($"Description = '{row("MaritalStatus").ToString().Replace("'", "''")}'").Length > 0 Then
            MaritalStatus = Catchnull(dsMaritalStatus.Tables(0).Select($"Description = '{row("MaritalStatus").ToString().Replace("'", "''")}'")(0).Item("ObjectID"), 0)
        End If

        'If dsVillages.Tables(0).Select($"Name = '{row("Village").ToString().Replace("'", "''")}'").Length > 0 Then
        '    Village = Catchnull(dsVillages.Tables(0).Select($"Name = '{row("Village").ToString().Replace("'", "''")}'")(0).Item("VillageID"), 0)
        'End If
        'If dsGroups.Tables(0).Select($"GroupName = '{row("Group").ToString().Replace("'", "''")}'").Length > 0 Then
        '    GroupID = Catchnull(dsGroups.Tables(0).Select($"GroupName = '{row("Group").ToString().Replace("'", "''")}'")(0).Item("GroupID"), 0)
        'End If

        With objBeneficiary

            If row("FirstName") = "" Or row("Surname") = "" Then Return 0

            .BeneficiaryID = 0
            .FirstName = row("Firstname")
            .Surname = row("Surname")
            .Sex = Catchnull(row("Gender"), "")
            If IsDate(row("DateOfBirth")) Then .DateOfBirth = row("DateOfBirth")
            .NationlIDNo = Catchnull(row("IDNumber"), "")
            .ContactNo = Catchnull(row("ContactNo"), "")
            '  .CountryOfOriginID = CountryOfOrigin
            .SectionName = row("Village")
            .WardID = Ward
            .MaritalStatus = MaritalStatus

            Try
                '   .MaritalStatus = dsMaritalStatus.Tables(0).Select("Description = '" & Catchnull(row("MaritalStatus"), "") & "'")(0).Item("ObjectID")
            Catch ex As Exception
            End Try
            .Suffix = 1
            .IsDependant = 0

            If .Save Then

                .MemberNo = .GenerateMemberNo()

                If .MemberNo <> "" Then .Save()

                With objAddress

                    .IsUrban = 0
                    .OwnerID = objBeneficiary.BeneficiaryID
                    .DistrictID = District
                    .WardID = Ward
                    .VillageID = Village

                    .Save()

                End With

                '    AddToGroup(.BeneficiaryID, GroupID)

                '  AddToActivity(Catchnull(row("Activity"), ""), Catchnull(row("Staff"), ""), Catchnull(row("Subject"), ""), Catchnull(row("Description"), ""), Catchnull(row("StartDate"), ""), Catchnull(row("EndDate"), ""), .BeneficiaryID)


                sql = "DELETE FROM tblGeneralActivityAttendants WHERE  AttendantID = " & .BeneficiaryID & " AND [GeneralActivityID] = " & objUrlEncoder.Decrypt(Request.QueryString("id"))

                db.ExecuteNonQuery(CommandType.Text, sql)


                sql = "INSERT [tblGeneralActivityAttendants] ([GeneralActivityID], [AttendantTypeID],[AttendantID],[CreatedBy],[CreatedDate]) " &
                    " VALUES (" & objUrlEncoder.Decrypt(Request.QueryString("id")) &
                            ", 2," & .BeneficiaryID & "," & CookiesWrapper.thisUserID & ",'" & Today & "') "

                db.ExecuteNonQuery(CommandType.Text, sql)


                Return .BeneficiaryID

            End If

        End With

        Return 0

    End Function

    Public Function AddToGroup(ByVal memberId As Long, ByVal groupId As Long) As Boolean

        'Dim objGroup As New BusinessLogic.HouseholdGroups(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        'If memberId > 0 And groupId > 0 Then

        '    With objGroup

        '        .HouseholdGroupID = 0
        '        .GroupID = groupId
        '        .HouseholdID = memberId

        '        If .HouseholdIsInGroup() Then Return False

        '        If .Save() Then

        '            Return True

        '        End If

        '    End With

        'End If

        'Return False

    End Function

    Public Function AddToActivity(ByVal activity As String, ByVal user As String, ByVal subject As String, ByVal Description As String, ByVal StartDate As String, ByVal EndDate As String, ByVal memberId As Long) As Boolean

        Dim activityId = activity.Split(" - ")
        Dim userId = user.Split(" - ")

        Dim objAppointment As New BusinessLogic.Appointments(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim objActivity As New BusinessLogic.GeneralActivityAttendants(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If memberId > 0 AndAlso activityId.Length > 0 AndAlso IsNumeric(activityId(0).Trim()) Then

            With objAppointment

                .ID = 0
                .ActivityID = activityId(0).Trim()
                .Description = Description
                .Subject = subject
                .UserID = IIf(IsNumeric(userId(0).Trim()), userId(0).Trim(), 0)
                If IsDate(StartDate) Then .Start = Convert.ToDateTime(StartDate).ToString("s")
                If IsDate(EndDate) Then .EndDate = Convert.ToDateTime(EndDate).ToString("s")

                'If .RetrieveByActivityUserStartDateEndDate() Or .Save() Then

                '    With objActivity

                '        .AttendantTypeID = 2
                '        .AttendantID = memberId
                '        .GeneralActivityID = objAppointment.ID
                '        .CreatedBy = CookiesWrapper.thisUserID
                '        .CreatedDate = Now.ToString("s")

                '        If .UserIsInActivity() Then Return False

                '        If .Save() Then

                '            Return True

                '        End If

                '    End With

                'End If

            End With

        End If

        Return False

    End Function

    Private Sub radIndividuals_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radIndividuals.NeedDataSource

        radIndividuals.DataSource = CType(Session("dt"), DataTable)

    End Sub

    Private Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/GeneralActivityPage.aspx?id=" & Request.QueryString("id"))

    End Sub

    Protected Sub txtFromDate_TextChanged(sender As Object, e As EventArgs) Handles txtFromDate.TextChanged

    End Sub
End Class

Public Class TemplateModel

    Property BeneficiaryId() As Long
    Property GroupId() As Long

End Class