Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectsControl
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private ProjectID As Long

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Private objCustomFields As New BusinessLogic.CustomFields.CustomFieldsManager("ConnectionString", CookiesWrapper.thisUserID)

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

    Private Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init

        If Not IsNothing(Request.QueryString("id")) Then

            ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))
            '  phCustomFields.Controls.Add(objCustomFields.LoadCustomFieldsPanel(Page, ProjectID, "P", My.Settings.DisplayDateFormat))

        End If

    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load

        If Not Page.IsPostBack Then

            LoadComboBoxes()

            If ProjectID > 0 Then LoadProjects(ProjectID)

        End If

    End Sub

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Not SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddOrEditProjects) Then

            ShowMessage("You are not authorised to Add/Edit Project details!", MessageTypeEnum.Error)

        Else
            If validSave() = False Then Exit Sub

            Save()

        End If

    End Sub

    Private Sub InsertCountryProjectAccess()

        Try

            Dim sql As String = "INSERT tblStaffMemberProjects (UserId,projectId ) VALUES ('" & CookiesWrapper.thisUserID & "'," & Val(txtProject.Text) & ")"

            db.ExecuteNonQuery(CommandType.Text, sql)

            sql = "INSERT tblStaffMemberCountries (UserId,CountryId ) VALUES ('" & CookiesWrapper.thisUserID & "'," & cboCountry.SelectedValue & ")"

            db.ExecuteNonQuery(CommandType.Text, sql)

            sql = "DELETE FROM tblCountryProjectCountries WHERE CountryId = " & cboCountry.SelectedValue & " AND  countryProjectId = " & Val(txtProject.Text)

            db.ExecuteNonQuery(CommandType.Text, sql)

            sql = "INSERT tblCountryProjectCountries (CountryId,countryProjectId)  VALUES (" & cboCountry.SelectedValue & "," & Val(txtProject.Text) & ") "

            db.ExecuteNonQuery(CommandType.Text, sql)

        Catch ex As Exception

        End Try

    End Sub

    Public Function validSave() As Boolean

        If txtName.Text = "" Then
            ShowMessage("Please enter the Project Name, it cannot be empty.", MessageTypeEnum.Error)
            Return False

        ElseIf cboProjectManager.Text = "" Then
            ShowMessage("Please Select the Project Manager, it field cannot be empty.", MessageTypeEnum.Error)
            Return False
        ElseIf radStartDate.IsEmpty Then
            ShowMessage("Please Select the Project start Date, it cannot be empty.", MessageTypeEnum.Error)
            Return False
        ElseIf RadEndDate.IsEmpty Then
            ShowMessage("Please Select the Project start Date, it cannot be empty.", MessageTypeEnum.Error)
            Return False

        ElseIf cboActiveStatus.Text = "" Then
            ShowMessage("Please specify the Project Active Status, it cannot be empty.", MessageTypeEnum.Error)
            Return False
        End If

        'cboActiveStatus

        If Val(txtProject.Text) = 0 Then
            If ProjectExists(txtName.Text, Val(cboCountry.SelectedValue)) = True Then
                Return False
            End If
        End If

        Return True

    End Function


    Public Function ProjectExists(ByVal projectName As String, ByVal countryId As Long) As Boolean

        Try
            Dim qry As String = "Select * FROM tblProjects WHERE [Name] = '" & projectName & "' AND CountryID  = " & countryId

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                ShowMessage("Project already exists!", MessageTypeEnum.Error)
                ProjectExists = True
            Else
                ProjectExists = False
            End If
        Catch ex As Exception
            ShowMessage("Failed to check if Project already exists.", MessageTypeEnum.Error)
            ProjectExists = True
        End Try

    End Function
    Private Sub LoadComboBoxes()

        On Error Resume Next

        Dim objLookup As New BusinessLogic.CommonFunctions
        Dim qry As String = ""

        With cboStrategicObjective

            .DataSource = objLookup.Lookup("tblStrategicObjectives", "StrategicObjectiveID", "Code").Tables(0)
            .DataValueField = "StrategicObjectiveID"
            .DataTextField = "Code"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

        With cboKeyChangePromise

            .DataSource = objLookup.Lookup("tblKeyChangePromises", "KeyChangePromiseID", "KeyChangePromiseNo").Tables(0)
            .DataValueField = "KeyChangePromiseID"
            .DataTextField = "KeyChangePromiseNo"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

        End With

        With cboProjectManager

            .DataSource = objLookup.Lookup("tblStaffMembers", "StaffID", "StaffFullName").Tables(0)
            .DataValueField = "StaffID"
            .DataTextField = "StaffFullName"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

        End With

        qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries "
        With cboCountry
            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "CountryID"
            .DataTextField = "Name"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedValue = 254

        End With

        With cboGlobalProject
            qry = " SELECT [ProgrammeID], [ProgrammeName] FROM [dbo].[tblProgrammeDetails] "

            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "ProgrammeID"
            .DataTextField = "ProgrammeName"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedValue = 1

        End With

        With cboActiveStatus
            qry = " SELECT ProjectActiveStatusID, [Description] FROM luProjectActiveStatus "

            obj.ConnectionString = con

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            .DataSource = ds
            .DataValueField = "ProjectActiveStatusID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Private Sub ClearSelection()

        cboKeyChangePromise.ClearSelection()
        cboProjectManager.ClearSelection()
        cboStrategicObjective.ClearSelection()

    End Sub

    Public Function LoadProjects(ByVal Project As Long) As Boolean

        If Val(Project) = 0 Then
            Return False
        End If

        Try

            Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            ClearSelection()

            With objProjects

                If .Retrieve(Project) Then
                    cboCountry.SelectedValue = 254
                    txtProject.Text = .Project
                    txtProjectCode.Text = .ProjectCode
                    If Not IsNothing(cboKeyChangePromise.Items.FindByValue(.KeyChangePromiseID)) Then cboKeyChangePromise.SelectedValue = .KeyChangePromiseID
                    If Not IsNothing(cboProjectManager.Items.FindByValue(.ProjectManager)) Then cboProjectManager.SelectedValue = .ProjectManager

                    If Not IsNothing(cboGlobalProject.Items.FindByValue(.ProgrammeId)) Then cboGlobalProject.SelectedValue = .ProgrammeId

                    txtTargetedNoOfBeneficiaries.Text = .TargetedNoOfBeneficiaries
                    txtActualBeneficiaries.Text = .ActualBeneficiaries
                    radStartDate.SelectedDate = .StartDate
                    radFinalEvlDate.SelectedDate = .FinalEvlDate
                    RadEndDate.SelectedDate = .EndDate
                    txtProjectBudget.Text = .ProjectBudget
                    txtName.Text = .Name
                    If Not IsNothing(cboStrategicObjective.Items.FindByValue(.StrategicObjectiveID)) Then cboStrategicObjective.SelectedValue = .StrategicObjectiveID
                    txtAcronym.Text = .Acronym
                    txtFinalGStatement.Text = .FinalGStatement
                    txtBenDescription.Text = .BenDescription
                    txtStakeholderDescription.Text = .StakeholderDescription

                    txtBoys.Text = .Boys
                    txtGirls.Text = .Girls

                    txtProjectBudget.Text = .ProjectBudget
                    txtTotalReceived.Text = .TotalBudgetReceived
                    txtTotalSpent.Text = .TotalBudgetSpent

                    txtBalance.Text = Val(txtTotalReceived.Text) - Val(txtTotalSpent.Text)

                    txtMen.Text = .Men
                    txtWomen.Text = .Women
                    If Not IsNothing(cboActiveStatus.Items.FindByValue(.ProjectActiveStatusID)) Then cboActiveStatus.SelectedValue = .ProjectActiveStatusID

                    ShowMessage("Project loaded successfully...", MessageTypeEnum.Information)

                    '  cmdSaveGeoCoverage.Enabled = True

                    Return True

                Else

                    ShowMessage("Failed to load Projects: & .ErrorMessage", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)

            Return False

        End Try

    End Function

    Public Function Save() As Boolean

        Try

            Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objProjects

                .Project = IIf(txtProject.Text = "", 0, txtProject.Text)
                .ProjectCode = txtProjectCode.Text
                txtAcronym.Text = txtProject.Text
                ' If cboKeyChangePromise.SelectedIndex > -1 Then .KeyChangePromiseID = cboKeyChangePromise.SelectedValue
                .CountryId = 254

                If cboKeyChangePromise.SelectedIndex > -1 Then .KeyChangePromiseID = 2
                If cboProjectManager.SelectedIndex > -1 Then .ProjectManager = cboProjectManager.SelectedValue
                .TargetedNoOfBeneficiaries = IIf(IsNumeric(txtTargetedNoOfBeneficiaries.Text), txtTargetedNoOfBeneficiaries.Text, 0)
                .ActualBeneficiaries = IIf(IsNumeric(txtActualBeneficiaries.Text), txtActualBeneficiaries.Text, 0)
                .StartDate = radStartDate.SelectedDate?.ToString("yyyy-MM-dd")
                .FinalEvlDate = RadEndDate.SelectedDate?.ToString("yyyy-MM-dd")
                .EndDate = RadEndDate.SelectedDate?.ToString("yyyy-MM-dd")

                .ProjectBudget = IIf(IsNumeric(txtProjectBudget.Text), txtProjectBudget.Text, 0)
                .Name = txtName.Text
                If cboStrategicObjective.SelectedIndex > -1 Then .StrategicObjectiveID = Val(cboStrategicObjective.SelectedValue)
                .Acronym = txtAcronym.Text
                .FinalGStatement = txtFinalGStatement.Text
                .BenDescription = txtBenDescription.Text
                .StakeholderDescription = txtStakeholderDescription.Text


                .ProgrammeId = 1
                .CountryId = 254

                ' If cboGlobalProject.SelectedIndex > -1 Then .ProgrammeId = cboGlobalProject.SelectedValue
                '  If cboCountry.SelectedIndex > -1 Then .CountryId = cboCountry.SelectedValue

                .Boys = txtBoys.Text
                .Girls = txtGirls.Text

                .TotalProjectBudget = Val(txtProjectBudget.Text)
                .TotalBudgetReceived = Val(txtTotalReceived.Text)
                .TotalBudgetSpent = Val(txtTotalSpent.Text)

                .Men = txtMen.Text
                .Women = txtWomen.Text
                .ProjectActiveStatusID = cboActiveStatus.SelectedValue


                If .Save Then

                    '  cmdSaveGeoCoverage.Enabled = True

                    Dim NumberOfNewFields As Integer = UpdateCustomFieldTemplates(.Project)

                    If (phCustomFields.Controls.Count > 0) Then
                        objCustomFields.SaveCustomFields(DirectCast(phCustomFields.Controls(0), RadPanelBar), .Project, "P")
                    End If

                    If Not IsNumeric(txtProject.Text) OrElse Trim(txtProject.Text) = 0 Then txtProject.Text = .Project

                    ShowMessage("Projects saved successfully...", MessageTypeEnum.Information)

                    InsertCountryProjectAccess()

                    Return True

                Else

                    ShowMessage("Error saving data", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function


    Public Function UpdateCustomFieldTemplates(ByVal ProjectID As Long) As Integer

        'Creating a project: 
        '   - Now we know the type, and/or the status, so we need to 
        '     load the relevant custom fields
        'Updating a project: 
        '   - We check if the type/status has changed, and if so, we 
        '     need to load the relevant custom fields for this new 
        '     project type/status.

        Dim NewStatusTemplates As Long = 0, NewTypeTemplates As Long = 0

        If ProjectID > 0 Then

            Dim objCustomFields As New BusinessLogic.CustomFields.CustomFieldsManager("ConnectionString", CookiesWrapper.thisUserID)

            objCustomFields.UpdateObjectWithStatusTemplates(ProjectID, "P", ProjectID, BusinessLogic.CustomFields.AutomatorTypes.Project, RowsAffected:=NewStatusTemplates)

        End If

        Return NewStatusTemplates + NewTypeTemplates

    End Function

    Public Sub Clear()

        txtProject.Text = 0
        txtProjectCode.Text = 0
        txtTargetedNoOfBeneficiaries.Text = 0
        txtActualBeneficiaries.Text = 0
        radStartDate.SelectedDate = ""
        radFinalEvlDate.SelectedDate = ""
        RadEndDate.SelectedDate = ""
        txtProjectBudget.Text = 0.0
        txtName.Text = ""
        cboKeyChangePromise.SelectedValue = 0
        txtAcronym.Text = ""
        txtFinalGStatement.Text = ""
        txtBenDescription.Text = ""
        txtStakeholderDescription.Text = ""
        cboProjectManager.SelectedValue = 0
        cboStrategicObjective.SelectedValue = 0

        txtBoys.Text = ""
        txtGirls.Text = ""
        txtMen.Text = ""
        txtWomen.Text = ""

    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

        Response.Redirect("~/Projects.aspx")

    End Sub

    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click

        Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If IsNumeric(txtProject.Text) Then

            With objProjects
                .Project = txtProject.Text
                If .Delete() Then
                    Clear()
                    ShowMessage("Project deleted successfully...", MessageTypeEnum.Information)
                End If
            End With
        End If

    End Sub

End Class
