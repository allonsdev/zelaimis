Imports Microsoft.Practices.EnterpriseLibrary.Data 
Imports Universal.CommonFunctions 

Public Class Indiactor

#region "Variables"

    Protected mIndicatorID As long
    Protected mIndicatorType As Long
    Protected mOutputID As Long
    Protected mOutcomeID As Long
    Protected mActivityID As Long
    Protected mOrganizationID As Long
    Protected mDistrictID As Long
    Protected mUnitOfMeasurement As Long
    Protected mBaselineValue As Long
    Protected mDataSource As Long
    Protected mTool As Long
    Protected mDataCollectionFrequency As Long
    Protected mName As String
    Protected mDefinition As String
    Protected mDescription As String
    Protected mDataCollectionMethod As String
    Protected mResponsibleParty As String
    Protected mProgramTargetValue As String
    Protected mYear As Integer
    Protected mMonth As Integer
    Protected mTarget As Double
    Protected mAchievement As Double
    Protected mComment As String
    Protected mProjectID As Long
    Protected mObjectiveID As Long
    Protected mCategoryID As Long
    Protected mCountryID As Long
    Protected mQuarter As String

    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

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

    Public Property IndicatorID() As Long
        Get
            Return mIndicatorID
        End Get
        Set(ByVal value As Long)
            mIndicatorID = value
        End Set
    End Property

    Public Property CategoryID() As Long
        Get
            Return mCategoryID
        End Get
        Set(ByVal value As Long)
            mCategoryID = value
        End Set

    End Property

    Public Property CountryID() As Long
        Get
            Return mCountryID
        End Get
        Set(ByVal value As Long)
            mCountryID = value
        End Set

    End Property

    Public Property IndicatorType() As Long
        Get
            Return mIndicatorType
        End Get
        Set(ByVal value As Long)
            mIndicatorType = value
        End Set
    End Property

    Public Property OrganizationID() As Long
        Get
            Return mOrganizationID
        End Get
        Set(ByVal value As Long)
            mOrganizationID = value
        End Set
    End Property
    Public Property DistrictID() As Long
        Get
            Return mDistrictID
        End Get
        Set(ByVal value As Long)
            mDistrictID = value
        End Set
    End Property

    Public Property OutputID() As Long
        Get
            Return mOutputID
        End Get
        Set(ByVal value As Long)
            mOutputID = value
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

    Public Property ActivityID() As Long
        Get
            Return mActivityID
        End Get
        Set(ByVal value As Long)
            mActivityID = value
        End Set
    End Property

    Public Property UnitOfMeasurement() As Long
        Get
            Return mUnitOfMeasurement
        End Get
        Set(ByVal value As Long)
            mUnitOfMeasurement = value
        End Set
    End Property

    Public Property BaselineValue() As Long
        Get
            Return mBaselineValue
        End Get
        Set(ByVal value As Long)
            mBaselineValue = value
        End Set
    End Property

    Public Property DataSource() As Long
        Get
            Return mDataSource
        End Get
        Set(ByVal value As Long)
            mDataSource = value
        End Set
    End Property

    Public Property Tool() As Long
        Get
            Return mTool
        End Get
        Set(ByVal value As Long)
            mTool = value
        End Set
    End Property

    Public Property DataCollectionFrequency() As Long
        Get
            Return mDataCollectionFrequency
        End Get
        Set(ByVal value As Long)
            mDataCollectionFrequency = value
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

    Public Property Definition() As String
        Get
            Return mDefinition
        End Get
        Set(ByVal value As String)
            mDefinition = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return mDescription
        End Get
        Set(ByVal value As String)
            mDescription = value
        End Set
    End Property

    Public Property DataCollectionMethod() As String
        Get
            Return mDataCollectionMethod
        End Get
        Set(ByVal value As String)
            mDataCollectionMethod = value
        End Set
    End Property

    Public Property ResponsibleParty() As String
        Get
            Return mResponsibleParty
        End Get
        Set(ByVal value As String)
            mResponsibleParty = value
        End Set
    End Property

    Public Property ProgramTargetValue() As String
        Get
            Return mProgramTargetValue
        End Get
        Set(ByVal value As String)
            mProgramTargetValue = value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return mYear
        End Get
        Set(ByVal value As Integer)
            mYear = value
        End Set
    End Property

    Public Property Month() As Integer
        Get
            Return mMonth
        End Get
        Set(ByVal value As Integer)
            mMonth = value
        End Set
    End Property

    Public Property Target() As Double
        Get
            Return mTarget
        End Get
        Set(ByVal value As Double)
            mTarget = value
        End Set
    End Property
    Public Property Achievement() As Double
        Get
            Return mAchievement
        End Get
        Set(ByVal value As Double)
            mAchievement = value
        End Set
    End Property

    Public Property Comment() As String
        Get
            Return mComment
        End Get
        Set(ByVal value As String)
            mComment = value
        End Set
    End Property


    Public Property ProjectID() As Long
        Get
            Return mProjectID
        End Get
        Set(ByVal value As Long)
            mProjectID = value
        End Set
    End Property


    Public Property ObjectiveID() As Integer
        Get
            Return mObjectiveID
        End Get
        Set(ByVal value As Integer)
            mObjectiveID = value
        End Set
    End Property

    Public Property Quarter() As String
        Get
            Return mQuarter
        End Get
        Set(ByVal value As String)
            mQuarter = value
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

        IndicatorID = 0
        mIndicatorType = 0
        mOutputID = 0
        mOutcomeID = 0
        mActivityID = 0
        mUnitOfMeasurement = 0
        mBaselineValue = 0
        mOrganizationID = 0
        mDistrictID = 0
        mDataSource = 0
        mTool = 0
        mDataCollectionFrequency = 0
        mName = ""
        mDefinition = ""
        mDescription = ""
        mDataCollectionMethod = ""
        mResponsibleParty = ""
        mProgramTargetValue = ""
        mProjectID = 0
        mObjectiveID = 0
        mCategoryID = 0
        mCountryID = 0
        mQuarter = ""


    End Sub

