
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Universal.CommonFunctions
Public Class TertiaryInstitution

#Region "Variables"

    Protected mInstitutionID As Long
    Protected mWardID As Long
    Protected mProvinceID As Long
    Protected mDistrictID As Long
    Protected mInstitutionTypeID As Long
    Protected mStaffCompliment As Long
    Protected mNoOfMaleStudents As Long
    Protected mNoOfFemaleStudents As Long
    Protected mTotalEnrollment As Long
    Protected mCreatedBy As Long
    Protected mUpdatedBy As Long
    Protected mCreatedDate As String
    Protected mUpdatedDate As String
    Protected mLongitude As Decimal
    Protected mLatitude As Decimal
    Protected mName As String
    Protected mContactPerson As String
    Protected mContactNumber As String
    Protected mContactDesignation As String
    Protected mContactEmail As String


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

    Public Property InstitutionID() As Long
        Get
            Return mInstitutionID
        End Get
        Set(ByVal value As Long)
            mInstitutionID = value
        End Set
    End Property

    Public Property WardID() As Long
        Get
            Return mWardID
        End Get
        Set(ByVal value As Long)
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

    Public Property InstitutionTypeID() As Long
        Get
            Return mInstitutionTypeID
        End Get
        Set(ByVal value As Long)
            mInstitutionTypeID = value
        End Set
    End Property

    Public Property StaffCompliment() As Long
        Get
            Return mStaffCompliment
        End Get
        Set(ByVal value As Long)
            mStaffCompliment = value
        End Set
    End Property

    Public Property NoOfMaleStudents() As Long
        Get
            Return mNoOfMaleStudents
        End Get
        Set(ByVal value As Long)
            mNoOfMaleStudents = value
        End Set
    End Property

    Public Property NoOfFemaleStudents() As Long
        Get
            Return mNoOfFemaleStudents
        End Get
        Set(ByVal value As Long)
            mNoOfFemaleStudents = value
        End Set
    End Property

    Public Property TotalEnrollment() As Long
        Get
            Return mTotalEnrollment
        End Get
        Set(ByVal value As Long)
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

    Public Property Longitude() As Decimal
        Get
            Return mLongitude
        End Get
        Set(ByVal value As Decimal)
            mLongitude = value
        End Set
    End Property

    Public Property Latitude() As Decimal
        Get
            Return mLatitude
        End Get
        Set(ByVal value As Decimal)
            mLatitude = value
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

        InstitutionID = 0
        mWardID = 0
        mInstitutionTypeID = 0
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

        Return Me.Retrieve(mInstitutionID)

    End Function

    Public Overridable Function Retrieve(ByVal InstitutionID As Long) As Boolean

        Dim sql As String

        If InstitutionID > 0 Then
            sql = "SELECT C.*, D.DistrictID, P.ProvinceID FROM tblTertiaryInstitution C inner join tblWards W on W.WardID = C.WardID "
            sql &= "inner join tblDistricts D on D.DistrictID = W.DistrictID "
            sql &= "inner join tblProvinces P on P.ProvinceID = D.ProvinceID  WHERE TertiaryInstitutionID = " & InstitutionID
        Else
            sql = "SELECT * FROM tblTertiaryInstitution WHERE TertiaryInstitutionID= " & mInstitutionID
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

                log.Warn("Tertiary Institutions not found.")

                Return False

            End If

        Catch e As Exception

            log.Error(e)
            Return False

        End Try

    End Function

    Public Function RetrieveAll() As DataSet

        ' Dim sql As String = "SELECT S.*, ST.Description As [Institution Type] FROM tblTertiaryInstitution S inner join luTertiaryInstitutionTypes ST on S.TertiaryInstitutionTypeID = ST.TertiaryInstitutionTypeID"

        Dim sql As String = "SELECT tblTertiaryInstitution.TertiaryInstitutionID, tblProvinces.Name AS Province, tblDistricts.Name AS District, luTertiaryInstitutionTypes.Description " & _
                            " AS [Type of Institution], tblTertiaryInstitution.Name AS [Name of Institution], " & _
                            " tblTertiaryInstitution.StaffCompliment, tblTertiaryInstitution.NoOfMaleStudents, " & _
                            " tblTertiaryInstitution.NoOfFemaleStudents, tblTertiaryInstitution.TotalEnrollment, " & _
                            " tblTertiaryInstitution.Longitude, tblTertiaryInstitution.Latitude, " & _
                            " tblTertiaryInstitution.contactPerson, tblTertiaryInstitution.contactNumber,tblTertiaryInstitution.contactDesignation, tblTertiaryInstitution.contactEmail FROM  " & _
                            " tblTertiaryInstitution INNER JOIN tblWards ON tblTertiaryInstitution.WardID = " & _
                            " tblWards.WardID INNER JOIN tblDistricts ON tblWards.DistrictID = tblDistricts.DistrictID INNER JOIN " & _
                            " tblProvinces ON tblDistricts.ProvinceID = tblProvinces.ProvinceID INNER JOIN " & _
                            " luTertiaryInstitutionTypes ON tblTertiaryInstitution.TertiaryInstitutionTypeID = " & _
                            " luTertiaryInstitutionTypes.TertiaryInstitutionTypeID"

        Return GetInstitutions(sql)

    End Function


    Public Function RetrieveStudents(ByVal InstitutionID As Long) As DataSet
        Dim sql As String = "SELECT tblBeneficiaries.BeneficiaryID, tblBeneficiaries.Surname, tblBeneficiaries.FirstName, tblBeneficiaries.Sex, " & _
                            " tblBeneficiaries.DateOfBirth, tblBeneficiaries.NationlIDNo, tblBeneficiaries.ContactNo FROM   " & _
                            " tblBeneficiaries INNER JOIN tblTertiaryInstitution ON tblBeneficiaries.InstitutionID = tblTertiaryInstitution.TertiaryInstitutionID " & _
                            " WHERE tblTertiaryInstitution.TertiaryInstitutionID = " & InstitutionID & " ORDER BY tblBeneficiaries.Surname, tblBeneficiaries.FirstName"

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function
    Public Overridable Function GetInstitutions() As System.Data.DataSet

        Return GetInstitutions(mInstitutionID)

    End Function

    Public Overridable Function GetInstitutions(ByVal InstitutionID As Long) As DataSet

        Dim sql As String

        If InstitutionID > 0 Then
            sql = "SELECT * FROM tblTertiaryInstitution WHERE TertiaryInstitutionID = " & InstitutionID
        Else
            sql = "SELECT * FROM tblTertiaryInstitution WHERE TertiaryInstitutionID = " & mInstitutionID
        End If

        Return GetInstitutions(sql)

    End Function

    Protected Overridable Function GetInstitutions(ByVal sql As String) As DataSet

        Return db.ExecuteDataSet(CommandType.Text, sql)

    End Function

