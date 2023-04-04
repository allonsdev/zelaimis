Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality

Public Class CoreIndicatorDetailsControl
    Inherits System.Web.UI.UserControl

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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            InitializeComponents()


            If Not IsNothing(Request.QueryString("Inid")) Then
                Dim indId As String = Request.QueryString("Inid")
                Dim innnn As String = objUrlEncoder.Decrypt(Request.QueryString("Inid"))
                Dim x As Boolean = LoadIndiactor(objUrlEncoder.Decrypt(Request.QueryString("Inid")))

                txtIndicatorID.Text = innnn

                LoadTrackingGrid()
                pnlIndicatorTracking.Visible = True

                'loadCustomIndicatorDashboard()
                loadCoreIndicatorTrackingByQuarterDashboard()

            End If
        End If

    End Sub

    Private Sub loadCoreIndicatorTrackingByQuarterDashboard()

        Dim ds As DataSet = New DataSet
        Dim qry As String = ""

        Dim yYear As Long = cboYearTwo.SelectedValue

        Try

            qry = "SELECT  Year, Quarter, SUM(Target) AS Target, SUM(Achievement) AS Achievement " & _
                  " FROM dbo.tblIndicatorTracking WHERE (IndicatorID = " & Val(txtIndicatorID.Text) & ") AND (Year = " & yYear & ") " & _
                   " AND dbo.tblIndicatorTracking.OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
                  " GROUP BY Year, Quarter "

            qry = "SELECT Year, Quarter, SUM(Target) AS Target, SUM(Achievement) AS Achievement, SUM(Achievement) / SUM(Target) * 100 AS [%Achievement] " & _
                  " FROM dbo.tblCoreIndicatorTracking  WHERE (IndicatorID = " & Val(txtIndicatorID.Text) & ") AND (Year = " & yYear & ")  GROUP BY Year, Quarter "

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
    Private Sub LoadTrackingGrid()

        If IsNothing(IndicatorID) Or IndicatorID = 0 Then
            IndicatorID = objUrlEncoder.Decrypt(Request.QueryString("Inid"))
        End If

        'Dim sql As String = "SELECT I.*, O.Name as Organization FROM tblIndicatorTracking I left outer join tblOrganization O on I.OrganizationID = O.OrganizationID "
        'sql &= " WHERE IndicatorID = " & IndicatorID

        'Dim sql As String = "SELECT   I.IndicatorTrackingID, I.IndicatorID, I.Year, I.Month, CAST(ROUND(I.Target,2,1) AS DECIMAL (9,2)) AS Target, " & _
        '        " CAST(ROUND(I.Achievement,2,1) AS DECIMAL (9,2)) as Achievement, I.Comments, I.OrganizationID, O.Name AS Organization " & _
        '        " FROM            dbo.tblIndicatorTracking AS I LEFT OUTER JOIN dbo.tblOrganization AS O ON I.OrganizationID = O.OrganizationID " & _
        '       "  WHERE IndicatorID = " & IndicatorID

        'sql = "SELECT I.Quarter, I.IndicatorTrackingID, I.IndicatorID, dbo.luCountries.CountryName, I.Year, I.Month, CAST(ROUND(I.Target, 2, 1) AS " & _
        '    " DECIMAL(9, 2)) AS Target, CAST(ROUND(I.Achievement, 2, 1) AS DECIMAL(9, 2)) AS Achievement, I.Comments, " & _
        '    " I.OrganizationID, O.Name AS Organization FROM  dbo.tblIndicatorTracking AS I LEFT OUTER JOIN " & _
        '    " dbo.luCountries ON I.Country = dbo.luCountries.CountryID LEFT OUTER JOIN dbo.tblOrganization AS O ON I.OrganizationID = O.OrganizationID " & _
        ' "  WHERE IndicatorID = " & IndicatorID & "  AND I.OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        Dim sql As String = "SELECT T.IndicatorTrackingID, C.CountryName AS Country, O.Name AS Organization, P.Name AS Project, T.Year, T.Quarter, T.Month, " & _
              " CAST(ROUND(T.Target,2,1) AS DECIMAL (9,2)) AS Target, CAST(ROUND(T.Achievement,2,1) AS DECIMAL (9,2)) as Achievement,CAST(ROUND((T.Achievement/T.Target)*100,2,1) AS DECIMAL(9,1)) AS [%Achievement], T.Comments FROM   dbo.luCountries AS C INNER JOIN dbo.tblCoreIndicatorTracking AS T ON " & _
              " C.CountryID = T.Country INNER JOIN  dbo.tblProjects AS P ON T.ProjectID = P.Project INNER JOIN " & _
              " dbo.tblOrganization AS O ON T.OrganizationID = O.OrganizationID  WHERE  (T.IndicatorID = " & IndicatorID & ") ORDER BY T.Year, T.Month, T.Quarter"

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
        ' LoadCombo(cboDistrict, "tblDistricts", "Name", "DistrictID")
        LoadCombo(cboCategory, "luIndicatorCategory", "Description", "IndicatorCategoryID")
        ' LoadCombo(cboCountry, "luCountries", "CountryName", "CountryID")


        For ctr = 2017 To 2020
            cboYear.Items.Add(ctr)
            cboYearTwo.Items.Add(ctr)
        Next


        Dim Sql As String = "SELECT Description, MonthID FROM luMonths ORDER BY MonthID ASC"
        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, Sql)

        With cboMonth
            .DataSource = ds
            .DataTextField = "Description"
            .DataValueField = "MonthID"
            .DataBind()
        End With


        Dim qry As String = "SELECT  Name,OrganizationID FROM tblOrganization  WHERE OrganizationID IN (SELECT [OrganizationID] FROM [dbo].[tblStaffMemberOrganizations] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboOrganization

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            .DataSource = ds
            .DataValueField = "OrganizationID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

        With cboCountry

            ds = db.ExecuteDataSet(CommandType.Text, qry)

            .DataSource = ds
            .DataValueField = "CountryID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            ' .SelectedIndex = 0

        End With

    End Sub

    Public Sub LoadCombo(ByVal cboCombo As DropDownList, ByVal Table As String, ByVal TextField As String, ByVal ValueField As String)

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
            ' saveBooleanIndicator()
        Else
            Save()
        End If


    End Sub

    Public Function Save() As Boolean

        Try
            Dim objIndiactor As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objIndiactor

                .IndicatorID = IIf(IsNumeric(txtIndicatorID.Text), txtIndicatorID.Text, 0)
                If cboIndicatorType.SelectedIndex > -1 Then .IndicatorType = cboIndicatorType.SelectedValue
                'If cboOutput.SelectedIndex > -1 AndAlso cboOutput.Enabled Then .OutputID = cboOutput.SelectedValue
                'If cboOutcome.SelectedIndex > -1 AndAlso cboOutcome.Enabled Then .OutcomeID = cboOutcome.SelectedValue
                'If cboActivity.SelectedIndex > -1 AndAlso cboActivity.Enabled Then .ActivityID = cboActivity.SelectedValue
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

                If .SaveCoreIndicator Then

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


    Public Function LoadIndiactor(ByVal IndicatorID As Long) As Boolean

        Try

            Dim objIndiactor As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objIndiactor

                If .RetrieveCoreIndicator(IndicatorID) Then

                    txtIndicatorID.Text = .IndicatorID

                    If Not IsNothing(cboIndicatorType.Items.FindByValue(.IndicatorType)) Then cboIndicatorType.SelectedValue = .IndicatorType

                    'If Not IsNothing(cboProject.Items.FindByValue(.ProjectID)) Then cboProject.SelectedValue = .ProjectID

                    'loadProjectObjectives()

                    'If Not IsNothing(cboObjective.Items.FindByValue(.ObjectiveID)) Then cboObjective.SelectedValue = .ObjectiveID

                    'If Not IsNothing(cboCategory.Items.FindByValue(.CategoryID)) Then cboCategory.SelectedValue = .CategoryID

                    'Select Case cboIndicatorType.SelectedValue
                    '    Case 1
                    '        'outcome
                    '        loadObjectiveOutcomes()
                    '        If Not IsNothing(cboOutcome.Items.FindByValue(.OutcomeID)) Then cboOutcome.SelectedValue = .OutcomeID
                    '    Case 2
                    '        'activity
                    '        loadObjectiveOutputs()
                    '        If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                    '        loadOutputActivities()
                    '        If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID
                    '    Case 3
                    '        'output
                    '        loadObjectiveOutputs()
                    '        If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                    '    Case 4
                    '        'impact
                    '    Case 1004
                    '        'process
                    'End Select

                    'If Not IsNothing(cboOutput.Items.FindByValue(.OutputID)) Then cboOutput.SelectedValue = .OutputID
                    ''   If Not IsNothing(cboOutcome.Items.FindByValue(.OutcomeID)) Then cboOutcome.SelectedValue = .OutcomeID
                    ''If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID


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

                    ' CheckIndicatorType(cboIndicatorType)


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

    Protected Sub cmdSaveTracking_Click(sender As Object, e As EventArgs) Handles cmdSaveTracking.Click
        If cboOrganization.Text = "" Then
            ShowMessage("Please select the Organization. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboCountry.Text = "" Then
            ShowMessage("Please select the Organization. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboProject.Text = "" Then
            ShowMessage("Please select the Project. It cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboYear.Text = "" Then
            ShowMessage("Please select the Year. It cannot be empty.", MessageTypeEnum.Error)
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
                .Month = cboMonth.SelectedValue
                .Target = IIf(IsNumeric(txtTarget.Text), txtTarget.Text, 0)
                .Quarter = cboQuarter.SelectedValue
                .ProjectID = cboProject.SelectedValue

                If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue
                If cboCountry.SelectedIndex > -1 Then .CountryID = cboCountry.SelectedValue
                ' If cboDistrict.SelectedIndex > -1 Then .DistrictID = cboDistrict.SelectedValue

                Dim qry As String = "DELETE FROM [dbo].[tblCoreIndicatorTracking] WHERE [IndicatorID]=" & .IndicatorID & "   AND ProjectID = " & .ProjectID & " AND [Year]=" & .Year & " AND " & _
                    " [Month]=" & .Month & " AND [OrganizationID]=" & .OrganizationID & " AND [Country]=" & .CountryID & " AND [Quarter]='" & .Quarter & "'"

                db.ExecuteNonQuery(CommandType.Text, qry)

                If .SaveCoreIndicatorTracking(0) Then

                    IndicatorID = .IndicatorID

                    LoadTrackingGrid()

                    'loadCustomIndicatorDashboard()
                    loadCoreIndicatorTrackingByQuarterDashboard()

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



    Protected Sub radIndicatorTargets_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radIndicatorTargets.NeedDataSource
        radIndicatorTargets.DataSource = DirectCast(ViewState("Tracking"), DataTable)
    End Sub

    Protected Sub cboYearTwo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYearTwo.SelectedIndexChanged
        loadCoreIndicatorTrackingByQuarterDashboard()
    End Sub

    Private Sub radIndicatorTargets_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radIndicatorTargets.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            '    If e.CommandName = "View" Then

            '        Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            '        Dim item As GridDataItem = radIndicatorTargets.Items(index)

            '        Dim IndicatorTrackingID As Long = Server.HtmlDecode(item("IndicatorTrackingID").Text)

            '        Response.Redirect("~/IndicatorSegregatedTracking.aspx?IndST=" & objUrlEncoder.Encrypt(IndicatorTrackingID) & "&Prj=" & objUrlEncoder.Encrypt(cboProject.SelectedValue))
            '        '  Response.Redirect("~/Webform2.aspx?IndST=" & objUrlEncoder.Encrypt(IndicatorTrackingID) & "&Prj=" & objUrlEncoder.Encrypt(cboProject.SelectedValue))

            '    End If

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

        Dim AchievementText As RadNumericTextBox = DirectCast(editedItem.FindControl("achieveNum"), RadNumericTextBox)
        Dim CommentsText As RadTextBox = DirectCast(editedItem.FindControl("commentsTextBox"), RadTextBox)

        Try

            Dim objTracking As New Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objTracking

                .Achievement = AchievementText.Text
                .Comment = CommentsText.Text

                .SaveCoreIndicatorTracking(editedItem.OwnerTableView.DataKeyValues(e.Item.ItemIndex)("IndicatorTrackingID"))

                ' loadCustomIndicatorDashboard()
                ' loadCustomIndicatorTrackingByQuarterDashboard()
                loadCoreIndicatorTrackingByQuarterDashboard()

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
End Class