#Region "Retrieve Overloads"

    Public Overridable Function Retrieve() As Boolean

        Return Me.Retrieve(mIndicatorID)

    End Function

    Public Overridable Function RetrieveCoreIndicator(ByVal IndicatorID As Long) As Boolean
        Dim sql As String = ""

        If IndicatorID > 0 Then

            sql = " SELECT [IndicatorID],[IndicatorType],[OutputID],[OutcomeID],[ActivityID], [Name],[Definition],[Description],[UnitOfMeasurement], " &
                " [BaselineValue], [DataSource], [DataCollectionMethod], [Tool], [DataCollectionFrequency], [ResponsibleParty], [ProgramTargetValue], [CategoryID],  " &
                " 0 AS ProjectID , 0 AS ObjectiveID  FROM [tblCoreIndicators] WHERE IndicatorID = " & IndicatorID

        End If

        Return Retrieve(sql)

    End Function


    Public Overridable Function Retrieve(ByVal IndicatorID As Long) As Boolean

        Dim sql As String = ""

        If IndicatorID > 0 Then

            sql = " SELECT DISTINCT 
                  dbo.tblProjectObjectives.ProjectID, dbo.tblIndicators.IndicatorID, dbo.tblIndicators.CategoryID, dbo.tblIndicators.IndicatorType, dbo.tblIndicators.OutputID, dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID, dbo.tblIndicators.Name, 
                  dbo.tblIndicators.Definition, dbo.tblIndicators.Description, dbo.tblIndicators.UnitOfMeasurement, dbo.tblIndicators.BaselineValue, dbo.tblIndicators.DataSource, dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool, 
                  dbo.tblIndicators.DataCollectionFrequency, dbo.tblIndicators.ResponsibleParty, dbo.tblIndicators.ProgramTargetValue, dbo.tblObjectiveOutcomes.ObjectiveID
                    FROM     dbo.tblOutcomeOutputs INNER JOIN
                  dbo.tblIndicators ON dbo.tblOutcomeOutputs.OutputID = dbo.tblIndicators.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                WHERE  (dbo.tblIndicators.IndicatorType = 3) AND  dbo.tblIndicators.IndicatorID = " & IndicatorID & "  " &
                  " UNION    " &
                  " SELECT DISTINCT  dbo.tblProjectObjectives.ProjectID, dbo.tblIndicators.IndicatorID, dbo.tblIndicators.CategoryID, dbo.tblIndicators.IndicatorType, dbo.tblIndicators.OutputID,  " &
                  " dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID,  dbo.tblIndicators.Name, dbo.tblIndicators.Definition,  " &
                  " dbo.tblIndicators.Description,dbo.tblIndicators.UnitOfMeasurement, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue,   " &
                  " dbo.tblIndicators.DataSource,  dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool, dbo.tblIndicators.DataCollectionFrequency,  " &
                  "   dbo.tblIndicators.ResponsibleParty , CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar)  AS ProgramTargetValue,   " &
                  "  dbo.tblProjectObjectives.ObjectiveID   " &
                  " FROM  dbo.tblIndicators INNER JOIN  dbo.luIndicatorType   " &
                  " ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN  dbo.tblOutcomes   " &
                  " ON dbo.tblIndicators.OutcomeID = dbo.tblOutcomes.OutcomeID INNER JOIN  dbo.tblObjectiveOutcomes   " &
                  " ON dbo.tblOutcomes.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN  dbo.tblObjectives   " &
                  " ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblObjectives.ObjectiveID INNER JOIN   dbo.tblProjectObjectives   " &
                  " ON dbo.tblObjectives.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN   dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project    " &
                  " WHERE (dbo.luIndicatorType.IndicatorTypeID = 1) And dbo.tblIndicators.IndicatorID = " & IndicatorID & "  AND ProjectID IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") "


            'The code below uses Project and Organizational level security details.
            'sql = " SELECT DISTINCT dbo.tblProjectObjectives.ProjectID, dbo.tblIndicators.IndicatorID, dbo.tblIndicators.CategoryID, dbo.tblIndicators.IndicatorType, dbo.tblIndicators.OutputID,  " &
            '      " dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID, dbo.tblIndicators.Name,  dbo.tblIndicators.Definition,   " &
            '      " dbo.tblIndicators.Description, dbo.tblIndicators.UnitOfMeasurement, dbo.tblIndicators.BaselineValue,    " &
            '      " dbo.tblIndicators.DataSource, dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool,    " &
            '      " dbo.tblIndicators.DataCollectionFrequency, dbo.tblIndicators.ResponsibleParty, dbo.tblIndicators.ProgramTargetValue,  dbo.tblObjectiveOutputs.ObjectiveID   " &
            '      " FROM            dbo.tblProjectObjectives RIGHT OUTER JOIN              dbo.tblObjectiveOutputs   " &
            '      " ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN             dbo.tblIndicators   " &
            '      " ON dbo.tblObjectiveOutputs.OutputID = dbo.tblIndicators.OutputID    " &
            '      " WHERE        (dbo.tblIndicators.IndicatorType = 3)  AND  dbo.tblIndicators.IndicatorID = " & IndicatorID & "  AND ProjectID IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " &
            '      " UNION    " &
            '      " SELECT DISTINCT  dbo.tblProjectObjectives.ProjectID, dbo.tblIndicators.IndicatorID, dbo.tblIndicators.CategoryID, dbo.tblIndicators.IndicatorType, dbo.tblIndicators.OutputID,  " &
            '      " dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID,  dbo.tblIndicators.Name, dbo.tblIndicators.Definition,  " &
            '      " dbo.tblIndicators.Description,dbo.tblIndicators.UnitOfMeasurement, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue,   " &
            '      " dbo.tblIndicators.DataSource,  dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool, dbo.tblIndicators.DataCollectionFrequency,  " &
            '      "   dbo.tblIndicators.ResponsibleParty , CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar)  AS ProgramTargetValue,   " &
            '      "  dbo.tblProjectObjectives.ObjectiveID   " &
            '      " FROM  dbo.tblIndicators INNER JOIN  dbo.luIndicatorType   " &
            '      " ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN  dbo.tblOutcomes   " &
            '      " ON dbo.tblIndicators.OutcomeID = dbo.tblOutcomes.OutcomeID INNER JOIN  dbo.tblObjectiveOutcomes   " &
            '      " ON dbo.tblOutcomes.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN  dbo.tblObjectives   " &
            '      " ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblObjectives.ObjectiveID INNER JOIN   dbo.tblProjectObjectives   " &
            '      " ON dbo.tblObjectives.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN   dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project    " &
            '      " WHERE (dbo.luIndicatorType.IndicatorTypeID = 1) And dbo.tblIndicators.IndicatorID = " & IndicatorID & "  AND ProjectID IN (SELECT [projectId] AS Project FROM [dbo].[tblStaffMemberProjects] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") "





        Else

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

                log.Warn("Indicator not found.")

                Return False

            End If

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

    Public Overridable Function GetIndiactor() As System.Data.DataSet

        Return GetIndiactor(mIndicatorID)

    End Function

    Public Overridable Function GetIndiactor(ByVal IndicatorID As Long) As DataSet

        Dim sql As String

        If IndicatorID > 0 Then
            sql = "SELECT * FROM tblIndicators WHERE IndicatorID = " & IndicatorID
        Else
            sql = "SELECT * FROM tblIndicators WHERE IndicatorID = " & mIndicatorID
        End If

        Return GetIndiactor(sql)

    End Function


    Public Function DeleteIndicator(ByVal IndicatorID As Long) As Long

        Try
            Dim sql As String = "DELETE FROM tblIndicators WHERE IndicatorID = " & IndicatorID

            db.ExecuteNonQuery(CommandType.Text, sql)

            sql = "DELETE FROM  [tblIndicatorSegregatedTracking]  WHERE [segregatedIndicatorTrackingId] IN (SELECT [IndicatorTrackingID] FROM tblIndicatorTracking WHERE IndicatorID = " & IndicatorID & ") "

            db.ExecuteNonQuery(CommandType.Text, sql)

            sql = "DELETE FROM tblIndicatorTracking WHERE IndicatorID = " & IndicatorID

            db.ExecuteNonQuery(CommandType.Text, sql)

            Return 1
        Catch ex As Exception
            Return 0
        End Try

    End Function

    Public Overridable Function GetTracking() As DataSet

        'Dim sql As String = "Select IndicatorTrackingID ,IT.Description As IndicatorType, Definition, I.Description, [Year], luMonths.Description As [Month], [Target], Achievement, Comments from tblIndicators I inner join tblIndicatorTracking T"
        'sql &= " on I.IndicatorID =T.IndicatorID inner join luMonths on luMonths.MonthID = T.[Month]"
        'sql &= "  inner join luIndicatorType IT on IT.IndicatorTypeID = I.IndicatorType "

        Dim sql As String = "Select T.Quarter, IndicatorTrackingID ,IT.Description As IndicatorType,Name AS  Definition, I.Description, [Year], " &
            " luMonths.Description As [Month], CAST(ROUND(Target,2,1) AS DECIMAL (9,2)) AS Target, CAST(ROUND(Achievement,2,1) AS DECIMAL (9,2)) AS Achievement, " &
            " CAST(ROUND(((Achievement/Target)*100),2,1) AS DECIMAL (9,2)) AS [%Achievement], Comments from tblIndicators I inner join tblIndicatorTracking T"
        sql &= " on I.IndicatorID =T.IndicatorID inner join luMonths on luMonths.MonthID = T.[Month]"
        sql &= "  inner join luIndicatorType IT on IT.IndicatorTypeID = I.IndicatorType "

        'CAST(ROUND(((Target/Achievement)*100),2,1) AS DECIMAL (9,2)) AS [%Achievement]

        Return GetIndiactor(sql)

    End Function

    Public Overridable Function GetTracking(ByVal projectID As Long) As DataSet

        Dim qry As String = "SELECT * FROM tblIndicators"

        qry = "Select DISTINCT AA.IndicatorID FROM " &
  " ((SELECT DISTINCT 
                  dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID INNER JOIN
                  dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblIndicators.OutputID = dbo.tblOutcomeOutputs.OutputID ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID ON 
                  dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID
