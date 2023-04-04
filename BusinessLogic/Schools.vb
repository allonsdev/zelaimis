Imports Microsoft.Practices.EnterpriseLibrary.Data 
Imports Universal.CommonFunctions 

Public Class Schools

#region "Variables"

    Protected mSchoolID As long
    Protected mWardID As Long
    Protected mProvinceID As Long
    Protected mDistrictID As Long
    Protected mSchoolTypeID As long
    Protected mStaffCompliment As long
    Protected mNoOfMaleStudents As long
    Protected mNoOfFemaleStudents As long
    Protected mTotalEnrollment As long
    Protected mCreatedBy As long
    Protected mUpdatedBy As long
    Protected mCreatedDate As string
    Protected mUpdatedDate As string
    Protected mLongitude As decimal
    Protected mLatitude As Decimal

    Protected mContactPerson As String
    Protected mContactNumber As String
    Protected mContactDesignation As String
    Protected mContactEmail As String

    Protected mCountryID As Long


    Protected mName As string
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

    Protected db As Database 
    Protected mConnectionName As String 
    Protected mObjectUserID As Long 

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

    Public  Property SchoolID() As long
        Get
		return mSchoolID
        End Get
        Set(ByVal value As long)
		mSchoolID = value
        End Set
    End Property

    Public  Property WardID() As long
        Get
		return mWardID
        End Get
        Set(ByVal value As long)
		mWardID = value
        End Set
    End Property

    Public Property ProvinceID() As Long
        Get
            Return mProvinceID
        End Get
        Set(ByVal value As Long)
            mProvinceID = value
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

    Public  Property SchoolTypeID() As long
        Get
		return mSchoolTypeID
        End Get
        Set(ByVal value As long)
		mSchoolTypeID = value
        End Set
    End Property

    Public  Property StaffCompliment() As long
        Get
		return mStaffCompliment
        End Get
        Set(ByVal value As long)
		mStaffCompliment = value
        End Set
    End Property

    Public  Property NoOfMaleStudents() As long
        Get
		return mNoOfMaleStudents
        End Get
        Set(ByVal value As long)
		mNoOfMaleStudents = value
        End Set
    End Property

    Public  Property NoOfFemaleStudents() As long
        Get
		return mNoOfFemaleStudents
        End Get
        Set(ByVal value As long)
		mNoOfFemaleStudents = value
        End Set
    End Property

    Public  Property TotalEnrollment() As long
        Get
		return mTotalEnrollment
        End Get
        Set(ByVal value As long)
		mTotalEnrollment = value
        End Set
    End Property

    Public Property ContactEmail() As String
        Get
            Return mContactEmail
        End Get
        Set(ByVal value As String)
            mContactEmail = value
        End Set
    End Property

    Public Property ContactPerson() As String
        Get
            Return mContactPerson
        End Get
        Set(ByVal value As String)
            mContactPerson = value
        End Set
    End Property

    Public Property ContactNumber() As String
        Get
            Return mContactNumber
        End Get
        Set(ByVal value As String)
            mContactNumber = value
        End Set
    End Property

    Public Property ContactDesignation() As String
        Get
            Return mContactDesignation
        End Get
        Set(ByVal value As String)
            mContactDesignation = value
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

    Public Property CountryID() As Long
        Get
            Return mCountryID
        End Get
        Set(ByVal value As Long)
            mCountryID = value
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

    Public  Property Longitude() As decimal
        Get
		return mLongitude
        End Get
        Set(ByVal value As decimal)
		mLongitude = value
        End Set
    End Property

    Public  Property Latitude() As decimal
        Get
		return mLatitude
        End Get
        Set(ByVal value As decimal)
		mLatitude = value
        End Set
    End Property

    Public  Property Name() As string
        Get
		return mName
        End Get
        Set(ByVal value As string)
		mName = value
        End Set
    End Property

#end region

#region "Methods"

#Region "Constructors" 
 
    Public Sub New(ByVal ConnectionName As String, ByVal ObjectUserID As Long) 

        mObjectUserID = ObjectUserID 
        mConnectionName = ConnectionName 
        db = New DatabaseProviderFactory().Create(ConnectionName)

    End Sub 

#End Region 

    Public Sub Clear()

        CountryID = 0
        mProvinceID = 0
        mDistrictID = 0
        mWardID = 0
        SchoolID = 0
        mSchoolTypeID = 0
        mStaffCompliment = 0
        mNoOfMaleStudents = 0
        mNoOfFemaleStudents = 0
        mTotalEnrollment = 0
        mCreatedBy = mObjectUserID
        mUpdatedBy = 0
        mCreatedDate = ""
        mUpdatedDate = ""
        mLongitude = 0.0
        mLatitude = 0.0
        mName = ""
        mContactPerson = ""
        mContactDesignation = ""
        mContactNumber = ""
        mContactEmail = ""

    End Sub

