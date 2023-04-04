
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class ProjectAndCountryLevelAccess
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'obj.loadComboBox(cboUserGroup, "SELECT  [userGroupId], [userGroup] FROM [dbo].[tbl_userGroups]", "userGroup", "userGroupId")

            'obj.loadComboBox(cboOrganization, "SELECT [OrganizationID], [Name] FROM [dbo].[tbl_Organization] ORDER BY [Name]", "Name", "OrganizationID")

            'obj.loadComboBox(cboCountry, "SELECT [CountryID], [CountryName] FROM [dbo].[lu_Countries] ORDER BY [CountryName]", "CountryName", "CountryID")
            LoadUsers()
            loadQueries()

            If Not IsNothing(Request.QueryString("op")) Then

            End If

        End If
    End Sub

    Sub LoadUsers()

        Dim objLookup As New BusinessLogic.CommonFunctions

        With lstUsers

            '.Items.Clear 'CHECK: Is it necessary to clear items before we load new data?
            .DataTextField = "Username"
            .DataValueField = "UserID"
            .DataSource = objLookup.Lookup("tblUsers", "UserID", "Username", "Username", "Deleted=0 AND [Type] = 'SystemUser' ").Tables(0)
            .DataBind()

        End With

    End Sub

    Sub lstUsers_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If IsNumeric(lstUsers.SelectedValue) Then

            loadExistingUserDetails(lstUsers.SelectedValue)
            '   txtUserID.Text = lstUsers.SelectedValue
            '   LoadUserTreeViewData(lstUsers.SelectedValue)

        End If

    End Sub

    Private Sub loadExistingUserDetails(ByVal userId As Long)

        Dim qry As String = "SELECT  [UserFirstName] + ' ' + [UserSurname] AS UserName FROM [dbo].[tblUsers] WHERE [UserID]  = " & userId
        obj.ConnectionString = con

        lblSelectedUser.Text = ""
        lblSelectedUserId.Text = ""

        Try
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)
            If ds.Tables(0).Rows.Count > 0 Then
                lblSelectedUser.Text = ds.Tables(0).Rows(0).Item("UserName")
                lblSelectedUserId.Text = userId

                clearGrid(gwCountries)
                clearGrid(gwProjects)

                loadSelectedStaffMemberCountries()
                loadSelectedStaffMemberProjects()

            End If
        Catch ex As Exception
            '   obj.MessageLabel(lblMsg, "Error while loading user details.", "Red")
        End Try

    End Sub
    Private Sub loadQueries()

        Dim qry As String = "SELECT 0 AS [Select], [Project] AS ID, [Name] AS Project FROM [dbo].[tblProjects] "
        loadGrids(qry, gwProjects)

        qry = "SELECT 0 AS [Select],[CountryID], [CountryName] AS Country FROM [dbo].[luCountries] ORDER BY [CountryName]"
        loadGrids(qry, gwCountries)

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

    Private Sub insertUserProjects()
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM tbl_StaffMemberProjects WHERE UserId ='" & lblSelectedUserId.Text & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwProjects.Items
                If gridRow.Selected Then
                    sqlQry = "INSERT tbl_StaffMemberProjects (UserId,projectId ) VALUES ('" & lblSelectedUserId.Text & "'," & gridRow("ID").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub

    Private Sub insertUserCountries()
        Dim sqlQry As String = ""

        Try
            obj.ConnectionString = con
            sqlQry = "DELETE FROM tbl_StaffMemberCountries WHERE UserId ='" & lblSelectedUserId.Text & "'"
            obj.ExecuteNonQRY(sqlQry)

            For Each gridRow As GridDataItem In gwCountries.Items
                If gridRow.Selected Then
                    sqlQry = "INSERT tbl_StaffMemberCountries (UserId,CountryId ) VALUES ('" & lblSelectedUserId.Text & "'," & gridRow("CountryId").Text & ")"
                    obj.ExecuteNonQRY(sqlQry)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub

    Private Sub loadSelectedStaffMemberCountries()
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In gwCountries.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tbl_StaffMemberCountries WHERE UserId ='" & lblSelectedUserId.Text & "' AND CountryId =" & gridRow("CountryId").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub

    Private Sub loadSelectedStaffMemberProjects()
        Dim sqlQry As String = ""
        For Each gridRow As GridDataItem In gwProjects.Items
            obj.ConnectionString = con
            sqlQry = "SELECT * FROM tbl_StaffMemberProjects WHERE UserId ='" & lblSelectedUserId.Text & "' AND ProjectID =" & gridRow("ID").Text

            Dim ds As DataSet = obj.ExecuteDsQRY(sqlQry)
            If ds.Tables(0).Rows.Count > 0 Then
                gridRow.Selected = True
            End If
        Next
    End Sub

    Private Sub saveUserCountriesAndProjects()
        Try

            insertUserProjects()
            insertUserCountries()

          
        Catch Ex As Exception

        End Try
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        saveUserCountriesAndProjects()
    End Sub


    Private Sub clearGrid(gdGrid As RadGrid)
        For Each gridRow As GridDataItem In gdGrid.Items
            gridRow.Selected = False
        Next
    End Sub
End Class