
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Partial Class ProcumentDetailsControl
    Inherits System.Web.UI.UserControl

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)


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

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Dim qry As String = "INSERT tblProcurementAquisitionDescription (" &
            "  SerialNo, AWPBActivities, lotNumber, [Description], Quantity, EstAmtInUSDPerUnit, " &
            " TotalAmount, ProcMethod, PrePostPreview, PlanVsActual, Comments )   VALUES  (" &
            "  '" & txtSN.Text & "','" & txtAWPBActivities.Text & "','" & txtlotNumber.Text & "','" & txtDescription.Text & "'," &
            txtQuantity.Text & "," & txtEstAmtPerUnit.Text & ", " & txtTotalAmt.Text & ",'" & cboProcurementMethod.SelectedValue &
            "','" & cboPrePostReview.SelectedValue & "','" & cboPlanVsActual.SelectedValue & "','" & txtComments.Text & "')"

        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            ShowMessage("Procurement details successfully saved.", MessageTypeEnum.Information)
        Catch ex As Exception
            ShowMessage("Error while saving Procurement details.", MessageTypeEnum.Error)
        End Try

    End Sub

    Private Sub loadGrid()

        Dim qry As String = "SELECT SerialNo,AWPBActivities,lotNumber,[Description],Quantity,EstAmtInUSDPerUnit,TotalAmount,ProcMethod," &
                            " PrePostPreview, PlanVsActual,Comments FROM tblProcurementAquisitionDescription "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        With radProcumentListing
            Session("Procurement") = ds
            .DataSource = ds
            .DataBind()
        End With

    End Sub

    Protected Sub radProcumentListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radProcumentListing.NeedDataSource
        radProcumentListing.DataSource = Session("Procurement")
    End Sub

    Private Sub radProcumentListing_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProcumentListing.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            If e.CommandName = "Delete" Then

                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
                Dim item As GridDataItem = radProcumentListing.Items(index)

                Dim EntryID As Long = Server.HtmlDecode(item("EntryID").Text)

                Dim qry As String = "DELETE FROM tblProcurementAquisitionDescription WHERE EntryID = " & EntryID

                Try

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    loadGrid()
                    ShowMessage("Entry deleted successfully.", MessageTypeEnum.Error)

                Catch ex As Exception
                    ShowMessage("Error while trying to delete entry.", MessageTypeEnum.Error)
                End Try

            End If

        End If

    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click

        txtAWPBActivities.Text = ""
        txtComments.Text = ""
        txtDescription.Text = ""
        txtEstAmtPerUnit.Text = ""
        txtlotNumber.Text = ""
        txtQuantity.Text = ""
        txtSN.Text = ""
        txtTotalAmt.Text = ""
        cboPlanVsActual.ClearSelection()
        cboPrePostReview.ClearSelection()
        cboProcurementMethod.ClearSelection()

        radProcumentListing.DataSource = String.Empty
        radProcumentListing.DataBind()

    End Sub


    Private Sub hideSelectedPanels()

        pnlBiddingProcess.Visible = False
        pnlContract.Visible = False
        pnlEvaluationProcess.Visible = False
        pnlTenderingPrep.Visible = False

    End Sub

    Protected Sub lnkTenderingPrep_Click(sender As Object, e As EventArgs) Handles lnkTenderingPrep.Click
        hideSelectedPanels()
        pnlTenderingPrep.Visible = True
    End Sub

    Protected Sub lnkBiddingProcess_Click(sender As Object, e As EventArgs) Handles lnkBiddingProcess.Click
        hideSelectedPanels()
        pnlBiddingProcess.Visible = True
    End Sub

    Protected Sub lnkEvaluationProcess_Click(sender As Object, e As EventArgs) Handles lnkEvaluationProcess.Click
        hideSelectedPanels()
        pnlEvaluationProcess.Visible = True
    End Sub

    Protected Sub lnkContract_Click(sender As Object, e As EventArgs) Handles lnkContract.Click
        hideSelectedPanels()
        pnlContract.Visible = True
    End Sub
End Class