#Region "Retrieve Overloads" 

    Public Overridable Function Retrieve() As Boolean 

        Return Me.Retrieve(mSchoolID) 

    End Function 

    Public Overridable Function Retrieve(ByVal SchoolID As Long) As Boolean 

        Dim sql As String 

        If SchoolID > 0 Then 
            sql = "SELECT C.*, D.DistrictID, P.ProvinceID, P.CountryID FROM tblSchools C inner join tblWards W on W.WardID = C.WardID "
            sql &= "inner join tblDistricts D on D.DistrictID = W.DistrictID "
            sql &= "inner join tblProvinces P on P.ProvinceID = D.ProvinceID  WHERE SchoolID = " & SchoolID
        Else 
            sql = "SELECT * FROM tblSchools WHERE SchoolID = " & mSchoolID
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

                log.Warn("Schools not found.")

                Return False 

            End If 

        Catch e As Exception 

            log.Error(e)
            Return False 

        End Try 

    End Function

    Public Function RetrieveAll() As DataSet

        'Dim sql As String = "SELECT S.*, ST.Description As SchoolType FROM tblSchools S inner join luSchoolTypes ST on S.SchoolTypeID = ST.SchoolTypeID"
        Dim sql As String = "SELECT distinct dbo.luCountries.CountryName, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District," &
                            " ST.Description AS SchoolType, S.SchoolID, S.WardID, S.SchoolTypeID, S.Name, S.Longitude, " &
                            " S.Latitude, S.StaffCompliment, S.NoOfMaleStudents, S.NoOfFemaleStudents, S.TotalEnrollment, " &
                            " S.CreatedBy, S.CreatedDate, S.UpdatedBy, S.UpdatedDate, S.contactPerson, S.contactNumber, S.contactDesignation, " &
                            " S.contactEmail, dbo.luCountries.CountryID FROM            dbo.tblSchools AS S INNER JOIN " &
                            "  dbo.luSchoolTypes AS ST ON S.SchoolTypeID = ST.SchoolTypeID INNER JOIN  " &
                          " dbo.tblWards ON S.WardID = dbo.tblWards.WardID INNER JOIN  " &
                          " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN  " &
                         "  dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID INNER JOIN " &
                         "  dbo.luCountries ON dbo.tblProvinces.CountryID = dbo.luCountries.CountryID INNER JOIN  " &
                         "  dbo.tblStaffMemberCountries ON dbo.luCountries.CountryID = dbo.tblStaffMemberCountries.CountryId  " &
 " WHERE        (dbo.tblStaffMemberCountries.UserId = " & CookiesWrapper.thisUserID & ")  " &
 " ORDER BY dbo.luCountries.CountryName, Province, District, SchoolType, S.Name  "

        Return GetSchools(sql)

    End Function


    Public Function RetrieveAllProjectSchools(ByVal ProjectId As Long) As DataSet

        'Dim sql As String = "SELECT S.*, ST.Description As SchoolType FROM tblSchools S inner join luSchoolTypes ST on S.SchoolTypeID = ST.SchoolTypeID"
        Dim sql As String = "SELECT dbo.luCountries.CountryName, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District," & _
                            " ST.Description AS SchoolType, S.SchoolID, S.WardID, S.SchoolTypeID, S.Name, S.Longitude, " & _
                            " S.Latitude, S.StaffCompliment, S.NoOfMaleStudents, S.NoOfFemaleStudents, S.TotalEnrollment, " & _
                            " S.CreatedBy, S.CreatedDate, S.UpdatedBy, S.UpdatedDate, S.contactPerson, S.contactNumber, S.contactDesignation, " & _
                            " S.contactEmail, dbo.luCountries.CountryID FROM            dbo.tblSchools AS S INNER JOIN " & _
                            "  dbo.luSchoolTypes AS ST ON S.SchoolTypeID = ST.SchoolTypeID INNER JOIN  " & _
                          " dbo.tblWards ON S.WardID = dbo.tblWards.WardID INNER JOIN  " & _
                          " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN  " & _
                         "  dbo.tblProvinces ON dbo.tblDistricts.ProvinceID = dbo.tblProvinces.ProvinceID INNER JOIN " & _
                         "  dbo.luCountries ON dbo.tblProvinces.CountryID = dbo.luCountries.CountryID INNER JOIN  " & _
                         "  dbo.tblStaffMemberCountries ON dbo.luCountries.CountryID = dbo.tblStaffMemberCountries.CountryId  " & _
 " WHERE        (dbo.tblStaffMemberCountries.UserId = " & CookiesWrapper.thisUserID & ")  " & _
 " AND  S.SchoolID  IN (SELECT SchoolId FROM tblProjectSchools WHERE ProjectId = " & ProjectId & ") " & _
 " ORDER BY dbo.luCountries.CountryName, Province, District, SchoolType, S.Name  "

        Return GetSchools(sql)

    End Function
    Public Function RetrieveStudents(ByVal SchoolID As Long) As DataSet

        Dim sql As String = "SELECT tblBeneficiaries.BeneficiaryID, tblBeneficiaries.Surname, tblBeneficiaries.FirstName, tblBeneficiaries.Sex, " & _
                            " tblBeneficiaries.DateOfBirth, tblBeneficiaries.NationlIDNo, tblBeneficiaries.ContactNo FROM   " & _
                            " tblBeneficiaries INNER JOIN tblSchools ON tblBeneficiaries.SchoolID = tblSchools.SchoolID " & _
                            " WHERE tblSchools.SchoolID = " & SchoolID & " ORDER BY tblBeneficiaries.Surname, tblBeneficiaries.FirstName"

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function



    Public Overridable Function GetSchools() As System.Data.DataSet

        Return GetSchools(mSchoolID)

    End Function

    Public Overridable Function GetSchools(ByVal SchoolID As Long) As DataSet 

        Dim sql As String 

        If SchoolID > 0 Then 
            sql = "SELECT * FROM tblSchools WHERE SchoolID = " & SchoolID
        Else 
            sql = "SELECT * FROM tblSchools WHERE SchoolID = " & mSchoolID
        End If 

        Return GetSchools(sql) 

    End Function 

    
    Protected Overridable Function GetSchools(ByVal sql As String) As DataSet 

        Return db.ExecuteDataSet(CommandType.Text, sql) 

    End Function 