WHERE  (dbo.tblIndicators.IndicatorType = 3   AND  dbo.tblProjects.Project = " & projectID & " )  ) " &
    " UNION ( SELECT TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID ON dbo.tblIndicators.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID
WHERE  (dbo.luIndicatorType.IndicatorTypeID = 1 AND  dbo.tblProjects.Project = " & projectID & ")  " &
             " ) " &
    "  UNION " &
              " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " &
              "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " &
              "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " &
              "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
              "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " &
              "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " &
               " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA  "

        Dim sql As String = "Select T.Quarter, IndicatorTrackingID ,IT.Description As IndicatorType,Name AS  Definition, I.Description, [Year], " &
          " luMonths.Description As [Month], CAST(ROUND(Target,2,1) AS DECIMAL (9,2)) AS Target, CAST(ROUND(Achievement,2,1) AS DECIMAL (9,2)) AS Achievement, " &
          " CAST(ROUND(((Achievement/Target)*100),2,1) AS DECIMAL (9,2)) AS [%Achievement], Comments from tblIndicators I inner join tblIndicatorTracking T"
        sql &= " on I.IndicatorID =T.IndicatorID inner join luMonths on luMonths.MonthID = T.[Month]"
        sql &= "  inner join luIndicatorType IT on IT.IndicatorTypeID = I.IndicatorType     WHERE  I.IndicatorID IN  (" & qry & ")    "

        Return GetIndiactor(sql)

    End Function
    Public Function GetCoreIndicatorTracking() As DataSet

        'CAST(ROUND((CT.Achievement),2,1) AS DECIMAL (9,2)) AS Achievement

        Dim sql As String = "SELECT  CT.Year, CT.Quarter, CT.Month, CT.IndicatorID, P.Name AS Project, CI.Name AS Indicator,CAST(ROUND((CT.Target),2,1) AS DECIMAL (9,2)) AS Target, CAST(ROUND((CT.Achievement),2,1) AS DECIMAL (9,2)) AS Achievement, " &
            " CAST(ROUND(((CT.Target/CT.Achievement)*100),2,1) AS DECIMAL (9,2)) AS [%Achievement], CT.Comments FROM    dbo.tblCoreIndicatorTracking AS CT INNER JOIN " &
            " dbo.tblProjects AS P ON CT.ProjectID = P.Project INNER JOIN  dbo.tblCoreIndicators AS CI ON CT.IndicatorID = CI.IndicatorID " &
            " ORDER BY CT.Year DESC, CT.Quarter, CT.Month "

        Return GetIndiactor(sql)


    End Function



    Public Function GetCoreIndicatorsListing() As DataSet

        Dim sql As String = "SELECT  dbo.tblCoreIndicators.IndicatorID, dbo.tblCoreIndicators.Name, dbo.tblCoreIndicators.Definition, " &
                            " dbo.tblCoreIndicators.Description, dbo.luUnitOfMeasurement.Description AS UnitOfMeasurement, " &
                            " dbo.luDataCollectionFrequency.Description AS DataCollectionFrequency, dbo.tblCoreIndicators.BaselineValue, " &
                            " dbo.tblCoreIndicators.ProgramTargetValue, dbo.luIndicatorType.Description AS IndicatorType " &
                            " FROM   dbo.tblCoreIndicators INNER JOIN " &
                            "  dbo.luUnitOfMeasurement ON dbo.tblCoreIndicators.UnitOfMeasurement = dbo.luUnitOfMeasurement.UnitOfMeasurementID INNER JOIN " &
                            "  dbo.luDataCollectionFrequency ON dbo.tblCoreIndicators.DataCollectionFrequency = dbo.luDataCollectionFrequency.DataCollectionFrequencyID INNER JOIN " &
                            "   dbo.luIndicatorType ON dbo.tblCoreIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN " &
                            "  dbo.luIndicatorCategory ON dbo.tblCoreIndicators.CategoryID = dbo.luIndicatorCategory.IndicatorCategoryID INNER JOIN " &
                            "  dbo.luDataSource ON dbo.tblCoreIndicators.DataSource = dbo.luDataSource.DataSourceID "

        Return GetIndiactor(sql)

    End Function

    Public Function GetAllIndicators() As DataSet

        Dim sql As String = "SELECT * FROM tblIndicators"

        sql = "Select AA.IndicatorID, AA.Project, AA.IndicatorType, AA.Name, AA.BaselineValue, AA.ProgramTargetValue, AA.ResponsibleParty FROM " &
  " ((SELECT DISTINCT 
                  dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID INNER JOIN
                  dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblIndicators.OutputID = dbo.tblOutcomeOutputs.OutputID ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID ON 
                  dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID
