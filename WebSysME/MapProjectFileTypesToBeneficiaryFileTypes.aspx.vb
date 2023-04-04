Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class MapProjectFileTypesToBeneficiaryFileTypes
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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
            loadProjectFileTypes()
            tickExistingProjectFiles()
        End If
    End Sub

    Private Sub loadProjectFileTypes()

        Dim qry As String = "SELECT [FileTypeID], [Description] AS FileType FROM [dbo].[luFileTypes] ORDER BY [Description]"

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        With gwList
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Private Sub saveFromCheckGrid()

        Dim sql As String = ""
        Try
            obj.ConnectionString = con

            For Each gridRow As GridDataItem In gwList.Items

                sql = "DELETE FROM [dbo].[tblBeneficiaryFileTypes] WHERE [ProjectFileTypeId] = '" & gridRow("FileTypeID").Text & "'"
                obj.ExecuteNonQRY(sql)

                If gridRow.Selected Then
                    sql = "INSERT [dbo].[tblBeneficiaryFileTypes]   ([ProjectFileTypeId]) " &
                          " VALUES('" & gridRow("FileTypeID").Text & "')"
                    obj.ExecuteNonQRY(sql)
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub tickExistingProjectFiles()

        Dim sql As String = ""
        Dim ds As DataSet = Nothing

        Try
            obj.ConnectionString = con

            For Each gridRow As GridDataItem In gwList.Items

                sql = "SELECT * FROM [dbo].[tblBeneficiaryFileTypes] WHERE [ProjectFileTypeId] = " & gridRow("FileTypeID").Text

                ds = obj.ExecuteDsQRY(sql)

                If ds.Tables(0).Rows.Count > 0 Then
                    gridRow.Selected = True
                End If
            Next

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cmdMap_Click(sender As Object, e As EventArgs) Handles cmdMap.Click
        saveFromCheckGrid()
    End Sub

End Class