Imports Microsoft.Practices.EnterpriseLibrary.Data 
Imports Universal.CommonFunctions 

Public Class Beneficiary

#region "Variables"

    Protected mBeneficiaryID As long
    Protected mSuffix As long
    Protected mMaritalStatus As long
    Protected mHealthStatus As long
    Protected mDisabilityStatus As long
    Protected mLevelOfEducation As long
    Protected mRegularity As long
    Protected mVillageID As long
    Protected mStreetID As long
    Protected mCreatedBy As long
    Protected mUpdatedBy As long
    Protected mOpharnhood As long
    Protected mMajorSourceIncome As long
    Protected mContactNo As long
    Protected mCondition As long
    Protected mAttendance As Long
    Protected mIsDependant As Integer
    Protected mDisability As long
    Protected mDateOfBirth As string
    Protected mCreatedDate As string
    Protected mUpdatedDate As string
    Protected mIsUrban As boolean
    Protected mMemberNo As string
    Protected mFirstName As string
    Protected mSurname As string
    Protected mSex As string
    Protected mNationlIDNo As string
    Protected mHouseNo As string
    Protected mSerialNo As String
    Protected mParentID As Long
    Protected mRelationshipID As Long
    Protected mCityID As Long
    Protected mSurburbID As Long
    Protected mSectionID As Long
    Protected mDistrictID As Long
    Protected mWardID As Long
    Protected mEmailAddress As String
    Protected mAgeCategory As String
    Protected db As Database 
    Protected mConnectionName As String 
    Protected mObjectUserID As Long

    Protected mInstitutionID As Long
    Protected mSchoolID As Long
    Protected mHealthCenterID As Long

    Protected mCountryOfOriginID As Long
    Protected mSectionName As String

    Protected mIsSponsorshipBeneficiary As Long

    Protected mInfluentialRoleId As Long

    Protected mHouseholdSize As Long

    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

#end region

