Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Public Class IndvBensProjectActivityParticipationMatrix
    Inherits System.Web.UI.UserControl
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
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

        If Not IsPostBack Then
            Dim objLookup As New BusinessLogic.CommonFunctions
            With cboProject

                .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))

                If Not IsNothing(Request.QueryString("id")) Then
                    .SelectedValue = objUrlEncoder.Decrypt(Request.QueryString("id"))
                Else
                    .SelectedIndex = 0
                End If
            End With

            With cboDistrict

                .DataSource = objLookup.Lookup("tblDistricts", "DistrictID", "Name").Tables(0)
                .DataValueField = "DistrictID"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub

    Private Function buildCriteriaString() As String

        buildCriteriaString = ""

        Dim quoteMark As String = Quotes()

        Dim projectActivities As String = "SELECT dbo.tblOutputActivities.ActivityID  FROM     dbo.tblOutputActivities INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                 WHERE  (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ")"

        Dim sql As String = "Select DISTINCT dbo.tblActivities.ActivityInShort FROM  dbo.Appointments INNER JOIN " &
                "  dbo.tblActivities On dbo.Appointments.ActivityID = dbo.tblActivities.ActivityID INNER JOIN " &
                "  dbo.tblGeneralActivityAttendants On dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
                "  dbo.tblBeneficiaries On dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID " &
                "  WHERE  (Not (dbo.tblActivities.ActivityInShort Is NULL))   AND   dbo.tblActivities.ActivityID   IN  (" & projectActivities & ")"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)
        Dim ctr As Long = 0
        If ds.Tables(0).Rows.Count > 0 Then
            For ctr = 0 To ds.Tables(0).Rows.Count - 1

                If ctr = 0 Then
                    buildCriteriaString = quoteMark & ds.Tables(0).Rows(ctr).Item("ActivityInShort") & quoteMark
                Else
                    buildCriteriaString = buildCriteriaString & "," & quoteMark & ds.Tables(0).Rows(ctr).Item("ActivityInShort") & quoteMark
                End If

            Next

        End If

        Return buildCriteriaString

    End Function
    Private Function Quotes() As String
        'INSERT [luQuotes]  ([Description]) VALUES ('"')
        Dim sql As String = "SELECT  [Description] FROM luQuotes"
        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)
        Quotes = ds.Tables(0).Rows(0).Item("Description")
    End Function

    Protected Sub cboProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProject.SelectedIndexChanged

        loadBeneficiaryProjectActivityParticipationData()

    End Sub

    Private Sub loadBeneficiaryProjectActivityParticipationData()

        With radBenListing

            .DataSource = String.Empty
            .DataBind()

        End With

        If Val(cboProject.SelectedValue) = 0 Then Exit Sub

        If Val(cboDistrict.SelectedValue) = 0 Then Exit Sub

        Try
            Dim sqlCriteriaString = ""

            sqlCriteriaString = buildCriteriaString()

            If sqlCriteriaString = "" Then

                ShowMessage("Could not find Project Activity Names under specified criteria.", MessageTypeEnum.Error)

                Exit Sub

            End If

            Dim projectActivities As String = "SELECT dbo.tblOutputActivities.ActivityID  FROM     dbo.tblOutputActivities INNER JOIN
                  dbo.tblOutcomeOutputs ON dbo.tblOutputActivities.OutputID = dbo.tblOutcomeOutputs.OutputID INNER JOIN
                  dbo.tblObjectiveOutcomes ON dbo.tblOutcomeOutputs.OutcomeID = dbo.tblObjectiveOutcomes.OutcomeID INNER JOIN
                  dbo.tblProjectObjectives ON dbo.tblObjectiveOutcomes.ObjectiveID = dbo.tblProjectObjectives.ObjectiveID
                 WHERE  (dbo.tblProjectObjectives.ProjectID = " & cboProject.SelectedValue & ")"

            Dim sql As String = "Select * FROM (SELECT dbo.tblDistricts.Name AS District, dbo.tblWards.Name AS Ward, dbo.tblBeneficiaries.BeneficiaryID, " &
                " dbo.tblBeneficiaries.FirstName, dbo.tblBeneficiaries.Surname, dbo.tblBeneficiaries.Sex, 1 AS Participated, dbo.tblActivities.ActivityInShort, " &
                " DATEDIFF(yyyy, dbo.tblBeneficiaries.DateOfBirth, GETDATE()) AS Age, dbo.tblBeneficiaries.NationlIDNo FROM dbo.Appointments INNER JOIN  " &
                "  dbo.tblActivities ON dbo.Appointments.ActivityID = dbo.tblActivities.ActivityID INNER JOIN " &
               "   dbo.tblGeneralActivityAttendants ON dbo.Appointments.ID = dbo.tblGeneralActivityAttendants.GeneralActivityID INNER JOIN " &
               "   dbo.tblBeneficiaries ON dbo.tblGeneralActivityAttendants.AttendantID = dbo.tblBeneficiaries.BeneficiaryID INNER JOIN " &
               "   dbo.tblWards ON dbo.tblBeneficiaries.wardID = dbo.tblWards.WardID INNER JOIN " &
               "   dbo.tblDistricts ON dbo.tblWards.DistrictID = dbo.tblDistricts.DistrictID " &
               "   WHERE    ((Not (dbo.tblActivities.ActivityInShort Is NULL))  And  dbo.tblActivities.ActivityID In (" & projectActivities & ") ) )   As AA " &
               "   PIVOT (COUNT (Participated) For ActivityInShort In (" & sqlCriteriaString & ")) As BB "

            '(dbo.tblDistricts.DistrictID = " & cboDistrict.SelectedValue & ") And

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim dtColumn1 As New DataColumn("NumOfActivities", GetType(Long))

                Dim ctrRows As Integer = 0

                ds.Tables(0).Columns.Add(dtColumn1)

                For Each row As DataRow In ds.Tables(0).Rows

                    Dim NumOfActivities As Integer = 0
                    Dim ctrCol As Integer = ds.Tables(0).Columns.Count - 1

                    Do While ctrCol > 8

                        Dim x As Integer = Val(ds.Tables(0).Rows(ctrRows).Item(ctrCol - 1))

                        If x > 1 Then
                            x = 1
                            ds.Tables(0).Rows(ctrRows).Item(ctrCol - 1) = x
                        End If

                        NumOfActivities = NumOfActivities + x
                        ctrCol = ctrCol - 1

                    Loop

                    row(dtColumn1) = NumOfActivities
                    ctrRows = ctrRows + 1

                Next

                ds.Tables(0).AcceptChanges()

                With radBenListing

                    .DataSource = ds
                    .DataBind()

                    Session("BenListing") = .DataSource

                End With
            Else

            End If

        Catch ex As Exception
            ShowMessage(ex.Message, MessageTypeEnum.Error)
        End Try

    End Sub

    Protected Sub cmdExportToExcel_Click(sender As Object, e As EventArgs) Handles cmdExportToExcel.Click

        radBenListing.ExportSettings.Excel.Format = GridExcelExportFormat.ExcelML
        radBenListing.ExportSettings.IgnorePaging = True
        radBenListing.ExportSettings.ExportOnlyData = True
        radBenListing.ExportSettings.OpenInNewWindow = True
        radBenListing.MasterTableView.ExportToExcel()

    End Sub
    Protected Sub cboDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDistrict.SelectedIndexChanged

        loadBeneficiaryProjectActivityParticipationData()

    End Sub

    Protected Sub radBenListing_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radBenListing.NeedDataSource
        radBenListing.DataSource = Session("BenListing")
    End Sub

End Class