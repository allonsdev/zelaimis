
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectGoal
    Inherits System.Web.UI.UserControl
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private objCustomFields As New BusinessLogic.CustomFields.CustomFieldsManager("ConnectionString", CookiesWrapper.thisUserID)
    Private ProjectID As Long


    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database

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
    Private Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init

        If Not IsNothing(Request.QueryString("id")) Then

            ProjectID = objUrlEncoder.Decrypt(Request.QueryString("id"))

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If ProjectID > 0 Then loadProjectGoal(ProjectID)

    End Sub

    Private Sub loadProjectGoal(ByVal ProjectID As Long)

        Dim qry As String = "SELECT FinalGStatement  FROM [dbo].[tblProjects]   WHERE [Project] =  " & ProjectID

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                txtFinalGStatement.Text = .Item("FinalGStatement")
            End With
        End If

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim qry As String = "UPDATE   tblProjects   SET   FinalGStatement  = '" & txtFinalGStatement.Text & "'    WHERE  [Project] =  " & ProjectID

        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Project Goal successfully saved.", MessageTypeEnum.Information)
        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub



End Class