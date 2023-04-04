Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class CountryLevelProjectDetailsControl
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

        If Not IsPostBack Then


            Dim objLookup As New BusinessLogic.CommonFunctions
            Dim qry As String = ""

            With cboProjectManager

                .DataSource = objLookup.Lookup("tblStaffMembers", "StaffID", "StaffFullName").Tables(0)
                .DataValueField = "StaffID"
                .DataTextField = "StaffFullName"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '.SelectedIndex = 0
            End With

            qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"
            With cboCountry
                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "CountryID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboGlobalProject
                qry = "SELECT Project, Name FROM dbo.tblProjects WHERE  (Project IN  (SELECT  projectId FROM dbo.tblStaffMemberProjects " & _
                       " WHERE  (UserId = " & CookiesWrapper.thisUserID & "))) "

                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("CPrjID")) Then

                ProjectID = objUrlEncoder.Decrypt(Request.QueryString("CPrjID"))

                txtCountryProjectId.Text = ProjectID

                'qry = "SELECT  CountryID , [CountryName] AS Name FROM luCountries WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"
                'With cboCountry
                '    obj.ConnectionString = con
                '    Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                '    .DataSource = ds
                '    .DataValueField = "CountryID"
                '    .DataTextField = "Name"
                '    .DataBind()
                '    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                '    .SelectedIndex = 0
                'End With

                loadProjectDetails(ProjectID)

            End If
        End If
    End Sub
    Private Sub loadGeographicalCoverage()
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"

            Case "Province"
                loadCoveredProjectProvinces()
            Case "District"
                loadCoveredProjectDistricts()
            Case "Ward"

            Case "Village"

        End Select
    End Sub
    Private Sub loadLocations(ByVal locationType As String)
      
        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                qry = "SELECT CountryID, CountryName FROM dbo.luCountries ORDER BY CountryName "
            Case "Province"
                qry = "SELECT  dbo.luCountries.CountryID, dbo.luCountries.CountryName, dbo.tblProvinces.ProvinceID, " & _
               " dbo.tblProvinces.Name FROM   dbo.luCountries INNER JOIN  dbo.tblProvinces ON dbo.luCountries.CountryID = " & _
               " dbo.tblProvinces.CountryID "
                ' WHERE luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")" & _
                '" ORDER BY dbo.luCountries.CountryName, dbo.tblProvinces.Name"
            Case "District"

                Dim partCriteria As String = "SELECT dbo.tblDistricts.DistrictID FROM   dbo.tblCountryProjectProvinces INNER JOIN " & _
                      "   dbo.tblDistricts ON dbo.tblCountryProjectProvinces.ProvinceId = dbo.tblDistricts.ProvinceID INNER JOIN " & _
                      "   dbo.tblProvinces ON dbo.tblCountryProjectProvinces.ProvinceId = dbo.tblProvinces.ProvinceID " & _
                      "   WHERE dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

                qry = "SELECT  TOP (100) PERCENT dbo.luCountries.CountryID, dbo.luCountries.CountryName, " & _
               " dbo.tblProvinces.ProvinceID, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.DistrictID, " & _
               " dbo.tblDistricts.Name AS District FROM            dbo.luCountries INNER JOIN " & _
               " dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
               " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID "
                '  '" WHERE dbo.tblDistricts.DistrictID IN (" & partCriteria & ") " & _
                '" ORDER BY dbo.luCountries.CountryName, Province, District "


            Case "Ward"

            Case "Village"

        End Select
        Try
            If qry <> "" Then
                obj.ConnectionString = con
                Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                radGeoCoverage.DataSource = ds
                radGeoCoverage.DataBind()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click


        If cboGlobalProject.Text = "" Then
            ShowMessage("Invalid Global Project", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboCountry.Text = "" Then
            ShowMessage("Please specify the Country, it cannot be null.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtNameProject.Text = "" Then
            ShowMessage("Please specify the Country Project Name, it cannot be null.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim sql As String = "INSERT  tblCoutryProjectDetails ( " & _
        " globalProjectId , " & _
        " countryId, " & _
        " countryProjectName,  " & _
        " projectCode," & _
        " projectAcronym, " & _
        " projectManagerId, " & _
        " startDate, " & _
        " endDate, " & _
        " totalBudget, " & _
        " totalReceived, " & _
        " totalSpent, " & _
        " beneficiaryDescription, " & _
        " stakeholderDescription, " & _
        " totalNoOfTargetedDirectBens, " & _
        " NoOfMaleBeneficiaries, " & _
        " NoOfFemaleBeneficiaries, " & _
        " finalGoalStatement ) " & _
        "VALUES(" & _
        cboGlobalProject.SelectedValue & ", " & _
        cboCountry.SelectedValue & ", '" & _
        txtNameProject.Text & "', '" & _
        txtProjectCode.Text & "', '" & _
        txtAcronym.Text & "', " & _
        cboProjectManager.SelectedValue & ", '" & _
        radStartDate.SelectedDate & "' , '" & _
        RadEndDate.SelectedDate & "', " & _
        txtProjectBudget.Text & ", " & _
        txtTotalReceived.Text & ", " & _
        txtTotalSpent.Text & ", '" & _
        txtBenDescription.Text & "', '" & _
        txtStakeholderDescription.Text & "', " & _
        txtTargetedNoOfBeneficiaries.Text & ", " & _
        txtMaleBeneficiaries.Text & ", " & _
        txtFemaleBeficiaries.Text & ", '" & _
        txtFinalGStatement.Text & _
        "')"

        obj.ConnectionString = con

        'Dim ds As DataSet = obj.ExecuteDsQRY(sql)
        'If ds.Tables(0).Rows.Count > 0 Then '
        '    ds.Tables(0).Rows(0).Item("")
        'End If

        If Not SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddOrEditProjects) Then

            ShowMessage("You are not authorised to Add/Edit Project details!", MessageTypeEnum.Error)

        Else

            If obj.ExecuteNonQRY(sql) = 1 Then
                ShowMessage("Project details successfully save!", MessageTypeEnum.Information)

                txtCountryProjectId.Text = getCountryProjectId()

                If Val(txtCountryProjectId.Text) > 0 Then
                    sql = "SELECT * FROM tblCountryProjectCountries WHERE CountryId = " & cboCountry.SelectedValue & " AND countryProjectId = " & txtCountryProjectId.Text

                    If obj.RecordExists(sql) Then Exit Sub
                    sql = "INSERT [dbo].[tblCountryProjectCountries] ([countryProjectId], [CountryId]) VALUES (" & txtCountryProjectId.Text & "," & cboCountry.SelectedValue & ") "
                    obj.ExecuteNonQRY(sql)
                End If
               

            Else
                ShowMessage("Error while saving Project Details!", MessageTypeEnum.Error)
            End If

        End If


    End Sub

    Private Function getCountryProjectId() As Long
        Dim qry As String = "SELECT TOP 1 [countryProjectId] FROM  [dbo].[tblCoutryProjectDetails]  WHERE [countryProjectName] = '" & txtNameProject.Text & "' " & _
            " AND  [countryId] =  " & cboCountry.SelectedValue & "   ORDER BY [countryProjectId] DESC "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("countryProjectId")
        Else
            Return 0
        End If


    End Function
    Private Sub loadProjectDetails(ProjectId)
        Dim qry As String = "SELECT  CPD.globalProjectId, CPD.countryId, CPD.countryProjectId, CPD.countryProjectName, CPD.projectCode," & _
                            " CPD.projectAcronym, CPD.projectManagerId, CPD.startDate, CPD.endDate, CPD.totalBudget, CPD.totalReceived, " & _
                            " CPD.totalSpent, CPD.beneficiaryDescription, CPD.stakeholderDescription, CPD.totalNoOfTargetedDirectBens," & _
                            " CPD.NoOfMaleBeneficiaries, CPD.NoOfFemaleBeneficiaries, CPD.finalGoalStatement, " & _
                            "    P.Name AS GlobalProjectName FROM  dbo.tblCoutryProjectDetails AS CPD INNER JOIN " & _
                           " dbo.tblProjects AS P ON CPD.globalProjectId = P.Project  WHERE CPD.countryProjectId = " & ProjectId

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                cboGlobalProject.SelectedValue = .Item("globalProjectId")
                cboCountry.SelectedValue = .Item("countryId")
                txtNameProject.Text = .Item("countryProjectName")
                txtProjectCode.Text = .Item("projectCode")
                txtAcronym.Text = .Item("projectAcronym")
                cboProjectManager.SelectedValue = .Item("projectManagerId")
                radStartDate.SelectedDate = .Item("startDate")
                RadEndDate.SelectedDate = .Item("endDate")
                txtProjectBudget.Text = .Item("totalBudget")
                txtTotalReceived.Text = .Item("totalReceived")
                txtTotalSpent.Text = .Item("totalSpent")
                txtBenDescription.Text = .Item("beneficiaryDescription")
                txtStakeholderDescription.Text = .Item("stakeholderDescription")
                txtTargetedNoOfBeneficiaries.Text = .Item("totalNoOfTargetedDirectBens")
                txtMaleBeneficiaries.Text = .Item("NoOfFemaleBeneficiaries")
                txtFemaleBeficiaries.Text = .Item("NoOfFemaleBeneficiaries")
                txtFinalGStatement.Text = .Item("finalGoalStatement")
            End With
        End If
    End Sub

    Protected Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged
        loadLocations(rbLstSaveOption.SelectedValue)
        loadGeographicalCoverage()
    End Sub

    Protected Sub cmdSaveGeoCoverage_Click(sender As Object, e As EventArgs) Handles cmdSaveGeoCoverage.Click

        Dim qry As String = ""

        Select Case rbLstSaveOption.SelectedValue
            Case "Province"

                saveGeoCoverageProvinces()

            Case "District"

                saveGeoCoverageDistricts()

            Case "Ward"

            Case "Village"

        End Select

    End Sub


    Private Sub saveGeoCoverageProvinces()
        Dim qry As String = "txtCountryProjectId"

        Try
            obj.ConnectionString = con
           

            For Each gridRow As GridDataItem In radGeoCoverage.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtCountryProjectId.Text & " AND ProvinceId =  " & gridRow("ProvinceId").Text
                    obj.ExecuteNonQRY(qry)

                    qry = "INSERT dbo.tblCountryProjectProvinces (countryProjectId, ProvinceId) VALUES (" & txtCountryProjectId.Text & ", " & gridRow("ProvinceId").Text & ")"
                    obj.ExecuteNonQRY(qry)
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub saveGeoCoverageDistricts()
        Dim qry As String = "txtCountryProjectId"

        Try
            obj.ConnectionString = con


            For Each gridRow As GridDataItem In radGeoCoverage.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM [dbo].[tblCountryProjectDistricts] WHERE [countryProjectId] = " & txtCountryProjectId.Text & " AND [DistrictId] = " & gridRow("DistrictId").Text

                    obj.ExecuteNonQRY(qry)

                    qry = "INSERT dbo.tblCountryProjectDistricts (countryProjectId, DistrictId) VALUES (" & txtCountryProjectId.Text & ", " & gridRow("DistrictId").Text & ")"
                    obj.ExecuteNonQRY(qry)
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub loadCoveredProjectDistricts()
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM [tblCountryProjectDistricts] WHERE countryProjectId ='" & txtCountryProjectId.Text & "' AND DistrictId =" & gridRow("DistrictId").Text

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
            sqlQry = "SELECT * FROM [tblCountryProjectProvinces] WHERE countryProjectId ='" & txtCountryProjectId.Text & "' AND ProvinceId =" & gridRow("ProvinceId").Text
            ' qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtCountryProjectId.Text & " AND ProvinceId =  " & gridRow("ProvinceId").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next

    End Sub

    Protected Sub cmdSaveCategory_Click(sender As Object, e As EventArgs) Handles cmdSaveCategory.Click

    End Sub


End Class