WHERE  (dbo.tblIndicators.IndicatorType = 3)  ) " &
    " UNION ( SELECT TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID ON dbo.tblIndicators.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID
WHERE  (dbo.luIndicatorType.IndicatorTypeID = 1)  " &
             " ) " &
    "  UNION " &
              " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " &
              "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " &
              "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " &
              "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
              "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " &
              "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " &
               " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "

        '      sql = "Select AA.IndicatorID, AA.Project, AA.IndicatorType, AA.Name, AA.BaselineValue, AA.ProgramTargetValue, AA.ResponsibleParty FROM " &
        '" ((SELECT        TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, " &
        '            " dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar)  " &
        '                   "    AS BaselineValue, CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty " &
        '                  " FROM            dbo.tblProjectObjectives LEFT OUTER JOIN " &
        '                     "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
        '                     "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN " &
        '                     "  dbo.tblIndicators INNER JOIN " &
        '                     "  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID ON " &
        '     " dbo.tblObjectiveOutputs.OutputID = dbo.tblIndicators.OutputID " &
        '                  " WHERE        (dbo.tblIndicators.IndicatorType = 3)) " &
        '  " UNION ( " &
        '           " SELECT        TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS " &
        '            " IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) " &
        '                     "  AS BaselineValue, CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty " &
        '                  " FROM            dbo.tblIndicators INNER JOIN " &
        '                      "  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN " &
        '                      "  dbo.tblOutcomes ON dbo.tblIndicators.OutcomeID = dbo.tblOutcomes.OutcomeID INNER JOIN " &
        '                      "  dbo.tblObjectiveOutcomes ON dbo.tblOutcomes.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN " &
        '                      "  dbo.tblObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblObjectives.ObjectiveID INNER JOIN " &
        '                      "  dbo.tblProjectObjectives ON dbo.tblObjectives.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN " &
        '                      "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project " &
        '                      " WHERE    (dbo.luIndicatorType.IndicatorTypeID = 1) " &
        '           " ) " &
        '  "  UNION " &
        '            " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " &
        '            "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " &
        '            "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " &
        '            "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
        '            "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " &
        '            "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " &
        '             " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "

        Return GetIndiactor(sql)

    End Function
    Public Function GetIndicators(ByVal ProjectID As Integer) As DataSet
        Dim qry As String = "SELECT        dbo.tblIndicators.IndicatorID, dbo.tblIndicators.OutputID, dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID, dbo.tblIndicators.Name, dbo.tblIndicators.Definition, dbo.tblIndicators.Description, 
                         dbo.tblIndicators.BaselineValue, dbo.tblIndicators.DataSource, dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool, dbo.tblIndicators.DataCollectionFrequency, dbo.tblIndicators.ResponsibleParty, 
                         dbo.tblIndicators.ProgramTargetValue, dbo.tblIndicators.CategoryID, dbo.luIndicatorType.Description AS IndicatorType, dbo.luUnitOfMeasurement.Description AS UnitOfMeasurement
