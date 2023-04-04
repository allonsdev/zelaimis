Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI

Public Class IndividualOperatingPlan
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

    Private PermissionMsg As String = "?"
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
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

        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboDepartment

                .DataSource = objLookup.Lookup("luDepartments", "DepartmentID", "Description").Tables(0)
                .DataValueField = "DepartmentID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboActivityStatus

                .DataSource = objLookup.Lookup("luAnnualPlanActivityStatus", "AnnualPlanActivityStatusID", "Description").Tables(0)
                .DataValueField = "AnnualPlanActivityStatusID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            Dim qry As String = "SELECT DISTINCT Project, Name    FROM     dbo.tblProjects"
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With cboProgramme
                .DataSource = ds
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

            loadGrid()

        End If

    End Sub

    Protected Sub cboDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDepartment.SelectedIndexChanged

        Dim qry As String = "SELECT DISTINCT DPA.Description, DPA.DepartmentalPlanActivityID  FROM     dbo.tblDepartmentalPlans AS DP INNER JOIN
                                 dbo.luDepartmentalPlanActivities AS DPA ON DP.DepartmentalPlanActivityID = DPA.DepartmentalPlanActivityID
                                 WHERE  DP.DepartmentID = " & cboDepartment.SelectedValue

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboDepartmentalActivity

            .DataSource = ds
            .DataValueField = "DepartmentalPlanActivityID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub cboProgramme_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProgramme.SelectedIndexChanged

        Dim qry As String = " SELECT DISTINCT dbo.Appointments.ActivityID, dbo.tblActivities.Description  FROM     dbo.Appointments INNER JOIN dbo.tblActivities 
                             ON dbo.Appointments.ActivityID = dbo.tblActivities.ActivityID   WHERE  dbo.Appointments.ProjectId = " & cboProgramme.SelectedValue

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With cboRelatedAnnualPlanActivity

            .DataSource = ds
            .DataValueField = "ActivityID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = "INSERT tblIndividualOperatingPlan (UserID, DepartmentID,ProjectID, FromDate,toDate,descriptionOfTask, activityStatusID,
                             comments,dateCaptured)  VALUES  (" & CookiesWrapper.thisUserID & ", " & cboDepartment.SelectedValue & ", " & cboProgramme.SelectedValue & ", 
                             '" & radFromDate.SelectedDate & "','" & radToDate.SelectedDate & "', '" & txtTask.Text & "', " & cboActivityStatus.SelectedValue & ",
                            '" & txtComments.Text & "','" & Now & "') "

        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Task successfully saved.", MessageTypeEnum.Information)
            loadGrid()
        Catch ex As Exception

            ShowMessage(ex.Message, MessageTypeEnum.Error)

        End Try

    End Sub

    Private Sub loadGrid()

        Dim qry As String = "SELECT dbo.luDepartments.Description AS Department, dbo.tblProjects.Name AS Project, dbo.tblUsers.UserFirstName + ' ' + dbo.tblUsers.UserSurname AS Name, dbo.tblIndividualOperatingPlan.FromDate, 
                  dbo.tblIndividualOperatingPlan.toDate AS ToDate, dbo.tblIndividualOperatingPlan.descriptionOfTask, dbo.luAnnualPlanActivityStatus.Description AS ActivityStatus, dbo.tblIndividualOperatingPlan.comments
                  FROM     dbo.tblIndividualOperatingPlan INNER JOIN   dbo.tblUsers ON dbo.tblIndividualOperatingPlan.UserID = dbo.tblUsers.UserID INNER JOIN
                  dbo.luAnnualPlanActivityStatus ON dbo.tblIndividualOperatingPlan.activityStatusID = dbo.luAnnualPlanActivityStatus.AnnualPlanActivityStatusID LEFT OUTER JOIN
                  dbo.tblProjects ON dbo.tblIndividualOperatingPlan.ProjectID = dbo.tblProjects.Project LEFT OUTER JOIN  dbo.luDepartments ON dbo.tblIndividualOperatingPlan.DepartmentID = dbo.luDepartments.DepartmentID
                  WHERE  (dbo.tblIndividualOperatingPlan.UserID = " & CookiesWrapper.thisUserID & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With radFileListing
            .DataSource = ds
            .DataBind()
        End With

    End Sub

End Class