#region "Properties"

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

    Public  Property BeneficiaryID() As long
        Get
		return mBeneficiaryID
        End Get
        Set(ByVal value As long)
		mBeneficiaryID = value
        End Set
    End Property

    Public Property Suffix() As Long
        Get
            Return mSuffix
        End Get
        Set(ByVal value As Long)
            mSuffix = value
        End Set
    End Property

    Public Property RelationshipID() As Long
        Get
            Return mRelationshipID
        End Get
        Set(ByVal value As Long)
            mRelationshipID = value
        End Set
    End Property

    Public  Property MaritalStatus() As long
        Get
		return mMaritalStatus
        End Get
        Set(ByVal value As long)
		mMaritalStatus = value
        End Set
    End Property

    Public  Property HealthStatus() As long
        Get
		return mHealthStatus
        End Get
        Set(ByVal value As long)
		mHealthStatus = value
        End Set
    End Property

    Public  Property DisabilityStatus() As long
        Get
		return mDisabilityStatus
        End Get
        Set(ByVal value As long)
		mDisabilityStatus = value
        End Set
    End Property

    Public  Property LevelOfEducation() As long
        Get
		return mLevelOfEducation
        End Get
        Set(ByVal value As long)
		mLevelOfEducation = value
        End Set
    End Property

    Public  Property Regularity() As long
        Get
		return mRegularity
        End Get
        Set(ByVal value As long)
		mRegularity = value
        End Set
    End Property

    Public  Property VillageID() As long
        Get
		return mVillageID
        End Get
        Set(ByVal value As long)
		mVillageID = value
        End Set
    End Property

    Public  Property StreetID() As long
        Get
		return mStreetID
        End Get
        Set(ByVal value As long)
		mStreetID = value
        End Set
    End Property

    Public  Property CreatedBy() As long
        Get
		return mCreatedBy
        End Get
        Set(ByVal value As long)
		mCreatedBy = value
        End Set
    End Property

    Public  Property UpdatedBy() As long
        Get
		return mUpdatedBy
        End Get
        Set(ByVal value As long)
		mUpdatedBy = value
        End Set
    End Property

    Public Property IsDependant() As Integer
        Get
            Return mIsDependant
        End Get
        Set(ByVal value As Integer)
            mIsDependant = value
        End Set
    End Property

    Public  Property Opharnhood() As long
        Get
		return mOpharnhood
        End Get
        Set(ByVal value As long)
		mOpharnhood = value
        End Set
    End Property

    Public  Property MajorSourceIncome() As long
        Get
		return mMajorSourceIncome
        End Get
        Set(ByVal value As long)
		mMajorSourceIncome = value
        End Set
    End Property

    Public  Property ContactNo() As long
        Get
		return mContactNo
        End Get
        Set(ByVal value As long)
		mContactNo = value
        End Set
    End Property

    Public  Property Condition() As long
        Get
		return mCondition
        End Get
        Set(ByVal value As long)
		mCondition = value
        End Set
    End Property

    Public  Property Attendance() As long
        Get
		return mAttendance
        End Get
        Set(ByVal value As long)
		mAttendance = value
        End Set
    End Property

    Public  Property Disability() As long
        Get
		return mDisability
        End Get
        Set(ByVal value As long)
		mDisability = value
        End Set
    End Property

    Public  Property DateOfBirth() As string
        Get
		return mDateOfBirth
        End Get
        Set(ByVal value As string)
		mDateOfBirth = value
        End Set
    End Property

    Public  Property CreatedDate() As string
        Get
		return mCreatedDate
        End Get
        Set(ByVal value As string)
		mCreatedDate = value
        End Set
    End Property

    Public  Property UpdatedDate() As string
        Get
		return mUpdatedDate
        End Get
        Set(ByVal value As string)
		mUpdatedDate = value
        End Set
    End Property

    Public  Property IsUrban() As boolean
        Get
		return mIsUrban
        End Get
        Set(ByVal value As boolean)
		mIsUrban = value
        End Set
    End Property

    Public  Property MemberNo() As string
        Get
		return mMemberNo
        End Get
        Set(ByVal value As string)
		mMemberNo = value
        End Set
    End Property

    Public  Property FirstName() As string
        Get
		return mFirstName
        End Get
        Set(ByVal value As string)
		mFirstName = value
        End Set
    End Property

    Public  Property Surname() As string
        Get
		return mSurname
        End Get
        Set(ByVal value As string)
		mSurname = value
        End Set
    End Property

    Public  Property Sex() As string
        Get
		return mSex
        End Get
        Set(ByVal value As string)
		mSex = value
        End Set
    End Property

    Public Property NationlIDNo() As String
        Get
            Return mNationlIDNo
        End Get
        Set(ByVal value As String)
            mNationlIDNo = value
        End Set
    End Property
    Public Property AgeCategory() As String
        Get
            Return mAgeCategory
        End Get
        Set(ByVal value As String)
            mAgeCategory = value
        End Set
    End Property

    Public  Property HouseNo() As string
        Get
		return mHouseNo
        End Get
        Set(ByVal value As string)
		mHouseNo = value
        End Set
    End Property

    Public Property ParentID() As Long
        Get
            Return mParentID
        End Get
        Set(ByVal value As Long)
            mParentID = value
        End Set
    End Property

    Public Property HouseholdSize() As Long
        Get
            Return mHouseholdSize
        End Get
        Set(ByVal value As Long)
            mHouseholdSize = value
        End Set
    End Property
    Public Property SerialNo() As String
        Get
            Return mSerialNo
        End Get
        Set(ByVal value As String)
            mSerialNo = value
        End Set
    End Property

    Public Property CityID As Long
        Get
            Return mCityID
        End Get
        Set(ByVal value As Long)
            mCityID = value
        End Set
    End Property
    Public Property SurburbID As Long
        Get
            Return mSurburbID
        End Get
        Set(ByVal value As Long)
            mSurburbID = value
        End Set
    End Property
    Public Property SectionID As Long
        Get
            Return mSectionID
        End Get
        Set(ByVal value As Long)
            mSectionID = value
        End Set
    End Property
    Public Property DistrictID As Long
        Get
            Return mDistrictID
        End Get
        Set(ByVal value As Long)
            mDistrictID = value
        End Set
    End Property
    Public Property WardID As Long
        Get
            Return mWardID
        End Get
        Set(ByVal value As Long)
            mWardID = value
        End Set
    End Property


    Public Property InstitutionID As Long
        Get
            Return mInstitutionID
        End Get
        Set(ByVal value As Long)
            mInstitutionID = value
        End Set
    End Property

    'mSchoolID

    Public Property SchoolID As Long
        Get
            Return mSchoolID
        End Get
        Set(ByVal value As Long)
            mSchoolID = value
        End Set
    End Property

    Public Property HealthCenterID As Long
        Get
            Return mHealthCenterID
        End Get
        Set(ByVal value As Long)
            mHealthCenterID = value
        End Set
    End Property

    Public Property CountryOfOriginID As Long
        Get
            Return mCountryOfOriginID
        End Get
        Set(ByVal value As Long)
            mCountryOfOriginID = value
        End Set
    End Property

    Public Property SectionName As String
        Get
            Return mSectionName
        End Get
        Set(ByVal value As String)
            mSectionName = value
        End Set

    End Property
    Public Property EmailAddress As String
        Get
            Return mEmailAddress
        End Get
        Set(ByVal value As String)
            mEmailAddress = value
        End Set

    End Property

    Public Property IsSponsorshipBeneficiary As Long
        Get
            Return mIsSponsorshipBeneficiary
        End Get
        Set(ByVal value As Long)
            mIsSponsorshipBeneficiary = value
        End Set
    End Property

    Public Property InfluentialRoleId As Long
        Get
            Return mInfluentialRoleId
        End Get
        Set(ByVal value As Long)
            mInfluentialRoleId = value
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

    BeneficiaryID = 0
        mSuffix = 0
        mMaritalStatus = 0
    mHealthStatus = 0
    mDisabilityStatus = 0
    mLevelOfEducation = 0
    mRegularity = 0
    mVillageID = 0
    mStreetID = 0
    mCreatedBy = mObjectUserID
    mUpdatedBy = 0
    mOpharnhood = 0
    mMajorSourceIncome = 0
    mContactNo = 0
        mCondition = 0
        mIsDependant = 0
    mAttendance = 0
    mDisability = 0
    mDateOfBirth = ""
    mCreatedDate = ""
    mUpdatedDate = ""
    mIsUrban = FALSE
    mMemberNo = ""
    mFirstName = ""
    mSurname = ""
    mSex = ""
        mNationlIDNo = ""
        mEmailAddress = ""
        mHouseNo = ""
        mSerialNo = ""
        mParentID = 0
        mRelationshipID = 0
        mInstitutionID = 0
        mSchoolID = 0
        mHealthCenterID = 0
        mCountryOfOriginID = 0
        mSectionName = ""
        mWardID = 0
        mIsSponsorshipBeneficiary = 0
        mInfluentialRoleId = 0
        mHouseholdSize = 0
        mAgeCategory = ""
    End Sub

