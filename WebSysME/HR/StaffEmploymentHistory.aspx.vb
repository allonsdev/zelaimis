Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class StaffEmploymentHistory1
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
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
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("id")) Then
                txtStaffID.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))
                loadStaffDetails()
                loadGrid()
                ' loadStaffBankingDetails()
            End If
        End If
    End Sub

    Private Sub loadStaffDetails()

        Dim qry As String = "SELECT Firstname, Surname, NationalIDNumber, ContactNo  FROM  tblStaffMembers  WHERE StaffID = " & Val(txtStaffID.Text)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtName.Text = ds.Tables(0).Rows(0).Item("Firstname")
                txtSurname.Text = ds.Tables(0).Rows(0).Item("Surname")
                txtNationalIDNumber.Text = ds.Tables(0).Rows(0).Item("NationalIDNumber")
                txtContactNumber.Text = ds.Tables(0).Rows(0).Item("ContactNo")
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = "INSERT tblStaffEmploymentHistory (StaffID, FromDate, ToDate,Organization,PositionHeld,RolePlayed)
                            VALUES (" & txtStaffID.Text & ", '" & radFromDate.SelectedDate & "', '" & radFromDate.SelectedDate & "','" & txtOrganization.Text & "','" & txtPositionHeld.Text & "','" & txtRole.Text & "')"
        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Employment history entry successfully saved.", MessageTypeEnum.Information)
            loadGrid()
        Catch ex As Exception
            ShowMessage("Error while trying to save entry: " & ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub loadGrid()

        Dim qry As String = "SELECT EntryID, FromDate,ToDate, Organization, PositionHeld, RolePlayed  FROM tblStaffEmploymentHistory WHERE StaffID =  " & Val(txtStaffID.Text)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Session("EmpHistory") = ds

        With radEmploymentHistory
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Protected Sub radEmploymentHistory_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radEmploymentHistory.NeedDataSource

        radEmploymentHistory.DataSource = Session("EmpHistory")

    End Sub

    Private Sub radEmploymentHistory_InsertCommand(sender As Object, e As GridCommandEventArgs) Handles radEmploymentHistory.InsertCommand

        If e.CommandName = "cmdDelete" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radEmploymentHistory.Items(index1)
            Dim EntryID As Integer

            EntryID = Server.HtmlDecode(item1("EntryID").Text)

            Dim qry As String = "DELETE FROM tblStaffEmploymentHistory  WHERE EntryID = " & EntryID

            db.ExecuteNonQuery(CommandType.Text, qry)

            loadGrid()

        End If

    End Sub
End Class