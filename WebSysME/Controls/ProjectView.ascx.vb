Imports Telerik.Web.UI
Imports System.IO
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectView
    Inherits System.Web.UI.UserControl

    Private dsFileTypes As DataSet
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init

        If Not Page.IsPostBack Then

            CookiesWrapper.RadTreeSelectedNode = ""
            '  this.UserControl2.setValue(this.UserControl1.TextBox1.Value)

        End If

    End Sub

    Private Sub LoadProjectDetails(ByVal nodeText As String)

        Dim objProject As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        If objProject.Retrieve(objUrlEncoder.Decrypt(Request.QueryString("id"))) Then

            lblProject.Text = objProject.Name & " - " & nodeText
            lblProject.ForeColor = Drawing.Color.DarkBlue

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            LoadProjectDetails("")

        End If

        If Session("showIndicatorDetailsControl") IsNot Nothing AndAlso CBool(Session("showIndicatorDetailsControl")) Then
            EnableControls(ucIndiactorDetailsControl)
            Session("showIndicatorDetailsControl") = False
        End If

        If Session("showProjectActivityParticipants") IsNot Nothing AndAlso CBool(Session("showProjectActivityParticipants")) Then
            EnableControls(ucProjectActivityPaticipants)
            Session("showProjectActivityParticipants") = False
        End If

        If Session("showProjectActivityDetailsMergedControls") IsNot Nothing AndAlso CBool(Session("showProjectActivityDetailsMergedControls")) Then
            EnableControls(ucProjectActivityDetailsMergedControls)
            Session("showProjectActivityDetailsMergedControls") = False
        End If

        If Not IsNothing(Request.QueryString("id")) Then

            txtProjectID.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))

        End If

    End Sub

    Private Sub displayControl()

    End Sub
    Private Sub hideControls()

        lblSelectedPageTitle.Visible = True
        radFileListing.Visible = False
        radListing.Visible = False
        ucProjectGoalControl.Visible = False
        ProjectActivityDetailsControl.Visible = False
        ucProjectObjectiveDetailsControl.Visible = False
        ucObjectiveOutcomesDetailsControl.Visible = False
        ucObjectiveOutputDetailsControl.Visible = False
        ucOutputActivityDetailsControl.Visible = False
        ProjectsControl.Visible = False
        ucProjectGeoCoverageControl.Visible = False
        ucIndicatorListingControl.Visible = False
        ucIndicatorTracking.Visible = False
        ucProjectObjectsMapping.Visible = False
        ucProjectDashboard.Visible = False
        ucEvaluationControl.Visible = False
        ucProcumentControl.Visible = False
        ucProjectMeetingControl.Visible = False
        ucSchedulerControl.Visible = False
        ucTripDetailsControl.Visible = False
        ucIndiactorDetailsControl.visible = False
        ucProjectActivityDetailsMergedControls.Visible = False
        ucProjectActiviesParticipationMatrixControl.Visible = False
        ucProjectLibraryFilesControl.Visible = False
        ucProjectActivityPaticipants.Visible = False

    End Sub

    Private Sub LoadRadListing(ByVal sql As String)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With radListing

            .DataSource = ds.Tables(0)
            .DataBind()
            .Rebind()

            ViewState("MyRadList") = .DataSource

        End With

        radListing.Visible = True
        lblSelectedPageTitle.Visible = True

    End Sub

    Public Function EnableControls(ByVal Control As UserControl)

        hideControls()

        If Not IsNothing(Control) Then

            Control.Visible = True

        End If

    End Function

    Public Function CheckFileType(ByVal FileType As String) As Boolean

        Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        dsFileTypes = objFiles.GetFileTypes()

        If dsFileTypes.Tables(0).Select("Description = '" & FileType & "'").Length > 0 Then

            Return True

        End If

        Return False

    End Function

    Private Sub radFileListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radFileListing.ItemCommand

        If e.CommandName = "Download" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radFileListing.Items(index)
            Dim FilePath As String

            FilePath = Server.HtmlDecode(item("FilePath").Text)

            With Response

                .Clear()
                .ClearContent()
                .ClearHeaders()
                .BufferOutput = True

            End With

            If File.Exists(Request.PhysicalApplicationPath & FilePath) Or File.Exists(Server.MapPath("~/FileUploads/" & FilePath)) Then

                Dim oFileStream As FileStream
                Dim fileLen As Long

                Try

                    oFileStream = File.Open(Server.MapPath("~/FileUploads/" & FilePath), FileMode.Open, FileAccess.Read, FileShare.None)
                    fileLen = oFileStream.Length

                    Dim ByteFile(fileLen - 1) As Byte

                    If fileLen > 0 Then
                        oFileStream.Read(ByteFile, 0, oFileStream.Length - 1)
                        oFileStream.Close()

                        With Response

                            .AddHeader("Content-Disposition", "attachment; filename=" & FilePath.Replace(" ", "_"))
                            .ContentType = "application/octet-stream"
                            .BinaryWrite(ByteFile)
                            '.WriteFile(Server.MapPath("~/FileUploads/" & FilePath))
                            .End()
                            HttpContext.Current.ApplicationInstance.CompleteRequest()

                        End With

                    Else
                        log.Error("Empty File...")
                    End If

                Catch ex As Exception

                End Try
            End If

        End If

        If e.CommandName = "View" Then

            Dim index1 As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item1 As GridDataItem = radFileListing.Items(index1)
            Dim FileID As Integer

            FileID = Server.HtmlDecode(item1("FileID").Text)

            Response.Redirect("~/Files.aspx?id=" & FileID)

        End If

    End Sub

    Private Sub radListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radListing.NeedDataSource

        radListing.DataSource = DirectCast(ViewState("MyRadList"), DataTable)

    End Sub

    Protected Sub radProjectTree_NodeClick(sender As Object, e As RadTreeNodeEventArgs) Handles radProjectTree.NodeClick

        EnableControls(Nothing)

        LoadProjectDetails(radProjectTree.SelectedNode.Text)

        lblSelectedPageTitle.Text = ""
        lblSelectedPageTitle.Text = radProjectTree.SelectedNode.Text

        Select Case radProjectTree.SelectedNode.Value
            Case "ProjectBrief"
                CookiesWrapper.RadTreeSelectedNode = "Project Brief"
                EnableControls(ProjectsControl)
            Case "Goal"
                CookiesWrapper.RadTreeSelectedNode = "Project Goal"
                EnableControls(ucProjectGoalControl)
            Case "GeoCoverage"
                CookiesWrapper.RadTreeSelectedNode = "Geographical Coverage"
                EnableControls(ucProjectGeoCoverageControl)
            Case "ProjectDashboard"
                CookiesWrapper.RadTreeSelectedNode = "Project Dashboard"
                EnableControls(ucProjectDashboard)
            Case "ObjectMapping"
                CookiesWrapper.RadTreeSelectedNode = "Project Object Mapping"
                EnableControls(ucProjectObjectsMapping)
            Case "Schedule"
                CookiesWrapper.RadTreeSelectedNode = "Schedule"
                EnableControls(ucSchedulerControl)
            Case "ActivitiesTracking"
                CookiesWrapper.RadTreeSelectedNode = "ActivitiesTracking"
                EnableControls(ProjectActivityDetailsControl)
            Case "Objectives"
                CookiesWrapper.RadTreeSelectedNode = "Objectives"
                EnableControls(ucProjectObjectiveDetailsControl)
            Case "Outcomes"
                CookiesWrapper.RadTreeSelectedNode = "Outcomes"
                EnableControls(ucObjectiveOutcomesDetailsControl)
            Case "Outputs"
                CookiesWrapper.RadTreeSelectedNode = "Outputs"
                EnableControls(ucObjectiveOutputDetailsControl)
            Case "Activities"
                CookiesWrapper.RadTreeSelectedNode = "Activities"
                EnableControls(ucOutputActivityDetailsControl)
            Case "ActivitiesParticipationMatrix"
                CookiesWrapper.RadTreeSelectedNode = "ActivitiesParticipationMatrix"
                EnableControls(ucProjectActiviesParticipationMatrixControl)

            Case "IndividualContacts"
                CookiesWrapper.RadTreeSelectedNode = "IndividualContacts"
                Dim sql As String = "SELECT        S.StaffID, O.Name AS Organization, SP.Description AS Position, S.FirstName, S.Surname, S.ContactNo, S.EmailAddress, S.Address, S.Sex, dbo.tblProjectObjects.ObjectTypeID