#Region "Retrieve Overloads" 

    Public Overridable Function Retrieve() As Boolean 

        Return Me.Retrieve(mBeneficiaryID) 

    End Function 

    Public Overridable Function Retrieve(ByVal BeneficiaryID As Long) As Boolean 

        Dim sql As String 

        If BeneficiaryID > 0 Then
            'sql = "Select B.*, W.WardID, D.DistrictID, C.CityID, S.SectionID, SC.SuburbID  FROM tblBeneficiaries B "
            'sql &= "left outer join tblAddresses A On B.BeneficiaryID = A.OwnerID "
            'sql &= "left outer join tblVillages V On V.VillageID = A.VillageID "
            'sql &= "left outer join tblWards W On W.WardID = V.WardID "
            'sql &= "left outer join tblDistricts D On D.DistrictID = W.DistrictID "
            'sql &= "left outer join tblStreets ST On ST.StreetID = A.StreetID "
            'sql &= "left outer join tblSection S On S.SectionID = ST.SectionID "
            'sql &= "left outer join tblSuburbs SC On SC.SuburbID = S.SuburbID "
            'sql &= "left outer join tblCities C On C.CityID = SC.CityID WHERE BeneficiaryID = " & BeneficiaryID

            sql = "SELECT B.*, D.DistrictID, W.Name AS Ward, D.Name AS District " & _
                  " FROM  dbo.tblWards AS W INNER JOIN dbo.tblBeneficiaries AS B ON W.WardID = B.wardID LEFT OUTER JOIN " & _
                  " dbo.tblDistricts AS D ON D.DistrictID = W.DistrictID WHERE BeneficiaryID = " & BeneficiaryID

        Else
            'sql = "SELECT B.*, W.WardID, D.DistrictID, C.CityID, S.SectionID, SC.SuburbID  FROM tblBeneficiaries B "
            'sql &= "left outer join tblAddresses A on B.BeneficiaryID = A.OwnerID "
            'sql &= "left outer join tblVillages V On V.VillageID = A.VillageID "
            'sql &= "left outer join tblWards W on W.WardID = V.WardID "
            'sql &= "left outer join tblDistricts D on D.DistrictID = W.DistrictID "
            'sql &= "left outer join tblStreets ST on ST.StreetID = A.StreetID "
            'sql &= "left outer join tblSection S on S.SectionID = ST.SectionID "
            'sql &= "left outer join tblSuburbs SC On SC.SuburbID = S.SuburbID "
            'sql &= "left outer join tblCities C on C.CityID = SC.CityID WHERE BeneficiaryID = " & mBeneficiaryID
            sql = "SELECT B.*, D.DistrictID, W.Name AS Ward, D.Name AS District " & _
                             " FROM  dbo.tblWards AS W INNER JOIN dbo.tblBeneficiaries AS B ON W.WardID = B.wardID LEFT OUTER JOIN " & _
                             " dbo.tblDistricts AS D ON D.DistrictID = W.DistrictID WHERE BeneficiaryID = " & mBeneficiaryID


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

                log.Warn("Beneficiary Not found.")

                Return False 

            End If 

        Catch e As Exception 

            log.Error(e)
            Return False 

        End Try 

    End Function 

    Public Overridable Function GetBeneficiary() As System.Data.DataSet

        Return GetBeneficiary(mBeneficiaryID) 

    End Function 

    Public Overridable Function GetBeneficiary(ByVal BeneficiaryID As Long) As DataSet 

        Dim sql As String 

        If BeneficiaryID > 0 Then 
            sql = "Select * FROM tblBeneficiaries WHERE BeneficiaryID = " & BeneficiaryID
        Else 
            sql = "Select * FROM tblBeneficiaries WHERE BeneficiaryID = " & mBeneficiaryID
        End If 

        Return GetBeneficiary(sql) 

    End Function

    Public Function RetriveRecordByID(ByVal IDNumber As String) As DataSet

        Dim sql As String = "SELECT TOP 1 * FROM tblBeneficiaries WHERE REPLACE(REPLACE(REPLACE(NationlIDNo, '-', ''), ' ', ''), '_', '') = '" & Replace(Replace(IDNumber, "-", ""), " ", "") & "'"


        '  sql = "SELECT TOP 1 * FROM tblBeneficiaries WHERE NationlIDNo = '" & IDNumber & "'"


        Return GetBeneficiary(sql)

    End Function



    Public Overridable Function GetDataset(ByVal sqlStr As String) As DataSet

        'Dim sql As String

        'If BeneficiaryID > 0 Then
        '    sql = "Select * FROM tblBeneficiaries WHERE BeneficiaryID = " & BeneficiaryID
        'Else
        '    sql = "Select * FROM tblBeneficiaries WHERE BeneficiaryID = " & mBeneficiaryID
        'End If

        Return GetBeneficiary(sqlStr)

    End Function
    Public Function GetAllBeneficiaries(ByVal Criteria As String) As DataSet

        'Dim sql As String = "Select B.[BeneficiaryID], B.[MemberNo], B.[Suffix], B.[FirstName], B.[Surname], B.[Sex], convert(varchar(10), B.[DateOfBirth],10) As DateOfBirth , B.[NationlIDNo], B.[ContactNo]," & _
        '    " M.[Name] As TertiaryInstitute, W.WardID, D.DistrictID, D.Name As District, W.Name As Ward, C.CityID, S.SectionID, SC.SuburbID FROM tblBeneficiaries B "
        'sql &= "left outer join tblAddresses A On B.BeneficiaryID = A.OwnerID "
        'sql &= "left outer join tblVillages V On V.VillageID = A.VillageID "
        'sql &= "left outer join tblWards W On W.WardID = V.WardID "
        'sql &= "left outer join tblDistricts D On D.DistrictID = W.DistrictID "
        'sql &= "left outer join tblStreets ST On ST.StreetID = A.StreetID "
        'sql &= "left outer join tblSection S On S.SectionID = ST.SectionID "
        'sql &= "left outer join tblSuburbs SC On SC.SuburbID = S.SuburbID "
        'sql &= "left outer join tblCities C On C.CityID = SC.CityID "
        'sql &= "left outer join tblTertiaryInstitution M On M.TertiaryInstitutionID = B.InstitutionID " & Criteria & " " & " ORDER BY D.Name, W.Name, B.Surname, B.FirstName "

        'Dim sql As String = "Select B.BeneficiaryID, B.MemberNo, B.Suffix, B.FirstName, B.Surname, B.Sex, CONVERT(varchar(10), B.DateOfBirth, 10) As DateOfBirth, " & _
        '    " B.NationlIDNo, B.ContactNo, M.Name As TertiaryInstitute, W.WardID, " & _
        '               "  D.DistrictID, D.Name As District, W.Name As Ward, C.CityID, S.SectionID, SC.SuburbID, dbo.tblSchools.Name As School " & _
        '                " FROM            dbo.tblBeneficiaries As B LEFT OUTER JOIN " & _
        '                " dbo.tblSchools On B.SchoolId = dbo.tblSchools.SchoolID LEFT OUTER JOIN " & _
        '                " dbo.tblAddresses As A On B.BeneficiaryID = A.OwnerID LEFT OUTER JOIN " & _
        '               "  dbo.tblVillages As V On V.VillageID = A.VillageID LEFT OUTER JOIN " & _
        '               "  dbo.tblWards As W On W.WardID = V.WardID LEFT OUTER JOIN " & _
        '               "  dbo.tblDistricts As D On D.DistrictID = W.DistrictID LEFT OUTER JOIN " & _
        '               "  dbo.tblStreets As ST On ST.StreetID = A.StreetID LEFT OUTER JOIN " & _
        '               "  dbo.tblSection As S On S.SectionID = ST.SectionID LEFT OUTER JOIN " & _
        '              "   dbo.tblSuburbs As SC On SC.SuburbID = S.SuburbID LEFT OUTER JOIN " & _
        '               "  dbo.tblCities As C On C.CityID = SC.CityID LEFT OUTER JOIN " & _
        '               "  dbo.tblTertiaryInstitution As M On M.TertiaryInstitutionID = B.InstitutionID " & Criteria & " " & " ORDER BY D.Name, W.Name, B.Surname, B.FirstName "


        'Dim sql = "Select B.BeneficiaryID, B.MemberNo, B.Suffix, B.FirstName, B.Surname, B.Sex, CONVERT(varchar(10), B.DateOfBirth, 10) As DateOfBirth," &
        '          " B.NationlIDNo, B.ContactNo, M.Name As TertiaryInstitute, W.WardID,  D.DistrictID, D.Name As District, W.Name As Ward, " &
        '          " dbo.tblSchools.Name As School, B.SectionName FROM            dbo.tblDistricts As D RIGHT OUTER JOIN " &
        '          " dbo.tblTertiaryInstitution As M RIGHT OUTER JOIN  dbo.tblSchools RIGHT OUTER JOIN " &
        '          " dbo.tblBeneficiaries As B INNER JOIN  dbo.tblWards As W On B.wardID = W.WardID On dbo.tblSchools.SchoolID = " &
        '          " B.SchoolId On M.TertiaryInstitutionID = B.InstitutionID On D.DistrictID = W.DistrictID " &
        '            Criteria & " ORDER BY District, Ward, B.Surname, B.FirstName "

        Dim sql = "SELECT        TOP (100) PERCENT B.BeneficiaryID,B.AgeCategory, B.MemberNo, B.EmailAddress, B.Suffix, B.FirstName, B.Surname, B.Sex, CONVERT(varchar(10), B.DateOfBirth, 10) AS Expr1, B.NationlIDNo, B.ContactNo, M.Name AS TertiaryInstitute, 
                         W.WardID, D.DistrictID, D.Name AS District, W.Name AS Ward, dbo.tblSchools.Name AS School, B.SectionName, dbo.tblDisability.Description, dbo.tblDisabilityStatus.Description AS DisabilityStatus