#End Region 

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object) 

        With Record 

            mSchoolID = Catchnull(.Item("SchoolID"), 0)
            mWardID = Catchnull(.Item("WardID"), 0)
            mProvinceID = Catchnull(.Item("ProvinceID"), 0)
            mDistrictID = Catchnull(.Item("DistrictID"), 0)
            mSchoolTypeID = Catchnull(.Item("SchoolTypeID"), 0)
            mStaffCompliment = Catchnull(.Item("StaffCompliment"), 0)
            mNoOfMaleStudents = Catchnull(.Item("NoOfMaleStudents"), 0)
            mNoOfFemaleStudents = Catchnull(.Item("NoOfFemaleStudents"), 0)
            mTotalEnrollment = Catchnull(.Item("TotalEnrollment"), 0)
            mCreatedBy = Catchnull(.Item("CreatedBy"), 0)
            mUpdatedBy = Catchnull(.Item("UpdatedBy"), 0)
            mCreatedDate = Catchnull(.Item("CreatedDate"), "")
            mUpdatedDate = Catchnull(.Item("UpdatedDate"), "")
            mLongitude = Catchnull(.Item("Longitude"), 0.0)
            mLatitude = Catchnull(.Item("Latitude"), 0.0)
            mName = Catchnull(.Item("Name"), "")
            mContactPerson = Catchnull(.Item("contactPerson"), "")
            mContactDesignation = Catchnull(.Item("contactDesignation"), "")
            mContactNumber = Catchnull(.Item("contactNumber"), "")
            mContactEmail = Catchnull(.Item("contactEmail"), "")
            mCountryID = Catchnull(.Item("CountryID"), "")

        End With 

    End Sub 

#region "Save" 

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand) 

        db.AddInParameter(cmd, "@SchoolID", DBType.Int32, mSchoolID) 
        db.AddInParameter(cmd, "@WardID", DBType.Int32, mWardID) 
        db.AddInParameter(cmd, "@SchoolTypeID", DBType.Int32, mSchoolTypeID) 
        db.AddInParameter(cmd, "@StaffCompliment", DBType.Int32, mStaffCompliment) 
        db.AddInParameter(cmd, "@NoOfMaleStudents", DBType.Int32, mNoOfMaleStudents) 
        db.AddInParameter(cmd, "@NoOfFemaleStudents", DBType.Int32, mNoOfFemaleStudents) 
        db.AddInParameter(cmd, "@TotalEnrollment", DBType.Int32, mTotalEnrollment) 
        db.AddInParameter(cmd, "@UpdatedBy", DBType.Int32, mObjectUserID) 
        db.AddInParameter(cmd, "@Longitude", DbType.Decimal, mLongitude) 
        db.AddInParameter(cmd, "@Latitude", DbType.Decimal, mLatitude) 
        db.AddInParameter(cmd, "@Name", DbType.String, mName)
        db.AddInParameter(cmd, "@contactPerson", DbType.String, mContactPerson)
        db.AddInParameter(cmd, "@contactDesignation", DbType.String, mContactDesignation)
        db.AddInParameter(cmd, "@contactNumber", DbType.String, mContactNumber)
        db.AddInParameter(cmd, "@contactEmail", DbType.String, mContactEmail)

    End Sub 

Public Overridable Function Save() As Boolean 

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_Schools") 

        GenerateSaveParameters(db, cmd)

        Try 

            Dim ds As DataSet = db.ExecuteDataSet(cmd) 

            If ds isnot nothing andalso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then 

                mSchoolID = ds.Tables(0).Rows(0)(0) 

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

        'Return Delete("UPDATE tblSchools SET Deleted = 1 WHERE SchoolID = " & mSchoolID) 
        Return Delete("DELETE FROM tblSchools WHERE SchoolID = " & mSchoolID) 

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

#end region

End Class