FROM            dbo.tblStaffMembers AS S INNER JOIN
                         dbo.tblOrganization AS O ON S.OrganizationID = O.OrganizationID INNER JOIN
                         dbo.tblProjectObjects ON S.StaffID = dbo.tblProjectObjects.ObjectID LEFT OUTER JOIN
                         dbo.luStaffPosition AS SP ON SP.PositionID = S.PositionID
WHERE        (dbo.tblProjectObjects.ProjectID = " & txtProjectID.Text & ") AND (dbo.tblProjectObjects.ObjectTypeID = 2)"

                LoadRadListing(sql)

            Case "AndNewIndicator"
                CookiesWrapper.RadTreeSelectedNode = "AndNewIndicator"
                ucIndiactorDetailsControl.Clear()
                EnableControls(ucIndiactorDetailsControl)
            Case "Inventory"
                CookiesWrapper.RadTreeSelectedNode = "Inventory"
                EnableControls(ucIndicatorListingControl)

            Case "OrganizationalContacts", "Institutions/Organizations"

                CookiesWrapper.RadTreeSelectedNode = "OrganizationalContacts"
                'Dim sql As String = "SELECT T.Description AS OrganizationType, O.Name, O.Description, O.ContactName, O.ContactNo, O.Address, O.EmailAddress " &
                '                " FROM     dbo.tblOrganization AS O INNER JOIN  dbo.luOrganizationTypes AS T ON O.OrganizationTypeID = T.OrganizationTypeID "

                Dim sql As String = "SELECT        TOP (100) PERCENT dbo.tblOrganization.OrganizationID, dbo.tblOrganization.Name AS NameOfOrganization, dbo.luOrganizationTypes.Description AS OrganizationType, dbo.tblOrganization.Address, 
                         dbo.tblOrganization.ContactNo, dbo.tblOrganization.ContactName
