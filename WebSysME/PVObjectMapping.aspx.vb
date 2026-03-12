Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Public Class PVObjectMapping
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet
    Public dsPrjObj As DataSet
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageType As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageType)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageType As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageType)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageType)

    End Sub

#End Region


    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not IsPostBack Then
            If Not Page.IsPostBack Then

                Dim objLookup As New BusinessLogic.CommonFunctions

                With cboObjectType

                    .DataSource = objLookup.Lookup("luObjectTypes", "ObjectTypeID", "Description").Tables(0)
                    .DataValueField = "ObjectTypeID"
                    .DataTextField = "Description"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                With cboProject

                    .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                    .DataValueField = "Project"
                    .DataTextField = "Name"
                    .DataBind()

                    .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                    .SelectedIndex = 0

                End With

                If Not IsNothing(Request.QueryString("id")) Then
                    cboProject.SelectedValue = Val(objUrlEncoder.Decrypt(Request.QueryString("id")))
                    cboProject.Enabled = False
                End If



            End If
        End If


    End Sub

    Private Sub refreshDataGrid()

        radProjectObjects.DataSource = String.Empty
        radProjectObjects.DataBind()

    End Sub


    Private Sub loadProjectObjects()

        refreshDataGrid()

        If Val(cboProject.SelectedValue) = 0 Then Exit Sub

        If Val(cboObjectType.SelectedValue) = 0 Then Exit Sub


        Try
            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radProjectObjects
                Dim qry As String = ""
                Dim qrySelectedPrjObjs As String = ""


                Select Case cboObjectType.SelectedItem().Text

                    Case "Staff"

                        qry = "SELECT TOP (100) PERCENT S.StaffID AS ObjectID, S.FirstName, S.Surname, O.Name AS Organization, SP.Description AS Position, "
                        qry &= "S.ContactNo, S.EmailAddress, S.Address, S.Sex FROM     dbo.tblStaffMembers AS S INNER JOIN "
                        qry &= " dbo.tblOrganization AS O ON S.OrganizationID = O.OrganizationID LEFT OUTER JOIN dbo.luStaffPosition AS SP "
                        qry &= " ON SP.PositionID = S.PositionID "

                        If chkShowSelectedOnly.Checked = True Then

                            qry &= " WHERE StaffID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Staff') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY S.FirstName, S.Surname "

                            qrySelectedPrjObjs = qry
                        Else
                            qrySelectedPrjObjs = qry & " WHERE StaffID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Staff') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY S.FirstName, S.Surname "

                            qry &= " ORDER BY S.FirstName, S.Surname"

                        End If

                    Case "Group"

                        qry = "SELECT dbo.tblGroups.GroupID AS ObjectID, dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward," &
                              " dbo.tblGroups.GroupName, dbo.luGroupTypes.Description AS GroupType, dbo.tblGroups.Description, dbo.tblGroups.GroupSize " &
                              " FROM  dbo.tblGroups INNER JOIN  dbo.tblWards ON dbo.tblGroups.WardID = dbo.tblWards.WardID INNER JOIN " &
                              " dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID INNER JOIN dbo.luGroupTypes ON " &
                              " dbo.tblGroups.GroupTypeID = dbo.luGroupTypes.GroupTypeID  "

                        If chkShowSelectedOnly.Checked = True Then

                            qry &= " WHERE GroupID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Group') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY District, Ward, dbo.tblGroups.GroupName "

                            qrySelectedPrjObjs = qry
                        Else
                            qrySelectedPrjObjs = qry & " WHERE GroupID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Group') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY District, Ward, dbo.tblGroups.GroupName "

                            qry &= " ORDER BY District, Ward, dbo.tblGroups.GroupName"
                        End If

                    Case "Organization"

                        qry = "SELECT O.OrganizationID As ObjectID, T.Description AS OrganizationType, O.Name, O.Description, O.ContactName, O.ContactNo, O.Address, O.EmailAddress " &
                                " FROM     dbo.tblOrganization AS O INNER JOIN  dbo.luOrganizationTypes AS T ON O.OrganizationTypeID = T.OrganizationTypeID "

                        If chkShowSelectedOnly.Checked = True Then

                            qry &= " WHERE OrganizationID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Organization') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY O.Name "

                            qrySelectedPrjObjs = qry
                        Else
                            qrySelectedPrjObjs = qry & " WHERE OrganizationID IN ( SELECT PO.ObjectID FROM  dbo.tblProjectObjects AS PO INNER JOIN " &
                                   " dbo.luObjectTypes AS OT ON OT.ObjectTypeID = PO.ObjectTypeID WHERE  (OT.Description = 'Organization') AND (PO.ProjectID = " & cboProject.SelectedValue & "))  ORDER BY O.Name "

                            qry &= " ORDER BY O.Name"
                        End If

                    Case "School"

                        'qry = "SELECT S.SchoolID As ObjectID, Name, StaffCompliment, NoOfMaleStudents ,NoOfFemaleStudents FROM tblSchools S inner join tblProjectObjects PO "
                        'qry &= " on S.SchoolID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                        'qry &= " WHERE OT.Description = 'School'  "

                        'If chkShowSelectedOnly.Checked = True Then
                        '    qry &= " AND PO.ProjectID = " & projectId & " "
                        'End If


                    Case "HealthCenter"

                        'qry = "SELECT H.HealthCenterID As ObjectID, Name, H.Description, NoOfDoctors ,NoOfNurses, NoOfBeds FROM tblHealthCenters H inner join tblProjectObjects PO "
                        'qry &= " on H.HealthCenterID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                        'qry &= " WHERE OT.Description = 'HealthCenter'"

                        'If chkShowSelectedOnly.Checked = True Then
                        '    qry &= " AND PO.ProjectID = " & projectId & " "
                        'End If

                    Case "Household"

                        'qry = "SELECT B.BeneficiaryID As ObjectID,     MemberNo, FirstName ,Surname, Sex, DateOfBirth, NationalID FROM tblBeneficiaries B inner join tblProjectObjects PO "
                        'qry &= " on B.BenficiaryID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
                        'qry &= " WHERE OT.Description = 'Household' AND B.Suffx = 1 "

                        'If chkShowSelectedOnly.Checked = True Then
                        '    qry &= " AND PO.ProjectID = " & projectId & " "
                        'End If

                    Case "Individual"

                        qry = "SELECT TOP (100) PERCENT dbo.tblBeneficiaries.BeneficiaryID AS ObjectID, dbo.tblDistricts.Name AS District," &
                              " dbo.tblWards.Name AS Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, " &
                              " dbo.tblBeneficiaries.NationlIDNo, dbo.tblBeneficiaries.ContactNo, dbo.tblBeneficiaries.Age, " &
                              " dbo.tblBeneficiaries.IsSponsorshipBeneficiary FROM     dbo.tblDistricts INNER JOIN " &
                              " dbo.tblWards ON dbo.tblDistricts.DistrictID = dbo.tblWards.DistrictID INNER JOIN " &
                              " dbo.tblBeneficiaries ON dbo.tblWards.WardID = dbo.tblBeneficiaries.wardID  "

                        If chkShowSelectedOnly.Checked = True Then

                            qry &= " WHERE BeneficiaryID IN (SELECT dbo.tblProjectObjects.ObjectID  FROM  dbo.luObjectTypes INNER JOIN    " &
                                   " dbo.tblProjectObjects ON dbo.luObjectTypes.ObjectTypeID = dbo.tblProjectObjects.ObjectTypeID " &
                                   " WHERE  (dbo.luObjectTypes.Description = 'Individual') AND (dbo.tblProjectObjects.ProjectID = " & cboProject.SelectedValue & "))    ORDER BY District, Ward  "

                            qrySelectedPrjObjs = qry
                        Else
                            qrySelectedPrjObjs = qry & " WHERE BeneficiaryID IN (SELECT dbo.tblProjectObjects.ObjectID  FROM  dbo.luObjectTypes INNER JOIN    " &
                                   " dbo.tblProjectObjects ON dbo.luObjectTypes.ObjectTypeID = dbo.tblProjectObjects.ObjectTypeID " &
                                   " WHERE  (dbo.luObjectTypes.Description = 'Individual') AND (dbo.tblProjectObjects.ProjectID = " & cboProject.SelectedValue & "))    ORDER BY District, Ward  "

                            qry &= " ORDER BY District, Ward, dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname "

                        End If





                        'Dim sql As String = "Select B.BeneficiaryID As ObjectID, MemberNo, FirstName ,Surname, Sex, DateOfBirth, NationalID FROM tblBeneficiaries B inner join tblProjectObjects PO "
                        'sql &= " On B.BenficiaryID = PO.ObjectID INNER JOIN luObjectTypes OT On OT.ObjectTypeID = PO.ObjectTypeID "
                        'sql &= " WHERE OT.Description = 'Individual'  "

                        'If chkShowSelectedOnly.Checked = True Then
                        '    qry &= " AND PO.ProjectID = " & projectId & " "
                        'End If

                    Case Else

                End Select


                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                dsPrjObj = db.ExecuteDataSet(CommandType.Text, qrySelectedPrjObjs)


                Session("ProjectObjects") = ds
                .DataSource = ds

                .DataBind()

            End With


        Catch ex As Exception
            log.Error(ex)
        End Try


    End Sub


    Private Sub loadObjectData()
        '        ObjectTypeID    Description
        '1   ProjectMeetings
        '2   Staff
        '3   Group
        '4   Organization
        '5   Project
        '6   School
        '7   HealthCenter
        '8   Household
        '9   Individual
        '10  Activity
        '11  Training
        '12  District
        '13  Province
        '14  Ward
        '15  City
        '16  Site/Location
        '17  Donor
        '18  Department
        '19  Country
        '21  SchoolInfrastructure
        '22  SchoolActivity
        '1020    Delivery Note
        '1021    GeneralActivity



    End Sub

    Protected Sub radProjectObjects_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProjectObjects.NeedDataSource
        radProjectObjects.DataSource = Session("ProjectObjects")
    End Sub

    Private Sub radProjectObjects_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProjectObjects.ItemDataBound

        If cboProject.SelectedIndex > 0 Then
            Try


                If TypeOf e.Item Is GridDataItem Then

                    Dim gridItem As GridDataItem = e.Item
                    Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                    If Not IsNothing(dsPrjObj) AndAlso dsPrjObj.Tables.Count > 0 AndAlso dsPrjObj.Tables(0).Select("ObjectID = " & gridItem("ObjectID").Text).Length > 0 Then

                        Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                        chkbx.Enabled = False
                        chkbx.ToolTip = "Already mapped To selected Project"
                        chkbx.Checked = True
                        btnImage.Visible = True

                    End If

                End If
            Catch ex As Exception

            End Try

        End If

    End Sub

    Private Sub radProjectObjects_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProjectObjects.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectObjects.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry As String = ""
                    qry = "DELETE FROM tblProjectObjects WHERE ProjectID = " & cboProject.SelectedValue & "  AND ObjectID = " & Server.HtmlDecode(e.CommandArgument) & " AND ObjectTypeID = " & cboObjectType.SelectedValue & " "

                    db.ExecuteNonQuery(CommandType.Text, qry)



            End Select

        End If

        loadProjectObjects()


    End Sub

    Protected Sub cboObjectType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboObjectType.SelectedIndexChanged

        loadProjectObjects()

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        loadProjectObjects()
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            loadProjectObjects()
            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

        Else

            ShowMessage("Error while saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Private Function Map() As Boolean

        Dim ObjectIDs() As String = GetSelectedObjectIDs.Split(",")

        If ObjectIDs.Length > 0 Then

            For i As Long = 0 To ObjectIDs.Length - 1
                Dim qry As String = ""
                qry = "DELETE FROM tblProjectObjects WHERE ProjectID = " & cboProject.SelectedValue & "  AND ObjectID = " & ObjectIDs(i) & " AND ObjectTypeID = " & cboObjectType.SelectedValue & " "

                db.ExecuteNonQuery(CommandType.Text, qry)

                qry = "INSERT tblProjectObjects (ProjectID,ObjectID,ObjectTypeID )   VALUES    (" & cboProject.SelectedValue & "," & ObjectIDs(i) & "," & cboObjectType.SelectedValue & ") "

                db.ExecuteNonQuery(CommandType.Text, qry)

            Next

            Return True

        End If

        Return False

    End Function

    Protected Function GetSelectedObjectIDs() As String

        Dim ObjectIDsArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radProjectObjects.SelectedItems
            ObjectIDsArray.Add(gridRow.Item("ObjectID").Text.ToString())
        Next

        Return String.Join(",", ObjectIDsArray.ToArray())

    End Function

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        loadProjectObjects()
    End Sub

End Class