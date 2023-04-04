Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class ProjectGeographicalLocal
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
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

            cboProvince.Enabled = False
            cboDistrict.Enabled = False
            cboWard.Enabled = False

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboCountry

                .DataSource = objLookup.Lookup("luCountries", "CountryID", "CountryName").Tables(0)
                .DataValueField = "CountryID"
                .DataTextField = "CountryName"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            loadLocations(rbLstSaveOption.SelectedValue)

            If Not IsNothing(Request.QueryString("CPrjId")) Then

                LoadCountryProjectDetails(objUrlEncoder.Decrypt(Request.QueryString("CPrjId")))

            End If

        End If

    End Sub

    Private Sub LoadCountryProjectDetails(CountryProjectId As Long)
        Dim qry As String = "SELECT   TOP (100) PERCENT dbo.tblCoutryProjectDetails.countryProjectName, " & _
            " dbo.tblProjects.Name AS GlobalProjectName, dbo.luCountries.CountryName, dbo.tblCoutryProjectDetails.countryProjectId " & _
            " FROM   dbo.tblCoutryProjectDetails INNER JOIN  dbo.luCountries ON dbo.tblCoutryProjectDetails.countryId = dbo.luCountries.CountryID INNER JOIN " & _
            " dbo.tblProjects ON dbo.tblCoutryProjectDetails.globalProjectId = dbo.tblProjects.Project " & _
            " WHERE(dbo.tblCoutryProjectDetails.countryProjectId = " & CountryProjectId & ") "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            txtCountryName.Text = ds.Tables(0).Rows(0).Item("CountryName")
            txtCountryProjectName.Text = ds.Tables(0).Rows(0).Item("countryProjectName")
            txtGlobalProjectName.Text = ds.Tables(0).Rows(0).Item("GlobalProjectName")
            txtCountryProjectId.Text = CountryProjectId
        End If

    End Sub
    Protected Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged
        Select Case rbLstSaveOption.SelectedValue

            Case "Country"
                cboProvince.Enabled = False
                cboDistrict.Enabled = False
                cboWard.Enabled = False

            Case "Province"
                cboProvince.Enabled = True
                cboDistrict.Enabled = False
                cboWard.Enabled = False

            Case "District"
                cboProvince.Enabled = True
                cboDistrict.Enabled = True
                cboWard.Enabled = False

            Case "Ward"
                cboProvince.Enabled = True
                cboWard.Enabled = True
                cboDistrict.Enabled = True

            Case "Village"
                cboProvince.Enabled = True
                cboWard.Enabled = True
                cboDistrict.Enabled = True

        End Select

        loadLocations(rbLstSaveOption.SelectedValue)

    End Sub

    Private Sub loadLocations(ByVal locationType As String)
        'radListing
        '  On Error Resume Next
        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                qry = "SELECT CountryID, CountryName FROM dbo.luCountries ORDER BY CountryName "
            Case "Province"
                qry = "SELECT  dbo.luCountries.CountryID, dbo.luCountries.CountryName, dbo.tblProvinces.ProvinceID, " & _
               " dbo.tblProvinces.Name FROM   dbo.luCountries INNER JOIN  dbo.tblProvinces ON dbo.luCountries.CountryID = " & _
               " dbo.tblProvinces.CountryID ORDER BY dbo.luCountries.CountryName, dbo.tblProvinces.Name "
            Case "District"
                qry = "SELECT  TOP (100) PERCENT dbo.luCountries.CountryID, dbo.luCountries.CountryName, " & _
               " dbo.tblProvinces.ProvinceID, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.DistrictID, " & _
               " dbo.tblDistricts.Name AS District FROM            dbo.luCountries INNER JOIN " & _
               " dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
               " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID " & _
               " ORDER BY dbo.luCountries.CountryName, Province, District "
            Case "Ward"

            Case "Village"

        End Select
        Try
            If qry <> "" Then
                obj.ConnectionString = con
                Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                radListing.DataSource = ds
                radListing.DataBind()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub cboCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCountry.SelectedIndexChanged

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboCountry.SelectedIndex > 0 Then

            With cboProvince

                .DataSource = objLookup.Lookup("tblProvinces", "ProvinceID", "Name", , "CountryID = " & cboCountry.SelectedValue).Tables(0)
                .DataValueField = "ProvinceID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Sub cboProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProvince.SelectedIndexChanged

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboProvince.SelectedIndex > 0 Then

            With cboDistrict

                .DataSource = objLookup.Lookup("tblDistricts", "DistrictID", "Name", , "ProvinceID = " & cboProvince.SelectedValue).Tables(0)
                .DataValueField = "DistrictID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboDistrict.SelectedIndex > 0 Then

            With cboWard

                .DataSource = objLookup.Lookup("tblWards", "WardID", "Name", , "DistrictID = " & cboDistrict.SelectedValue).Tables(0)
                .DataValueField = "WardID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub


    Private Sub loadCountriesGrid()

    End Sub

    Private Sub loadGrid()
        'For Each gridRow As GridDataItem In radIndicatorListing.Items
        '    If gridRow.Selected = True Then
        '        loadIndicatorTracking(gridRow("IndicatorId").Text, gridRow("Name").Text)
        '        dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
        '    End If
        'Next
    End Sub


    Private Sub loadCheckGrid()
        Dim qry As String = ""








        '" UNION ( " & _
        '         " SELECT        TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS " & _
        '          " IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) " & _
        '                   "  AS BaselineValue, CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty " & _
        '                " FROM            dbo.tblIndicators INNER JOIN " & _
        '                    "  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN " & _
        '                    "  dbo.tblOutcomes ON dbo.tblIndicators.OutcomeID = dbo.tblOutcomes.OutcomeID INNER JOIN " & _
        '                    "  dbo.tblObjectiveOutcomes ON dbo.tblOutcomes.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN " & _
        '                    "  dbo.tblObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblObjectives.ObjectiveID INNER JOIN " & _
        '                    "  dbo.tblProjectObjectives ON dbo.tblObjectives.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " & _
        '                    "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project " & _
        '                    " WHERE    (dbo.luIndicatorType.IndicatorTypeID = 1) " & _
        '         " ) " & _
        '"  UNION " & _
        '          " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " & _
        '          "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " & _
        '          "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " & _
        '          "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " & _
        '          "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " & _
        '          "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " & _
        '           " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "


        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                radListing.DataSource = ds
                radListing.DataBind()
            Else
                radListing.DataSource = String.Empty
                radListing.DataBind()
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue

            Case "Country"
                For Each gridRow As GridDataItem In radListing.Items
                    If gridRow.Selected = True Then
                        If obj.RecordExists(qry) Then Exit Sub
                        ' dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
                        qry = "INSERT tblCountryProjectCountries (countryProjectId,CountryId ) VALUES (" & txtCountryProjectId.Text & "," & gridRow("CountryId").Text & ")"
                        obj.ExecuteNonQRY(qry)
                    Else
                        qry = "DELETE FROM tblCountryProjectCountries WHERE countryProjectId =" & txtCountryProjectId.Text & " AND CountryId =" & gridRow("CountryId").Text
                        obj.ExecuteNonQRY(qry)
                    End If
                Next
            Case "Province"
                'INSERT tblCountryProjectProvinces (countryProjectId,ProvinceId ) VALUES (countryProjectId,ProvinceId)
                For Each gridRow As GridDataItem In radListing.Items
                    If gridRow.Selected = True Then
                        If obj.RecordExists(qry) Then Exit Sub
                        ' dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
                        qry = "INSERT tblCountryProjectProvinces (countryProjectId,ProvinceId ) VALUES (" & txtCountryProjectId.Text & "," & gridRow("ProvinceId").Text & ")"
                        obj.ExecuteNonQRY(qry)
                    Else
                        qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtCountryProjectId.Text & " AND ProvinceId =" & gridRow("ProvinceId").Text
                        obj.ExecuteNonQRY(qry)
                    End If
                Next

            Case "District"
                'INSERT tblCountryProjectDistricts (countryProjectId,DistrictId ) VALUES (countryProjectId,DistrictId)
                For Each gridRow As GridDataItem In radListing.Items
                    If gridRow.Selected = True Then
                        If obj.RecordExists(qry) Then Exit Sub
                        ' dt.Rows.Add(gridRow("IndicatorId").Text, gridRow("Name").Text)
                        qry = "INSERT tblCountryProjectDistricts (countryProjectId,DistrictId ) VALUES (" & txtCountryProjectId.Text & "," & gridRow("DistrictId").Text & ")"
                        obj.ExecuteNonQRY(qry)
                    Else
                        qry = "DELETE FROM tblCountryProjectDistricts WHERE countryProjectId =" & txtCountryProjectId.Text & " AND DistrictId =" & gridRow("DistrictId").Text
                        obj.ExecuteNonQRY(qry)
                    End If
                Next

            Case "Ward"
              

            Case "Village"

              

        End Select
    End Sub
End Class