Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class GroupsListing
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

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


    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            loadGrid()
        End If

    End Sub
    Private Sub loadGrid()

        Dim objGroups As New BusinessLogic.Groups(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With radGroupListing

            .DataSource = objGroups.RetrieveAll().Tables(0)
            .DataBind()

            Session("GroupListing") = .DataSource

        End With

    End Sub
    Private Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        Response.Redirect("~/GroupsDetails.aspx")

    End Sub

    Private Sub radGroupListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radGroupListing.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radGroupListing.Items(index)

            Select Case e.CommandName

                Case "View"

                    Response.Redirect("~/GroupsDetails.aspx?id=" & objUrlEncoder.Encrypt(Server.HtmlDecode(item("GroupID").Text)))

                Case "Delete"
                    Try
                        Dim groupID As Long = Val(Server.HtmlDecode(item("GroupID").Text))

                        db.ExecuteNonQuery(CommandType.Text, "DELETE FROM tblGroups WHERE GroupID = " & groupID)

                        loadGrid()

                        ShowMessage("Group deleted successfully.", MessageTypeEnum.Information)

                    Catch ex As Exception

                    End Try
            End Select

        End If




    End Sub

    Private Sub radGroupListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radGroupListing.NeedDataSource

        radGroupListing.DataSource = Session("GroupListing")

    End Sub

End Class