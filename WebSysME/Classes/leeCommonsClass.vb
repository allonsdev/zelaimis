Imports System
Imports System.Collections.Generic
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections
Imports System.Configuration
Imports System.Web
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Public Class leeCommonsClass
    'insertRecord
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Protected db As Database

    Public ReadOnly Property Database() As Database
        Get
            Return db
        End Get
    End Property
    Protected mConnectionName As String
    Public ReadOnly Property ConnectionName() As String
        Get
            Return mConnectionName
        End Get
    End Property

    Public Sub New(ByVal ConnectionName As String)

        mConnectionName = ConnectionName
        Dim factory As DatabaseProviderFactory = New DatabaseProviderFactory()
        db = factory.Create(ConnectionName)

    End Sub
    Private mConnectionString As String
    Property ConnectionString As String
        Get
            Return mConnectionString
        End Get
        Set(ByVal value As String)
            mConnectionString = value
        End Set
    End Property

    Public Function ExecuteNonQRY(qrySTR As String) As Integer
        Dim conn As New SqlConnection(ConnectionString)
        Dim cmd As New SqlCommand(qrySTR, conn)
        cmd.CommandType = CommandType.Text

        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            Return 1
        Catch
            Return 0
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Dispose()
            cmd.Dispose()

        End Try
    End Function

    Public Function RecordExists(qrySTR As String) As Boolean
        Dim conn As New SqlConnection(ConnectionString)
        Dim cmd As New SqlCommand(qrySTR, conn)
        cmd.CommandType = CommandType.Text

        Try
            conn.Open()
            cmd.ExecuteNonQuery()

            Dim ds As DataSet = db.ExecuteDataSet(qrySTR)
            If ds.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If
        Catch
            Return False
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Dispose()
            cmd.Dispose()

        End Try
    End Function

    Public Function ExecuteDsQRY(qrySTR As String) As DataSet
        Dim conn As New SqlConnection(ConnectionString)
        Dim cmd As New SqlCommand(qrySTR, conn)
        cmd.CommandType = CommandType.Text

        Try
            conn.Open()

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qrySTR)
            Return ds

        Catch
            Return Nothing
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Dispose()
            cmd.Dispose()
        End Try
    End Function

    Public Sub loadComboBox(cbo As DropDownList, qry As String, textField As String, valueField As String)
        Try
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With cbo
                Try
                    .DataSource = ds
                    .DataTextField = textField
                    .DataValueField = valueField
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0
                Catch ex As Exception
                    log.Error(ex.Message)
                End Try
            End With
        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub

End Class