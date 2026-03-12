Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions
Public Class ActivityFacilitators

#Region "Variables"

    Protected mAppointmentFacilitatorID As Long
    Protected mAppointmentID As Long
    Protected mFacilitatorID As Long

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

    Public Property AppointmentFacilitatorID() As Long
        Get
            Return mAppointmentFacilitatorID
        End Get
        Set(ByVal value As Long)
            mAppointmentFacilitatorID = value
        End Set
    End Property

    Public Property AppointmentID() As Long
        Get
            Return mAppointmentID
        End Get
        Set(ByVal value As Long)
            mAppointmentID = value
        End Set
    End Property

    Public Property FacilitatorID() As Long
        Get
            Return mFacilitatorID
        End Get
        Set(ByVal value As Long)
            mFacilitatorID = value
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

        AppointmentFacilitatorID = 0
        mAppointmentID = 0
        mFacilitatorID = 0

    End Sub

#Region "Retrieve Overloads"

    Public Overridable Function Retrieve() As Boolean

        Return Me.Retrieve(mAppointmentFacilitatorID)

    End Function

    Public Overridable Function Retrieve(ByVal ObjectiveOutcomeID As Long) As Boolean

        Dim sql As String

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

                log.Error("AppointmentFacilitators not found.")

                Return False

            End If

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

    Public Overridable Function GetAppointmentFacilitators(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)

        With Record

            mAppointmentFacilitatorID = Catchnull(.Item("AppointmentFacilitatorID"), 0)
            mAppointmentID = Catchnull(.Item("AppointmentID"), 0)
            mFacilitatorID = Catchnull(.Item("FacilitatorID"), 0)

        End With

    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@AppointmentFacilitatorID", DbType.Int32, mAppointmentFacilitatorID)
        db.AddInParameter(cmd, "@AppointmentID", DbType.Int32, mAppointmentID)
        db.AddInParameter(cmd, "@FacilitatorID", DbType.Int32, mFacilitatorID)

    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_AppointmentFacilitators")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mAppointmentFacilitatorID = ds.Tables(0).Rows(0)(0)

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
        'Return Delete("DELETE FROM tblObjectiveOutcomes WHERE ObjectiveOutcomeID = " & mObjectiveOutcomeID)

    End Function

    Public Function DeleteEntries() As Boolean

        Return Delete("DELETE FROM [dbo].[tblAppointmentFacilitators] WHERE AppointmentID = " & mAppointmentID & " AND FacilitatorID = " & mFacilitatorID)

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
