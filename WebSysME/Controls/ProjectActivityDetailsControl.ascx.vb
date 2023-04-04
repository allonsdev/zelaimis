
Imports Telerik.Web.UI
Imports System.Drawing
Public Class ProjectActivityDetailsControl
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageTypeEnum)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageTypeEnum)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

    End Sub

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            If IsNothing(Request.QueryString("id")) Then
                LoadGrid()
            Else
                Dim projectId As Long = objUrlEncoder.Decrypt(Request.QueryString("id"))
                LoadGridByProject(projectId)
            End If
        End If

    End Sub
    Private Sub LoadGrid()

        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Dim sql As String = "SELECT DISTINCT  TOP (100) PERCENT A.ID, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator, dbo.tblDistricts.Name AS District, dbo.tblOrganization.Name AS Organization
             FROM   dbo.luActivityStatus INNER JOIN 
             dbo.Appointments AS A INNER JOIN
             dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER JOIN
             dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER JOIN
             dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
             dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID  ORDER BY A.Start DESC     "

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub

    Private Sub LoadGridByProject(ByVal ProjectID As Long)

        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        'Dim sql As String = "SELECT DISTINCT  TOP (100) PERCENT A.ID, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator, dbo.tblDistricts.Name AS District, dbo.tblOrganization.Name AS Organization
        '     FROM   dbo.luActivityStatus INNER JOIN 
        '     dbo.Appointments AS A INNER JOIN
        '     dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER JOIN
        '     dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER JOIN
        '     dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
        '     dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID WHERE A.ProjectId = " & ProjectID & "
        '     ORDER BY A.Start DESC     "

        Dim sql As String = "SELECT DISTINCT 
                  TOP (100) PERCENT A.ID, AT.Description AS Activity, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator, dbo.tblDistricts.Name AS District, 
                  dbo.tblOrganization.Name AS Organization, A.ProjectId, COUNT(dbo.tblBeneficiaries.BeneficiaryID) AS NoOfBeneficiaries
                FROM     dbo.tblBeneficiaries RIGHT OUTER JOIN
                  dbo.tblGeneralActivityAttendants ON dbo.tblBeneficiaries.BeneficiaryID = dbo.tblGeneralActivityAttendants.AttendantID LEFT OUTER JOIN
                  dbo.luActivityStatus INNER JOIN
                  dbo.Appointments AS A INNER JOIN
                  dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER JOIN
                  dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID INNER JOIN
                  dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
                  dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID ON dbo.tblGeneralActivityAttendants.GeneralActivityID = A.ID
                GROUP BY A.ProjectId, A.ID, AT.Description, A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description, dbo.tblStaffMembers.StaffFullName, dbo.tblDistricts.Name, dbo.tblOrganization.Name
                HAVING  A.ProjectId = " & ProjectID & "  ORDER BY A.Start DESC"

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub
    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        '   Response.Redirect("~/GeneralActivityPage.aspx")
        Dim x As UserControl = Me.Parent.FindControl("ProjectActivityDetailsMergedControls")
        '  x.Request.QueryString("a_id") = "aefewgfwr"
        x.Visible = True

        Me.Visible = False

    End Sub

    Private Sub loadActivitiesByDates()

        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        Dim sql As String = "SELECT DISTINCT A.ID, dbo.luCountries.CountryName, dbo.tblOrganization.Name AS Organization, AT.Description AS Activity," &
             " A.ActivitySite, A.Start, A.[End], dbo.luActivityStatus.Description AS ActivityStatus, A.ProjectId, A.CountryId, A.OrganizationId, " &
             " dbo.tblDistricts.Name AS District, dbo.tblStaffMembers.StaffFullName AS LeadStaffFacilitator " &
             " FROM     dbo.luActivityStatus INNER JOIN  dbo.Appointments AS A INNER JOIN " &
             "   dbo.tblActivities AS AT ON A.ActivityID = AT.ActivityID ON dbo.luActivityStatus.ActivityStatusID = A.ActivityStatusID INNER JOIN " &
             "   dbo.luCountries ON A.CountryId = dbo.luCountries.CountryID INNER JOIN " &
             "   dbo.tblOrganization ON A.OrganizationId = dbo.tblOrganization.OrganizationID INNER JOIN " &
            "    dbo.tblDistricts ON A.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN dbo.tblStaffMembers ON A.UserID = dbo.tblStaffMembers.StaffID " &
            "  WHERE   A.Start >= '" & radFromDate.SelectedDate & "'  AND  A.[End] <=  '" & radToDate.SelectedDate & "' " &
            "    ORDER BY A.Start DESC "

        With radActivities

            .DataSource = objActivities.GetGeneralActivity(sql).Tables(0)
            .DataBind()

            Session("qActivities") = .DataSource

        End With

    End Sub

    Protected Sub cmdLoadActivitiesByDates_Click(sender As Object, e As EventArgs) Handles cmdLoadActivitiesByDates.Click

        If radFromDate.IsEmpty Then
            ShowMessage("Please specify the activity Start Date", MessageTypeEnum.Error)
            Exit Sub
        End If

        If radToDate.IsEmpty Then
            ShowMessage("Please specify the activity End Date", MessageTypeEnum.Error)
            Exit Sub
        End If

        ' Dim x As Integer = DateDiff(DateInterval.Day, radFromDate.SelectedDate, radToDate.SelectedDate)
        If radFromDate.SelectedDate > radToDate.SelectedDate Then
            ShowMessage("The Activity End Date cannot be smaller that the activity start date.", MessageTypeEnum.Error)
            Exit Sub
        End If

        loadActivitiesByDates()

    End Sub
    Private Function countParticipants(ByVal activityID As Long) As Long
        Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim qry As String = "SELECT COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS NumOfParticipants " &
                            " FROM     dbo.Appointments INNER JOIN  dbo.luActivityStatus ON dbo.Appointments.ActivityStatusID = " &
                            " dbo.luActivityStatus.ActivityStatusID INNER JOIN   dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = " &
                            " dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID =  " &
                            "dbo.tblBeneficiaries.BeneficiaryID WHERE dbo.Appointments.ID =" & activityID

        Dim ds As DataSet = objActivities.GetGeneralActivity(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item("NumOfParticipants")
        Else
            Return 0
        End If

    End Function

    Private Sub radActivities_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radActivities.ItemCommand

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            ' Response.Redirect("~/GeneralActivityPage?id=" & objUrlEncoder.Encrypt(GeneralActivityID))

            Dim x As UserControl = Me.Parent.FindControl("ProjectActivityDetailsMergedControls")

            ' x.Request.QueryString("a_id") = GeneralActivityID
            'x.FindControl()
            'ProjectActivityDetailsMergedControls.ActivityID = GeneralActivityID
            '  CookiesWrapper.ProjectActivityID = GeneralActivityID
            CookiesWrapper.GeneralActivityID = GeneralActivityID
            x.Visible = True
            ' Me.Parent.Controls.lo
            Me.Visible = False

        ElseIf e.CommandName = "Participants" Or e.CommandName = "RowClick" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then

                ' Response.Redirect("~/GeneralActivityAttendantsPage.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))
                Response.Redirect("~/ProjectActivityParticipants.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))

            End If

        ElseIf e.CommandName = "FilesView" Then
            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then

                Response.Redirect("~/GeneralActivityFilesView.aspx?id=" & objUrlEncoder.Encrypt(GeneralActivityID))

            End If

        ElseIf e.CommandName = "Delete" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radActivities.Items(index1)
            Dim GeneralActivityID As Integer

            GeneralActivityID = Server.HtmlDecode(item1("GeneralActivityID").Text)

            If IsNumeric(GeneralActivityID) Then
                Dim objActivities As New BusinessLogic.GeneralActivity(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                If objActivities.Delete(GeneralActivityID) Then
                    ShowMessage("Record deleted successully", MessageTypeEnum.Information)
                    LoadGrid()
                    Exit Sub
                Else
                    ShowMessage("Error while deleting record.", MessageTypeEnum.Error)
                    Exit Sub
                End If

            End If

        End If

    End Sub

    Private Sub radActivities_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radActivities.ItemDataBound

        Try
            If TypeOf e.Item Is GridDataItem Then

                Dim item As GridDataItem = DirectCast(e.Item, GridDataItem)

                Dim cell As TableCell = item("Participants")
                Dim totPart As TableCell = item("TotalParticipants")
                Dim ap As GridDataItem = e.Item
                Dim numOfParticipants As Long = countParticipants(ap("GeneralActivityID").Text)
                If numOfParticipants > 0 Then
                    cell.ForeColor = Color.Green
                    '   cell.Text = "(" & numOfParticipants & ")" & " participants"
                    totPart.Text = numOfParticipants & " participants"
                Else
                    cell.ForeColor = Color.Red
                    totPart.Text = "0 participants"
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub radActivities_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radActivities.NeedDataSource

        radActivities.DataSource = Session("qActivities")

    End Sub

End Class