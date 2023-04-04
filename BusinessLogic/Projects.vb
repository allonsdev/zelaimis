Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions

Public Class Projects

#Region "Variables"

    Protected mProject As Long
    Protected mProjectCode As String
    Protected mKeyChangePromiseID As Long
    Protected mProjectManager As Long
    Protected mTargetedNoOfBeneficiaries As Long
    Protected mActualBeneficiaries As Long
    Protected mCreatedBy As Long
    Protected mUpdatedBy As Long
    Protected mStartDate As String
    Protected mFinalEvlDate As String
    Protected mEndDate As String
    Protected mCreatedDate As String
    Protected mUpdatedDate As String
    Protected mProjectBudget As Decimal
    Protected mName As String
    Protected mStrategicObjectiveID As Long
    Protected mAcronym As String
    Protected mProjectDocument As String
    Protected mFinalGStatement As String
    Protected mObjective As String
    Protected mBenDescription As String
    Protected mStakeholderDescription As String
    Protected mProgrammeId As Long
    Protected mCountryId As Long
    Protected mBoys As Long
    Protected mGirls As Long
    Protected mMen As Long
    Protected mWomen As Long
    Protected mProjectActiveStatusID As Long

    Protected mTotalProjectBudget As Long
    Protected mTotalBudgetReceived As Long
    Protected mTotalBudgetSpent As Long

    Protected db As Database
    Protected mConnectionName As String
    Protected mObjectUserID As Long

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

    Public Property Project() As Long
        Get
            Return mProject
        End Get
        Set(ByVal value As Long)
            mProject = value
        End Set
    End Property

    Public Property ProjectCode() As String
        Get
            Return mProjectCode
        End Get
        Set(ByVal value As String)
            mProjectCode = value
        End Set
    End Property

    Public Property KeyChangePromiseID() As Long
        Get
            Return mKeyChangePromiseID
        End Get
        Set(ByVal value As Long)
            mKeyChangePromiseID = value
        End Set
    End Property

    Public Property ProjectManager() As Long
        Get
            Return mProjectManager
        End Get
        Set(ByVal value As Long)
            mProjectManager = value
        End Set
    End Property

    Public Property TargetedNoOfBeneficiaries() As Long
        Get
            Return mTargetedNoOfBeneficiaries
        End Get
        Set(ByVal value As Long)
            mTargetedNoOfBeneficiaries = value
        End Set
    End Property

    Public Property ActualBeneficiaries() As Long
        Get
            Return mActualBeneficiaries
        End Get
        Set(ByVal value As Long)
            mActualBeneficiaries = value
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

    Public Property StartDate() As String
        Get
            Return mStartDate
        End Get
        Set(ByVal value As String)
            mStartDate = value
        End Set
    End Property

    Public Property FinalEvlDate() As String
        Get
            Return mFinalEvlDate
        End Get
        Set(ByVal value As String)
            mFinalEvlDate = value
        End Set
    End Property

    Public Property EndDate() As String
        Get
            Return mEndDate
        End Get
        Set(ByVal value As String)
            mEndDate = value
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

    Public Property ProjectBudget() As Decimal
        Get
            Return mProjectBudget
        End Get
        Set(ByVal value As Decimal)
            mProjectBudget = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mName
        End Get
        Set(ByVal value As String)
            mName = value
        End Set
    End Property

    Public Property StrategicObjectiveID() As Long
        Get
            Return mStrategicObjectiveID
        End Get
        Set(ByVal value As Long)
            mStrategicObjectiveID = value
        End Set
    End Property

    Public Property Acronym() As String
        Get
            Return mAcronym
        End Get
        Set(ByVal value As String)
            mAcronym = value
        End Set
    End Property

    Public Property ProjectDocument() As String
        Get
            Return mProjectDocument
        End Get
        Set(ByVal value As String)
            mProjectDocument = value
        End Set
    End Property

    Public Property FinalGStatement() As String
        Get
            Return mFinalGStatement
        End Get
        Set(ByVal value As String)
            mFinalGStatement = value
        End Set
    End Property

    Public Property Objective() As String
        Get
            Return mObjective
        End Get
        Set(ByVal value As String)
            mObjective = value
        End Set
    End Property

    Public Property BenDescription() As String
        Get
            Return mBenDescription
        End Get
        Set(ByVal value As String)
            mBenDescription = value
        End Set
    End Property

    Public Property StakeholderDescription() As String
        Get
            Return mStakeholderDescription
        End Get
        Set(ByVal value As String)
            mStakeholderDescription = value
        End Set
    End Property


    Public Property ProgrammeId() As String
        Get
            Return mProgrammeId
        End Get
        Set(ByVal value As String)
            mProgrammeId = value
        End Set
    End Property

    Public Property CountryId() As String
        Get
            Return mCountryId
        End Get
        Set(ByVal value As String)
            mCountryId = value
        End Set
    End Property

    Public Property Boys() As String
        Get
            Return mBoys
        End Get
        Set(ByVal value As String)
            mBoys = value
        End Set
    End Property

    Public Property Girls() As String
        Get
            Return mGirls
        End Get
        Set(ByVal value As String)
            mGirls = value
        End Set
    End Property

    Public Property Men() As String
        Get
            Return mMen
        End Get
        Set(ByVal value As String)
            mMen = value
        End Set
    End Property

    Public Property Women() As String
        Get
            Return mWomen
        End Get
        Set(ByVal value As String)
            mWomen = value
        End Set
    End Property

    Public Property TotalProjectBudget() As Long
        Get
            Return mTotalProjectBudget
        End Get
        Set(ByVal value As Long)
            mTotalProjectBudget = value
        End Set
    End Property

    Public Property TotalBudgetReceived() As Long
        Get
            Return mTotalBudgetReceived
        End Get
        Set(ByVal value As Long)
            mTotalBudgetReceived = value
        End Set
    End Property

    Public Property TotalBudgetSpent() As Long
        Get
            Return mTotalBudgetSpent
        End Get
        Set(ByVal value As Long)
            mTotalBudgetSpent = value
        End Set
    End Property

    Public Property ProjectActiveStatusID() As Long
        Get
            Return mProjectActiveStatusID
        End Get
        Set(ByVal value As Long)
            mProjectActiveStatusID = value
        End Set
    End Property


