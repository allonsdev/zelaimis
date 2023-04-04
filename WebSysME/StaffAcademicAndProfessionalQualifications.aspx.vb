Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class StaffAcademicAndProfessionalQualifications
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
            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboQLevel

                .DataSource = objLookup.Lookup("luAcademicAndProfessionalQualificationLevels", "LevelID", "QLevel").Tables(0)
                .DataValueField = "LevelID"
                .DataTextField = "QLevel"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboYearAttained
                For ctr = 1980 To Year(Now)
                    .Items.Add(ctr)
                Next
            End With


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
    Private Sub loadGrid()

        Dim qry As String = "SELECT Q.EntryID, L.QLevel AS Level, Q.Institution, Q.Qualification, Q.YearAttained, Q.CertificateFileID AS FileID
                             FROM     dbo.tblStaffQualifications AS Q INNER JOIN dbo.luAcademicAndProfessionalQualificationLevels AS L ON Q.LevelID = L.LevelID
                             WHERE  (Q.StaffID = " & Val(txtStaffID.Text) & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Session("Qualifications") = ds

        With radQualifications
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        'CertificateFileID

        Dim qry As String = "INSERT tblStaffQualifications (StaffID,LevelID,Institution, Qualification, YearAttained, CertificateFileID,
                            CapturedBy,DateCaptured)  VALUES   (" & Val(txtStaffID.Text) & "," & cboQLevel.SelectedValue & ",'" & txtinstitution.Text &
                            "', '" & txtQualification.Text & "', " & Val(cboYearAttained.Text) & ", 0,
                            " & CookiesWrapper.thisUserID & ",'" & Now & "')"
        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Qualification entry saved successfully.", MessageTypeEnum.Information)
            loadGrid()
        Catch ex As Exception
            ShowMessage("Qualification entry could not be saved: " & ex.Message, MessageTypeEnum.Information)
        End Try

    End Sub

    Protected Sub radQualifications_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radQualifications.NeedDataSource

        radQualifications.DataSource = Session("Qualifications")

    End Sub

    Private Sub radQualifications_InsertCommand(sender As Object, e As GridCommandEventArgs) Handles radQualifications.InsertCommand



    End Sub

    Private Sub radQualifications_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radQualifications.ItemCommand

        If e.CommandName = "cmdDelete" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radQualifications.Items(index1)
            Dim EntryID As Integer

            EntryID = Server.HtmlDecode(item1("EntryID").Text)

            Dim qry As String = "DELETE FROM tblStaffQualifications  WHERE EntryID = " & EntryID

            db.ExecuteNonQuery(CommandType.Text, qry)

            loadGrid()

        End If

    End Sub

End Class