FROM            dbo.tblProjectObjects AS PO INNER JOIN
                         dbo.tblOrganization ON PO.ObjectID = dbo.tblOrganization.OrganizationID INNER JOIN
                         dbo.luOrganizationTypes ON dbo.tblOrganization.OrganizationTypeID = dbo.luOrganizationTypes.OrganizationTypeID
WHERE        (PO.ProjectID = " & txtProjectID.Text & ") AND (PO.ObjectTypeID = 4)
ORDER BY NameOfOrganization"

                LoadRadListing(sql)

            Case "TertiaryInstitutions"

            Case "Tracking"
                CookiesWrapper.RadTreeSelectedNode = "Indicator Tracking"
                EnableControls(ucIndicatorTracking)
            Case "Project Meetings"
                CookiesWrapper.RadTreeSelectedNode = "Project Meetings"
                EnableControls(ucProjectMeetingControl)
            Case "Procument"
                CookiesWrapper.RadTreeSelectedNode = "Procument"
                EnableControls(ucProcumentControl)
            Case "Evaluation"
                CookiesWrapper.RadTreeSelectedNode = "Evaluation"
                EnableControls(ucEvaluationControl)
            Case "Project Trips"
                CookiesWrapper.RadTreeSelectedNode = "Project Trips"
                EnableControls(ucTripDetailsControl)

            Case "TertiaryInstitutions"

                CookiesWrapper.RadTreeSelectedNode = "Tertiary Institutions"

                Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, dbo.tblTertiaryInstitution.Name, dbo.luTertiaryInstitutionTypes.Description AS TypeOfTertiaryInstitution, dbo.tblTertiaryInstitution.contactPerson, 
                    dbo.tblTertiaryInstitution.contactNumber, dbo.tblTertiaryInstitution.contactEmail, dbo.tblTertiaryInstitution.TotalEnrollment, dbo.tblTertiaryInstitution.StaffCompliment
                    FROM     dbo.tblDistricts INNER JOIN
                    dbo.tblWards ON dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN
                    dbo.tblTertiaryInstitution ON dbo.tblWards.WardID = dbo.tblTertiaryInstitution.WardID INNER JOIN
                    dbo.luTertiaryInstitutionTypes ON dbo.tblTertiaryInstitution.TertiaryInstitutionTypeID = dbo.luTertiaryInstitutionTypes.TertiaryInstitutionTypeID INNER JOIN
                    dbo.tblProjectObjects ON dbo.tblTertiaryInstitution.TertiaryInstitutionID = dbo.tblProjectObjects.ObjectID INNER JOIN
                    dbo.luObjectTypes ON dbo.tblProjectObjects.ObjectTypeID = dbo.luObjectTypes.ObjectTypeID
                    WHERE  (dbo.tblProjectObjects.ProjectID = " & txtProjectID.Text & ") AND (dbo.luObjectTypes.Description = 'TertiaryInstitute')
                    ORDER BY District, Ward, dbo.tblTertiaryInstitution.Name"

                LoadRadListing(sql)

            Case "Schools"

                CookiesWrapper.RadTreeSelectedNode = "Schools"
                Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblDistricts.Name AS District, dbo.tblWards.Name As Ward, S.Name, S.StaffCompliment, S.NoOfMaleStudents, S.NoOfFemaleStudents
                    From dbo.tblSchools AS S INNER Join
                    dbo.tblProjectObjects AS PO ON S.SchoolID = PO.ObjectID INNER Join
                    dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID INNER Join
                    dbo.tblWards ON S.WardID = dbo.tblWards.WardID INNER Join
                    dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID
                    Where (PO.ProjectID = " & txtProjectID.Text & ") And (OT.Description = 'School')
                    ORDER BY District, Ward, S.Name"

                LoadRadListing(sql)

            Case "HealthCenters"

                CookiesWrapper.RadTreeSelectedNode = "Health Centres"

                Dim sql As String = "Select Name, H.Description, NoOfDoctors ,NoOfNurses, NoOfBeds FROM tblHealthCenters H inner join tblProjectObjects PO "
                sql &= " On H.HealthCenterID = PO.ObjectID INNER JOIN luObjectTypes OT On OT.ObjectTypeID = PO.ObjectTypeID "
                sql &= " WHERE PO.ProjectID = " & txtProjectID.Text & " And OT.Description = 'HealthCenter'"

                LoadRadListing(sql)

            Case "Groups"

                CookiesWrapper.RadTreeSelectedNode = "Groups"
                Dim sql As String = "SELECT GroupName, G.Description, GroupSize  FROM tblGroups G inner join tblProjectObjects PO "
                sql &= " on G.GroupID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                sql &= " WHERE PO.ProjectID = " & txtProjectID.Text & " AND OT.Description = 'Group'"

                LoadRadListing(sql)

            Case "Households"

                CookiesWrapper.RadTreeSelectedNode = "Households"
                Dim sql As String = "SELECT MemberNo, FirstName ,Surname, Sex, DateOfBirth, NationlIDNo FROM tblBeneficiaries B inner join tblProjectObjects PO "
                sql &= " on B.BeneficiaryID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                sql &= " WHERE PO.ProjectID = " & txtProjectID.Text & " AND OT.Description = 'Household' AND B.Suffx = 1"

                LoadRadListing(sql)

            Case "Individuals"

                Dim sql As String = "SELECT MemberNo, FirstName ,Surname, Sex, DateOfBirth, NationlIDNo FROM tblBeneficiaries B inner join tblProjectObjects PO "
                sql &= " on B.BeneficiaryID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                sql &= " WHERE PO.ProjectID = " & txtProjectID.Text & " AND OT.Description = 'Individuals'"

                LoadRadListing(sql)

            Case "Library", "All Files"
                'GetFilesByFileType
                CookiesWrapper.RadTreeSelectedNode = "Library"
                ucProjectLibraryFilesControl.PanelClose()
                EnableControls(ucProjectLibraryFilesControl)

            'Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            'With radFileListing

            '    .DataSource = objFiles.GetFilesByFileType("Project", IIf(IsNumeric(txtProjectID.Text), txtProjectID.Text, 0))
            '    .DataBind()
            '    .Rebind()

            'End With

            'radFileListing.Visible = True

            Case ""

                If CheckFileType(radProjectTree.SelectedNode.Value) Then

                    Dim objFiles As New BusinessLogic.Files(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                    With radFileListing

                        .DataSource = objFiles.GetFilesByFileType(radProjectTree.SelectedNode.Value, "Project", IIf(IsNumeric(txtProjectID.Text), txtProjectID.Text, 0))
                        .DataBind()
                        .Rebind()

                    End With

                    radFileListing.Visible = True

                End If
        End Select

    End Sub


End Class