#End Region

    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

#Region "Methods"

#Region "Constructors"

    Public Sub New(ByVal ConnectionName As String, ByVal ObjectUserID As Long)

        mObjectUserID = ObjectUserID
        mConnectionName = ConnectionName
        db = New DatabaseProviderFactory().Create(ConnectionName)

    End Sub

#End Region

    Public Sub Clear()

        Project = 0
        mProjectCode = ""
        mKeyChangePromiseID = 0
        mProjectManager = 0
        mTargetedNoOfBeneficiaries = 0
        mActualBeneficiaries = 0
        mCreatedBy = mObjectUserID
        mUpdatedBy = 0
        mStartDate = ""
        mFinalEvlDate = ""
        mEndDate = ""
        mCreatedDate = ""
        mUpdatedDate = ""
        mProjectBudget = 0.0
        mName = ""
        mStrategicObjectiveID = 0
        mAcronym = ""
        mProjectDocument = ""
        mFinalGStatement = ""
        mObjective = ""
        mBenDescription = ""
        mStakeholderDescription = ""
        mProgrammeId = 0
        mCountryId = 0
        mBoys = 0
        mGirls = 0
        mTotalProjectBudget = 0
        mTotalBudgetReceived = 0
        mTotalBudgetSpent = 0
        mMen = 0
        mWomen = 0
        mProjectActiveStatusID = 0

    End Sub

