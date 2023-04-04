
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions
Public Class StrategicObjectiveStrategicOutcome
#Region "Variables"

    Protected mObjectiveOutcomeID As Long
    Protected mObjectiveID As Long
    Protected mOutcomeID As Long
    Protected mCreatedBy As Long
    Protected mUpdatedBy As Long
    Protected mCreatedDate As String
    Protected mUpdatedDate As String

    Protected db As Database
    Protected mConnectionName As String
    Protected mObjectUserID As Long

    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

#End Region

#Region "Properties"

    Public ReadOnly Property Database() As Database
        Get
            Return db
        End Get
    End Property

    Public ReadOnly Property OwnerType() As String
        Get
            Return Me.GetType.Name
        End Get
    End Property

    Public ReadOnly Property ConnectionName() As String
        Get
            Return mConnectionName
        End Get
    End Property

    Public Property ObjectiveOutcomeID() As Long
        Get
            Return mObjectiveOutcomeID
        End Get
        Set(ByVal value As Long)
            mObjectiveOutcomeID = value
        End Set
    End Property

    Public Property ObjectiveID() As Long
        Get
            Return mObjectiveID
        End Get
        Set(ByVal value As Long)
            mObjectiveID = value
        End Set
    End Property

    Public Property OutcomeID() As Long
        Get
            Return mOutcomeID
        End Get
        Set(ByVal value As Long)
            mOutcomeID = value
        End Set
    End Property

    Public Property CreatedBy() As Long
        Get
            Return mCreatedBy
        End Get
        Set(ByVal value As Long)
            mCreatedBy = value
        End Set
    End Property

    Public Property UpdatedBy() As Long
        Get
            Return mUpdatedBy
        End Get
        Set(ByVal value As Long)
            mUpdatedBy = value
        End Set
    End Property

    Public Property CreatedDate() As String
        Get
            Return mCreatedDate
        End Get
        Set(ByVal value As String)
            mCreatedDate = value
        End Set
    End Property

    Public Property UpdatedDate() As String
        Get
            Return mUpdatedDate
        End Get
        Set(ByVal value As String)
            mUpdatedDate = value
        End Set
    End Property

#End Region

#Region "Methods"

#Region "Constructors"

    Public Sub New(ByVal ConnectionName As String, ByVal ObjectUserID As Long)

        mObjectUserID = ObjectUserID
        mConnectionName = ConnectionName
        db = New DatabaseProviderFactory().Create(ConnectionName)

    End Sub

#End Region

    Public Sub Clear()

        ObjectiveOutcomeID = 0
        mObjectiveID = 0
        mOutcomeID = 0
        mCreatedBy = mObjectUserID
        mUpdatedBy = 0
        mCreatedDate = ""
        mUpdatedDate = ""

    End Sub

#Region "Retrieve Overloads"

    Public Overridable Function Retrieve() As Boolean

        Return Me.Retrieve(mObjectiveOutcomeID)

    End Function

    Public Overridable Function Retrieve(ByVal ObjectiveOutcomeID As Long) As Boolean

        Dim sql As String

        If ObjectiveOutcomeID > 0 Then
            sql = "SELECT * FROM tblStrategicObjectiveStrategicOutcomes WHERE StrategicObjectiveStrategicOutcomeID = " & ObjectiveOutcomeID
        Else
            sql = "SELECT * FROM tblStrategicObjectiveStrategicOutcomes WHERE StrategicObjectiveStrategicOutcomeID = " & mObjectiveOutcomeID
        End If

        Return Retrieve(sql)

    End Function

    Protected Overridable Function Retrieve(ByVal sql As String) As Boolean

        Try

            Dim dsRetrieve As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If dsRetrieve IsNot Nothing AndAlso dsRetrieve.Tables.Count > 0 AndAlso dsRetrieve.Tables(0).Rows.Count > 0 Then

                LoadDataRecord(dsRetrieve.Tables(0).Rows(0))

                dsRetrieve = Nothing
                Return True

            Else

                log.Error("Records not Found")

                Return False

            End If

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

    Public Overridable Function GetObjectiveOutcomes() As System.Data.DataSet

        Return GetObjectiveOutcomes(mObjectiveOutcomeID)

    End Function

    Public Overridable Function GetObjectiveOutcomes(ByVal ObjectiveOutcomeID As Long) As DataSet

        Dim sql As String

        If ObjectiveOutcomeID > 0 Then
            sql = "SELECT * FROM StrategicObjectiveStrategicOutcomes WHERE StrategicObjectiveStrategicOutcomeID = " & ObjectiveOutcomeID
        Else
            sql = "SELECT * FROM StrategicObjectiveStrategicOutcomes WHERE StrategicObjectiveStrategicOutcomeID = " & mObjectiveOutcomeID
        End If

        Return GetObjectiveOutcomes(sql)

    End Function

    Protected Overridable Function GetObjectiveOutcomes(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)

        With Record

            mObjectiveOutcomeID = Catchnull(.Item("StrategicObjectiveStrategicOutcomeID"), 0)
            mObjectiveID = Catchnull(.Item("StrategicObjectiveID"), 0)
            mOutcomeID = Catchnull(.Item("StrategicOutcomeID"), 0)
            mCreatedBy = Catchnull(.Item("CreatedBy"), 0)
            mUpdatedBy = Catchnull(.Item("UpdatedBy"), 0)
            mCreatedDate = Catchnull(.Item("CreatedDate"), "")
            mUpdatedDate = Catchnull(.Item("UpdatedDate"), "")

        End With

    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@StrategicObjectiveStrategicOutcomeID", DbType.Int32, mObjectiveOutcomeID)
        db.AddInParameter(cmd, "@ObjectiveID", DbType.Int32, mObjectiveID)
        db.AddInParameter(cmd, "@OutcomeID", DbType.Int32, mOutcomeID)
        db.AddInParameter(cmd, "@UpdatedBy", DbType.Int32, mObjectUserID)

    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_StrategicObjectiveStrategicOutcomes")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mObjectiveOutcomeID = ds.Tables(0).Rows(0)(0)

            End If

            Return True

        Catch ex As Exception

            log.Error(ex)
            Return False

        End Try

    End Function

#End Region

#Region "Delete"

    Public Overridable Function Delete() As Boolean

        'Return Delete("UPDATE tblObjectiveOutcomes SET Deleted = 1 WHERE ObjectiveOutcomeID = " & mObjectiveOutcomeID) 
        Return Delete("DELETE FROM tblStrategicObjectiveStrategicOutcomeID WHERE StrategicObjectiveStrategicOutcomeID = " & mObjectiveOutcomeID)

    End Function

    Public Function DeleteEntries() As Boolean

        'Return Delete("UPDATE tblObjectiveOutcomes SET Deleted = 1 WHERE ObjectiveOutcomeID = " & mObjectiveOutcomeID) 
        Return Delete("DELETE FROM tblStrategicObjectiveStrategicOutcomeID WHERE StrategicObjectiveStrategicOutcomeID = " & mObjectiveID & " AND OutcomeID = " & mOutcomeID)

    End Function

    Protected Overridable Function Delete(ByVal DeleteSQL As String) As Boolean

        Try

            db.ExecuteNonQuery(CommandType.Text, DeleteSQL)
            Return True

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

#End Region

#End Region

End Class
