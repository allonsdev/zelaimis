Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Public Class PVIndicatorDetails
    Inherits System.Web.UI.Page
    Protected ProjectID As Integer = 0
    Protected IndicatorID As Integer = 0
    Protected db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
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

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        If Not IsPostBack Then
            InitializeComponents()
            If Not IsNothing(Request.QueryString("Inid")) Then
                Dim indId As String = Request.QueryString("Inid")
                Dim innnn As String = objUrlEncoder.Decrypt(Request.QueryString("Inid"))
                Dim x As Boolean = LoadIndiactor(objUrlEncoder.Decrypt(Request.QueryString("Inid")))

                txtIndicatorID.Text = innnn

                LoadGrid()
                pnlIndicatorTracking.Visible = True

                loadCustomIndicatorDashboard()
                loadCustomIndicatorTrackingByQuarterDashboard()
                loadDistrictIndicatorTracking()
                loadOrganizationIndicatorTracking()
                loadYearIndicatorTracking()
                'ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
                'cboProject.SelectedValue = ProjectID
                'If ProjectID <> 0 Then

                '    Dim sql As String = "SELECT o.ObjectiveID, o.Description FROM tblObjectives o INNER JOIN [dbo].[tblProjectObjectives] oa on o.ObjectiveID = oa.ObjectiveID "
                '    sql &= "INNER JOIN tblProjects obj on obj.Project  = oa.ProjectID WHERE obj.Project = " & ProjectID
                '   loadProjectObjectives
                'End If
                Dim currentUrl As String = Request.Url.AbsolutePath
                If currentUrl.Contains("ProjectView") Then
                    cboProject.Enabled = False
                End If
            End If
        End If

        'If Not Page.IsPostBack Then

        '    InitializeComponents()

        '    'radIndicatorTargets.EditIndexes.Add(0)

        '    If Not IsNothing(Request.QueryString("id")) Then 'pid = ProjectID, Inid = IndicatorID

        '        ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

        '        cboProject.SelectedValue = ProjectID

        '        'SELECT  [Project], [Name] FROM [dbo].[tblProjects]

        '        If ProjectID <> 0 Then

        '            Dim sql As String = "SELECT o.ObjectiveID, o.Description FROM tblObjectives o INNER JOIN [dbo].[tblProjectObjectives] oa on o.ObjectiveID = oa.ObjectiveID "
        '            sql &= "INNER JOIN tblProjects obj on obj.Project  = oa.ProjectID WHERE obj.Project = " & ProjectID

        '            With cboObjective

        '                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
        '                .DataValueField = "ObjectiveID"
        '                .DataTextField = "Description"
        '                .DataBind()

        '                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
        '                .SelectedIndex = 0

        '            End With

        '        End If

        '    ElseIf Not IsNothing(Request.QueryString("Inid")) Then

        '        ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

        '        cboProject.SelectedValue = ProjectID

        '        'SELECT  [Project], [Name] FROM [dbo].[tblProjects]

        '        If ProjectID <> 0 Then

        '            Dim sql As String = "SELECT o.ObjectiveID, o.Description FROM tblObjectives o INNER JOIN [dbo].[tblProjectObjectives] oa on o.ObjectiveID = oa.ObjectiveID "
        '            sql &= "INNER JOIN tblProjects obj on obj.Project  = oa.ProjectID WHERE obj.Project = " & ProjectID

        '            With cboObjective

        '                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
        '                .DataValueField = "ObjectiveID"
        '                .DataTextField = "Description"
        '                .DataBind()

        '                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
        '                .SelectedIndex = 0

        '            End With

        '            IndicatorID = objUrlEncoder.Decrypt(Request.QueryString("Inid"))

        '            Dim sql As String = "SELECT * FROM tblObjectives WHERE ObjectiveID in (SELECT ObjectiveID FROM tblIndicators WHERE IndicatorID =" & IndicatorID & ")"

        '            With cboObjective

        '                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
        '                .DataValueField = "ObjectiveID"
        '                .DataTextField = "Description"
        '                .DataBind()

        '                .SelectedIndex = -1

        '            End With

        '            LoadIndiactor(IndicatorID)
        '            LoadGrid()
        '            pnlIndicatorTracking.Visible = True

        '        Else

        '            'Dim sql As String = "SELECT * FROM tblObjectives"

        '            'With cboObjective

        '            '    .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
        '            '    .DataValueField = "ObjectiveID"
        '            '    .DataTextField = "Description"
        '            '    .DataBind()

        '            '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
        '            '    .SelectedIndex = 0

        '            'End With

        '        End If

        '        LoadComponents()

        'End If

    End Sub

    Private Sub LoadGrid()

        If IsNothing(IndicatorID) Or IndicatorID = 0 Then
            IndicatorID = objUrlEncoder.Decrypt(Request.QueryString("Inid"))
        End If

        'Dim sql As String = "SELECT I.*, O.Name as Organization FROM tblIndicatorTracking I left outer join tblOrganization O on I.OrganizationID = O.OrganizationID "
        'sql &= " WHERE IndicatorID = " & IndicatorID

        Dim sql As String = "SELECT        I.IndicatorTrackingID, I.IndicatorID, I.Year, I.Month, CAST(ROUND(I.Target,2,1) AS DECIMAL (9,2)) AS Target, " &
                " CAST(ROUND(I.Achievement,2,1) AS DECIMAL (9,2)) as Achievement, I.Comments, I.OrganizationID, O.Name AS Organization " &
                " FROM            dbo.tblIndicatorTracking AS I LEFT OUTER JOIN dbo.tblOrganization AS O ON I.OrganizationID = O.OrganizationID " &
               "  WHERE IndicatorID = " & IndicatorID

        'sql = "SELECT I.Quarter, I.IndicatorTrackingID, I.IndicatorID, dbo.luCountries.CountryName, I.Year, I.Month, CAST(ROUND(I.Target, 2, 1) AS " &
        '    " DECIMAL(9, 2)) AS Target, CAST(ROUND(I.Achievement, 2, 1) AS DECIMAL(9, 2)) AS Achievement, CAST(ROUND((I.Achievement/I.Target)*100,2,1) AS DECIMAL(9,1)) AS [%Achievement], I.Comments, " &
        '    " I.OrganizationID, O.Name AS Organization FROM  dbo.tblIndicatorTracking AS I LEFT OUTER JOIN " &
        '    " dbo.luCountries ON I.Country = dbo.luCountries.CountryID LEFT OUTER JOIN dbo.tblOrganization AS O ON I.OrganizationID = O.OrganizationID " &
        ' "  WHERE IndicatorID = " & IndicatorID  '" AND I.OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        sql = "SELECT        dbo.tblIndicatorTracking.IndicatorTrackingID, dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.Target, dbo.tblIndicatorTracking.Comments, dbo.tblIndicatorTracking.Quarter, 
                         FORMAT(CASE WHEN dbo.luUnitOfMeasurement.Description IN ('individuals') THEN
                             (SELECT        COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Expr1
                               FROM            dbo.Appointments INNER JOIN
                                                         dbo.tblIndicatorActivities ON dbo.Appointments.ID = dbo.tblIndicatorActivities.ActivityID INNER JOIN
                                                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID
                               WHERE        dbo.tblIndicatorActivities.IndicatorID = dbo.tblIndicatorTracking.IndicatorTrackingID AND YEAR(dbo.Appointments.[End]) = dbo.tblIndicatorTracking.Year AND ((dbo.tblIndicatorTracking.Quarter = 'Q1' AND 
                                                         MONTH(dbo.Appointments.Start) BETWEEN 1 AND 3) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q2' AND MONTH(dbo.Appointments.Start) BETWEEN 4 AND 6) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q3' AND MONTH(dbo.Appointments.Start) BETWEEN 7 AND 9) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q4' AND MONTH(dbo.Appointments.Start) BETWEEN 10 AND 12)) AND dbo.Appointments.DistrictID = dbo.tblIndicatorTracking.DistrictID) 
                         ELSE dbo.tblIndicatorTracking.Achievement END, 'N2') AS Achievement, dbo.tblIndicatorTracking.IndicatorID, dbo.tblOrganization.Name AS Organisation, dbo.tblDistricts.Name AS District, 
                         dbo.luUnitOfMeasurement.Description AS UnitofMeasurement, dbo.luMonths.Description AS Month
FROM            dbo.tblIndicatorTracking INNER JOIN
                         dbo.tblOrganization ON dbo.tblIndicatorTracking.OrganizationID = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.tblDistricts ON dbo.tblIndicatorTracking.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
                         dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN
                         dbo.luUnitOfMeasurement ON dbo.tblIndicators.UnitOfMeasurement = dbo.luUnitOfMeasurement.UnitOfMeasurementID INNER JOIN
                         dbo.luMonths ON dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID
WHERE        dbo.tblIndicatorTracking.IndicatorID = " & IndicatorID  '" And I.OrganizationID In (Select [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"


        With radIndicatorTargets

            .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
            .DataBind()

            ViewState("Tracking") = .DataSource

        End With



    End Sub

    Private Sub InitializeComponents()

        LoadCombo(cboProject, "tblProjects", "Name", "Project")
        LoadCombo(cboIndicatorType, "luIndicatorType", "Description", "IndicatorTypeID")
        LoadCombo(cboTool, "luTools", "Description", "ToolID")
        LoadCombo(cboDataCollectionFrequency, "luDataCollectionFrequency", "Description", "DataCollectionFrequencyID")
        LoadCombo(cboDataSource, "luDataSource", "Description", "DataSourceID")
        LoadCombo(cboUnitOfMeasurement, "luUnitOfMeasurement", "Description", "UnitOfMeasurementID")
        LoadCombo(cboMonth, "luMonths", "Description", "MonthID")
        ' LoadCombo(cboOrganization, "tblOrganization", "Name", "OrganizationID")

        LoadCombo(cboCategory, "luIndicatorCategory", "Description", "IndicatorCategoryID")
        ' LoadCombo(cboCountry, "luCountries", "CountryName", "CountryID")

        For ctr = 2017 To 2025
            cboYear.Items.Add(ctr)
            cboYearTwo.Items.Add(ctr)
        Next

        Dim Sql As String = "Select Description, MonthID FROM luMonths ORDER BY MonthID ASC"
        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, Sql)

        With cboMonth
            .DataSource = ds
            .DataTextField = "Description"
            .DataValueField = "MonthID"
            .DataBind()
        End With


        Dim qry As String = "Select  Name,OrganizationID FROM tblOrganization " ' WHERE OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboOrganization

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            .DataSource = ds
            .DataValueField = "OrganizationID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries " ' WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboCountry

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            .DataSource = ds
            .DataValueField = "CountryID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))

            .SelectedValue = 254

        End With

        '   LoadCombo(cboDistrict, "tblDistricts", "Name", "DistrictID")
        qry = "SELECT  DistrictID , [Name] FROM tblDistricts ORDER BY [Name] " ' WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboDistrict

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            .DataSource = ds
            .DataValueField = "DistrictID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            ' .SelectedIndex = 0

        End With

    End Sub

    Public Sub LoadCombo(ByVal cboCombo As DropDownList, ByVal Table As String, ByVal TextField As String, ByVal ValueField As String)

        On Error Resume Next

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboCombo

            .DataSource = objLookup.Lookup(Table, ValueField, TextField).Tables(0)
            .DataValueField = ValueField
            .DataTextField = TextField
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click


        If Not SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddStandardIndicator) Then

            ShowMessage("You are not authorised to Add/Edit Standard Indicators!", MessageTypeEnum.Error)

        End If

        If chkIsBoolean.Checked = True Then
            saveBooleanIndicator()
        Else
            Save()
        End If


    End Sub

    Private Sub saveBooleanIndicator()

        Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)

        Dim db As Database = obj.Database
        Dim con As String = db.ConnectionString
        Dim sql As String = ""

        If Not IsNothing(Request.QueryString("id")) Then 'pid = ProjectID, Inid = IndicatorID
            sql = "UPDATE [tblIndicatorsBoolean] SET IndicatorType =" & cboIndicatorType.SelectedValue & ", OutputID =" & Val(cboOutput.SelectedValue) &
                " ,OutcomeID=" & Val(cboOutcome.SelectedValue) & ", ActivityID =, " & Val(cboActivity.SelectedValue) &
                "UnitOfMeasurement =" & cboUnitOfMeasurement.SelectedValue & ", BaselineValue='" & txtBaselineValue.Text &
                "',DataSource=" & cboDataSource.SelectedValue & ",Tool=" & cboTool.SelectedValue &
                ",DataCollectionFrequency=" & cboDataCollectionFrequency.SelectedValue & ",Name='" & txtName.Text &
                "',Definition='" & txtDefinition.Text & "',Description='" & txtDescription.Text & "'," &
                "DataCollectionMethod='" & txtDataCollectionMethod.Text & "',ResponsibleParty='" & txtResponsibleParty.Text & "',ProgramTargetValue='" & txtProgramTargetValue.Text & "'"
        Else
            sql = "INSERT INTO [tblIndicatorsBoolean]([IndicatorType],[OutputID],[OutcomeID],[ActivityID],[UnitOfMeasurement],[BaselineValue],[DataSource]," &
                    "[Tool], [DataCollectionFrequency], [Name], [Definition],[Description], [DataCollectionMethod],[ResponsibleParty]," &
                    "[ProgramTargetValue] ) VALUES ( " & cboIndicatorType.SelectedValue & "," & Val(cboOutput.SelectedValue) & "," & Val(cboOutcome.SelectedValue) & ", " &
                    Val(cboActivity.SelectedValue) & "," & cboUnitOfMeasurement.SelectedValue & ",'" & txtBaselineValue.Text & "'," & cboDataSource.SelectedValue & "," &
                    cboTool.SelectedValue & "," & cboDataCollectionFrequency.SelectedValue & ",'" & txtName.Text & "','" & txtDefinition.Text & "','" & txtDescription.Text &
                    "','" & txtDataCollectionMethod.Text & "','" & txtResponsibleParty.Text & "','" & txtProgramTargetValue.Text & "') "
        End If

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(sql) = 1 Then
            ShowMessage("Indicator saved successfully...", MessageTypeEnum.Information)
        Else
            ShowMessage("Failed to saved Indicator..!!", MessageTypeEnum.Error)
        End If

    End Sub
    Public Function LoadIndiactor(ByVal IndicatorID As Long) As Boolean

        Try

            Dim objIndiactor As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objIndiactor

                If .Retrieve(IndicatorID) Then

                    txtIndicatorID.Text = .IndicatorID

                    If Not IsNothing(cboIndicatorType.Items.FindByValue(.IndicatorType)) Then cboIndicatorType.SelectedValue = .IndicatorType

                    If Not IsNothing(cboProject.Items.FindByValue(.ProjectID)) Then cboProject.SelectedValue = .ProjectID

                    loadProjectObjectives()

                    If Not IsNothing(cboObjective.Items.FindByValue(.ObjectiveID)) Then cboObjective.SelectedValue = .ObjectiveID

                    If Not IsNothing(cboCategory.Items.FindByValue(.CategoryID)) Then cboCategory.SelectedValue = .CategoryID

                    loadObjectiveOutcomes()

                    If Not IsNothing(cboOutcome.Items.FindByValue(.OutcomeID)) Then cboOutcome.SelectedValue = .OutcomeID

                    Select Case cboIndicatorType.SelectedValue
                        Case 1
                            'outcome
                            loadObjectiveOutcomes()
                            If Not IsNothing(cboOutcome.Items.FindByValue(.OutcomeID)) Then cboOutcome.SelectedValue = .OutcomeID
                        Case 2
                            'activity
                            loadOutcomeOutputs()
                            If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                            loadOutputActivities()
                            If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID
                        Case 3
                            'output
                            loadOutcomeOutputs()
                            If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                        Case 4
                            'impact
                        Case 1004
                            'process
                    End Select

                    If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                    '   If Not IsNothing(cboOutcome.Items.FindByValue(.OutcomeID)) Then cboOutcome.SelectedValue = .OutcomeID
                    'If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID
                    If Not IsNothing(cboUnitOfMeasurement.Items.FindByValue(.UnitOfMeasurement)) Then cboUnitOfMeasurement.SelectedValue = .UnitOfMeasurement
                    txtBaselineValue.Text = .BaselineValue
                    If Not IsNothing(cboDataSource.Items.FindByValue(.DataSource)) Then cboDataSource.SelectedValue = .DataSource
                    If Not IsNothing(cboTool.Items.FindByValue(.Tool)) Then cboTool.SelectedValue = .Tool
                    If Not IsNothing(cboDataCollectionFrequency.Items.FindByValue(.DataCollectionFrequency)) Then cboDataCollectionFrequency.SelectedValue = .DataCollectionFrequency
                    txtName.Text = .Name
                    txtDefinition.Text = .Definition
                    txtDescription.Text = .Description
                    txtDataCollectionMethod.Text = .DataCollectionMethod
                    txtResponsibleParty.Text = .ResponsibleParty
                    txtProgramTargetValue.Text = .ProgramTargetValue

                    CheckIndicatorType(cboIndicatorType)


                    If Not IsNothing(cboCategory.Items.FindByValue(.CategoryID)) Then cboCategory.SelectedValue = .CategoryID

                    ShowMessage("Indicator loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to load Indicator: & .ErrorMessage", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Private Function CheckIndicatorType(ByVal cboIndicatorType As DropDownList) As Boolean

        Select Case cboIndicatorType.SelectedItem.Text

            Case "Output"
                cboOutput.Enabled = True
                cboOutcome.Enabled = False
                cboActivity.Enabled = False

            Case "Outcome"
                cboOutput.Enabled = False
                cboOutcome.Enabled = True
                cboActivity.Enabled = False

            Case "Activity"
                cboOutput.Enabled = True
                cboOutcome.Enabled = True
                cboActivity.Enabled = True

        End Select

    End Function

    Public Function Save() As Boolean

        Try
            Dim objIndiactor As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objIndiactor

                .IndicatorID = IIf(IsNumeric(txtIndicatorID.Text), txtIndicatorID.Text, 0)
                If cboIndicatorType.SelectedIndex > -1 Then .IndicatorType = cboIndicatorType.SelectedValue
                If cboOutput.SelectedIndex > -1 AndAlso cboOutput.Enabled Then .OutputID = cboOutput.SelectedValue
                If cboOutcome.SelectedIndex > -1 AndAlso cboOutcome.Enabled Then .OutcomeID = cboOutcome.SelectedValue
                If cboActivity.SelectedIndex > -1 AndAlso cboActivity.Enabled Then .ActivityID = cboActivity.SelectedValue
                If cboUnitOfMeasurement.SelectedIndex > -1 Then .UnitOfMeasurement = cboUnitOfMeasurement.SelectedValue
                If cboCategory.SelectedIndex > -1 Then .CategoryID = cboCategory.SelectedValue

                .BaselineValue = txtBaselineValue.Text
                If cboDataSource.SelectedIndex > -1 Then .DataSource = cboDataSource.SelectedValue
                If cboTool.SelectedIndex > -1 Then .Tool = cboTool.SelectedValue
                If cboDataCollectionFrequency.SelectedIndex > -1 Then .DataCollectionFrequency = cboDataCollectionFrequency.SelectedValue
                .Name = txtName.Text
                .Definition = txtDefinition.Text
                .Description = txtDescription.Text
                .DataCollectionMethod = txtDataCollectionMethod.Text
                .ResponsibleParty = txtResponsibleParty.Text
                .ProgramTargetValue = txtProgramTargetValue.Text
                ' .CategoryID = cboCategory.SelectedValue

                If .Save Then

                    If Not IsNumeric(txtIndicatorID.Text) OrElse Trim(txtIndicatorID.Text) = 0 Then txtIndicatorID.Text = .IndicatorID
                    LoadIndiactor(.IndicatorID)

                    txtIndicatorID.Text = .IndicatorID

                    ShowMessage("Indiactor saved successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Error: Failed to save indicator...", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Sub Clear()

        txtIndicatorID.Text = ""
        If Not IsNothing(cboDataCollectionFrequency.Items.FindByValue("")) Then
            cboDataCollectionFrequency.SelectedValue = ""
        ElseIf Not IsNothing(cboDataCollectionFrequency.Items.FindByValue(0)) Then
            cboDataCollectionFrequency.SelectedValue = 0
        Else
            cboDataCollectionFrequency.SelectedIndex = -1
        End If
        If Not IsNothing(cboIndicatorType.Items.FindByValue("")) Then
            cboIndicatorType.SelectedValue = ""
        ElseIf Not IsNothing(cboIndicatorType.Items.FindByValue(0)) Then
            cboIndicatorType.SelectedValue = 0
        Else
            cboIndicatorType.SelectedIndex = -1
        End If
        If Not IsNothing(cboOutput.Items.FindByValue("")) Then
            cboOutput.SelectedValue = ""
        ElseIf Not IsNothing(cboOutput.Items.FindByValue(0)) Then
            cboOutput.SelectedValue = 0
        Else
            cboOutput.SelectedIndex = -1
        End If
        If Not IsNothing(cboOutcome.Items.FindByValue("")) Then
            cboOutcome.SelectedValue = ""
        ElseIf Not IsNothing(cboOutcome.Items.FindByValue(0)) Then
            cboOutcome.SelectedValue = 0
        Else
            cboOutcome.SelectedIndex = -1
        End If
        If Not IsNothing(cboActivity.Items.FindByValue("")) Then
            cboActivity.SelectedValue = ""
        ElseIf Not IsNothing(cboActivity.Items.FindByValue(0)) Then
            cboActivity.SelectedValue = 0
        Else
            cboActivity.SelectedIndex = -1
        End If
        If Not IsNothing(cboUnitOfMeasurement.Items.FindByValue("")) Then
            cboUnitOfMeasurement.SelectedValue = ""
        ElseIf Not IsNothing(cboUnitOfMeasurement.Items.FindByValue(0)) Then
            cboUnitOfMeasurement.SelectedValue = 0
        Else
            cboUnitOfMeasurement.SelectedIndex = -1
        End If
        txtBaselineValue.Text = 0
        If Not IsNothing(cboDataSource.Items.FindByValue("")) Then
            cboDataSource.SelectedValue = ""
        ElseIf Not IsNothing(cboDataSource.Items.FindByValue(0)) Then
            cboDataSource.SelectedValue = 0
        Else
            cboDataSource.SelectedIndex = -1
        End If
        If Not IsNothing(cboTool.Items.FindByValue("")) Then
            cboTool.SelectedValue = ""
        ElseIf Not IsNothing(cboTool.Items.FindByValue(0)) Then
            cboTool.SelectedValue = 0
        Else
            cboTool.SelectedIndex = -1
        End If
        If Not IsNothing(cboDataCollectionFrequency.Items.FindByValue("")) Then
            cboDataCollectionFrequency.SelectedValue = ""
        ElseIf Not IsNothing(cboDataCollectionFrequency.Items.FindByValue(0)) Then
            cboDataCollectionFrequency.SelectedValue = 0
        Else
            cboDataCollectionFrequency.SelectedIndex = -1
        End If
        txtName.Text = ""
        txtDefinition.Text = ""
        txtDescription.Text = ""
        txtDataCollectionMethod.Text = ""
        txtResponsibleParty.Text = ""
        txtProgramTargetValue.Text = ""
        txtBaselineValue.Text = ""

    End Sub

    Private Sub LoadComponents()

        Dim sql As String = ""

        cboOutput.ClearSelection()
        cboOutcome.ClearSelection()
        cboActivity.ClearSelection()

        If cboObjective.SelectedValue <> "" Then

            If cboObjective.SelectedValue > 0 Then

                'sql = "SELECT o.OutputID, o.Description FROM tblOutput o INNER JOIN tblObjectiveOutputs oo on o.OutputID = oo.OutputID "
                'sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID = oo.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

                'With cboOutput

                '    .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                '    .DataValueField = "OutputID"
                '    .DataTextField = "Description"
                '    .DataBind()

                '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '    .SelectedIndex = 0

                'End With

                'sql = ""
                'sql = "SELECT o.OutcomeID, o.Description FROM tblOutcomes o INNER JOIN [dbo].[tblObjectiveOutcomes] oa on o.OutcomeID = oa.OutcomeID "
                'sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID  = oa.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

                'With cboOutcome

                '    .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                '    .DataValueField = "OutcomeID"
                '    .DataTextField = "Description"
                '    .DataBind()

                '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '    .SelectedIndex = 0

                'End With

            End If

        End If

        If cboOutput.SelectedValue <> "" Then
            If cboOutput.SelectedValue > 0 Then

                sql = "SELECT A.ActivityID, A.Description FROM tblOutputs o INNER JOIN tblOutputActivities oa on o.OutputID = oa.OutputID "
                sql &= "INNER JOIN tblActivities A on A.ActivityID = oa.ActivityID where o.OutputID = " & cboOutput.SelectedValue

                With cboActivity

                    .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                    .DataValueField = "ActivityID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

            End If

        End If

    End Sub

    Private Sub cboObjective_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjective.SelectedIndexChanged

        cboOutput.ClearSelection()
        cboOutcome.ClearSelection()
        cboActivity.ClearSelection()

        ' LoadComponents()

        Dim sql As String = ""
        'sql = "SELECT o.OutputID, o.Description FROM tblOutput o INNER JOIN tblObjectiveOutputs oo on o.OutputID = oo.OutputID "
        'sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID = oo.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

        'With cboOutput

        '    .DataSource = db.ExecuteDataSet(CommandType.Text, Sql).Tables(0)
        '    .DataValueField = "OutputID"
        '    .DataTextField = "Description"
        '    .DataBind()

        '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
        '    .SelectedIndex = 0

        'End With

        '   loadObjectiveOutputs()

        'sql = ""
        'sql = "SELECT o.OutcomeID, o.Description FROM tblOutcomes o INNER JOIN [dbo].[tblObjectiveOutcomes] oa on o.OutcomeID = oa.OutcomeID "
        'sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID  = oa.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

        'With cboOutcome

        '    .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
        '    .DataValueField = "OutcomeID"
        '    .DataTextField = "Description"
        '    .DataBind()

        '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
        '    .SelectedIndex = 0

        'End With
        loadObjectiveOutcomes()

    End Sub
    Private Sub loadObjectiveOutputs()
        Dim sql As String = ""
        sql = "SELECT o.OutputID, o.Description FROM tblOutputs o INNER JOIN tblObjectiveOutputs oo on o.OutputID = oo.OutputID "
        sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID = oo.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

        With cboOutput

            .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
            .DataValueField = "OutputID"
            .DataTextField = "Description"
            .DataBind()

            '.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

        End With
    End Sub

    Private Sub loadObjectiveOutcomes()

        Dim sql As String = ""
        sql = "SELECT DISTINCT o.OutcomeID, o.Description FROM tblOutcomes o INNER JOIN [dbo].[tblObjectiveOutcomes] oa on o.OutcomeID = oa.OutcomeID "
        sql &= "INNER JOIN tblObjectives obj on obj.ObjectiveID  = oa.ObjectiveID where obj.ObjectiveID = " & cboObjective.SelectedValue

        With cboOutcome


            .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
            .DataValueField = "OutcomeID"
            .DataTextField = "Description"
            .DataBind()

            '.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0
        End With

    End Sub
    Private Sub cboOutput_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOutput.SelectedIndexChanged
        loadOutputActivities()
    End Sub

    Private Sub loadOutputActivities()
        Dim objLookup As New BusinessLogic.CommonFunctions
        Dim sql As String = ""

        If cboOutput.SelectedValue > 0 Then

            sql = "SELECT DISTINCT A.ActivityID, A.Description FROM tblOutputs o INNER JOIN tblOutputActivities oa on o.OutputID = oa.OutputID "
            sql &= "INNER JOIN tblActivities A on A.ActivityID = oa.ActivityID where o.OutputID = " & cboOutput.SelectedValue

            With cboActivity

                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                .DataValueField = "ActivityID"
                .DataTextField = "Description"
                .DataBind()

                '.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '.SelectedIndex = 0

            End With

        End If
    End Sub
    Private Sub radIndicatorTargets_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radIndicatorTargets.NeedDataSource

        radIndicatorTargets.DataSource = DirectCast(ViewState("Tracking"), DataTable)

    End Sub

    Private Sub radIndicatorTargets_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radIndicatorTargets.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "View" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radIndicatorTargets.Items(index)

                Dim IndicatorTrackingID As Long = Server.HtmlDecode(item("IndicatorTrackingID").Text)

                Response.Redirect("~/IndicatorSegregatedTracking.aspx?IndST=" & objUrlEncoder.Encrypt(IndicatorTrackingID) & "&Prj=" & objUrlEncoder.Encrypt(cboProject.SelectedValue))
                '  Response.Redirect("~/Webform2.aspx?IndST=" & objUrlEncoder.Encrypt(IndicatorTrackingID) & "&Prj=" & objUrlEncoder.Encrypt(cboProject.SelectedValue))
            ElseIf e.CommandName = "Delete" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radIndicatorTargets.Items(index)

                Dim IndicatorTrackingID As Long = Server.HtmlDecode(item("IndicatorTrackingID").Text)

                Dim qry As String = "DELETE FROM tblIndicatorTracking WHERE IndicatorTrackingID =  " & IndicatorTrackingID

                db.ExecuteNonQuery(CommandType.Text, qry)

                LoadGrid()
                loadCustomIndicatorDashboard()
                loadCustomIndicatorTrackingByQuarterDashboard()
                ShowMessage("Indicator tracking entry deleted successfully...", MessageTypeEnum.Information)

            End If

        End If

    End Sub

    Private Sub radIndicatorTargets_UpdateCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radIndicatorTargets.UpdateCommand

        Dim editedItem As GridEditableItem = CType(e.Item, GridEditableItem)

        'Locate the changed row in the DataSource
        Dim changedRows() As DataRow = DirectCast(ViewState("Tracking"), DataTable).Select("IndicatorTrackingID = " & editedItem.OwnerTableView.DataKeyValues(e.Item.ItemIndex)("IndicatorTrackingID"))

        'Update new values
        Dim newValues As Hashtable = New Hashtable
        'The GridTableView will fill the values from all editable columns in the hash
        e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editedItem)
        changedRows(0).BeginEdit()

        Dim AchievementText As RadNumericTextBox = DirectCast(editedItem.FindControl("achievementTextBox"), RadNumericTextBox)
        Dim CommentsText As RadTextBox = DirectCast(editedItem.FindControl("commentsTextBox"), RadTextBox)

        Try

            Dim objTracking As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objTracking

                .Achievement = AchievementText.Text
                .Comment = CommentsText.Text

                .SaveTracking(editedItem.OwnerTableView.DataKeyValues(e.Item.ItemIndex)("IndicatorTrackingID"))
                LoadGrid()
                loadCustomIndicatorDashboard()
                loadCustomIndicatorTrackingByQuarterDashboard()
                loadYearIndicatorTracking()

            End With


            For Each entry As DictionaryEntry In newValues

                changedRows(0)(CType(entry.Key, String)) = entry.Value

            Next

            changedRows(0).EndEdit()

        Catch ex As Exception

            changedRows(0).CancelEdit()
            radIndicatorTargets.Controls.Add(New LiteralControl("Unable to update Indicator Tracking. Reason: " & ex.Message))
            e.Canceled = True

        End Try

    End Sub

    Private Sub cmdSaveTracking_Click(sender As Object, e As EventArgs) Handles cmdSaveTracking.Click


        'If cboOrganization.Text = "" Then
        '    ShowMessage("Please select the Organization. It cannot be empty.", MessageTypeEnum.Error)
        '    Exit Sub
        'ElseIf cboCountry.Text = "" Then
        '    ShowMessage("Please select the Organization. It cannot be empty.", MessageTypeEnum.Error)
        '    Exit Sub
        'ElseIf cboYear.Text = "" Then
        '    ShowMessage("Please select the Year. It cannot be empty.", MessageTypeEnum.Error)
        '    Exit Sub
        'ElseIf txtTarget.Text = "" Then
        '    ShowMessage("Invalid Target value.", MessageTypeEnum.Error)
        '    Exit Sub
        'End If


        ' Dim objIndicators As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        'With objIndicators

        '    .IndicatorID = txtIndicatorID.Text
        '    .Year = IIf(IsNumeric(cboYear.Text), cboYear.Text, 0)
        '    .Month = cboMonth.SelectedValue
        '    .Target = IIf(IsNumeric(txtTarget.Text), txtTarget.Text, 0)
        '    If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue
        '    If cboCountry.SelectedIndex > -1 Then .CountryID = cboCountry.SelectedValue
        '    ' If cboDistrict.SelectedIndex > -1 Then .DistrictID = cboDistrict.SelectedValue

        '    If .SaveTracking(0) Then

        '        IndicatorID = .IndicatorID
        '        LoadGrid()
        '        ShowMessage("Indicator tracking saved successfully...", MessageTypeEnum.Information)

        '    Else

        '        ShowMessage("Error while saving Indicator tracking...", MessageTypeEnum.Error)

        '    End If

        'End With


        '-------------------------------------------------




        If cboOrganization.Text = "" Then
            ShowMessage("Please select the Organization. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboDistrict.Text = "" Then
            ShowMessage("Please select the District. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboYear.Text = "" Then
            ShowMessage("Please select the Year. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboQuarter.Text = "" Then
            ShowMessage("Please select the Quarter. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboMonth.Text = "" Then
            ShowMessage("Please select the Month. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtTarget.Text = "" Then
            ShowMessage("Invalid Target value.", MessageTypeEnum.Error)
            Exit Sub
        End If


        Dim objIndicators As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Try

            With objIndicators

                .IndicatorID = txtIndicatorID.Text
                .Year = IIf(IsNumeric(cboYear.Text), cboYear.Text, 0)
                .Quarter = cboQuarter.SelectedValue
                .DistrictID = cboDistrict.SelectedValue
                .Month = cboMonth.SelectedValue
                .Target = IIf(IsNumeric(txtTarget.Text), txtTarget.Text, 0)
                .Quarter = cboQuarter.SelectedValue


                If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue
                If cboCountry.SelectedIndex > -1 Then .CountryID = cboCountry.SelectedValue
                ' If cboDistrict.SelectedIndex > -1 Then .DistrictID = cboDistrict.SelectedValue

                Dim qry As String = "DELETE FROM [dbo].[tblIndicatorTracking] WHERE [IndicatorID]=" & .IndicatorID & "AND [Year]=" & .Year & " AND " &
                    " [Month]=" & .Month & " AND [OrganizationID]=" & .OrganizationID & " AND [Country]=" & .CountryID & " AND [Quarter]='" & .Quarter & "' AND DistrictID = " & cboDistrict.SelectedValue

                db.ExecuteNonQuery(CommandType.Text, qry)

                If .SaveTracking(0) Then

                    Dim dtCheckDate As New Date(Val(.Year), Val(.Month), 28)

                    qry = "UPDATE [tblIndicatorTracking] SET checkDate = '" & dtCheckDate.ToString("yyyy-MM-dd") & "'    WHERE [IndicatorID]=" & .IndicatorID & "AND [Year]=" & .Year & " AND " &
                    " [Month]=" & .Month & " AND [OrganizationID]=" & .OrganizationID & " AND [Country]=" & .CountryID & " AND [Quarter]='" & .Quarter & "' AND DistrictID = " & cboDistrict.SelectedValue

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    IndicatorID = .IndicatorID
                    LoadGrid()
                    loadCustomIndicatorDashboard()
                    loadCustomIndicatorTrackingByQuarterDashboard()
                    loadYearIndicatorTracking()
                    ShowMessage("Indicator tracking saved successfully...", MessageTypeEnum.Information)

                    txtTarget.Text = ""

                Else

                    ShowMessage("Error while saving Indicator tracking...", MessageTypeEnum.Error)

                End If

            End With

        Catch ex As Exception
            ShowMessage("Error while saving Indicator tracking...", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

        CookiesWrapper.RadTreeSelectedNode = "AndNewIndicator"
        Response.Redirect("~/PVAddIndicator.aspx?id=" & Request.QueryString("id"))

    End Sub

    Private Sub cboIndicatorType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIndicatorType.SelectedIndexChanged

        Select Case cboIndicatorType.SelectedItem.Text

            Case "Output"
                cboOutput.Enabled = True
                cboOutcome.Enabled = True
                cboActivity.Enabled = False

            Case "Outcome"
                cboOutput.Enabled = False
                cboOutcome.Enabled = True
                cboActivity.Enabled = False

            Case "Activity"
                cboOutput.Enabled = True
                cboOutcome.Enabled = True
                cboActivity.Enabled = True

        End Select

    End Sub

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        loadProjectObjectives()
    End Sub
    Private Sub loadProjectObjectives()

        Dim sql As String = "SELECT DISTINCT o.ObjectiveID, o.Description FROM tblObjectives o INNER JOIN [dbo].[tblProjectObjectives] oa on o.ObjectiveID = oa.ObjectiveID "
        sql &= "INNER JOIN tblProjects obj on obj.Project  = oa.ProjectID WHERE obj.Project = " & Val(cboProject.SelectedValue)

        cboObjective.ClearSelection()
        cboOutput.ClearSelection()
        cboOutcome.ClearSelection()
        cboActivity.ClearSelection()

        With cboObjective
            '.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

            .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
            .DataValueField = "ObjectiveID"
            .DataTextField = "Description"
            .DataBind()


        End With

    End Sub
    Protected Sub cmdSegregation_Click(sender As Object, e As EventArgs) Handles cmdSegregation.Click

        If Not IsNothing(Request.QueryString("Inid")) Then

            Dim indId As String = Request.QueryString("Inid")

            Response.Redirect("~/IndicatorDisaggregation.aspx?Inid=" & indId)

        End If

    End Sub


    Private Sub loadCustomIndicatorDashboard()

        Dim ds As DataSet = New DataSet
        Dim qry As String = ""
        Dim yYear As Long = cboYearTwo.SelectedValue

        Try

            'qry = "SELECT dbo.tblIndicators.Name AS Indicator, dbo.luMonths.Description AS Month, dbo.tblIndicatorTracking.Target, " & _
            '                  " dbo.tblIndicatorTracking.Achievement FROM            dbo.tblIndicatorTracking INNER JOIN " & _
            '          "  dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
            '         "  dbo.luMonths ON dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID " & _
            '          " WHERE (dbo.tblIndicatorTracking.Year = " & yYear & ") And (dbo.tblIndicatorTracking.IndicatorID = " & IndicatorID & ") " & _
            '          " AND dbo.tblIndicatorTracking.OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
            '          " ORDER BY dbo.luMonths.MonthID "

            'qry = " SELECT        dbo.tblIndicators.Name AS Indicator, dbo.luMonths.Description AS Month, SUM(dbo.tblIndicatorTracking.Target) AS " &
            '    " Target, SUM(dbo.tblIndicatorTracking.Achievement) AS Achievement FROM     dbo.tblIndicatorTracking INNER JOIN " &
            '     "  dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " &
            '     " dbo.luMonths ON dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID " &
            '       " WHERE (dbo.tblIndicatorTracking.Year = " & yYear & ") And (dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & ") " &
            '          " AND dbo.tblIndicatorTracking.OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " &
            '            " GROUP BY dbo.tblIndicators.Name, dbo.luMonths.Description "


            qry = " SELECT     dbo.tblIndicators.Name AS Indicator, dbo.luMonths.Description AS Month, SUM(dbo.tblIndicatorTracking.Target) AS " &
                " Target, SUM(dbo.tblIndicatorTracking.Achievement) AS Achievement FROM     dbo.tblIndicatorTracking INNER JOIN " &
                 "  dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " &
                 " dbo.luMonths ON dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID " &
                   " WHERE (dbo.tblIndicatorTracking.Year = " & yYear & ") And (dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & ") " &
                      " GROUP BY dbo.tblIndicators.Name, dbo.luMonths.Description  , dbo.luMonths.MonthID  ORDER BY dbo.luMonths.MonthID "

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then

                With RadHtmlChart1
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Month"
                    .PlotArea.YAxis.TitleAppearance.Text = "Indicator Value"
                End With
            Else
                BindChartToEmptyString(RadHtmlChart1)
            End If
        Catch ex As Exception
            BindChartToEmptyString(RadHtmlChart1)
        End Try

    End Sub

    Private Sub loadCustomIndicatorTrackingByQuarterDashboard()

        Dim ds As DataSet = New DataSet
        Dim qry As String = ""

        Dim yYear As Long = cboYearTwo.SelectedValue
        Try

            If cboUnitOfMeasurement.SelectedValue = 3 Then

                qry = "SELECT
    SUM(Achievement) AS Achievement,
    IndicatorID,
    Target,
    Quarter,
    Year
FROM
    (
        SELECT
            COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Achievement,
            dbo.tblIndicatorTracking.IndicatorID,
            dbo.tblIndicatorTracking.Target,
            CASE
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 1 AND 3 THEN 'Q1'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 4 AND 6 THEN 'Q2'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 7 AND 9 THEN 'Q3'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 10 AND 12 THEN 'Q4'
            END AS Quarter,
            YEAR(dbo.Appointments.Start) AS Year
        FROM dbo.Appointments
        INNER JOIN dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID
        INNER JOIN dbo.tblIndicatorActivities ON dbo.Appointments.ID = dbo.tblIndicatorActivities.ActivityID
        INNER JOIN dbo.tblIndicatorTracking ON dbo.tblIndicatorActivities.IndicatorID = dbo.tblIndicatorTracking.IndicatorTrackingID
        WHERE YEAR(dbo.Appointments.Start) = " & yYear & " AND dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & "
        GROUP BY
            dbo.tblIndicatorTracking.IndicatorID,
            dbo.tblIndicatorTracking.Target,
            CASE
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 1 AND 3 THEN 'Q1'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 4 AND 6 THEN 'Q2'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 7 AND 9 THEN 'Q3'
                WHEN MONTH(dbo.Appointments.Start) BETWEEN 10 AND 12 THEN 'Q4'
            END,
            YEAR(dbo.Appointments.Start)
    ) AS SubQuery
GROUP BY
    IndicatorID,
    Target,
    Quarter,
    Year;
"
            Else
                qry = "Select        Year, Quarter, SUM(Target) As Target, SUM(Achievement) As Achievement " &
                      " FROM dbo.tblIndicatorTracking WHERE (IndicatorID = " & Val(txtIndicatorID.Text) & ") And (Year = " & yYear & ") " &
                       " And dbo.tblIndicatorTracking.OrganizationID In (Select [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " &
                      " GROUP BY Year, Quarter "
            End If
            'qry = "Select dbo.tblIndicators.Name As Indicator, dbo.luMonths.Description As Month, dbo.tblIndicatorTracking.Target, " & _
            '                  " dbo.tblIndicatorTracking.Achievement FROM            dbo.tblIndicatorTracking INNER JOIN " & _
            '          "  dbo.tblIndicators On dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
            '         "  dbo.luMonths On dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID " & _
            '          " WHERE(dbo.tblIndicatorTracking.Year = " & yYear & ") And (dbo.tblIndicatorTracking.IndicatorID = " & IndicatorID & ") " & _
            '           " And dbo.tblIndicatorTracking.OrganizationID In (Select [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
            '          " ORDER BY dbo.luMonths.MonthID "

            'qry = "Select        Year, Quarter, SUM(Target) As Target, SUM(Achievement) As Achievement " & _
            '      " FROM dbo.tblIndicatorTracking WHERE (IndicatorID = " & Val(txtIndicatorID.Text) & ") And (Year = " & yYear & ") " & _
            '       " And dbo.tblIndicatorTracking.OrganizationID In (Select [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
            '      " GROUP BY Year, Quarter "        




            ds = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then

                With RadHtmlChart2
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Quarter"
                    .PlotArea.YAxis.TitleAppearance.Text = "Cumulative Indicator Value"
                End With
            Else
                BindChartToEmptyString(RadHtmlChart2)
            End If
        Catch ex As Exception
            BindChartToEmptyString(RadHtmlChart2)
        End Try

    End Sub
    Private Sub BindChartToEmptyString(ByVal cChart As RadHtmlChart)
        With cChart
            .DataSource = String.Empty
            .DataBind()
            .PlotArea.XAxis.TitleAppearance.Text = ""
            .PlotArea.YAxis.TitleAppearance.Text = ""
        End With
    End Sub

    Protected Sub cboYearTwo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYearTwo.SelectedIndexChanged

        loadCustomIndicatorDashboard()
        loadCustomIndicatorTrackingByQuarterDashboard()
        loadDistrictIndicatorTracking()
        loadOrganizationIndicatorTracking()

    End Sub

    Private Sub loadYearIndicatorTracking()

        BindChartToEmptyString(RadHtmlChartTrackingByYear)
        'RadHtmlChartTrackingByYear.PlotArea.Series.Clear()
        Dim qry As String
        Try
            If cboUnitOfMeasurement.SelectedValue = 3 Then

                qry = "SELECT         dbo.tblIndicatorTracking.Year, SUM(dbo.tblIndicatorTracking.Target) AS Target, COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Achievement, dbo.tblIndicatorTracking.IndicatorID
FROM            dbo.tblIndicatorActivities INNER JOIN
                         dbo.tblIndicatorTracking ON dbo.tblIndicatorActivities.IndicatorID = dbo.tblIndicatorTracking.IndicatorTrackingID INNER JOIN
                         dbo.Appointments ON dbo.tblIndicatorActivities.ActivityID = dbo.Appointments.ID AND dbo.tblIndicatorTracking.Year = DATEPART(yyyy, dbo.Appointments.Start) INNER JOIN
                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID
WHERE        (dbo.tblIndicatorTracking.IndicatorID =" & Val(txtIndicatorID.Text) & ")
GROUP BY dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.IndicatorID "

            Else
                qry = "SELECT        dbo.tblIndicatorTracking.Year, SUM(Target) AS Target, Sum(Achievement) as Achievement
FROM            dbo.tblIndicatorTracking, IndicatorID
WHERE        (IndicatorID = 46)
group by dbo.tblIndicatorTracking.Year,IndicatorID"
            End If

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then

                With RadHtmlChart4
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Year"
                    .PlotArea.YAxis.TitleAppearance.Text = "Targets and Achievements"
                End With
            Else
                BindChartToEmptyString(RadHtmlChart4)
            End If
        Catch ex As Exception
            BindChartToEmptyString(RadHtmlChart4)
        End Try

        'Dim qry As String = "Select DISTINCT [Year] FROM  dbo.tblIndicatorTracking  WHERE  (dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & " ) "

        'Try

        '    Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        '    If ds.Tables(0).Rows.Count > 0 Then
        '        For ctr = 0 To ds.Tables(0).Rows.Count - 1

        '            loadIndicatorTrackingByYear(Val(txtIndicatorID.Text), txtName.Text, ds.Tables(0).Rows(ctr).Item("OrganizationID"), ds.Tables(0).Rows(ctr).Item("OrganizationName"))

        '        Next
        '    End If
        'Catch ex As Exception

        'End Try

    End Sub
    Private Sub loadIndicatorTrackingByYear(ByVal indicatorId As Long, ByVal indicatorName As String, ByVal OrganizationID As Long, ByVal OrganizationName As String)


    End Sub
    Private Sub loadOrganizationIndicatorTracking()

        BindChartToEmptyString(RadHtmlChart3)
        RadHtmlChart3.PlotArea.Series.Clear()

        Dim qry As String = "Select DISTINCT dbo.tblOrganization.Name As OrganizationName, dbo.tblOrganization.OrganizationID " &
               " FROM  dbo.tblIndicatorTracking INNER JOIN  dbo.tblOrganization On dbo.tblIndicatorTracking.OrganizationID = " &
               " dbo.tblOrganization.OrganizationID  WHERE  (dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & " ) "

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                For ctr = 0 To ds.Tables(0).Rows.Count - 1
                    loadIndicatorTrackingByOrganization(Val(txtIndicatorID.Text), txtName.Text, ds.Tables(0).Rows(ctr).Item("OrganizationID"), ds.Tables(0).Rows(ctr).Item("OrganizationName"))
                Next
            End If

        Catch ex As Exception

        End Try

    End Sub
    Private Sub loadIndicatorTrackingByOrganization(ByVal indicatorId As Long, ByVal indicatorName As String, ByVal OrganizationID As Long, ByVal OrganizationName As String)


        Dim yYear As Long = Val(cboYearTwo.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem


        jan.Y = getIndicatorValueByOrganization(indicatorId, yYear, 1, OrganizationID)
        feb.Y = getIndicatorValueByOrganization(indicatorId, yYear, 2, OrganizationID)
        mar.Y = getIndicatorValueByOrganization(indicatorId, yYear, 3, OrganizationID)
        apr.Y = getIndicatorValueByOrganization(indicatorId, yYear, 4, OrganizationID)
        may.Y = getIndicatorValueByOrganization(indicatorId, yYear, 5, OrganizationID)
        jun.Y = getIndicatorValueByOrganization(indicatorId, yYear, 6, OrganizationID)
        jul.Y = getIndicatorValueByOrganization(indicatorId, yYear, 7, OrganizationID)
        aug.Y = getIndicatorValueByOrganization(indicatorId, yYear, 8, OrganizationID)
        sep.Y = getIndicatorValueByOrganization(indicatorId, yYear, 9, OrganizationID)
        oct.Y = getIndicatorValueByOrganization(indicatorId, yYear, 10, OrganizationID)
        nov.Y = getIndicatorValueByOrganization(indicatorId, yYear, 11, OrganizationID)
        dec.Y = getIndicatorValueByOrganization(indicatorId, yYear, 12, OrganizationID)

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = OrganizationName

        RadHtmlChart3.PlotArea.Series.Add(ls1)

    End Sub
    Private Sub loadDistrictIndicatorTracking()

        BindChartToEmptyString(LineChart)
        LineChart.PlotArea.Series.Clear()

        Dim qry As String = " Select DISTINCT dbo.tblDistricts.DistrictID, dbo.tblDistricts.Name As DistrictName FROM  dbo.tblIndicatorTracking INNER JOIN " &
                            " dbo.tblDistricts On dbo.tblIndicatorTracking.DistrictID = dbo.tblDistricts.DistrictID  " &
                            " WHERE  (dbo.tblIndicatorTracking.IndicatorID = " & Val(txtIndicatorID.Text) & " )   "

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                For ctr = 0 To ds.Tables(0).Rows.Count - 1
                    loadIndicatorTrackingByDistrict(Val(txtIndicatorID.Text), txtName.Text, ds.Tables(0).Rows(ctr).Item("DistrictID"), ds.Tables(0).Rows(ctr).Item("DistrictName"))
                Next
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub loadIndicatorTrackingByDistrict(ByVal indicatorId As Long, ByVal indicatorName As String, ByVal DistrictID As Long, ByVal DistrictName As String)

        Dim yYear As Long = Val(cboYearTwo.Text)
        Dim ls1 As LineSeries = New LineSeries

        Dim jan As CategorySeriesItem = New CategorySeriesItem
        Dim feb As CategorySeriesItem = New CategorySeriesItem
        Dim mar As CategorySeriesItem = New CategorySeriesItem
        Dim apr As CategorySeriesItem = New CategorySeriesItem
        Dim may As CategorySeriesItem = New CategorySeriesItem
        Dim jun As CategorySeriesItem = New CategorySeriesItem
        Dim jul As CategorySeriesItem = New CategorySeriesItem
        Dim aug As CategorySeriesItem = New CategorySeriesItem
        Dim sep As CategorySeriesItem = New CategorySeriesItem
        Dim oct As CategorySeriesItem = New CategorySeriesItem
        Dim nov As CategorySeriesItem = New CategorySeriesItem
        Dim dec As CategorySeriesItem = New CategorySeriesItem


        jan.Y = getIndicatorValue(indicatorId, yYear, 1, DistrictID)
        feb.Y = getIndicatorValue(indicatorId, yYear, 2, DistrictID)
        mar.Y = getIndicatorValue(indicatorId, yYear, 3, DistrictID)
        apr.Y = getIndicatorValue(indicatorId, yYear, 4, DistrictID)
        may.Y = getIndicatorValue(indicatorId, yYear, 5, DistrictID)
        jun.Y = getIndicatorValue(indicatorId, yYear, 6, DistrictID)
        jul.Y = getIndicatorValue(indicatorId, yYear, 7, DistrictID)
        aug.Y = getIndicatorValue(indicatorId, yYear, 8, DistrictID)
        sep.Y = getIndicatorValue(indicatorId, yYear, 9, DistrictID)
        oct.Y = getIndicatorValue(indicatorId, yYear, 10, DistrictID)
        nov.Y = getIndicatorValue(indicatorId, yYear, 11, DistrictID)
        dec.Y = getIndicatorValue(indicatorId, yYear, 12, DistrictID)

        ls1.SeriesItems.Add(jan)
        ls1.SeriesItems.Add(feb)
        ls1.SeriesItems.Add(mar)
        ls1.SeriesItems.Add(apr)
        ls1.SeriesItems.Add(may)
        ls1.SeriesItems.Add(jun)
        ls1.SeriesItems.Add(jul)
        ls1.SeriesItems.Add(aug)
        ls1.SeriesItems.Add(sep)
        ls1.SeriesItems.Add(oct)
        ls1.SeriesItems.Add(nov)
        ls1.SeriesItems.Add(dec)

        ls1.Name = DistrictName

        LineChart.PlotArea.Series.Add(ls1)

    End Sub

    Private Function getIndicatorValue(IndicatorId As Long, yYear As Long, mMonth As Long, DistrictID As Long) As Long

        Dim qry As String = " Select Year, Month, IndicatorID, DistrictID, SUM(Achievement) As Achievement " &
                            " FROM     dbo.tblIndicatorTracking GROUP BY Year, Month, IndicatorID, DistrictID " &
                            " HAVING (Year = " & yYear & ") And (Month = " & mMonth & ") And (IndicatorID = " & IndicatorId & " ) And (DistrictID = " & DistrictID & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("Achievement")
        Else
            Return 0
        End If

    End Function

    Private Function getIndicatorValueByOrganization(IndicatorId As Long, yYear As Long, mMonth As Long, OrganizationID As Long) As Long

        Dim qry As String = " Select Year, Month, IndicatorID, OrganizationID, SUM(Achievement) As Achievement " &
                            " FROM     dbo.tblIndicatorTracking GROUP BY Year, Month, IndicatorID, OrganizationID " &
                            " HAVING (Year = " & yYear & ") And (Month = " & mMonth & ") And (IndicatorID = " & IndicatorId & " ) And (OrganizationID = " & OrganizationID & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("Achievement")
        Else
            Return 0
        End If

    End Function

    Protected Sub cboOutcome_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboOutcome.SelectedIndexChanged
        loadOutcomeOutputs()
    End Sub

    Private Sub loadOutcomeOutputs()

        Dim qry As String = "Select DISTINCT dbo.tblOutputs.OutputID, dbo.tblOutputs.Description  FROM     dbo.tblOutputs INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputs.OutputID = dbo.tblOutcomeOutputs.OutputID
                  WHERE   (dbo.tblOutcomeOutputs.OutcomeID = " & cboOutcome.SelectedValue & " )"

        With cboOutput

            .DataSource = db.ExecuteDataSet(CommandType.Text, qry).Tables(0)
            .DataValueField = "OutputID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

        End With

    End Sub
    Public Function CalculatePercentage(target As Object, achievement As Object) As String
        Dim targetValue As Decimal
        Dim achievementValue As Decimal

        If Decimal.TryParse(target.ToString(), targetValue) AndAlso Decimal.TryParse(achievement.ToString(), achievementValue) Then
            Dim percentage As Decimal = If(targetValue > 0, (achievementValue / targetValue) * 100, 0)
            Return percentage.ToString("F2") & "%"
        End If

        Return ""
    End Function

    Private Sub cmdSaveTracking_Command(sender As Object, e As CommandEventArgs) Handles cmdSaveTracking.Command

    End Sub

    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        Response.Redirect("~/PVIndicatorInventory.aspx?id=" & Request.QueryString("id"))
    End Sub

    Private Sub radIndicatorTargets_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radIndicatorTargets.ItemDataBound
        If TypeOf e.Item Is GridEditableItem AndAlso CType(e.Item, GridEditableItem).IsInEditMode Then
            ' Find the controls within the edit item template
            Dim achievementTextBox As RadNumericTextBox = CType(e.Item.FindControl("achievementTextBox"), RadNumericTextBox)

            ' Get the data item bound to the current row
            Dim dataItem As DataRowView = CType(e.Item.DataItem, DataRowView)

            If dataItem IsNot Nothing Then
                ' Check the value of the "Achievement" field


                ' Conditionally decide whether to show the edit template
                If cboUnitOfMeasurement.SelectedValue = 3 Then ' Replace yourTargetValue with the value you're checking against
                    achievementTextBox.Enabled = False ' Hide the edit template
                Else
                    achievementTextBox.Enabled = True ' Show the edit template
                End If
            End If
        End If

    End Sub
End Class