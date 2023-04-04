Imports BusinessLogic
Imports Microsoft.Practices.EnterpriseLibrary.Data

Partial Class DistributionsDetailsControl
    Inherits System.Web.UI.UserControl
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

#Region "Status Messages"

    Public Event Message(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum)

    Public Sub ShowMessage(ByVal Message As String, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message
        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

        If Not LocalOnly Then RaiseEvent Message(Message, MessageTypeEnum)

    End Sub

    Public Sub ShowMessage(ByVal Message As Exception, ByVal MessageTypeEnum As MessageTypeEnum, Optional ByVal LocalOnly As Boolean = False)

        lblError.Text = Message.Message
        If Message.InnerException IsNot Nothing Then lblError.Text &= " - " & Message.InnerException.Message
        If Not LocalOnly Then RaiseEvent Message(Message.Message, MessageTypeEnum)

        pnlError.CssClass = "msg" & [Enum].GetName(GetType(MessageTypeEnum), MessageTypeEnum)

    End Sub

#End Region


    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboDistributionType

                .DataSource = objLookup.Lookup("luDistributionTypes", "DistributionTypeID", "Description").Tables(0)
                .DataValueField = "DistributionTypeID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboOrganization

                .DataSource = objLookup.Lookup("tblOrganization", "OrganizationID", "Name").Tables(0)
                .DataValueField = "OrganizationID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboCommodity

                .DataSource = objLookup.Lookup("luCommodities", "CommodityID", "Description").Tables(0)
                .DataValueField = "CommodityID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With



            Dim qry As String = "SELECT Project, Name FROM tblProjects"
            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            With cboProject
                'cboProject.DataSource = ds
                .DataSource = objLookup.Lookup("[tblProjects]", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With



            If Not IsNothing(Request.QueryString("id")) Then

                LoadDistributions(objUrlEncoder.Decrypt(Request.QueryString("id")))

            End If

        End If

    End Sub

    Protected Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        Save()

    End Sub

    Public Function LoadDistributions(ByVal DistributionID As Long) As Boolean

        Try

            Dim objDistributions As New Distributions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objDistributions

                If .Retrieve(DistributionID) Then

                    txtDistributionID1.Text = .DistributionID
                    If Not IsNothing(cboDistributionType.Items.FindByValue(.DistributionTypeID)) Then cboDistributionType.SelectedValue = .DistributionTypeID
                    If Not IsNothing(cboOrganization.Items.FindByValue(.OrganizationID)) Then cboOrganization.SelectedValue = .OrganizationID
                    If Not IsNothing(cboCommodity.Items.FindByValue(.CommodityID)) Then cboCommodity.SelectedValue = .CommodityID
                    If Not IsNothing(cboProject.Items.FindByValue(.ProjectID)) Then cboProject.SelectedValue = .ProjectID

                    loadProjectActivities()

                    If Not IsNothing(cboActivity.Items.FindByValue(.ActivityID)) Then cboActivity.SelectedValue = .ActivityID

                    txtName.Text = .Name
                    If Not .DistributionDate = "" Then radDate.SelectedDate = .DistributionDate
                    txtDescription.Text = .Description
                    txtLocation.Text = .Location
                    txtQuantityPerBen.Text = .QuantityPerBeneficiary
                    txtQuantityPerBen.Text = .Quantity

                    ShowMessage("Distributions loaded successfully...", MessageTypeEnum.Information)
                    Return True

                Else

                    ShowMessage("Failed to loadDistributions: & .ErrorMessage", MessageTypeEnum.Error)
                    Return False

                End If

            End With

        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Function Save() As Boolean

        Try

            Dim objDistributions As New Distributions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            With objDistributions

                .DistributionID = IIf(IsNumeric(txtDistributionID1.Text), txtDistributionID1.Text, 0)
                If cboDistributionType.SelectedIndex > -1 Then .DistributionTypeID = cboDistributionType.SelectedValue
                If cboOrganization.SelectedIndex > -1 Then .OrganizationID = cboOrganization.SelectedValue
                If cboCommodity.SelectedIndex > -1 Then .CommodityID = cboCommodity.SelectedValue
                If cboProject.SelectedIndex > -1 Then .ProjectID = cboProject.SelectedValue
                If cboActivity.SelectedIndex > -1 Then .ActivityID = cboActivity.SelectedValue
                'ActivityID

                .Name = txtName.Text
                If radDate.SelectedDate.HasValue Then .DistributionDate = radDate.SelectedDate
                .Description = txtDescription.Text
                .Location = txtLocation.Text
                .QuantityPerBeneficiary = txtQuantityPerBen.Text
                .Quantity = txtQuantityPerBen.Text

                If .Save Then

                    If Not IsNumeric(txtDistributionID1.Text) OrElse Trim(txtDistributionID1.Text) = 0 Then txtDistributionID1.Text = .DistributionID
                    LoadDistributions(.DistributionID)
                    ShowMessage("Distribution saved successfully...", MessageTypeEnum.Information)

                    Return True

                Else

                    ShowMessage("Failed to save details...", MessageTypeEnum.Error)
                    Return False

                End If

            End With


        Catch ex As Exception

            ShowMessage(ex, MessageTypeEnum.Error)
            Return False

        End Try

    End Function

    Public Sub Clear()

        txtDistributionID1.Text = ""
        If Not IsNothing(cboDistributionType.Items.FindByValue("")) Then
            cboDistributionType.SelectedValue = ""
        ElseIf Not IsNothing(cboDistributionType.Items.FindByValue(0)) Then
            cboDistributionType.SelectedValue = 0
        Else
            cboDistributionType.SelectedIndex = -1
        End If
        If Not IsNothing(cboOrganization.Items.FindByValue("")) Then
            cboOrganization.SelectedValue = ""
        ElseIf Not IsNothing(cboOrganization.Items.FindByValue(0)) Then
            cboOrganization.SelectedValue = 0
        Else
            cboOrganization.SelectedIndex = -1
        End If
        If Not IsNothing(cboCommodity.Items.FindByValue("")) Then
            cboCommodity.SelectedValue = ""
        ElseIf Not IsNothing(cboCommodity.Items.FindByValue(0)) Then
            cboCommodity.SelectedValue = 0
        Else
            cboCommodity.SelectedIndex = -1
        End If

        If Not IsNothing(cboProject.Items.FindByValue("")) Then
            cboProject.SelectedValue = ""
        ElseIf Not IsNothing(cboProject.Items.FindByValue(0)) Then
            cboProject.SelectedValue = 0
        Else
            cboProject.SelectedIndex = -1
        End If

        txtName.Text = ""
        radDate.Clear()
        txtDescription.Text = ""
        txtLocation.Text = ""
        txtQuantityPerBen.Text = ""

    End Sub

    

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged
        loadProjectActivities()
    End Sub


    Private Sub loadProjectActivities()
        Dim sql As String = "SELECT TOP (100) PERCENT dbo.tblActivities.ActivityID, dbo.tblActivities.Description " & _
                           " FROM  dbo.tblProjectObjectives INNER JOIN dbo.tblActivities INNER JOIN " & _
                           " dbo.tblOutputActivities ON dbo.tblActivities.ActivityID = dbo.tblOutputActivities.ActivityID INNER JOIN " & _
                           " dbo.tblObjectiveOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblObjectiveOutputs.OutputID ON " & _
                           " dbo.tblProjectObjectives.ObjectiveID = dbo.tblObjectiveOutputs.ObjectiveID " & _
                           " WHERE        (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ") ORDER BY dbo.tblActivities.Description "

        Dim dsRetrieve As DataSet = db.ExecuteDataSet(CommandType.Text, sql)
        With cboActivity
            .DataSource = dsRetrieve
            .DataValueField = "ActivityID"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With
    End Sub

    Protected Sub lnkActualRecipients_Click(sender As Object, e As EventArgs) Handles lnkActualRecipients.Click
        If IsNumeric(txtDistributionID1.Text) Then
            Response.Redirect("~/DistributionManifest.aspx?id=" & objUrlEncoder.Encrypt(txtDistributionID1.Text))
        Else
            ShowMessage("Please save Distribution first!...", MessageTypeEnum.Error)
        End If

        'DistributionManifest
    End Sub

    Private Sub lnkBeneficiaries_Click(sender As Object, e As EventArgs) Handles lnkBeneficiaries.Click

        If IsNumeric(txtDistributionID1.Text) Then
            Response.Redirect("~/DistributionBeneficiaryPage.aspx?id=" & objUrlEncoder.Encrypt(txtDistributionID1.Text))
        Else
            ShowMessage("Please save Distribution first!...", MessageTypeEnum.Error)
        End If

    End Sub

End Class