#End Region

    Protected Friend Overridable Sub LoadDataRecord(ByRef Record As Object)
        On Error Resume Next
        With Record

            mInstitutionID = Catchnull(.Item("TertiaryInstitutionID"), 0)
            mWardID = Catchnull(.Item("WardID"), 0)
            mProvinceID = Catchnull(.Item("ProvinceID"), 0)
            mDistrictID = Catchnull(.Item("DistrictID"), 0)
            mInstitutionTypeID = Catchnull(.Item("TertiaryInstitutionTypeID"), 0)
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

        End With

    End Sub

#Region "Save"

    Public Overridable Sub GenerateSaveParameters(ByRef db As Database, ByRef cmd As System.Data.Common.DbCommand)

        db.AddInParameter(cmd, "@InstitutionID", DBType.Int32, mInstitutionID)
        db.AddInParameter(cmd, "@WardID", DBType.Int32, mWardID)
        db.AddInParameter(cmd, "@InstitutionTypeID", DBType.Int32, mInstitutionTypeID)
        db.AddInParameter(cmd, "@StaffCompliment", DBType.Int32, mStaffCompliment)
        db.AddInParameter(cmd, "@NoOfMaleStudents", DBType.Int32, mNoOfMaleStudents)
        db.AddInParameter(cmd, "@NoOfFemaleStudents", DBType.Int32, mNoOfFemaleStudents)
        db.AddInParameter(cmd, "@TotalEnrollment", DBType.Int32, mTotalEnrollment)
        db.AddInParameter(cmd, "@UpdatedBy", DBType.Int32, mObjectUserID)
        db.AddInParameter(cmd, "@Longitude", DbType.Decimal, mLongitude)
        db.AddInParameter(cmd, "@Latitude", DbType.Decimal, mLatitude)
        db.AddInParameter(cmd, "@Name", DBType.String, mName)
        db.AddInParameter(cmd, "@contactPerson", DbType.String, mContactPerson)
        db.AddInParameter(cmd, "@contactDesignation", DbType.String, mContactDesignation)
        db.AddInParameter(cmd, "@contactNumber", DbType.String, mContactNumber)
        db.AddInParameter(cmd, "@contactEmail", DbType.String, mContactEmail)
    End Sub

    Public Overridable Function Save() As Boolean

        Dim cmd As System.Data.Common.DbCommand = db.GetStoredProcCommand("sp_Save_TertiaryInstitute")

        GenerateSaveParameters(db, cmd)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(cmd)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                mInstitutionID = ds.Tables(0).Rows(0)(0)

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

        'Return Delete("UPDATE tblTertiaryInstitution SET Deleted = 1 WHERE TertiaryInstitutionID = " & mInstitutionID) 
        Return Delete("DELETE FROM tblTertiaryInstitution WHERE TertiaryInstitutionID = " & mInstitutionID)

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
