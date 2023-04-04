Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class TransporterDetails
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            Dim qry As String = "SELECT  CountryID , [CountryName] AS Name FROM luCountries WHERE CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & ")"
            With cboCountry
                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "CountryID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("TrnsId")) Then

                LoadTransporterDetails(objUrlEncoder.Decrypt(Request.QueryString("TrnsId")))

            End If

        End If
    End Sub

    Private Sub LoadTransporterDetails(ByVal trnasporterId As Long)

        clearControls()

        Dim qry As String = "SELECT countryId,TransporterName,emailAddress,contactNumber,physicalAddress,contactPerson FROM tblTransporters " & _
            "WHERE TransporterId = " & trnasporterId

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ds.Tables(0).Rows(0)
                cboCountry.SelectedValue = .Item("countryId")
                txtAddress.Text = .Item("physicalAddress")
                txtContactNo.Text = .Item("contactNumber")
                txtContactPerson.Text = .Item("contactPerson")
                txtEmailAddress.Text = .Item("emailAddress")
                txtTransporterName.Text = .Item("TransporterName")
            End With

            ShowMessage("Transporter details loaded successfully...", MessageTypeEnum.Information)

        End If


    End Sub

    Private Sub clearControls()
        cboCountry.ClearSelection()
        txtAddress.Text = ""
        txtContactNo.Text = ""
        txtContactPerson.Text = ""
        txtEmailAddress.Text = ""
        txtTransporterName.Text = ""
    End Sub
    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click


        If txtTransporterName.Text = "" Then
            ShowMessage("Please enter the transporter's name, it cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf cboCountry.Text = "" Then
            ShowMessage("Please select the Country, it cannot be null.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtContactPerson.Text = "" Then
            ShowMessage("Please speficy the Contact person's name, it cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        ElseIf txtContactNo.Text = "" Then
            ShowMessage("Please enter the transporter's contact number.", MessageTypeEnum.Error)
            Exit Sub
        End If

        Dim qry As String = ""


        Try
            If Not IsNothing(Request.QueryString("TrnsId")) Then
                qry = "UPDATE tblTransporters SET countryId = " & cboCountry.SelectedValue & ", TransporterName ='" & txtTransporterName.Text & _
                    "', emailAddress ='" & txtEmailAddress.Text & "', contactNumber ='" & txtContactNo.Text & "', " & _
                    "physicalAddress='" & txtAddress.Text & "', contactPerson =  '" & txtContactNo.Text & "'  WHERE TransporterId = " & objUrlEncoder.Decrypt(Request.QueryString("TrnsId"))
            Else
                qry = "INSERT tblTransporters(countryId,TransporterName,emailAddress,contactNumber,physicalAddress,contactPerson)" & _
                        " VALUES(" & cboCountry.SelectedValue & ", '" & txtTransporterName.Text & "', '" & txtEmailAddress.Text & _
                        "', '" & txtContactNo.Text & "', '" & txtAddress.Text & "', '" & txtContactPerson.Text & "')"
            End If

            obj.ConnectionString = con

            If obj.ExecuteNonQRY(qry) = 1 Then

                ShowMessage("Transporter details saved successfully...", MessageTypeEnum.Information)
                '  clearControls()
            Else
                ShowMessage("Failed to save transporter details.", MessageTypeEnum.Error)
            End If
        Catch ex As Exception

        End Try

    End Sub


    Private Sub lnkBack_Click(sender As Object, e As EventArgs) Handles lnkBack.Click

        Response.Redirect("~/TransportersList.aspx")

    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        Response.Redirect("~/TransporterDetails.aspx")
    End Sub

End Class