#Region "Retrieve Overloads"

    Public Overridable Function Retrieve() As Boolean

        Return Me.Retrieve(mProject)

    End Function

    Public Overridable Function Retrieve(ByVal ProjectID As Long) As Boolean

        Dim sql As String

        If ProjectID > 0 Then
            sql = "SELECT * FROM tblProjects WHERE Project = " & ProjectID
        Else
            sql = "SELECT * FROM tblProjects WHERE Project = " & mProject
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

                Return False

            End If

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

    Public Overridable Function GetProjects() As System.Data.DataSet

        Return GetProjects(mProject)

    End Function

    Public Overridable Function GetProjects(ByVal Project As Long) As DataSet

        Dim sql As String

        If Project > 0 Then
            sql = "SELECT * FROM tblProjects WHERE Project = " & Project
        Else
            sql = "SELECT * FROM tblProjects WHERE Project = " & mProject
        End If

        Return GetProjects(sql)

    End Function

    Protected Overridable Function GetProjects(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

    Public Function GetAllProjects(ByVal StatusID As Int16) As DataSet

        Dim sql As String = "SELECT * FROM tblProjects"

        If Val(StatusID) > 0 Then

            sql = "SELECT DISTINCT  P.Project, P.Name, P.Program, P.Acronym, P.ProjectDocument, CONVERT(VARCHAR(10), P.StartDate, 10) AS StartDate," &
               " CONVERT(VARCHAR(10), P.FinalEvlDate, 10) AS FinalEvlDate, CONVERT(VARCHAR(10), P.EndDate, 10) AS EndDate, " &
               " P.ProjectManager, P.FinalGStatement, P.Objective, P.BenDescription, P.TargetedNoOfBeneficiaries, P.ActualBeneficiaries, " &
               " P.ProjectBudget, P.StakeholderDescription, P.CreatedBy, P.CreatedDate, P.UpdatedBy, P.UpdatedDate, " &
               " P.IsActive, P.ProjectCode, P.TotalProjectBudget, P.TotalBudgetReceived, P.TotalBudgetSpent, P.Boys, P.Girls, " &
               " P.ProgrammeId, P.CountryId, dbo.luCountries.CountryName, dbo.tblProgrammeDetails.ProgrammeName, P.men, P.women, " &
               "    dbo.luProjectActiveStatus.Description AS ActiveStatus FROM     dbo.tblProjects AS P INNER JOIN " &
               "   dbo.tblStaffMemberProjects ON P.Project = dbo.tblStaffMemberProjects.projectId LEFT OUTER JOIN " &
               "   dbo.luProjectActiveStatus ON P.ProjectActiveStatusID = dbo.luProjectActiveStatus.ProjectActiveStatusID LEFT OUTER JOIN " &
               "   dbo.tblProgrammeDetails ON P.ProgrammeId = dbo.tblProgrammeDetails.ProgrammeID LEFT OUTER JOIN " &
               "   dbo.luCountries ON P.CountryId = dbo.luCountries.CountryID WHERE (dbo.luProjectActiveStatus.ProjectActiveStatusID = " & Val(StatusID) & ")  AND  (dbo.tblStaffMemberProjects.UserId = " & CookiesWrapper.thisUserID & ") "

        Else

            sql = "SELECT DISTINCT  P.Project, P.Name, P.Program, P.Acronym, P.ProjectDocument, CONVERT(VARCHAR(10), P.StartDate, 10) AS StartDate," &
               " CONVERT(VARCHAR(10), P.FinalEvlDate, 10) AS FinalEvlDate, CONVERT(VARCHAR(10), P.EndDate, 10) AS EndDate, " &
               " P.ProjectManager, P.FinalGStatement, P.Objective, P.BenDescription, P.TargetedNoOfBeneficiaries, P.ActualBeneficiaries, " &
               " P.ProjectBudget, P.StakeholderDescription, P.CreatedBy, P.CreatedDate, P.UpdatedBy, P.UpdatedDate, " &
               " P.IsActive, P.ProjectCode, P.TotalProjectBudget, P.TotalBudgetReceived, P.TotalBudgetSpent, P.Boys, P.Girls, " &
               " P.ProgrammeId, P.CountryId, dbo.luCountries.CountryName, dbo.tblProgrammeDetails.ProgrammeName, P.men, P.women, " &
               "    dbo.luProjectActiveStatus.Description AS ActiveStatus FROM     dbo.tblProjects AS P INNER JOIN " &
               "   dbo.tblStaffMemberProjects ON P.Project = dbo.tblStaffMemberProjects.projectId LEFT OUTER JOIN " &
               "   dbo.luProjectActiveStatus ON P.ProjectActiveStatusID = dbo.luProjectActiveStatus.ProjectActiveStatusID LEFT OUTER JOIN " &
               "   dbo.tblProgrammeDetails ON P.ProgrammeId = dbo.tblProgrammeDetails.ProgrammeID LEFT OUTER JOIN " &
               "   dbo.luCountries ON P.CountryId = dbo.luCountries.CountryID WHERE  (dbo.tblStaffMemberProjects.UserId = " & CookiesWrapper.thisUserID & ") "

        End If




        Return GetProjects(sql)


    End Function


    Public Function GetGlobalProjectCountryProjects(ByVal Project As Long) As DataSet
        'CONVERT(VARCHAR(10), dbo.CPD.EndDate, 10) AS EndDate
        Dim sql As String = "SELECT  CPD.countryProjectId, CPD.globalProjectId AS Project, dbo.luCountries.CountryName, CPD.countryProjectName AS " & _
                             " CountryProjectName, CPD.projectCode AS ProjectCode, dbo.tblStaffMembers.StaffFullName AS ProjectManager, " & _
                            " CPD.projectAcronym AS Acronym, CONVERT(VARCHAR(10), CPD.StartDate, 10) AS StartDate, CONVERT(VARCHAR(10), CPD.EndDate, 10) AS EndDate, CPD.totalNoOfTargetedDirectBens AS " & _
                            " [TotalDirectBeneficiaries], CPD.NoOfMaleBeneficiaries AS [TotalMales], CPD.NoOfFemaleBeneficiaries AS [TotalFemales] " & _
                            " FROM  dbo.tblCoutryProjectDetails AS CPD INNER JOIN  dbo.luCountries ON CPD.countryId = dbo.luCountries.CountryID INNER JOIN " & _
                            " dbo.tblStaffMembers ON CPD.projectManagerId = dbo.tblStaffMembers.StaffID  WHERE CPD.globalProjectId = " & Project

        Return GetProjects(sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)
        On Error Resume Next
        With Record

            mProject = Catchnull(.Item("Project"), 0)
            mProjectCode = Catchnull(.Item("ProjectCode"), "")
            mKeyChangePromiseID = Catchnull(.Item("KeyChangePromiseID"), 0)
            mProjectManager = Catchnull(.Item("ProjectManager"), 0)
            mTargetedNoOfBeneficiaries = Catchnull(.Item("TargetedNoOfBeneficiaries"), 0)
            mActualBeneficiaries = Catchnull(.Item("ActualBeneficiaries"), 0)
            mCreatedBy = Catchnull(.Item("CreatedBy"), 0)
            mUpdatedBy = Catchnull(.Item("UpdatedBy"), 0)
            mStartDate = Catchnull(.Item("StartDate"), "")
            mFinalEvlDate = Catchnull(.Item("FinalEvlDate"), "")
            mEndDate = Catchnull(.Item("EndDate"), "")
            mCreatedDate = Catchnull(.Item("CreatedDate"), "")
            mUpdatedDate = Catchnull(.Item("UpdatedDate"), "")
            mProjectBudget = Catchnull(.Item("ProjectBudget"), 0.0)
            mName = Catchnull(.Item("Name"), "")
            mStrategicObjectiveID = Catchnull(.Item("StrategicObjectiveID"), 0)
            mAcronym = Catchnull(.Item("Acronym"), "")
            mProjectDocument = Catchnull(.Item("ProjectDocument"), "")
            mFinalGStatement = Catchnull(.Item("FinalGStatement"), "")
            mObjective = Catchnull(.Item("Objective"), "")
            mBenDescription = Catchnull(.Item("BenDescription"), "")
            mStakeholderDescription = Catchnull(.Item("StakeholderDescription"), "")
            mProgrammeId = Catchnull(.Item("ProgrammeId"), "")
            mCountryId = Catchnull(.Item("CountryId"), "")
            mBoys = Catchnull(.Item("Boys"), "")
            mGirls = Catchnull(.Item("Girls"), "")
            mTotalProjectBudget = Catchnull(.Item("TotalProjectBudget"), "")
            mTotalBudgetReceived = Catchnull(.Item("TotalBudgetReceived"), "")
            mTotalBudgetSpent = Catchnull(.Item("TotalBudgetSpent"), "")
            mMen = Catchnull(.Item("Men"), "")
            mWomen = Catchnull(.Item("Women"), "")
            mProjectActiveStatusID = Catchnull(.Item("ProjectActiveStatusID"), "")
        End With

    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@Project", DbType.Int32, mProject)
        db.AddInParameter(cmd, "@ProjectCode", DbType.String, mProjectCode)
        db.AddInParameter(cmd, "@KeyChangePromiseID", DbType.Int32, mKeyChangePromiseID)
        db.AddInParameter(cmd, "@ProjectManager", DbType.Int32, mProjectManager)
        db.AddInParameter(cmd, "@TargetedNoOfBeneficiaries", DbType.Int32, mTargetedNoOfBeneficiaries)
        db.AddInParameter(cmd, "@ActualBeneficiaries", DbType.Int32, mActualBeneficiaries)
        db.AddInParameter(cmd, "@UpdatedBy", DbType.Int32, mObjectUserID)
        db.AddInParameter(cmd, "@StartDate", DbType.String, mStartDate)
        db.AddInParameter(cmd, "@FinalEvlDate", DbType.String, mFinalEvlDate)
        db.AddInParameter(cmd, "@EndDate", DbType.String, mEndDate)
        db.AddInParameter(cmd, "@ProjectBudget", DbType.Decimal, mProjectBudget)
        db.AddInParameter(cmd, "@Name", DbType.String, mName)
        db.AddInParameter(cmd, "@StrategicObjectiveID", DbType.Int32, mStrategicObjectiveID)
        db.AddInParameter(cmd, "@Acronym", DbType.String, mAcronym)
        db.AddInParameter(cmd, "@ProjectDocument", DbType.String, mProjectDocument)
        db.AddInParameter(cmd, "@FinalGStatement", DbType.String, mFinalGStatement)
        db.AddInParameter(cmd, "@Objective", DbType.String, mObjective)
        db.AddInParameter(cmd, "@BenDescription", DbType.String, mBenDescription)
        db.AddInParameter(cmd, "@StakeholderDescription", DbType.String, mStakeholderDescription)
        db.AddInParameter(cmd, "@ProgrammeId", DbType.Int32, mProgrammeId)
        db.AddInParameter(cmd, "@CountryId", DbType.Int32, mCountryId)
        db.AddInParameter(cmd, "@Boys", DbType.Int32, mBoys)
        db.AddInParameter(cmd, "@Girls", DbType.Int32, mGirls)
        db.AddInParameter(cmd, "@TotalProjectBudget", DbType.Currency, mTotalProjectBudget)
        db.AddInParameter(cmd, "@TotalBudgetReceived", DbType.Currency, mTotalBudgetReceived)
        db.AddInParameter(cmd, "@TotalBudgetSpent", DbType.Currency, mTotalBudgetSpent)
        db.AddInParameter(cmd, "@Men", DbType.Int32, mMen)
        db.AddInParameter(cmd, "@Women", DbType.Int32, mWomen)
        db.AddInParameter(cmd, "@ProjectActiveStatusID", DbType.Int32, mProjectActiveStatusID)
    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_Projects")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mProject = ds.Tables(0).Rows(0)(0)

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

        'Return Delete("UPDATE tblProjects SET Deleted = 1 WHERE Project = " & mProject) 
        Return Delete("DELETE FROM tblProjects WHERE Project = " & mProject)

    End Function

    Protected Overridable Function Delete(ByVal DeleteSQL As String) As Boolean

        Try

            db.ExecuteNonQuery(CommandType.Text, DeleteSQL)
            Return True

        Catch e As Exception

            Return False

        End Try

    End Function

#End Region

#End Region

End Class