FROM            dbo.tblSchools RIGHT OUTER JOIN
                         dbo.tblDisability RIGHT OUTER JOIN
                         dbo.tblDisabilityStatus RIGHT OUTER JOIN
                         dbo.tblBeneficiaries AS B INNER JOIN
                         dbo.tblWards AS W ON B.wardID = W.WardID ON dbo.tblDisabilityStatus.ObjectID = B.DisabilityStatus ON dbo.tblDisability.ObjectID = B.Disability ON dbo.tblSchools.SchoolID = B.SchoolId LEFT OUTER JOIN
                         dbo.tblTertiaryInstitution AS M ON B.InstitutionID = M.TertiaryInstitutionID LEFT OUTER JOIN
                         dbo.tblDistricts AS D ON W.DistrictID = D.DistrictID " &
                    Criteria & "
Order By District, Ward, B.Surname, B.FirstName"

        Return GetBeneficiary(sql)

        

    End Function

    Public Function GetBeneficiaryHousehold(ByVal BeneficiaryID As Long) As DataSet

        ' Dim sql As String = "Select * FROM tblBeneficiaries WHERE ParentID = " & BeneficiaryID & " Or BeneficiaryID = " & BeneficiaryID

        Dim sql As String = "Select dbo.tblBeneficiaries.BeneficiaryID, dbo.tblBeneficiaries.AgeCategory, dbo.tblBeneficiaries.MemberNo, dbo.tblBeneficiaries.Suffix, " &
                " dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.EmailAddress, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, dbo.tblBeneficiaries.DateOfBirth," &
                " dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.HealthStatus, dbo.tblBeneficiaries.DisabilityStatus, " &
                " dbo.tblBeneficiaries.LevelOfEducation, dbo.tblBeneficiaries.Opharnhood, dbo.tblBeneficiaries.MajorSourceIncome, " &
                " dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.Condition, dbo.tblBeneficiaries.Attendance, " &
                " dbo.tblBeneficiaries.Disability, dbo.tblBeneficiaries.Regularity, dbo.tblBeneficiaries.HouseNo, " &
                " dbo.tblBeneficiaries.VillageID, dbo.tblBeneficiaries.StreetID, dbo.tblBeneficiaries.SerialNo, dbo.tblBeneficiaries.IsUrban, " &
                " dbo.tblBeneficiaries.ParentID, dbo.tblBeneficiaries.CreatedBy, dbo.tblBeneficiaries.CreatedDate, dbo.tblBeneficiaries.UpdatedBy, " &
                " dbo.tblBeneficiaries.UpdatedDate, dbo.tblBeneficiaries.IsDependant, dbo.tblBeneficiaries.RelationshipID, " &
                " dbo.tblBeneficiaries.InstitutionID, dbo.tblBeneficiaries.SchoolId, dbo.luMaritalStatus.Description As MaritalStatus, InfluentialRoleId  " &
                " FROM  dbo.tblBeneficiaries INNER JOIN dbo.luMaritalStatus On dbo.tblBeneficiaries.MaritalStatus = dbo.luMaritalStatus.ObjectID " &
                " WHERE ParentID = " & BeneficiaryID & " Or BeneficiaryID = " & BeneficiaryID

        Return GetBeneficiary(sql)



    End Function

    Protected Overridable Function GetBeneficiary(ByVal sql As String) As DataSet 

        Return db.ExecuteDataSet(CommandType.Text, sql) 

    End Function 

