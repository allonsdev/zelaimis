
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectGeoCoverage
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private ProjectID As Long

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Public dsAllLocs As DataSet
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
                loadProjectDetails()
            End If
        End If

    End Sub

    Private Sub loadProjectDetails()

        Try

            ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

            Dim qry As String = "SELECT  dbo.tblProjects.Name AS ProjectName, dbo.tblProjects.Project AS ProjectId, dbo.tblProjects.Acronym," & _
                                " dbo.tblProjects.StartDate, dbo.tblProjects.EndDate, dbo.tblProjects.CountryId, dbo.luCountries.CountryName,  " & _
                                "   dbo.tblProjects.ProjectCode FROM dbo.tblProjects INNER JOIN  dbo.luCountries ON dbo.tblProjects.CountryId = dbo.luCountries.CountryID " & _
                                " WHERE  (dbo.tblProjects.Project =" & ProjectID & ")  "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                With ds.Tables(0).Rows(0)
                    txtAcronym.Text = .Item("Acronym")
                    txtCountry.Text = .Item("CountryName")
                    txtCountryId.Text = .Item("CountryId")
                    txtEndDate.Text = .Item("EndDate")
                    txtProjectCode.Text = .Item("Acronym")
                    txtProjectId.Text = .Item("ProjectId")
                    txtProjectName.Text = .Item("ProjectName")
                    txtStartDate.Text = .Item("StartDate")
                End With
            End If

        Catch ex As Exception

            ShowMessage("Failed to load Projects Details.", MessageTypeEnum.Error)

        End Try


    End Sub



    Private Sub saveCountryProjectGeoCoverage()

        Dim qry As String = "SELECT * FROM tblCountryProjectCountries WHERE CountryId = " & txtCountryId.Text & " AND countryProjectId =" & Val(txtProjectId.Text)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then

        Else
            qry = "INSERT tblCountryProjectCountries (CountryId ,countryProjectId)  VALUES  (" & txtCountryId.Text & " ," & Val(txtProjectId.Text) & " )"
            db.ExecuteNonQuery(CommandType.Text, qry)

        End If

    End Sub

    Protected Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged
        loadLocations()
        loadGeographicalCoverage()
    End Sub

    Private Sub loadLocations()

        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                qry = "SELECT DISTINCT CountryID, CountryName FROM dbo.luCountries  WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")   ORDER BY CountryName "

            Case "Province"
                qry = "SELECT DISTINCT dbo.luCountries.CountryID, dbo.luCountries.CountryName, dbo.tblProvinces.ProvinceID, " &
               " dbo.tblProvinces.Name FROM   dbo.luCountries INNER JOIN  dbo.tblProvinces ON dbo.luCountries.CountryID = " &
               " dbo.tblProvinces.CountryID WHERE luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")" &
               "   AND  luCountries.CountryID IN (Select  CountryId FROM   dbo.tblCountryProjectCountries WHERE (countryProjectId = " & txtProjectId.Text & ")) " &
               " ORDER BY dbo.luCountries.CountryName, dbo.tblProvinces.Name "

            Case "District"



                qry = "SELECT DISTINCT dbo.luCountries.CountryName AS Country, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.DistrictID,  dbo.tblDistricts.Name AS District" &
                      " FROM dbo.luCountries INNER JOIN dbo.tblProvinces ON dbo.luCountries.CountryID =  dbo.tblProvinces.CountryID INNER JOIN " &
                      " dbo.tblCountryProjectProvinces ON dbo.tblProvinces.ProvinceID =  dbo.tblCountryProjectProvinces.ProvinceId INNER JOIN " &
                      " dbo.tblDistricts ON dbo.tblCountryProjectProvinces.ProvinceId =  dbo.tblDistricts.ProvinceID " &
                      " WHERE dbo.luCountries.CountryID IN (Select  CountryId FROM   dbo.tblCountryProjectCountries " &
                      " WHERE (countryProjectId = " & txtProjectId.Text & ")) AND (dbo.tblCountryProjectProvinces.countryProjectId = " & txtProjectId.Text & ") " &
                      " AND dbo.tblProvinces.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") ORDER BY dbo.tblProvinces.Name, dbo.tblDistricts.Name "




            Case "Ward"
                qry = "SELECT   DISTINCT dbo.luCountries.CountryName AS Country, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District, " &
                       " dbo.tblWards.WardID, dbo.tblWards.Name AS Ward  FROM      dbo.luCountries INNER JOIN " &
                      "   dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " &
                      "   dbo.tblCountryProjectProvinces ON dbo.tblProvinces.ProvinceID = dbo.tblCountryProjectProvinces.ProvinceId INNER JOIN " &
                       "  dbo.tblDistricts ON dbo.tblCountryProjectProvinces.ProvinceId = dbo.tblDistricts.ProvinceID INNER JOIN " &
                      "   dbo.tblCountryProjectDistricts ON dbo.tblDistricts.DistrictID = dbo.tblCountryProjectDistricts.DistrictId INNER JOIN " &
                      "   dbo.tblWards ON dbo.tblCountryProjectDistricts.DistrictId = dbo.tblWards.DistrictID WHERE  (dbo.luCountries.CountryID IN " &
                      "  (SELECT  CountryId FROM dbo.tblCountryProjectCountries " &
                       " WHERE        (countryProjectId = " & txtProjectId.Text & "))) AND (dbo.tblCountryProjectProvinces.countryProjectId = " & txtProjectId.Text & ") " &
                       " AND (dbo.tblProvinces.CountryID IN  (SELECT CountryId  FROM dbo.tblStaffMemberCountries " &
                       "  WHERE  (UserId = " & CookiesWrapper.thisUserID & ")))   ORDER BY Province, District, Ward "

            Case "Village"

        End Select

        Try
            If qry <> "" Then
                obj.ConnectionString = con
                Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                Session("AllLocs") = ds
                radGeoCoverage.DataSource = ds
                radGeoCoverage.DataBind()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub loadGeographicalCoverage()

        cmdSaveGeoCoverage.Enabled = True

        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                loadCoveredProjectCountriess()
            ' cmdSaveGeoCoverage.Enabled = False
            Case "Province"
                loadCoveredProjectProvinces()
            Case "District"
                loadCoveredProjectDistricts()
            Case "Ward"
                loadCoveredProjectWards()
            Case "Village"

        End Select
    End Sub

    Private Sub loadCoveredProjectCountriess()
        Try
            Dim sqlQry As String = ""
            For Each gridRow As GridDataItem In radGeoCoverage.Items
                obj.ConnectionString = con

                sqlQry = " SELECT   dbo.tblCountryProjectCountries.*  FROM dbo.tblCountryProjectCountries " &
                      " WHERE(countryProjectId = " & Val(txtProjectId.Text) & ") And (CountryId = " & gridRow("CountryId").Text & ") "

                Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
                If ds.Tables(0).Rows.Count > 0 Then
                    gridRow.Selected = True
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub loadCoveredProjectDistricts()

        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con

            sqlQry = "SELECT dbo.tblCountryProjectDistricts.* FROM dbo.tblCountryProjectDistricts WHERE " & _
                     " (countryProjectId = " & Val(txtProjectId.Text) & ") AND (DistrictId = " & gridRow("DistrictId").Text & ") "

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next

    End Sub
    Private Sub loadCoveredProjectWards()

        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In radGeoCoverage.Items
            obj.ConnectionString = con

            sqlQry = "SELECT dbo.[tblCountryProjectWards].* FROM dbo.[tblCountryProjectWards] WHERE " & _
                     " (countryProjectId = " & Val(txtProjectId.Text) & ") AND (WardId = " & gridRow("WardId").Text & ") "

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
                     " WHERE (countryProjectId = " & Val(txtProjectId.Text) & ") And (ProvinceId = " & gridRow("ProvinceId").Text & ") "

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If

        Next

    End Sub


    Protected Sub cmdSaveGeoCoverage_Click(sender As Object, e As EventArgs) Handles cmdSaveGeoCoverage.Click

        Dim qry As String = ""

        Select Case rbLstSaveOption.SelectedValue
            Case "Province"

                saveGeoCoverageProvinces()

            Case "District"

                saveGeoCoverageDistricts()

            Case "Ward"

                saveGeoCoverageWards()

            Case "Village"

        End Select

        ShowMessage("Geogrpahical Coverage Saved.", MessageTypeEnum.Information)

    End Sub

    Private Sub saveGeoCoverageProvinces()

        Dim qry As String = "txtCountryProjectId"

        Try
            obj.ConnectionString = con


            For Each gridRow As GridDataItem In radGeoCoverage.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtProjectId.Text & " AND ProvinceId =  " & gridRow("ProvinceId").Text
                    obj.ExecuteNonQRY(qry)

                    qry = "INSERT dbo.tblCountryProjectProvinces (countryProjectId, ProvinceId) VALUES (" & txtProjectId.Text & ", " & gridRow("ProvinceId").Text & ")"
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

                    qry = "DELETE FROM [dbo].[tblCountryProjectDistricts] WHERE [countryProjectId] = " & txtProjectId.Text & " AND [DistrictId] = " & gridRow("DistrictId").Text

                    obj.ExecuteNonQRY(qry)

                    qry = "INSERT dbo.tblCountryProjectDistricts (countryProjectId, DistrictId) VALUES (" & txtProjectId.Text & ", " & gridRow("DistrictId").Text & ")"
                    obj.ExecuteNonQRY(qry)

                End If
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub saveGeoCoverageWards()

        Dim qry As String = "txtCountryProjectId"

        Try
            obj.ConnectionString = con

            For Each gridRow As GridDataItem In radGeoCoverage.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM [dbo].[tblCountryProjectWards] WHERE [countryProjectId] = " & txtProjectId.Text & " AND [WardId] = " & gridRow("WardId").Text

                    obj.ExecuteNonQRY(qry)

                    qry = "INSERT dbo.tblCountryProjectWards (countryProjectId, WardId) VALUES (" & txtProjectId.Text & ", " & gridRow("WardId").Text & ")"
                    obj.ExecuteNonQRY(qry)

                End If
            Next
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub radGeoCoverage_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radGeoCoverage.NeedDataSource
        loadLocations()
        loadGeographicalCoverage()

        '  radGeoCoverage = Session("AllLocs")

    End Sub
    Private Sub radGeoCoverage_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radGeoCoverage.ItemDataBound
        ' loadGeographicalCoverage()
    End Sub

End Class