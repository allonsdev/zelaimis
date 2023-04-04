
Imports BusinessLogic
Imports Telerik.Web.UI
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class IndicatorDisaggregation
    Inherits System.Web.UI.Page
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            loadIndicators()

            If Not IsNothing(Request.QueryString("Inid")) Then
                Dim indId As String = objUrlEncoder.Decrypt(Request.QueryString("Inid"))
                cboIndicator.SelectedValue = indId
                cboIndicator.Enabled = False
            End If

            loadControls()

            ucComplementaryListboxesOrderable.SelectedOptionsCaption = "Selected Indicator Labels"
            ucComplementaryListboxesOrderable.AvailableOptionsCaption = "Unselected Indicator Labels"

        End If

    End Sub

    Private Sub loadUnselectedLabels()

        With ucComplementaryListboxesOrderable
            .AvailableOptions.DataSource = String.Empty
            .AvailableOptions.DataBind()
        End With

        Dim qry As String = " SELECT DISTINCT Description AS Name, IndicatorDisaggregationLabelID AS ObjectID " & _
                            " FROM dbo.luIndicatorDisaggregationLabels WHERE  (IndicatorDisaggregationLabelID NOT IN " & _
                            " (SELECT        IndicatorDisaggregationLabelID  FROM dbo.tblIndicatorIndicatorDisaggregationLabels " & _
                            " WHERE  (IndicatorID = " & cboIndicator.SelectedValue & "))) "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ucComplementaryListboxesOrderable
                .AvailableOptions.DataSource = ds
                .AvailableOptions.DataTextField = "Name"
                .AvailableOptions.DataValueField = "ObjectID"
                .AvailableOptions.DataBind()
            End With
        End If

    End Sub
    Private Sub loadIndicators()
        Dim sql As String = "SELECT [IndicatorID], [Name] FROM [dbo].[tblIndicators] "

        obj.ConnectionString = con

        Dim ds As DataSet = obj.ExecuteDsQRY(sql)

        With cboIndicator
            .DataSource = ds
            .DataValueField = "IndicatorID"
            .DataTextField = "Name"
            .DataBind()
            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0
        End With

    End Sub

    Private Sub loadAppliedLabels()

        With ucComplementaryListboxesOrderable
            .SelectedOptions.DataSource = String.Empty
            .SelectedOptions.DataBind()
        End With

        With cboIndicatorLabel
            .DataSource = String.Empty
            .DataBind()

        End With

        Dim qry As String = " SELECT DISTINCT Description AS Name, IndicatorDisaggregationLabelID AS ObjectID " & _
                            " FROM dbo.luIndicatorDisaggregationLabels WHERE  (IndicatorDisaggregationLabelID IN " & _
                            " (SELECT  IndicatorDisaggregationLabelID  FROM dbo.tblIndicatorIndicatorDisaggregationLabels " & _
                            "   WHERE  (IndicatorID = " & cboIndicator.SelectedValue & ")))"

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then
            With ucComplementaryListboxesOrderable
                .SelectedOptions.DataSource = ds
                .SelectedOptions.DataTextField = "Name"
                .SelectedOptions.DataValueField = "ObjectID"
                .SelectedOptions.DataBind()
            End With

            With cboIndicatorLabel
                .DataSource = ds
                .DataTextField = "Name"
                .DataValueField = "ObjectID"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

        End If

    End Sub
    Private Sub loadIndicatorLabel()

        Dim qry As String = " SELECT DISTINCT Description AS Name, IndicatorDisaggregationLabelID AS ObjectID " & _
                            " FROM dbo.luIndicatorDisaggregationLabels WHERE  (IndicatorDisaggregationLabelID IN " & _
                            " (SELECT  IndicatorDisaggregationLabelID  FROM dbo.tblIndicatorIndicatorDisaggregationLabels " & _
                            "   WHERE  (IndicatorID = " & cboIndicator.SelectedValue & ")))"

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If ds.Tables(0).Rows.Count > 0 Then

            With cboIndicatorLabel
                .DataSource = ds
                .DataTextField = "Name"
                .DataValueField = "ObjectID"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0
            End With

        End If

    End Sub
    Protected Sub cboIndicator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIndicator.SelectedIndexChanged

        loadControls()

    End Sub

    Private Sub loadControls()

        loadUnselectedLabels()
        loadAppliedLabels()
        loadIndicatorLabel()

        radLabelValues.DataSource = String.Empty
        radLabelValues.DataBind()

    End Sub
    Private Sub SaveIndicatorDisaggregationLabels()
        '  Dim objPermissions As New Global.SysPermissionsManager.FilePermissions(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim qry As String = "DELETE FROM  tblIndicatorIndicatorDisaggregationLabels WHERE IndicatorID = " & cboIndicator.SelectedValue
        Try
            obj.ConnectionString = con
            obj.ExecuteNonQRY(qry)

            'save selected
            For i As Integer = 0 To ucComplementaryListboxesOrderable.SelectedOptions.Items.Count - 1

                ucComplementaryListboxesOrderable.SelectedOptions.SelectedIndex = i

                If ucComplementaryListboxesOrderable.SelectedOptions.SelectedValue <> 0 Then

                    qry = "INSERT tblIndicatorIndicatorDisaggregationLabels ([IndicatorID], [IndicatorDisaggregationLabelID], [hierarchyOrderNumber]) " & _
                        " VALUES (" & cboIndicator.SelectedValue & "," & ucComplementaryListboxesOrderable.SelectedOptions.SelectedValue & ", " & i & ")"

                    obj.ExecuteNonQRY(qry)

                End If
            Next

            For i As Integer = 0 To ucComplementaryListboxesOrderable.AvailableOptions.Items.Count - 1
                ucComplementaryListboxesOrderable.AvailableOptions.SelectedIndex = i
                If ucComplementaryListboxesOrderable.AvailableOptions.SelectedValue <> 0 Then
                    qry = "DELETE FROM [tblIndicatorIndicatorDisaggregationLabelValues] WHERE [IndicatorID] = " & cboIndicator.SelectedValue & _
                        " AND IndicatorDisaggregationLabelID = " & ucComplementaryListboxesOrderable.AvailableOptions.SelectedValue

                    obj.ExecuteNonQRY(qry)

                End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        SaveIndicatorDisaggregationLabels()
        loadIndicatorLabel()
    End Sub

    Private Sub radLabelValues_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radLabelValues.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radLabelValues.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim indicatorLabel As Long = 0

                    Dim sql As String = "DELETE [tblIndicatorIndicatorDisaggregationLabelValues] WHERE [IndicatorID] =  " & cboIndicator.SelectedValue & _
                                         " AND [IndicatorDisaggregationLabelID] = " & cboIndicatorLabel.SelectedValue & "  AND LabelValueID = " & item("ObjectID").Text

                    db.ExecuteDataSet(CommandType.Text, sql)

                    loadSelectedLabelValues()

            End Select
        End If



    End Sub

    Protected Function GetSelectedIndicatorLabelIDs() As String

        Dim LabelValuesIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radLabelValues.SelectedItems
            LabelValuesIDArray.Add(gridRow.Item("ObjectID").Text.ToString())
        Next

        Return String.Join(",", LabelValuesIDArray.ToArray())

    End Function
   
    Private Sub radLabelValues_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radLabelValues.ItemDataBound
        ' On Error Resume Next
        Try
            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim qry As String = "SELECT * FROM [dbo].[tblIndicatorIndicatorDisaggregationLabelValues] " & _
                         " WHERE [IndicatorID] = " & cboIndicator.SelectedValue & " AND [IndicatorDisaggregationLabelID] = " & cboIndicatorLabel.SelectedValue & _
                         " AND [LabelValueID] = " & gridItem("ObjectID").Text

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                'Dim x As Long = ds.Tables(0).Rows.Count
                'Dim s As String = ds.Tables(0).Rows(0).Item("BeneficiaryID")

                If ds.Tables(0).Rows.Count > 0 Then
                    '         Select("ObjectID = " & gridItem("ObjectID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already selected.."
                    btnImage.Visible = True

                End If

            End If
        Catch ex As Exception
        End Try

    End Sub

    Protected Sub cmdSaveIndicatorLabelValues_Click(sender As Object, e As EventArgs) Handles cmdSaveIndicatorLabelValues.Click
        Dim indicatorId As Long = cboIndicator.SelectedValue
        Dim indicatorLabel() As String = GetSelectedIndicatorLabelIDs.Split(",")
        Dim labelId As Long = 0
        Dim qry As String = ""

        qry = "DELETE FROM [tblIndicatorIndicatorDisaggregationLabelValues] WHERE [IndicatorID] = " & indicatorId & " AND IndicatorDisaggregationLabelID = " & cboIndicatorLabel.SelectedValue

        If indicatorLabel.Length > 0 Then
            For i As Long = 0 To indicatorLabel.Length - 1
                labelId = Val(indicatorLabel(i))
                qry = "INSERT tblIndicatorIndicatorDisaggregationLabelValues (IndicatorID,IndicatorDisaggregationLabelID, LabelValueID ) VALUES ('" & cboIndicator.SelectedValue & _
                       "'," & cboIndicatorLabel.SelectedValue & "," & labelId & ")"
                '[IndicatorID], [IndicatorDisaggregationLabelID], [LabelValueID]
                db.ExecuteDataSet(CommandType.Text, qry)
            Next
        End If

        loadSelectedLabelValues()

    End Sub

    Private Sub saveIndicatorLabelValues()

        Dim qry As String = ""
        obj.ConnectionString = con

        Try
            qry = "DELETE FROM [tblIndicatorIndicatorDisaggregationLabelValues] WHERE [IndicatorID] = " & cboIndicator.SelectedValue
            obj.ExecuteNonQRY(qry)

            For Each gridRow As GridDataItem In radLabelValues.Items
                If gridRow.Selected Then
                    qry = "INSERT tblIndicatorIndicatorDisaggregationLabelValues (IndicatorID,IndicatorDisaggregationLabelID ) VALUES ('" & cboIndicator.SelectedValue & _
                        "'," & gridRow("ObjectID").Text & ")"
                    obj.ExecuteNonQRY(qry)
                End If
            Next
        Catch ex As Exception
        End Try

    End Sub


    Private Sub loadSelectedLabelValues()

        Dim qry As String = ""
        obj.ConnectionString = con

        Try
            qry = "SELECT [IndicatorDisaggregationLabelValueID] AS ObjectID, [Description] " & _
                    " FROM [dbo].[luIndicatorDisaggregationLabelValues] WHERE [IndicatorDisaggregationLabelID] = " & cboIndicatorLabel.SelectedValue

            Dim ds As DataSet = obj.ExecuteDsQRY(qry)

            radLabelValues.DataSource = ds
            radLabelValues.DataBind()

        Catch ex As Exception
        End Try

    End Sub

    Private Sub checkSelectedIndicatorValues()
        Dim ds As DataSet
        Dim qry As String = ""
        obj.ConnectionString = con

        Try
            obj.ExecuteNonQRY(qry)

            For Each gridRow As GridDataItem In radLabelValues.Items
                qry = "SELECT * FROM [dbo].[tblIndicatorIndicatorDisaggregationLabelValues] " & _
                          " WHERE [IndicatorID] = " & cboIndicator.SelectedValue & " AND [IndicatorDisaggregationLabelID] = " & gridRow("ObjectID").Text
                ds = obj.ExecuteDsQRY(qry)

                If ds.Tables(0).Rows.Count > 0 Then
                    gridRow.Selected = True
                End If
            Next

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub cboIndicatorLabel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIndicatorLabel.SelectedIndexChanged
        loadSelectedLabelValues()
    End Sub

    Protected Sub radLabelValues_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radLabelValues.NeedDataSource

    End Sub
End Class