#End Region 

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object) 

        With Record 

            mBeneficiaryID = Catchnull(.Item("BeneficiaryID"), 0)
            mSuffix = Catchnull(.Item("Suffix"), 0)
            mMaritalStatus = Catchnull(.Item("MaritalStatus"), 0)
            mHealthStatus = Catchnull(.Item("HealthStatus"), 0)
            mDisabilityStatus = Catchnull(.Item("DisabilityStatus"), 0)
            mLevelOfEducation = Catchnull(.Item("LevelOfEducation"), 0)
            mRegularity = Catchnull(.Item("Regularity"), 0)
            mVillageID = Catchnull(.Item("VillageID"), 0)
            mStreetID = Catchnull(.Item("StreetID"), 0)
            mIsDependant = Catchnull(.Item("IsDependant"), 0)
            mCreatedBy = Catchnull(.Item("CreatedBy"), 0)
            mUpdatedBy = Catchnull(.Item("UpdatedBy"), 0)
            mOpharnhood = Catchnull(.Item("Opharnhood"), 0)
            mMajorSourceIncome = Catchnull(.Item("MajorSourceIncome"), 0)
            mContactNo = Catchnull(.Item("ContactNo"), 0)
            mCondition = Catchnull(.Item("Condition"), 0)
            mAttendance = Catchnull(.Item("Attendance"), 0)
            mDisability = Catchnull(.Item("Disability"), 0)
            mDateOfBirth = Catchnull(.Item("DateOfBirth"), "")
            mCreatedDate = Catchnull(.Item("CreatedDate"), "")
            mUpdatedDate = Catchnull(.Item("UpdatedDate"), "")
            mIsUrban = Catchnull(.Item("IsUrban"), FALSE)
            mMemberNo = Catchnull(.Item("MemberNo"), "")
            mFirstName = Catchnull(.Item("FirstName"), "")
            mSurname = Catchnull(.Item("Surname"), "")
            mSex = Catchnull(.Item("Sex"), "")
            mNationlIDNo = Catchnull(.Item("NationlIDNo"), "")
            mHouseNo = Catchnull(.Item("HouseNo"), "")
            mSerialNo = Catchnull(.Item("SerialNo"), "")
            mParentID = Catchnull(.Item("ParentID"), 0)
            mRelationshipID = Catchnull(.Item("RelationshipID"), 0)

            'mSurburbID = Catchnull(.Item("SuburbID"), 0)
            'mSectionID = Catchnull(.Item("SectionID"), 0)

            mCityID = 0
            mSurburbID = 0
            mSectionID = 0

            mDistrictID = Catchnull(.Item("DistrictID"), 0)
            mWardID = Catchnull(.Item("WardID"), 0)
            mInstitutionID = Catchnull(.item("InstitutionID"), 0)
            mSchoolID = Catchnull(.item("SchoolID"), 0)
            mSectionName = Catchnull(.Item("SectionName"), "")
            mCountryOfOriginID = Catchnull(.item("CountryOfOriginID"), 0)
            mIsSponsorshipBeneficiary = Catchnull(.Item("IsSponsorshipBeneficiary"), 0)
            mInfluentialRoleId = Catchnull(.Item("InfluentialRoleId"), 0)
            mHouseholdSize = Catchnull(.Item("HouseholdSize"), 0)

            mHealthCenterID = Catchnull(.Item("HealthCenterID"), 0)
            mEmailAddress = Catchnull(.Item("EmailAddress"), "")
            mAgeCategory = Catchnull(.Item("AgeCategory"), "")
            'mHealthCenterID
        End With 

    End Sub 

