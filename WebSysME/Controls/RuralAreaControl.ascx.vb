
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class RuralAreaControl
    Inherits System.Web.UI.UserControl
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            cboProvince.Enabled = False
            txtProvince.Enabled = False
            cboDistrict.Enabled = False
            txtDistrict.Enabled = False
            cboWard.Enabled = False
            txtWard.Enabled = False
            cboVillage.Enabled = False
            txtVillage.Enabled = False

            Dim objLookup As New BusinessLogic.CommonFunctions

            Dim sql As String = " SELECT CountryName, CountryID FROM luCountries  WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            With cboCountry

                '  .DataSource = objLookup.Lookup("luCountries", "CountryID", "CountryName").Tables(0)
                ' WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"

                ' .DataSource = objLookup.Lookup("luCountries", "CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")", "CountryName").Tables(0)

                .DataSource = ds

                .DataValueField = "CountryID"
                .DataTextField = "CountryName"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            loadLocations(rbLstSaveOption.SelectedValue)

        End If

    End Sub

    Private Sub rbLstSaveOption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbLstSaveOption.SelectedIndexChanged

        locationLoading()

    End Sub


    Private Sub locationLoading()

        txtCountry.Text = ""
        txtProvince.Text = ""
        txtDistrict.Text = ""
        txtWard.Text = ""
        txtVillage.Text = ""

        txtCountry.Enabled = False
        txtProvince.Enabled = False
        txtDistrict.Enabled = False
        txtWard.Enabled = False
        txtVillage.Enabled = False

        Select Case rbLstSaveOption.SelectedValue

            Case "Country"

                cboProvince.Enabled = False
                cboDistrict.Enabled = False
                cboWard.Enabled = False
                cboVillage.Enabled = False
                txtCountry.Enabled = True

            Case "Province"
                cboProvince.Enabled = True
                txtProvince.Enabled = True
                cboDistrict.Enabled = False
                cboWard.Enabled = False
                cboVillage.Enabled = False

                loadContryProvinces()

            Case "District"
                cboProvince.Enabled = True
                cboDistrict.Enabled = True
                txtDistrict.Enabled = True
                cboWard.Enabled = False
                cboVillage.Enabled = False

                loadProvinceDistricts()

            Case "Ward"
                cboProvince.Enabled = True
                cboWard.Enabled = True
                cboDistrict.Enabled = True
                txtWard.Enabled = True
                cboVillage.Enabled = False

                loadDistrictWards()

            Case "Village"
                cboProvince.Enabled = True
                cboWard.Enabled = True
                cboDistrict.Enabled = True
                cboVillage.Enabled = True
                txtVillage.Enabled = True

                loadWardVillages()

        End Select

        loadLocations(rbLstSaveOption.SelectedValue)

    End Sub
    Private Sub cboCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCountry.SelectedIndexChanged
        loadContryProvinces()
      

    End Sub

    Private Sub loadContryProvinces()
        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboCountry.SelectedIndex > 0 Then

            With cboProvince

                .DataSource = objLookup.Lookup("tblProvinces", "ProvinceID", "Name", , "CountryID = " & cboCountry.SelectedValue).Tables(0)
                .DataValueField = "ProvinceID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If
    End Sub
    Private Sub cboProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProvince.SelectedIndexChanged

        loadProvinceDistricts()

    End Sub

    Private Sub loadProvinceDistricts()

        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboProvince.SelectedIndex > 0 Then

            With cboDistrict

                .DataSource = objLookup.Lookup("tblDistricts", "DistrictID", "Name", , "ProvinceID = " & cboProvince.SelectedValue).Tables(0)
                .DataValueField = "DistrictID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub
    Private Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged

        loadDistrictWards()

    End Sub

    Private Sub loadDistrictWards()
        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboDistrict.SelectedIndex > 0 Then

            With cboWard

                .DataSource = objLookup.Lookup("tblWards", "WardID", "Name", , "DistrictID = " & cboDistrict.SelectedValue).Tables(0)
                .DataValueField = "WardID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If
    End Sub
    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim objRuralArea As New BusinessLogic.RuralArea(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With objRuralArea

            Select Case rbLstSaveOption.SelectedValue

                Case "Country"
                    If txtCountry.Text = "" Then Exit Sub
                    .Country = txtCountry.Text

                Case "Province"
                    If txtProvince.Text = "" Then Exit Sub
                    .Province = txtProvince.Text
                    .CountryID = cboCountry.SelectedValue

                Case "District"
                    If txtDistrict.Text = "" Then Exit Sub
                    .District = txtDistrict.Text
                    .ProvinceID = cboProvince.SelectedValue

                Case "Ward"
                    If txtWard.Text = "" Then Exit Sub
                    .Ward = txtWard.Text
                    .DistrictID = cboDistrict.SelectedValue

                Case "Village"
                    If txtVillage.Text = "" Then Exit Sub
                    .Village = txtVillage.Text
                    .WardID = cboWard.SelectedValue

            End Select


            Try
                If .Save(rbLstSaveOption.SelectedValue) Then

                    ShowMessage(rbLstSaveOption.SelectedValue & " saved successfully...", MessageTypeEnum.Information)

                    locationLoading()

                Else

                    ShowMessage("Error: Failed to save " & rbLstSaveOption.SelectedValue, MessageTypeEnum.Error)

                End If
            Catch ex As Exception
                ShowMessage("Error: While saving " & rbLstSaveOption.SelectedValue, MessageTypeEnum.Error)
            End Try

        End With



       


    End Sub

    Private Sub cboWard_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboWard.SelectedIndexChanged

        loadWardVillages()
    End Sub

    Private Sub loadWardVillages()
        Dim objLookup As New BusinessLogic.CommonFunctions

        If cboWard.SelectedIndex > 0 Then

            With cboVillage

                .DataSource = objLookup.Lookup("tblVillages", "VillageID", "Name", , "WardID = " & cboWard.SelectedValue).Tables(0)
                .DataValueField = "VillageID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If
    End Sub
    Private Sub loadLocations(ByVal locationType As String)
        'radListing
        On Error Resume Next
        Dim qry As String = ""
        Select Case rbLstSaveOption.SelectedValue
            Case "Country"
                qry = "SELECT  CountryID, CountryName FROM  dbo.luCountries  WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"
            Case "Province"
                qry = "SELECT TOP (100) PERCENT dbo.luCountries.CountryName, dbo.tblProvinces.ProvinceID, dbo.tblProvinces.Name AS Province " & _
                        " FROM dbo.luCountries INNER JOIN dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID " & _
                        " WHERE  luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
                        " ORDER BY dbo.luCountries.CountryName, Province "
            Case "District"
                qry = "SELECT TOP (100) PERCENT dbo.luCountries.CountryName, dbo.tblProvinces.Name AS Province, dbo.tblDistricts.Name AS District " & _
                        " FROM   dbo.luCountries INNER JOIN  dbo.tblProvinces ON dbo.luCountries.CountryID = dbo.tblProvinces.CountryID INNER JOIN " & _
                        " dbo.tblDistricts ON dbo.tblProvinces.ProvinceID = dbo.tblDistricts.ProvinceID " & _
                        "  WHERE luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ") " & _
                        " ORDER BY dbo.luCountries.CountryName, Province, District "
            Case "Ward"

            Case "Village"

        End Select

        If qry <> "" Then
            obj.ConnectionString = con
            Dim ds As DataSet = obj.ExecuteDsQRY(qry)
            radListing.DataSource = ds
            radListing.DataBind()
        End If
    End Sub

    Protected Sub radListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radListing.NeedDataSource
        loadLocations(rbLstSaveOption.SelectedValue)
    End Sub
End Class