
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI

Public Class DepartmentalPlanDetails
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

            Dim ctr As Integer = Year(Today)

            For ctrx = ctr To (ctr + 4)
                With cboYear
                    .Items.Add(ctrx)
                End With
            Next

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboDepartmentalActivity

                .DataSource = objLookup.Lookup("luDepartmentalPlanActivities", "DepartmentalPlanActivityID", "Description").Tables(0)
                .DataValueField = "DepartmentalPlanActivityID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboRelatedAnnualPlanActivity

                .DataSource = objLookup.Lookup("luAnnualPlanActivities", "AnnualPlanActivityID", "Description").Tables(0)
                .DataValueField = "AnnualPlanActivityID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboQuarter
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

            With cboDepartment

                .DataSource = objLookup.Lookup("luDepartments", "DepartmentID", "Description").Tables(0)
                .DataValueField = "DepartmentID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            loadGrid()

        End If

    End Sub
    Private Sub loadGrid()

        Dim qry As String = "SELECT TOP (100) PERCENT DP.EntryID, DP.yYear AS Year, DP.qQuarter AS Quarter, DPT.Description AS Department, DA.Description AS DepartmentalPlanActivity, APS.Description AS ActivityStatus, DP.txtComments AS Comments
                            FROM     dbo.tblDepartmentalPlans AS DP INNER JOIN
                            dbo.luDepartments AS DPT ON DP.DepartmentID = DPT.DepartmentID INNER JOIN
                            dbo.luDepartmentalPlanActivities AS DA ON DP.DepartmentalPlanActivityID = DA.DepartmentalPlanActivityID INNER JOIN
                            dbo.luAnnualPlanActivityStatus AS APS ON DP.ActivityStatusID = APS.AnnualPlanActivityStatusID
                            ORDER BY Year, Quarter, Department"


        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Session("DepartmentalPlans") = ds

        With radFileListing
            .DataSource = ds
            .DataBind()
        End With


    End Sub
    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = "INSERT tblDepartmentalPlans (yYear,qQuarter,DepartmentID, DepartmentalPlanActivityID, ActivityStatusID, txtComments, capturedBy)   
                            VALUES (" & cboYear.SelectedValue & "," & cboQuarter.SelectedValue & "," & cboDepartment.SelectedValue &
                            ", " & cboDepartmentalActivity.SelectedValue & ", " & cboActivityStatus.SelectedValue & ", '" & txtComments.Text & "', " & CookiesWrapper.thisUserID & ")"

        Try

            db.ExecuteNonQuery(CommandType.Text, qry)

            ShowMessage("Departmental activity successfully saved.", MessageTypeEnum.Information)

            loadGrid()

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub radFileListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radFileListing.NeedDataSource

        radFileListing.DataSource = Session("DepartmentalPlans")

    End Sub

End Class