#Region "Save" 

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand) 

        db.AddInParameter(cmd, "@BeneficiaryID", DBType.Int32, mBeneficiaryID) 
        db.AddInParameter(cmd, "@Suffix", DBType.Int32, mSuffix) 
        db.AddInParameter(cmd, "@MaritalStatus", DBType.Int32, mMaritalStatus) 
        db.AddInParameter(cmd, "@HealthStatus", DBType.Int32, mHealthStatus) 
        db.AddInParameter(cmd, "@DisabilityStatus", DBType.Int32, mDisabilityStatus) 
        db.AddInParameter(cmd, "@LevelOfEducation", DBType.Int32, mLevelOfEducation) 
        db.AddInParameter(cmd, "@Regularity", DBType.Int32, mRegularity) 
        db.AddInParameter(cmd, "@VillageID", DBType.Int32, mVillageID) 
        db.AddInParameter(cmd, "@StreetID", DBType.Int32, mStreetID) 
        db.AddInParameter(cmd, "@UpdatedBy", DBType.Int32, mObjectUserID) 
        db.AddInParameter(cmd, "@Opharnhood", DBType.Int32, mOpharnhood) 
        db.AddInParameter(cmd, "@MajorSourceIncome", DBType.Int32, mMajorSourceIncome) 
        db.AddInParameter(cmd, "@ContactNo", DBType.Int32, mContactNo) 
        db.AddInParameter(cmd, "@Condition", DBType.Int32, mCondition) 
        db.AddInParameter(cmd, "@Attendance", DBType.Int32, mAttendance) 
        db.AddInParameter(cmd, "@Disability", DBType.Int32, mDisability) 
        db.AddInParameter(cmd, "@DateOfBirth", DBType.String, mDateOfBirth) 
        db.AddInParameter(cmd, "@IsUrban", DBType.Boolean, mIsUrban) 
        db.AddInParameter(cmd, "@MemberNo", DBType.String, mMemberNo) 
        db.AddInParameter(cmd, "@FirstName", DBType.String, mFirstName) 
        db.AddInParameter(cmd, "@Surname", DbType.String, mSurname)
        db.AddInParameter(cmd, "@IsDependant", DbType.String, mIsDependant)
        db.AddInParameter(cmd, "@Sex", DBType.String, mSex) 
        db.AddInParameter(cmd, "@NationlIDNo", DBType.String, mNationlIDNo) 
        db.AddInParameter(cmd, "@HouseNo", DBType.String, mHouseNo) 
        db.AddInParameter(cmd, "@SerialNo", DbType.String, mSerialNo)
        db.AddInParameter(cmd, "@ParentID", DbType.Int32, IIf(mParentID > 0, mParentID, DBNull.Value))
        db.AddInParameter(cmd, "@RelationshipID", DbType.Int32, mRelationshipID)
        db.AddInParameter(cmd, "@InstitutionID", DbType.Int32, mInstitutionID)
        db.AddInParameter(cmd, "@SchoolID", DbType.Int32, mSchoolID)
        db.AddInParameter(cmd, "@CountryOfOriginID", DbType.Int32, mCountryOfOriginID)
        db.AddInParameter(cmd, "@SectionName", DbType.String, mSectionName)
        db.AddInParameter(cmd, "@WardID", DbType.Int32, mWardID)
        db.AddInParameter(cmd, "@IsSponsorshipBeneficiary", DbType.Int32, mIsSponsorshipBeneficiary)
        db.AddInParameter(cmd, "@InfluentialRoleId", DbType.Int32, mInfluentialRoleId)
        db.AddInParameter(cmd, "@HouseholdSize", DbType.Int32, mHouseholdSize)
        db.AddInParameter(cmd, "@HealthCenterID", DbType.Int32, mHealthCenterID)
        db.AddInParameter(cmd, "@EmailAddress", DbType.String, mEmailAddress)
        db.AddInParameter(cmd, "@AgeCategory", DbType.String, mAgeCategory)
        'mHealthCenterID
        'IsSponsorshipBeneficiary

    End Sub 

