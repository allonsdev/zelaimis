Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data


Public Class CountriesAndProjectsDataAccessPermissions
    Inherits System.Web.UI.Page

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
        If Not IsPostBack Then
            loadQueries()
        End If
    End Sub

    Private Sub loadQueries()

        Dim qry As String = "SELECT 0 AS [Select], [Project] AS ID, [Name] AS Project FROM [dbo].[tblProjects] "
        loadGrids(qry, gwProjects)

        qry = "SELECT 0 AS [Select],[CountryID], [CountryName] AS Country FROM [dbo].[luCountries] ORDER BY [CountryName]"
        loadGrids(qry, gwCountries)

        qry = "SELECT  0 AS [Select],  [OrganizationID] AS ID, [Name] AS Organization FROM [dbo].[tblOrganization]"

        loadGrids(qry, gwOrganizations)


        qry = "SELECT [UserID], [UserFirstName] + ' ' + [UserSurname] AS UserName FROM [dbo].[tblUsers] ORDER BY [UserFirstName], [UserSurname]"
        loadList(qry)

    End Sub

    Private Sub loadGrids(ByVal qry As String, gwList As RadGrid)

        obj.ConnectionString = con

        With gwList
            Try
                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
                .DataSource = ds
                .DataBind()
            Catch ex As Exception
                'log.Error(ex.Message)
            End Try
        End With

    End Sub

    Private Sub loadList(ByVal qry As String)

        obj.ConnectionString = con

        With lstUsers
            Try
                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
                .DataSource = ds
                .DataBind()
            Catch ex As Exception
                'log.Error(ex.Message)
            End Try
        End With

    End Sub

    Protected Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged
        lblSelectedUser.Text = "Selected User = " & lstUsers.SelectedItem.Text
        clearGridTicks(gwCountries)
        clearGridTicks(gwProjects)
        clearGridTicks(gwOrganizations)

        loadSelectedStaffMemberCountries(lstUsers.SelectedValue)
        loadSelectedStaffMemberProjects(lstUsers.SelectedValue)
        loadSelectedStaffMemberOrganizations(lstUsers.SelectedValue)

    End Sub

    Private Sub loadSelectedStaffMemberCountries(ByVal UserId As Long)
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In gwCountries.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tblStaffMemberCountries WHERE UserId ='" & UserId & "' AND CountryId =" & gridRow("CountryId").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub

    Private Sub loadSelectedStaffMemberProjects(ByVal UserId As Long)
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In gwProjects.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tblStaffMemberProjects WHERE UserId ='" & UserId & "' AND ProjectID =" & gridRow("ID").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub


    Private Sub loadSelectedStaffMemberOrganizations(ByVal UserId As Long)
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In gwOrganizations.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tblStaffMemberOrganizations WHERE UserId ='" & UserId & "' AND OrganizationID =" & gridRow("ID").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub

    Private Sub insertUserProjects(ByVal UserId As Long)
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM tblStaffMemberProjects WHERE UserId ='" & UserId & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwProjects.Items
                If gridRow.Selected Then

                    sqlQry = "INSERT tblStaffMemberProjects (UserId,projectId ) VALUES ('" & UserId & "'," & gridRow("ID").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub

    Private Sub insertUserCountries(ByVal UserId As Long)
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM tblStaffMemberCountries WHERE UserId ='" & UserId & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwCountries.Items
                If gridRow.Selected Then

                    sqlQry = "INSERT tblStaffMemberCountries (UserId,CountryId ) VALUES ('" & UserId & "'," & gridRow("CountryId").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub


    Private Sub insertUserOrganizations(ByVal UserId As Long)
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM [tblStaffMemberOrganizations] WHERE UserId ='" & UserId & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwOrganizations.Items
                If gridRow.Selected Then

                    sqlQry = "INSERT [tblStaffMemberOrganizations] (UserId,[OrganizationId] ) VALUES ('" & UserId & "'," & gridRow("ID").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub
    Private Sub clearGridTicks(gwList As RadGrid)
        For Each gridRow As GridDataItem In gwList.Items
            gridRow.Selected = False
        Next
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        If Val(lstUsers.SelectedValue) > 0 Then
            insertUserProjects(Val(lstUsers.SelectedValue))
            insertUserCountries(Val(lstUsers.SelectedValue))
            insertUserOrganizations(Val(lstUsers.SelectedValue))

            ShowMessage("Saving process completed.", MessageTypeEnum.Information)

        Else
            ShowMessage("Plaese selected the User first.", MessageTypeEnum.Error)
        End If
    End Sub

    Protected Sub gwCountries_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles gwCountries.NeedDataSource

    End Sub

    Protected Sub gwProjects_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles gwProjects.NeedDataSource
        Dim qry As String = "SELECT 0 AS [Select], [Project] AS ID, [Name] AS Project FROM [dbo].[tblProjects] "

        obj.ConnectionString = con

        With gwProjects
            Try
                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
                .DataSource = ds
                '  .DataBind()
            Catch ex As Exception
                'log.Error(ex.Message)
            End Try
        End With

    End Sub

    Protected Sub gwOrganizations_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles gwOrganizations.NeedDataSource

        Dim qry As String = "SELECT  0 AS [Select],  [OrganizationID] AS ID, [Name] AS Organization FROM [dbo].[tblOrganization]"

        obj.ConnectionString = con

        With gwOrganizations
            Try
                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)
                .DataSource = ds
                '  .DataBind()
            Catch ex As Exception
                'log.Error(ex.Message)
            End Try
        End With
    End Sub

    Private Sub gwProjects_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles gwProjects.ItemCommand

    End Sub

    Private Sub gwProjects_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles gwProjects.ItemDataBound

        'Dim sqlQry As String = "SELECT * FROM tblStaffMemberOrganizations WHERE UserId ='" & UserId & "' AND OrganizationID =" & gridRow("ID").Text

        'Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
        'If ds.Tables(0).Rows.Count > 0 Then
        '    gridRow.Selected = True
        'End If

        If Val(lstUsers.SelectedValue) = 0 Then Exit Sub

        If TypeOf e.Item Is GridDataItem Then

            Dim gridItem As GridDataItem = e.Item

            Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

            Dim sqlQry As String = "SELECT * FROM tblStaffMemberProjects WHERE UserId ='" & lstUsers.SelectedValue & "' AND ProjectID =" & gridItem("ID").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridItem.Selected = True
            End If

            'If Not IsNothing(ds) AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 AndAlso ds.Tables(0).Select("AttendantID = " & gridItem("ObjectID").Text).Length > 0 Then
            ' Asc String
            '    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

            '    chkbx.Enabled = False
            '    chkbx.Checked = True
            '    chkbx.ToolTip = "Already selected..."
            '    btnImage.Visible = True

            'End If

        End If


    End Sub

End Class



'sqlQry = "SELECT * FROM tblStaffMemberCountries WHERE UserId ='" & UserId & "' AND CountryId =" & gridRow("CountryId").Text

'     sqlQry = "SELECT * FROM tblStaffMemberOrganizations WHERE UserId ='" & UserId & "' AND OrganizationID =" & gridRow("ID").Text
