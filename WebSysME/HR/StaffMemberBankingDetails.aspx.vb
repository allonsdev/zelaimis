Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic

Public Class StaffMemberBankingDetails
    Inherits System.Web.UI.Page
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboBank

                .DataSource = objLookup.Lookup("luBanks", "BankID", "Bank").Tables(0)
                .DataValueField = "BankID"
                .DataTextField = "Bank"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            With cboAccountType

                .DataSource = objLookup.Lookup("luBankAccountTypyes", "AccountTypeID", "AccountType").Tables(0)
                .DataValueField = "AccountTypeID"
                .DataTextField = "AccountType"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            If Not IsNothing(Request.QueryString("id")) Then
                txtStaffID.Text = objUrlEncoder.Decrypt(Request.QueryString("id"))
                loadStaffDetails()
                loadStaffBankingDetails()
            End If

        End If

    End Sub

    Private Function validSave() As Boolean

        validSave = False

        If txtAccountName.Text = "" Then
            ShowMessage("Please enter the Account Name, it cannot be empty.", MessageTypeEnum.Information)
            Exit Function
        ElseIf txtAccountNumber.Text = "" Then
            ShowMessage("Please enter the Account Number, it cannot be empty.", MessageTypeEnum.Information)
            Exit Function
        ElseIf txtBankLocation.Text = "" Then
            ShowMessage("Please enter the bank location, it cannot be empty.", MessageTypeEnum.Information)
            Exit Function
        ElseIf cboBank.Text = "" Then
            ShowMessage("Please enter the bank name, it cannot be empty.", MessageTypeEnum.Information)
            Exit Function
        ElseIf txtBranch.Text = "" Then
            ShowMessage("Please enter the Branch, it cannot be empty.", MessageTypeEnum.Information)
            Exit Function
        End If

        Return True

    End Function

    Private Sub insertNewEntry()

        Dim qry As String = "INSERT tblStaffBankDetails (StaffID, BankID, AccountTypeID,  AccountName,AccountNumber,BankLocation,Branch, SwiftCode, dateCreated, createdBy )
                            VALUES (" & Val(txtStaffID.Text) & "," & cboBank.SelectedValue & ", " & cboAccountType.SelectedValue & ",'" & txtAccountName.Text & "','" & txtAccountNumber.Text & "','" & txtBankLocation.Text &
                            "','" & txtBranch.Text & "', '" & txtSwiftCode.Text & "', '" & Now & "', " & CookiesWrapper.thisUserID & ")"
        Try

            db.ExecuteNonQuery(CommandType.Text, qry)

            ShowMessage("Banking details saved successfully.", MessageTypeEnum.Information)

        Catch ex As Exception

            ShowMessage("Error while saving Banking Details: " & ex.Message, MessageTypeEnum.Information)

        End Try

    End Sub

    Private Sub updateEntry()

        Dim qry As String = "UPDATE  tblStaffBankDetails   set BankID = " & cboBank.SelectedValue & ", AccountTypeID = " & cboAccountType.SelectedValue & ",  AccountName = '" & txtAccountName.Text & "' , AccountNumber = '" & txtAccountNumber.Text & "' , BankLocation = '" & txtBankLocation.Text &
            "', Branch = '" & txtBranch.Text & "', SwiftCode = '" & txtSwiftCode.Text & "', dateUpdated = '" & Now & "', UpdatedBy = " & CookiesWrapper.thisUserID & "
                WHERE StaffID =" & Val(txtStaffID.Text)
        Try

            db.ExecuteNonQuery(CommandType.Text, qry)

            ShowMessage("Banking details Updated successfully.", MessageTypeEnum.Information)

        Catch ex As Exception

            ShowMessage("Error while saving banking details: " & ex.Message, MessageTypeEnum.Information)

        End Try

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Not validSave() Then Exit Sub

        Dim qry As String = ""

        qry = "SELECT * FROM tblStaffBankDetails   WHERE StaffID = " & Val(txtStaffID.Text)

        If StaffBankAccountExists(qry) = True Then
            updateEntry()
        Else
            insertNewEntry()
        End If

    End Sub

    Private Function StaffBankAccountExists(ByVal qry As String) As Boolean

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub loadStaffDetails()

        Dim qry As String = "SELECT Firstname, Surname, NationalIDNumber, ContactNo  FROM  tblStaffMembers  WHERE StaffID = " & Val(txtStaffID.Text)

        Try

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

            If ds.Tables(0).Rows.Count > 0 Then
                txtName.Text = ds.Tables(0).Rows(0).Item("Firstname")
                txtSurname.Text = ds.Tables(0).Rows(0).Item("Surname")
                txtNationalIDNumber.Text = ds.Tables(0).Rows(0).Item("NationalIDNumber")
                txtContactNumber.Text = ds.Tables(0).Rows(0).Item("ContactNo")
            End If

        Catch ex As Exception

        End Try

    End Sub


    Private Sub loadStaffBankingDetails()

        Dim qry As String = "SELECT EntryID, StaffID, AccountName, AccountNumber, BankLocation, Branch, SwiftCode, dateCreated, createdBy, dateUpdated, UpdatedBy, BankID, AccountTypeID
                                FROM     dbo.tblStaffBankDetails   where StaffID =" & Val(txtStaffID.Text)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Try


            If ds.Tables(0).Rows.Count > 0 Then


                txtAccountName.Text = ds.Tables(0).Rows(0).Item("AccountName")
                txtAccountNumber.Text = ds.Tables(0).Rows(0).Item("AccountNumber")
                txtBankLocation.Text = ds.Tables(0).Rows(0).Item("BankLocation")
                cboBank.SelectedValue = ds.Tables(0).Rows(0).Item("BankID")
                txtBranch.Text = ds.Tables(0).Rows(0).Item("Branch")
                txtSwiftCode.Text = ds.Tables(0).Rows(0).Item("SwiftCode")
                cboAccountType.SelectedValue = ds.Tables(0).Rows(0).Item("AccountTypeID")
            Else

            End If
        Catch ex As Exception

        End Try
    End Sub

End Class