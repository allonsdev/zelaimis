USE [PrimaSysActionAid]
GO

/****** Object:  StoredProcedure [dbo].[sp_Save_Schools]    Script Date: 1/22/2016 10:13:25 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

alter table tblSchools
Add contactPerson varChar(100)

alter table tblSchools
Add contactNumber varChar(50)

alter table tblSchools
Add contactDesignation varChar(100)

alter table tblSchools
Add contactEmail varChar(100)



alter table tblTertiaryInstitution
Add contactPerson varChar(100)

alter table tblTertiaryInstitution
Add contactNumber varChar(50)

alter table tblTertiaryInstitution
Add contactDesignation varChar(100)

alter table tblTertiaryInstitution
Add contactEmail varChar(100)

GO


ALTER PROCEDURE [dbo].[sp_Save_Schools] 
( 
	@SchoolID int = null output,  
	@WardID int = null, 
	@SchoolTypeID int = null, 
	@StaffCompliment int = null, 
	@NoOfMaleStudents int = null, 
	@NoOfFemaleStudents int = null, 
	@TotalEnrollment int = null, 
	@UpdatedBy int = null, 
	@Longitude numeric(18,6) = null, 
	@Latitude numeric(18,6) = null, 
	@Name varchar(150) = null,
	@contactPerson varchar(100) = null,
	@contactDesignation varchar(100) = null,
	@contactNumber varchar(50) = null,
	@contactEmail varchar(100) = null
) 
AS 
BEGIN 
 
	IF @SchoolID IS NULL OR @SchoolID <= 0 
	BEGIN 
		 
		SELECT @SchoolID = NULL 
 
		INSERT INTO [tblSchools](
			[WardID], 
			[SchoolTypeID], 
			[StaffCompliment], 
			[NoOfMaleStudents], 
			[NoOfFemaleStudents], 
			[TotalEnrollment], 
			[Longitude], 
			[Latitude], 
			[Name], 			
			[CreatedDate], 			
			[CreatedBy],
			[contactPerson],
			[contactNumber],
			[contactDesignation],
			[contactEmail]

		) VALUES ( 

			@WardID, 
			@SchoolTypeID, 
			@StaffCompliment, 
			@NoOfMaleStudents, 
			@NoOfFemaleStudents, 
			@TotalEnrollment, 
			@Longitude, 
			@Latitude, 
			@Name, 
			getdate(), 
			@UpdatedBy,
			@contactPerson,
			@contactNumber,
			@contactDesignation,
			@contactEmail 
		) 
	END 
	ELSE 
	BEGIN 
		UPDATE [tblSchools] SET  
			[WardID]=@WardID, 
			[SchoolTypeID]=@SchoolTypeID, 
			[StaffCompliment]=@StaffCompliment, 
			[NoOfMaleStudents]=@NoOfMaleStudents, 
			[NoOfFemaleStudents]=@NoOfFemaleStudents, 
			[TotalEnrollment]=@TotalEnrollment, 
			[UpdatedBy]=@UpdatedBy, 
			[Longitude]=@Longitude, 
			[Latitude]=@Latitude, 
			[Name]=@Name, 
			[UpdatedDate] = getdate(),
			[contactPerson] = @contactPerson,
			[contactNumber] = @contactNumber,
			[contactDesignation] = @contactDesignation,
			[contactEmail] = @contactEmail 
		WHERE [SchoolID]=@SchoolID 
	END 
 
	SELECT @SchoolID = ISNULL(@SchoolID, SCOPE_IDENTITY()) 
	SELECT * FROM (SELECT @SchoolID AS ReturnID) AS SchoolsReturnTable 
 
	RETURN @SchoolID 
 
END 
 

GO


ALTER PROCEDURE [dbo].[sp_Save_TertiaryInstitute] 
( 
	@InstitutionID int = null output,  
	@WardID int = null, 
	@InstitutionTypeID int = null, 
	@StaffCompliment int = null, 
	@NoOfMaleStudents int = null, 
	@NoOfFemaleStudents int = null, 
	@TotalEnrollment int = null, 
	@UpdatedBy int = null, 
	@Longitude numeric(18,6) = null, 
	@Latitude numeric(18,6) = null, 
	@Name varchar(150) = null,
	@contactPerson varchar(100) = null,
	@contactDesignation varchar(100) = null,
	@contactNumber varchar(50) = null,
	@contactEmail varchar(100) = null
) 
AS 
BEGIN 
 
	IF @InstitutionID IS NULL OR @InstitutionID <= 0 
	BEGIN 
		 
		SELECT @InstitutionID = NULL 
 
		INSERT INTO [tblTertiaryInstitution](
			[WardID], 
			[TertiaryInstitutionTypeID], 
			[StaffCompliment], 
			[NoOfMaleStudents], 
			[NoOfFemaleStudents], 
			[TotalEnrollment], 
			[Longitude], 
			[Latitude], 
			[Name], 			
			[CreatedDate], 			
			[CreatedBy],
			[contactPerson],
			[contactNumber],
			[contactDesignation],
			[contactEmail]
		) VALUES ( 

			@WardID, 
			@InstitutionTypeID, 
			@StaffCompliment, 
			@NoOfMaleStudents, 
			@NoOfFemaleStudents, 
			@TotalEnrollment, 
			@Longitude, 
			@Latitude, 
			@Name, 
			getdate(), 
			@UpdatedBy,
			@contactPerson,
			@contactNumber,
			@contactDesignation,
			@contactEmail 
		) 
	END 
	ELSE 
	BEGIN 
		UPDATE [tblTertiaryInstitution] SET  
			[WardID]=@WardID, 
			[TertiaryInstitutionTypeID]=@InstitutionTypeID, 
			[StaffCompliment]=@StaffCompliment, 
			[NoOfMaleStudents]=@NoOfMaleStudents, 
			[NoOfFemaleStudents]=@NoOfFemaleStudents, 
			[TotalEnrollment]=@TotalEnrollment, 
			[UpdatedBy]=@UpdatedBy, 
			[Longitude]=@Longitude, 
			[Latitude]=@Latitude, 
			[Name]=@Name, 
			[UpdatedDate] = getdate(),
			[contactPerson] = @contactPerson,
			[contactNumber] = @contactNumber,
			[contactDesignation] = @contactDesignation,
			[contactEmail] = @contactEmail 

		WHERE [TertiaryInstitutionTypeID]=@InstitutionID
	END 
 
	SELECT @InstitutionID = ISNULL(@InstitutionID, SCOPE_IDENTITY()) 
	SELECT * FROM (SELECT @InstitutionID AS ReturnID) AS TertiaryInstitutionsReturnTable 
 
	RETURN @InstitutionID
 
END 
 

GO


