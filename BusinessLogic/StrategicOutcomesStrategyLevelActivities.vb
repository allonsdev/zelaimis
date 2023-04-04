Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions


Public Class StrategicOutcomesStrategyLevelActivities
#Region "Variables"

    Protected mOutcomeActivityID As Long
    Protected mActivityID As Long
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

    Public Property OutcomeActivityID() As Long
        Get
            Return mOutcomeActivityID
        End Get
        Set(ByVal value As Long)
            mOutcomeActivityID = value
        End Set
    End Property

    Public Property ActivityID() As Long
        Get
            Return mActivityID
        End Get
        Set(ByVal value As Long)
            mActivityID = value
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

        OutcomeActivityID = 0
        mActivityID = 0
        mOutcomeID = 0
        mCreatedBy = mObjectUserID
        mUpdatedBy = 0
        mCreatedDate = ""
        mUpdatedDate = ""

    End Sub

#Region "Retrieve Overloads"

    Public Overridable Function Retrieve() As Boolean

        Return Me.Retrieve(mOutcomeActivityID)

    End Function

    Public Overridable Function Retrieve(ByVal OutcomeActivityID As Long) As Boolean

        Dim sql As String

        If OutcomeActivityID > 0 Then
            sql = "SELECT * FROM [tblStrategicOutcomesStrategicActivities] WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID
        Else
            sql = "SELECT * FROM [tblStrategicOutcomesStrategicActivities] WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID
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

    Public Overridable Function GetOutcomeActivities() As System.Data.DataSet

        Return GetOutcomeActivities(mOutcomeActivityID)

    End Function

    Public Overridable Function GetOutcomeActivities(ByVal OutcomeActivityID As Long) As DataSet

        Dim sql As String

        If OutcomeActivityID > 0 Then
            sql = "SELECT * FROM [tblStrategicOutcomesStrategicActivities] WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID
        Else
            sql = "SELECT * FROM [tblStrategicOutcomesStrategicActivities] WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID
        End If

        Return GetOutcomeActivities(sql)

    End Function

    Protected Overridable Function GetOutcomeActivities(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)

        With Record

            mOutcomeActivityID = Catchnull(.Item("StrategicObjectiveStrategicOutcomeID"), 0)
            mActivityID = Catchnull(.Item("StrategicActivityID"), 0)
            mOutcomeID = Catchnull(.Item("StrategicOutcomeID"), 0)
            mCreatedBy = Catchnull(.Item("CreatedBy"), 0)
            mUpdatedBy = Catchnull(.Item("UpdatedBy"), 0)
            mCreatedDate = Catchnull(.Item("CreatedDate"), "")
            mUpdatedDate = Catchnull(.Item("UpdatedDate"), "")

        End With


    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@StrategicOutcomesStrategicActivityID", DbType.Int32, mOutcomeActivityID)
        db.AddInParameter(cmd, "@ActivityID", DbType.Int32, mActivityID)
        db.AddInParameter(cmd, "@OutcomeID", DbType.Int32, mOutcomeID)
        db.AddInParameter(cmd, "@UpdatedBy", DbType.Int32, mObjectUserID)

    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("[sp_Save_StrategicOutcomesStrategicActivity]")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mOutcomeActivityID = ds.Tables(0).Rows(0)(0)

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
        Return Delete("DELETE FROM tblStrategicOutcomesStrategicActivities WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID)

    End Function

    Public Function DeleteEntries() As Boolean

        'Return Delete("UPDATE tblObjectiveOutcomes SET Deleted = 1 WHERE ObjectiveOutcomeID = " & mObjectiveOutcomeID) 
        Return Delete("DELETE FROM tblStrategicOutcomesStrategicActivities   WHERE [StrategicOutcomesStrategicActivityID] = " & OutcomeActivityID)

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