Public Overridable Function Save() As Boolean 

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_Beneficiary") 

        GenerateSaveParameters(db, cmd)

        Try 

            Dim ds As DataSet = db.ExecuteDataSet(cmd) 

            If ds isnot nothing andalso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then 

                mBeneficiaryID = ds.Tables(0).Rows(0)(0) 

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

        'Return Delete("UPDATE tblBeneficiaries Set Deleted = 1 WHERE BeneficiaryID = " & mBeneficiaryID) 
        Return Delete("DELETE FROM tblBeneficiaries WHERE BeneficiaryID = " & mBeneficiaryID) 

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

#Region "Miscellaneous"

    Public Function GenerateMemberNo() As String

        Return mSurname.Substring(0, 2) & mBeneficiaryID.ToString().PadLeft(4, "0")

    End Function

    Public Function GetNextSuffix() As Long

        Try

            Dim cmd As Common.DbCommand = db.GetStoredProcCommand("sp_GenerateNextSuffix")

            db.AddInParameter(cmd, "@ParentID", DbType.String, IIf(mIsDependant = 0, mBeneficiaryID, mParentID))

            Return db.ExecuteScalar(cmd)

        Catch ex As Exception

            log.Error(ex)
            Return 0

        End Try

    End Function

#End Region

End Class