FROM            dbo.tblProjectObjectives INNER JOIN
                         dbo.tblIndicators INNER JOIN
                         dbo.tblOutcomeOutputs ON dbo.tblIndicators.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                         dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID INNER JOIN
                         dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                         dbo.luUnitOfMeasurement ON dbo.tblIndicators.UnitOfMeasurement = dbo.luUnitOfMeasurement.UnitOfMeasurementID
WHERE        dbo.tblProjectObjectives.ProjectID =" & ProjectID & " UNION SELECT        dbo.tblIndicators.IndicatorID, dbo.tblIndicators.OutputID, dbo.tblIndicators.OutcomeID, dbo.tblIndicators.ActivityID, dbo.tblIndicators.Name, dbo.tblIndicators.Definition, dbo.tblIndicators.Description, 
                         dbo.tblIndicators.BaselineValue, dbo.tblIndicators.DataSource, dbo.tblIndicators.DataCollectionMethod, dbo.tblIndicators.Tool, dbo.tblIndicators.DataCollectionFrequency, dbo.tblIndicators.ResponsibleParty, 
                         dbo.tblIndicators.ProgramTargetValue, dbo.tblIndicators.CategoryID, dbo.luIndicatorType.Description AS IndicatorType, dbo.luUnitOfMeasurement.Description AS UnitOfMeasurement
