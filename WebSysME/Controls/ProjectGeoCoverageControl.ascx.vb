
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class ProjectGeoCoverageControl
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private ProjectID As Long

    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database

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

                radCountries.Visible = False
                radProvinces.Visible = False
                radDistricts.Visible = False
                radWards.Visible = False

            End If
        End If
    End Sub


    Private Sub loadProjectDetails()

        Try

            ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

            Dim qry As String = "SELECT  dbo.tblProjects.Name AS ProjectName, dbo.tblProjects.Project AS ProjectId, dbo.tblProjects.Acronym," &
                                " dbo.tblProjects.StartDate, dbo.tblProjects.EndDate, dbo.tblProjects.CountryId, dbo.luCountries.CountryName,  " &
                                "   dbo.tblProjects.ProjectCode FROM dbo.tblProjects INNER JOIN  dbo.luCountries ON dbo.tblProjects.CountryId = dbo.luCountries.CountryID " &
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

    Private Sub loadLocations()

        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                loadCountries()
            Case "Province"
                loadProvinces()
            Case "District"
                loadDistricts()

            Case "Ward"
                loadWards()
            Case "Village"

        End Select

    End Sub

    Private Sub loadCountries()

        Dim qry As String = "SELECT DISTINCT CountryID, CountryName FROM dbo.luCountries  WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")  "

        If chkShowSelectedOnly.Checked = True Then
            qry = qry & " AND   CountryID   IN (SELECT   dbo.tblCountryProjectCountries.CountryId  FROM dbo.tblCountryProjectCountries " &
                  " WHERE countryProjectId = " & Val(txtProjectId.Text) & ")   "
        End If

        qry = qry & "   ORDER BY CountryName "

        Try

            '  Dim ds As DataSet = obj.ExecuteDsQRY(qry)
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            radCountries.DataSource = ds
            radCountries.DataBind()

            Session("Countries") = ds

        Catch ex As Exception
        End Try

    End Sub

    Private Sub loadProvinces()

        Dim qry As String = "SELECT DISTINCT dbo.luCountries.CountryID, dbo.luCountries.CountryName, dbo.tblProvinces.ProvinceID, " &
              " dbo.tblProvinces.Name AS Province FROM   dbo.luCountries INNER JOIN  dbo.tblProvinces ON dbo.luCountries.CountryID = " &
              " dbo.tblProvinces.CountryID WHERE luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")" &
              "   AND  luCountries.CountryID IN (Select  CountryId FROM   dbo.tblCountryProjectCountries WHERE (countryProjectId = " & txtProjectId.Text & ")) " &
              " "

        If chkShowSelectedOnly.Checked = True Then
            qry = qry & " AND   ProvinceID   IN ( Select tblCountryProjectProvinces.ProvinceId FROM dbo.tblCountryProjectProvinces " &
                     " WHERE (countryProjectId = " & Val(txtProjectId.Text) & ")) "
        End If

        qry = qry & "  ORDER BY dbo.luCountries.CountryName, dbo.tblProvinces.Name"

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            radProvinces.DataSource = ds
            radProvinces.DataBind()

            Session("Provinces") = ds

        Catch ex As Exception

        End Try


    End Sub

    Private Sub loadDistricts()

        Dim qry As String = "Select DISTINCT dbo.luCountries.CountryName As Country, dbo.tblProvinces.Name As Province, dbo.tblDistricts.DistrictID,  dbo.tblDistricts.Name As District" &
                      " FROM dbo.luCountries INNER JOIN dbo.tblProvinces On dbo.luCountries.CountryID =  dbo.tblProvinces.CountryID INNER JOIN " &
                      " dbo.tblCountryProjectProvinces On dbo.tblProvinces.ProvinceID =  dbo.tblCountryProjectProvinces.ProvinceId INNER JOIN " &
                      " dbo.tblDistricts On dbo.tblCountryProjectProvinces.ProvinceId =  dbo.tblDistricts.ProvinceID " &
                      " WHERE dbo.luCountries.CountryID In (Select  CountryId FROM   dbo.tblCountryProjectCountries " &
                      " WHERE (countryProjectId = " & txtProjectId.Text & ")) And (dbo.tblCountryProjectProvinces.countryProjectId = " & txtProjectId.Text & ") " &
                      " And dbo.tblProvinces.CountryID In (Select [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")  "


        If chkShowSelectedOnly.Checked = True Then
            qry = qry & " AND   DistrictID   IN ( Select dbo.tblCountryProjectDistricts.DistrictId FROM dbo.tblCountryProjectDistricts WHERE " &
                     " countryProjectId = " & Val(txtProjectId.Text) & ") "
        End If

        qry = qry & "  ORDER BY dbo.tblProvinces.Name, dbo.tblDistricts.Name"

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            radDistricts.DataSource = ds
            radDistricts.DataBind()

            Session("Districts") = ds

        Catch ex As Exception

        End Try

    End Sub

    Private Sub loadWards()

        Dim qry As String = "Select   DISTINCT dbo.luCountries.CountryName As Country, dbo.tblProvinces.Name As Province, dbo.tblDistricts.Name As District, " &
                     " dbo.tblWards.WardID, dbo.tblWards.Name As Ward  FROM      dbo.luCountries INNER JOIN " &
                    "   dbo.tblProvinces On dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " &
                    "   dbo.tblCountryProjectProvinces On dbo.tblProvinces.ProvinceID = dbo.tblCountryProjectProvinces.ProvinceId INNER JOIN " &
                     "  dbo.tblDistricts On dbo.tblCountryProjectProvinces.ProvinceId = dbo.tblDistricts.ProvinceID INNER JOIN " &
                    "   dbo.tblCountryProjectDistricts On dbo.tblDistricts.DistrictID = dbo.tblCountryProjectDistricts.DistrictId INNER JOIN " &
                    "   dbo.tblWards On dbo.tblCountryProjectDistricts.DistrictId = dbo.tblWards.DistrictID WHERE  dbo.luCountries.CountryID In " &
                    "  (Select  CountryId FROM dbo.tblCountryProjectCountries " &
                     " WHERE        countryProjectId = " & txtProjectId.Text & ") And dbo.tblCountryProjectProvinces.countryProjectId = " & txtProjectId.Text & " " &
                     " And dbo.tblProvinces.CountryID In  (Select CountryId  FROM dbo.tblStaffMemberCountries " &
                     "  WHERE  UserId = " & CookiesWrapper.thisUserID & " )   "


        If chkShowSelectedOnly.Checked = True Then
            qry = qry & " AND   WardID   IN ( Select dbo.[tblCountryProjectWards].WardId FROM dbo.[tblCountryProjectWards] WHERE " &
                     " countryProjectId = " & Val(txtProjectId.Text) & ") "
        End If

        qry = qry & "  ORDER BY Province, District, Ward "


        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            radWards.DataSource = ds
            radWards.DataBind()

            Session("Wards") = ds

        Catch ex As Exception

        End Try

    End Sub

    Private Sub radCountries_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radCountries.ItemDataBound

        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            Dim sql As String = " Select   dbo.tblCountryProjectCountries.*  FROM dbo.tblCountryProjectCountries " &
                  " WHERE(countryProjectId = " & Val(txtProjectId.Text) & ") And (CountryId = " & gridItem.Item("CountryId").Text & ") "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Enabled = False
                chkbx.ToolTip = "Project already mapped To selected Country"
                btnImage.Visible = True
                gridItem.Selected = True

            End If

        End If

    End Sub



    Private Sub radProvinces_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProvinces.ItemDataBound
        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            Dim sql As String = " Select dbo.tblCountryProjectProvinces.* FROM dbo.tblCountryProjectProvinces " &
                     " WHERE (countryProjectId = " & Val(txtProjectId.Text) & ") And (ProvinceId = " & gridItem("ProvinceId").Text & ") "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Enabled = False
                chkbx.ToolTip = "Project already mapped To selected District."
                btnImage.Visible = True
                gridItem.Selected = True

            End If

        End If
    End Sub

    Private Sub radDistricts_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radDistricts.ItemDataBound
        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            Dim sql As String = "Select dbo.tblCountryProjectDistricts.* FROM dbo.tblCountryProjectDistricts WHERE " &
                     " (countryProjectId = " & Val(txtProjectId.Text) & ") And (DistrictId = " & gridItem("DistrictId").Text & ") "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Enabled = False
                chkbx.ToolTip = "Project already mapped To selected Province."
                btnImage.Visible = True
                gridItem.Selected = True

            End If

        End If
    End Sub

    Protected Sub radDistricts_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radDistricts.NeedDataSource
        radDistricts.DataSource = Session("Districts")
    End Sub


    Protected Sub radProvinces_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProvinces.NeedDataSource
        radProvinces.DataSource = Session("Provinces")
    End Sub

    Protected Sub radCountries_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radCountries.NeedDataSource
        radCountries.DataSource = Session("Countries")
    End Sub

    Protected Sub radWards_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radWards.NeedDataSource
        radWards.DataSource = Session("Wards")
    End Sub

    Private Sub radWards_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radWards.ItemDataBound

        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            Dim sql As String = "Select dbo.[tblCountryProjectWards].* FROM dbo.[tblCountryProjectWards] WHERE " &
                     " (countryProjectId = " & Val(txtProjectId.Text) & ") And (WardId = " & gridItem("WardId").Text & ") "

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                chkbx.Enabled = False
                chkbx.ToolTip = "Project already mapped To selected Ward."
                btnImage.Visible = True
                gridItem.Selected = True

            End If

        End If

    End Sub

    Protected Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged
        radCountries.Visible = False
        radProvinces.Visible = False
        radDistricts.Visible = False
        radWards.Visible = False
        ProjectSites.Visible = False

        cmdSaveGeoCoverage.Visible = True

        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                loadCountries()
                radCountries.Visible = True
            ' cmdSaveGeoCoverage.Enabled = False
            Case "Province"
                loadProvinces()
                radProvinces.Visible = True
            Case "District"
                loadDistricts()
                radDistricts.Visible = True
            Case "Ward"
                loadWards()
                radWards.Visible = True
            Case "Village"
            Case "ProjectSites"
                ProjectSites.Visible = True
                cmdSaveGeoCoverage.Visible = False
        End Select

    End Sub


    Protected Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click
        '  Response.Redirect("~/Projects.aspx?id=" & Request.QueryString("id"))
        '  Response.Redirect("~/Projects.aspx?id=" & objUrlEncoder.Encrypt(Request.QueryString("id")))

        Response.Redirect("~/ProjectListing.aspx")

    End Sub


    Protected Sub cmdSaveGeoCoverage_Click(sender As Object, e As EventArgs) Handles cmdSaveGeoCoverage.Click

        Dim qry As String = ""

        Select Case rbLstSaveOption.SelectedValue
            Case "Country"

                saveCountryProjectGeoCoverage()

            Case "Province"

                saveGeoCoverageProvinces()

            Case "District"

                saveGeoCoverageDistricts()

            Case "Ward"

                saveGeoCoverageWards()

            Case "Village"

        End Select

        loadLocations()

        ShowMessage("Geogrpahical Coverage Saved.", MessageTypeEnum.Information)

    End Sub


    Private Sub saveGeoCoverageProvinces()

        Dim qry As String = "txtCountryProjectId"

        Try

            For Each gridRow As GridDataItem In radProvinces.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtProjectId.Text & " And ProvinceId =  " & gridRow("ProvinceId").Text
                    db.ExecuteNonQuery(CommandType.Text, qry)

                    qry = "INSERT dbo.tblCountryProjectProvinces (countryProjectId, ProvinceId) VALUES (" & txtProjectId.Text & ", " & gridRow("ProvinceId").Text & ")"
                    db.ExecuteNonQuery(CommandType.Text, qry)
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub saveGeoCoverageDistricts()

        Dim qry As String = "txtCountryProjectId"

        Try

            For Each gridRow As GridDataItem In radDistricts.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM [dbo].[tblCountryProjectDistricts] WHERE [countryProjectId] = " & txtProjectId.Text & " And [DistrictId] = " & gridRow("DistrictId").Text

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    qry = "INSERT dbo.tblCountryProjectDistricts (countryProjectId, DistrictId) VALUES (" & txtProjectId.Text & ", " & gridRow("DistrictId").Text & ")"

                    db.ExecuteNonQuery(CommandType.Text, qry)

                End If
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub saveGeoCoverageWards()

        Dim qry As String = "txtCountryProjectId"

        Try

            For Each gridRow As GridDataItem In radWards.Items
                If gridRow.Selected Then

                    qry = "DELETE FROM [dbo].[tblCountryProjectWards] WHERE [countryProjectId] = " & txtProjectId.Text & " And [WardId] = " & gridRow("WardId").Text

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    qry = "INSERT dbo.tblCountryProjectWards (countryProjectId, WardId) VALUES (" & txtProjectId.Text & ", " & gridRow("WardId").Text & ")"
                    db.ExecuteNonQuery(CommandType.Text, qry)

                End If
            Next
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        loadLocations()
    End Sub

    Private Sub radWards_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radWards.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radWards.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry = "DELETE FROM [dbo].[tblCountryProjectWards] WHERE [countryProjectId] = " & txtProjectId.Text & " And [WardId] = " & Server.HtmlDecode(e.CommandArgument)
                    db.ExecuteNonQuery(CommandType.Text, qry)
                    loadLocations()

            End Select
        End If


    End Sub

    Private Sub radDistricts_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radDistricts.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radWards.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry = "DELETE FROM [dbo].[tblCountryProjectDistricts] WHERE [countryProjectId] = " & txtProjectId.Text & " And [DistrictId] = " & Server.HtmlDecode(e.CommandArgument)

                    db.ExecuteNonQuery(CommandType.Text, qry)
                    loadLocations()

            End Select
        End If
    End Sub

    Private Sub radProvinces_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProvinces.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radWards.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry = "DELETE FROM tblCountryProjectProvinces WHERE countryProjectId =" & txtProjectId.Text & " And ProvinceId =  " & Server.HtmlDecode(e.CommandArgument)

                    db.ExecuteNonQuery(CommandType.Text, qry)
                    loadLocations()

            End Select
        End If
    End Sub

    Private Sub radCountries_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radCountries.ItemCommand
        '  Dim qry As String = "SELECT * FROM tblCountryProjectCountries WHERE CountryId = " & txtCountryId.Text & " AND countryProjectId =" & Val(txtProjectId.Text)

        'If TypeOf e.Item Is GridDataItem Then

        '    Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
        '    Dim item As GridDataItem = radWards.Items(index)

        '    Select Case e.CommandName

        '        Case "Delete"

        '            Dim qry = "DELETE FROM tblCountryProjectCountries WHERE CountryId =" & Server.HtmlDecode(e.CommandArgument)

        '            db.ExecuteNonQuery(CommandType.Text, qry)
        '            loadLocations()

        '    End Select
        'End If



    End Sub

    Private Sub lnkProjectGeoCoverage_Click(sender As Object, e As EventArgs) Handles lnkProjectGeoCoverage.Click
        Session("Pid") = objUrlEncoder.Decrypt(Request.QueryString("id"))
        Response.Redirect("~/GIS.html")
    End Sub
End Class

