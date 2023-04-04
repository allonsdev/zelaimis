Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProgrammeDetailsControl
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private ProjectID As Long

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString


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
        If Not Page.IsPostBack Then

            LoadComboBoxes()
            '   If ProjectID > 0 Then LoadProjects(ProjectID)
            loadProjects(1)

        End If
    End Sub

    Private Sub LoadComboBoxes()

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboProjectManager

            .DataSource = objLookup.Lookup("tblStaffMembers", "StaffID", "StaffFullName").Tables(0)
            .DataValueField = "StaffID"
            .DataTextField = "StaffFullName"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            '.SelectedIndex = 0

        End With


    End Sub

    Private Sub loadProjects(ByVal ProjectID As Long)

        Dim qry As String = "SELECT ProgrammeID, ProgrammeName, Acronym, StartDate, EndDate, FinalEvlDate, ProjectManager, FinalGStatement, BenDescription, " & _
                            " TargetedNoOfBeneficiaries, ActualBeneficiaries, Males, Females, StakeholderDescription, IsActive, " & _
                            " CAST(ROUND(ProjectTotalBudget,2,1) AS DECIMAL (9,2)) as ProjectTotalBudget, ProgrammeID FROM dbo.tblProgrammeDetails WHERE (ProgrammeID = 1)"
        ''CAST(ROUND(ProjectTotalBudget,2,1) AS DECIMAL (9,2)) as ProjectTotalBudget
        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                txtProject.Text = .Item("ProgrammeId")
                txtName.Text = .Item("ProgrammeName")
                txtAcronym.Text = .Item("Acronym")
                radStartDate.SelectedDate = .Item("StartDate")
                RadEndDate.SelectedDate = .Item("EndDate")
                radFinalEvlDate.SelectedDate = .Item("FinalEvlDate")
                cboProjectManager.SelectedValue = .Item("ProjectManager")
                txtFinalGStatement.Text = .Item("FinalGStatement")
                txtBenDescription.Text = .Item("BenDescription")
                txtTargetedNoOfBeneficiaries.Text = .Item("TargetedNoOfBeneficiaries")
                txtTargetedNoOfMales.Text = .Item("Males")
                txtTargetedNoOfFemales.Text = .Item("Females")
                txtStakeholderDescription.Text = .Item("StakeholderDescription")
                txtProjectBudget.Text = .Item("ProjectTotalBudget")
            End With

            loadMappedProjects()

        End If


    End Sub


    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        UpdateProgrammeDetails()

        Exit Sub

        If validSave() = False Then Exit Sub

        Dim qry As String = "INSERT [tblProgrammeDetails] ([ProgrammeName],[Acronym],[StartDate], [EndDate],[FinalEvlDate], " & _
                            " [ProjectManager],[FinalGStatement],[BenDescription]," & _
                            " [TargetedNoOfBeneficiaries], [Males],[Females],[StakeholderDescription] ,[ProjectTotalBudget])  VALUES " & _
                            " ('" & txtName.Text & "','" & txtAcronym.Text & "','" & radStartDate.SelectedDate & "','" & RadEndDate.SelectedDate & _
                            "','" & radFinalEvlDate.SelectedDate & "'," & cboProjectManager.SelectedValue & ",'" & txtFinalGStatement.Text & _
                            "','" & txtBenDescription.Text & "'," & Val(txtTargetedNoOfBeneficiaries.Text) & "," & _
                            Val(txtTargetedNoOfMales.Text) & "," & Val(txtTargetedNoOfFemales.Text) & ",'" & _
                             txtStakeholderDescription.Text & "'," & Val(txtProjectBudget.Text) & ")"

        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then

            ShowMessage("Programme Details successfully saved.", MessageTypeEnum.Information)

        Else

            ShowMessage("ERROR! Failed to save Programme Details", MessageTypeEnum.Error)

        End If

    End Sub

    Private Sub UpdateProgrammeDetails()

        If validSave() = False Then Exit Sub

        Dim qry As String = "UPDATE tblProgrammeDetails SET [ProgrammeName] = '" & txtName.Text & "', [Acronym]= '" & txtAcronym.Text & _
                            "', [StartDate] = '" & radStartDate.SelectedDate & "', [EndDate] = '" & RadEndDate.SelectedDate & _
                            "', [FinalEvlDate] = '" & radFinalEvlDate.SelectedDate & "', " & _
                            " [ProjectManager] = " & cboProjectManager.SelectedValue & ",[FinalGStatement] = '" & txtFinalGStatement.Text & _
                            "',[BenDescription] = '" & txtBenDescription.Text & "',[TargetedNoOfBeneficiaries] = " & Val(txtTargetedNoOfBeneficiaries.Text) & _
                            ", [Males] = " & Val(txtTargetedNoOfMales.Text) & ",[Females] = " & Val(txtTargetedNoOfFemales.Text) & _
                            ",[StakeholderDescription] = '" & txtStakeholderDescription.Text & "',[ProjectTotalBudget] = " & Val(txtProjectBudget.Text)


        obj.ConnectionString = con

        If obj.ExecuteNonQRY(qry) = 1 Then

            ShowMessage("Programme Details successfully saved.", MessageTypeEnum.Information)

        Else

            ShowMessage("ERROR! Failed to save Programme Details", MessageTypeEnum.Error)

        End If

    End Sub


    Private Function validSave() As Boolean

        validSave = False

        If txtName.Text = "" Then
            ShowMessage("Please enter the Programme Name. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf radStartDate.IsEmpty = True Then
            ShowMessage("Please the Programme Start Date. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf RadEndDate.IsEmpty = True Then
            ShowMessage("Please enter the Programme End Date. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf cboProjectManager.Text = "" Then
            ShowMessage("Please specify the Programme Manager.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf txtFinalGStatement.Text = "" Then
            ShowMessage("Please enter the Programme Final Goal Statement. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf txtBenDescription.Text = "" Then
            ShowMessage("Please enter the Beneficiary Description Name. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf txtTargetedNoOfBeneficiaries.Text = "" Then
            ShowMessage("Please specify the Targeted Number of Beneficiaries. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        ElseIf txtStakeholderDescription.Text = "" Then
            ShowMessage("Please enter the stakeholder description. It cannot be empty.", MessageTypeEnum.Error)
            validSave = True
            Exit Function
        End If

        Return True

    End Function


    Private Sub loadLocations()

        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
               
                qry = " SELECT  dbo.luCountries.CountryID, dbo.luCountries.CountryName AS Country FROM   dbo.luCountries INNER JOIN " & _
                      " dbo.tblProjects ON dbo.luCountries.CountryID = dbo.tblProjects.CountryId  WHERE   (dbo.tblProjects.ProgrammeId = " & Val(txtProject.Text) & ") "

            Case "Province"
                qry = "SELECT TOP (100) PERCENT dbo.luCountries.CountryName AS Country, dbo.tblProvinces.Name AS Province " & _
                        " FROM  dbo.luCountries INNER JOIN  dbo.tblProjects ON dbo.luCountries.CountryID = dbo.tblProjects.CountryId INNER JOIN " & _
                        " dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
                        " dbo.tblCountryProjectProvinces ON dbo.tblProvinces.ProvinceID = dbo.tblCountryProjectProvinces.ProvinceId AND " & _
                        " dbo.tblProjects.Project = dbo.tblCountryProjectProvinces.countryProjectId  WHERE(dbo.tblProjects.ProgrammeId = " & Val(txtProject.Text) & ") " & _
                        " ORDER BY Country, Province "

            Case "District"

                qry = "SELECT  dbo.luCountries.CountryName AS Country, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District " & _
                       " FROM    dbo.luCountries INNER JOIN  dbo.tblProjects ON dbo.luCountries.CountryID = dbo.tblProjects.CountryId INNER JOIN " & _
                       "  dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
                       "  dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID INNER JOIN " & _
                       "  dbo.tblCountryProjectDistricts ON dbo.tblDistricts.DistrictID = dbo.tblCountryProjectDistricts.DistrictId AND " & _
                       " dbo.tblProjects.Project = dbo.tblCountryProjectDistricts.countryProjectId WHERE(dbo.tblProjects.ProgrammeId =" & Val(txtProject.Text) & ")  " & _
                       " ORDER BY Country, Province, District "

        End Select

        Try
            If qry <> "" Then
                obj.ConnectionString = con
                Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                radGeoCoverage.DataSource = ds
                radGeoCoverage.DataBind()

                For Each gridRow As GridDataItem In radGeoCoverage.Items
                    gridRow.Selected = True
                Next

            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub loadGeographicalCoverage()

        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                loadCoveredProjectCountriess()
            Case "Province"
                loadCoveredProjectProvinces()
            Case "District"
                loadCoveredProjectDistricts()
        End Select
    End Sub

    Private Sub loadCoveredProjectCountriess()

        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con

            sqlQry = " SELECT   dbo.tblCountryProjectCountries.*  FROM dbo.tblCountryProjectCountries " & _
                      " WHERE(countryProjectId = " & Val(txtProject.Text) & ") And (CountryId = " & gridRow("CountryId").Text & ") "

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next

    End Sub


    Private Sub loadCoveredProjectDistricts()

        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con

            sqlQry = "SELECT dbo.tblCountryProjectDistricts.* FROM dbo.tblCountryProjectDistricts WHERE " & _
                     " (countryProjectId = " & Val(txtProject.Text) & ") AND (DistrictId = " & gridRow("DistrictId").Text & ") "

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next

    End Sub

    Private Sub loadCoveredProjectProvinces()

        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con

            sqlQry = " SELECT dbo.tblCountryProjectProvinces.* FROM dbo.tblCountryProjectProvinces " &
                     " WHERE (countryProjectId = " & Val(txtProject.Text) & ") And (ProvinceId = " & gridRow("ProvinceId").Text & ") "

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If

        Next

    End Sub

    Protected Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged
        loadLocations()
    End Sub

    Private Sub loadMappedProjects()

        Dim qry As String = "SELECT  dbo.tblProjects.Name AS ProjectName, dbo.luCountries.CountryName AS Country, CONVERT(VARCHAR(10), dbo.tblProjects.StartDate, 10) AS StartDate, " & _
                            " CONVERT(VARCHAR(10), dbo.tblProjects.EndDate, 10) AS EndDate, dbo.tblStaffMembers.StaffFullName AS ProjectManager, " & _
                            " dbo.tblProjects.TargetedNoOfBeneficiaries, dbo.tblProjects.Males AS [Males/Boys], dbo.tblProjects.Females AS " & _
                            " [Females/Girls], CAST(ROUND(dbo.tblProjects.TotalProjectBudget,2,1) AS DECIMAL (9,2)) as ProjectTotalBudget, CAST(ROUND(dbo.tblProjects.TotalBudgetReceived,2,1) AS DECIMAL (9,2)) as TotalBudgetReceived, " & _
                            " CAST(ROUND(dbo.tblProjects.TotalBudgetSpent,2,1) AS DECIMAL (9,2)) as TotalBudgetSpent   FROM   dbo.tblProjects INNER JOIN dbo.luCountries ON dbo.tblProjects.CountryId " & _
                            " = dbo.luCountries.CountryID INNER JOIN dbo.tblStaffMembers ON dbo.tblProjects.ProjectManager = dbo.tblStaffMembers.StaffID " & _
                            " WHERE dbo.tblProjects.ProgrammeId = " & Val(txtProject.Text)

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        radProjectListing.DataSource = ds
        radProjectListing.DataBind()

    End Sub


End Class