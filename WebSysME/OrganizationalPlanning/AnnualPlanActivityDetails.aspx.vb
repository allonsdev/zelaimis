Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI

Public Class AnnualPlanActivityDetails
    Inherits System.Web.UI.Page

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

            With cboActivity

                .DataSource = objLookup.Lookup("luAnnualPlanActivities", "AnnualPlanActivityID", "Description").Tables(0)
                .DataValueField = "AnnualPlanActivityID"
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

            With cboFromMonth
                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

            With cboToMonth
                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

            loadGrid()

        End If

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = " INSERT  tblAnnualPlanDetails   ( yYear,ActivityID ,FromMonth ,ToMonth ,ActivityStatusID ,Comments) 
                     VALUES (" & cboYear.Text & "," & cboActivity.SelectedValue & "," & cboFromMonth.SelectedValue &
                     "," & cboToMonth.SelectedValue & "," & cboActivityStatus.SelectedValue & ",'" & txtComments.Text & "')"

        db.ExecuteNonQuery(CommandType.Text, qry)

        ShowMessage("Annual activity saved successfully.", MessageTypeEnum.Information)

        loadGrid()

    End Sub
    Private Sub loadGrid()

        Dim qry As String = "SELECT dbo.tblAnnualPlanDetails.EntryID, dbo.tblAnnualPlanDetails.yYear AS Year, dbo.tblAnnualPlanDetails.FromMonth, dbo.tblAnnualPlanDetails.ToMonth, dbo.tblAnnualPlanDetails.Comments, 
                  dbo.luAnnualPlanActivities.Description AS Activity, dbo.luAnnualPlanActivityStatus.Description AS ActivityStatus
                   FROM     dbo.tblAnnualPlanDetails INNER JOIN
                  dbo.luAnnualPlanActivities ON dbo.tblAnnualPlanDetails.ActivityID = dbo.luAnnualPlanActivities.AnnualPlanActivityID INNER JOIN
                  dbo.luAnnualPlanActivityStatus ON dbo.tblAnnualPlanDetails.ActivityStatusID = dbo.luAnnualPlanActivityStatus.AnnualPlanActivityStatusID"
        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With radFileListing
            .DataSource = ds
            .DataBind()
        End With

    End Sub

End Class


