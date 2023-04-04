Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class StaffJobDetails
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

            With cboDepartment

                .DataSource = objLookup.Lookup("luDepartments", "DepartmentID", "Description").Tables(0)
                .DataValueField = "DepartmentID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboPosition

                .DataSource = objLookup.Lookup("luStaffPosition", "PositionID", "Description").Tables(0)
                .DataValueField = "PositionID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            Dim qry As String = "SELECT [StaffID], [StaffFullName]   FROM [dbo].[tblStaffMembers]  where issupervisor = 1 "


            With cboSupervisor

                .DataSource = db.ExecuteDataSet(CommandType.Text, qry)
                .DataValueField = "StaffID"
                .DataTextField = "StaffFullName"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            If Not IsNothing(Request.QueryString("id")) Then
                txtStaffID.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))
                loadStaffDetails()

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

End Class