FROM            dbo.tblIndicators INNER JOIN
                         dbo.tblObjectiveOutcomes ON dbo.tblIndicators.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                         dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID INNER JOIN
                         dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                         dbo.luUnitOfMeasurement ON dbo.tblIndicators.UnitOfMeasurement = dbo.luUnitOfMeasurement.UnitOfMeasurementID
WHERE        (dbo.tblProjectObjectives.ProjectID = " & ProjectID & ")"

        Return GetIndiactor(qry)
    End Function
    Public Function GetIndicatorTracking(ByVal IndicatorID As Integer) As DataSet

        Dim qry As String = "SELECT        dbo.tblIndicatorTracking.IndicatorTrackingID, dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.Target, dbo.tblIndicatorTracking.Comments, dbo.tblIndicatorTracking.Quarter, 
                         FORMAT(CASE WHEN dbo.luUnitOfMeasurement.Description IN ('individuals') THEN
                             (SELECT        COUNT(dbo.tblGeneralActivityAttendants.AttendantID) AS Expr1
                               FROM            dbo.Appointments INNER JOIN
                                                         dbo.tblIndicatorActivities ON dbo.Appointments.ID = dbo.tblIndicatorActivities.ActivityID INNER JOIN
                                                         dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID
                               WHERE        dbo.tblIndicatorActivities.IndicatorID = dbo.tblIndicatorTracking.IndicatorTrackingID AND YEAR(dbo.Appointments.[End]) = dbo.tblIndicatorTracking.Year AND ((dbo.tblIndicatorTracking.Quarter = 'Q1' AND 
                                                         MONTH(dbo.Appointments.Start) BETWEEN 1 AND 3) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q2' AND MONTH(dbo.Appointments.Start) BETWEEN 4 AND 6) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q3' AND MONTH(dbo.Appointments.Start) BETWEEN 7 AND 9) OR
                                                         (dbo.tblIndicatorTracking.Quarter = 'Q4' AND MONTH(dbo.Appointments.Start) BETWEEN 10 AND 12)) AND dbo.Appointments.DistrictID = dbo.tblIndicatorTracking.DistrictID) 
                         ELSE dbo.tblIndicatorTracking.Achievement END, 'N2') AS Achievement, dbo.tblIndicatorTracking.IndicatorID, dbo.tblOrganization.Name AS Organisation, dbo.tblDistricts.Name AS District, 
                         dbo.luUnitOfMeasurement.Description AS UnitofMeasurement, dbo.luMonths.Description AS Month
FROM            dbo.tblIndicatorTracking INNER JOIN
                         dbo.tblOrganization ON dbo.tblIndicatorTracking.OrganizationID = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.tblDistricts ON dbo.tblIndicatorTracking.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN
                         dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN
                         dbo.luUnitOfMeasurement ON dbo.tblIndicators.UnitOfMeasurement = dbo.luUnitOfMeasurement.UnitOfMeasurementID INNER JOIN
                         dbo.luMonths ON dbo.tblIndicatorTracking.Month = dbo.luMonths.MonthID
WHERE        (dbo.tblIndicatorTracking.IndicatorID = " & IndicatorID & ")"

        Return GetIndiactor(qry)
    End Function
    Public Function GetAllIndicators(ByVal ProjectID As Integer) As DataSet

        Dim sql As String = "Select * FROM tblIndicators"

        sql = "Select AA.IndicatorID, AA.Project, AA.IndicatorType, AA.Name, AA.BaselineValue, AA.ProgramTargetValue, AA.ResponsibleParty FROM " &
  " ((Select DISTINCT 
                  dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID INNER JOIN
                  dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblIndicators.OutputID = dbo.tblOutcomeOutputs.OutputID ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID ON 
                  dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID
WHERE  (dbo.tblIndicators.IndicatorType = 3   AND  dbo.tblProjects.Project = " & ProjectID & " )  ) " &
    " UNION ( SELECT TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
FROM     dbo.tblIndicators INNER JOIN
                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
                  dbo.tblProjects INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID ON dbo.tblIndicators.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID
WHERE  (dbo.luIndicatorType.IndicatorTypeID = 1 AND  dbo.tblProjects.Project = " & ProjectID & ")  " &
             " ) " &
    "  UNION " &
              " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " &
              "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " &
              "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " &
              "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
              "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " &
              "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " &
               " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "


        '        sql = "Select AA.IndicatorID, AA.Project, AA.IndicatorType, AA.Name, AA.BaselineValue, AA.ProgramTargetValue, AA.ResponsibleParty FROM " &
        '  " ((SELECT DISTINCT 
        '                  dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
        '                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
        'FROM     dbo.tblProjects RIGHT OUTER JOIN
        '                  dbo.tblIndicators INNER JOIN
        '                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID LEFT OUTER JOIN
        '                  dbo.tblProjectObjectives RIGHT OUTER JOIN
        '                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID RIGHT OUTER JOIN
        '                  dbo.tblOutcomeOutputs ON dbo.tblObjectiveOutcomes.OutcomeID = dbo.tblOutcomeOutputs.OutcomeID ON dbo.tblIndicators.OutputID = dbo.tblOutcomeOutputs.OutputID ON 
        '                  dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID
        'WHERE  (dbo.tblIndicators.IndicatorType = 3)  AND  dbo.tblProjects.Project = " & ProjectID & ") " &
        '    " UNION ( SELECT TOP (100) PERCENT dbo.tblIndicators.IndicatorID, dbo.tblProjects.Name AS Project, dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name, CAST(dbo.tblIndicators.BaselineValue AS nvarchar) AS BaselineValue, 
        '                  CAST(dbo.tblIndicators.ProgramTargetValue AS nvarchar) AS ProgramTargetValue, dbo.tblIndicators.ResponsibleParty
        'FROM     dbo.tblIndicators INNER JOIN
        '                  dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN
        '                  dbo.tblProjects INNER JOIN
        '                  dbo.tblProjectObjectives ON dbo.tblProjects.Project = dbo.tblProjectObjectives.ProjectID INNER JOIN
        '                  dbo.tblObjectiveOutcomes ON dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutcomes.ObjectiveID ON dbo.tblIndicators.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID
        'WHERE  (dbo.luIndicatorType.IndicatorTypeID = 1  AND  dbo.tblProjects.Project = " & ProjectID & " )  " &
        '             " ) " &
        '    "  UNION " &
        '              " (SELECT  dbo.[tblIndicatorsBoolean].IndicatorID, dbo.tblProjects.Name AS Project, " &
        '              "  dbo.luIndicatorType.Description AS IndicatorType, dbo.[tblIndicatorsBoolean].Name, dbo.[tblIndicatorsBoolean].BaselineValue, " &
        '              "  dbo.[tblIndicatorsBoolean].ProgramTargetValue, dbo.[tblIndicatorsBoolean].ResponsibleParty FROM  dbo.tblProjectObjectives LEFT OUTER JOIN " &
        '              "  dbo.tblProjects ON dbo.tblProjectObjectives.ProjectID = dbo.tblProjects.Project RIGHT OUTER JOIN " &
        '              "  dbo.tblObjectiveOutputs ON dbo.tblProjectObjectives.ProjectObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID RIGHT OUTER JOIN  " &
        '              "  dbo.[tblIndicatorsBoolean] INNER JOIN dbo.luIndicatorType ON dbo.[tblIndicatorsBoolean].IndicatorType = dbo.luIndicatorType.IndicatorTypeID  " &
        '               " ON dbo.tblObjectiveOutputs.OutputID = dbo.[tblIndicatorsBoolean].OutputID)) AS AA ORDER BY AA.Project, AA.IndicatorType, AA.Name "

        Return GetIndiactor(sql)

    End Function

    Protected Overridable Function GetIndiactor(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)

        With Record

            mIndicatorID = Catchnull(.Item("IndicatorID"), 0)
            mIndicatorType = Catchnull(.Item("IndicatorType"), 0)
            mOutputID = Catchnull(.Item("OutputID"), 0)
            mOutcomeID = Catchnull(.Item("OutcomeID"), 0)
            mActivityID = Catchnull(.Item("ActivityID"), 0)
            mUnitOfMeasurement = Catchnull(.Item("UnitOfMeasurement"), 0)
            mBaselineValue = Catchnull(.Item("BaselineValue"), 0)
            mDataSource = Catchnull(.Item("DataSource"), 0)
            mTool = Catchnull(.Item("Tool"), 0)
            mDataCollectionFrequency = Catchnull(.Item("DataCollectionFrequency"), 0)
            mName = Catchnull(.Item("Name"), "")
            mDefinition = Catchnull(.Item("Definition"), "")
            mDescription = Catchnull(.Item("Description"), "")
            mDataCollectionMethod = Catchnull(.Item("DataCollectionMethod"), "")
            mResponsibleParty = Catchnull(.Item("ResponsibleParty"), "")
            mProgramTargetValue = Catchnull(.Item("ProgramTargetValue"), "")
            mProjectID = Catchnull(.Item("ProjectID"), 0)
            mObjectiveID = Catchnull(.Item("ObjectiveID"), 0)
            mCategoryID = Catchnull(.item("CategoryID"), 0)

        End With

    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@IndicatorID", DbType.Int32, mIndicatorID)
        db.AddInParameter(cmd, "@IndicatorType", DbType.Int32, mIndicatorType)
        db.AddInParameter(cmd, "@OutputID", DbType.Int32, mOutputID)
        db.AddInParameter(cmd, "@OutcomeID", DbType.Int32, mOutcomeID)
        db.AddInParameter(cmd, "@ActivityID", DbType.Int32, mActivityID)
        db.AddInParameter(cmd, "@UnitOfMeasurement", DbType.Int32, mUnitOfMeasurement)
        db.AddInParameter(cmd, "@BaselineValue", DbType.Int32, mBaselineValue)
        db.AddInParameter(cmd, "@DataSource", DbType.Int32, mDataSource)
        db.AddInParameter(cmd, "@Tool", DbType.Int32, mTool)
        db.AddInParameter(cmd, "@DataCollectionFrequency", DbType.Int32, mDataCollectionFrequency)
        db.AddInParameter(cmd, "@Name", DbType.String, mName)
        db.AddInParameter(cmd, "@Definition", DbType.String, mDefinition)
        db.AddInParameter(cmd, "@Description", DbType.String, mDescription)
        db.AddInParameter(cmd, "@DataCollectionMethod", DbType.String, mDataCollectionMethod)
        db.AddInParameter(cmd, "@ResponsibleParty", DbType.String, mResponsibleParty)
        db.AddInParameter(cmd, "@ProgramTargetValue", DbType.String, mProgramTargetValue)
        db.AddInParameter(cmd, "@CategoryID", DbType.Int32, mCategoryID)

    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_Indiactor")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mIndicatorID = ds.Tables(0).Rows(0)(0)

            End If

            Return True

        Catch ex As Exception

            log.Error(ex)
            Return False

        End Try

    End Function


    Public Overridable Function SaveCoreIndicator() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_CoreIndiactor")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mIndicatorID = ds.Tables(0).Rows(0)(0)

            End If

            Return True

        Catch ex As Exception

            log.Error(ex)
            Return False

        End Try

    End Function
    Public Function SaveTracking(ByVal IndicatorTrackingID As Long) As Boolean

        Dim sql As String = ""

        Try

            If IndicatorTrackingID > 0 Then

                sql = "UPDATE tblIndicatorTracking SET [Achievement] = " & mAchievement & ", [Comments] = '" & mComment & "' WHERE IndicatorTrackingID = " & IndicatorTrackingID

            Else

                sql = "INSERT INTO tblIndicatorTracking ([IndicatorID],[Year],[Month],[Target],[OrganizationID],[Country],[Quarter],[DistrictID] ) VALUES (" & mIndicatorID & "," & mYear & "," & mMonth & "," & mTarget & "," & mOrganizationID & ", " & mCountryID & ", '" & mQuarter & "'," & mDistrictID & ")"

            End If

            db.ExecuteNonQuery(CommandType.Text, sql)

            Return True

        Catch ex As Exception

            log.Error(ex)
            Return False

        End Try

    End Function


    Public Function SaveCoreIndicatorTracking(ByVal IndicatorTrackingID As Long) As Boolean

        Dim sql As String = ""

        Try

            If IndicatorTrackingID > 0 Then

                sql = "UPDATE tblCoreIndicatorTracking  SET [Achievement] = " & mAchievement & ", [Comments] = '" & mComment & "' WHERE IndicatorTrackingID = " & IndicatorTrackingID

            Else

                sql = "INSERT INTO tblCoreIndicatorTracking  ([IndicatorID],[Year],[Month],[Target],[OrganizationID],[Country],[Quarter],[ProjectID]) VALUES (" & mIndicatorID & "," & mYear & "," & mMonth & "," & mTarget & "," & mOrganizationID & ", " & mCountryID & ", '" & mQuarter & "'," & mProjectID & ")"

            End If

            db.ExecuteNonQuery(CommandType.Text, sql)

            Return True

        Catch ex As Exception

            log.Error(ex)
            Return False

        End Try

    End Function

#End Region

#Region "Delete"

    Public Overridable Function Delete() As Boolean

        'Return Delete("UPDATE tblIndicators SET Deleted = 1 WHERE IndicatorID = " & mIndicatorID) 
        Return Delete("DELETE FROM tblIndicators WHERE IndicatorID = " & mIndicatorID)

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