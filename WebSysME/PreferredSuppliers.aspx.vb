Imports BusinessLogic
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI


Public Class PreferredSuppliers
    Inherits System.Web.UI.Page


    Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private ds As DataSet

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

            With cboSupplierCategory

                .DataSource = objLookup.Lookup("luSupplierCategory", "SupplierCategoryID", "Description").Tables(0)
                .DataValueField = "SupplierCategoryID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

        End If

    End Sub


    Private Sub LoadGrid()

        Try

            Dim db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

            With radOutputs

                Dim qry As String = "SELECT  SupplierId, Supplier  FROM  tblSuppliers"

                If chkShowSelectedOnly.Checked = True Then
                    qry = qry & " WHERE SupplierId IN (SELECT SupplierID FROM tblPreferredSuppliers WHERE SupplierCategoryID = " & cboSupplierCategory.SelectedValue & ") "
                End If

                Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

                Session("PreferredSuppliers") = ds
                .DataSource = ds

                .DataBind()

            End With

        Catch ex As Exception
            log.Error(ex)
        End Try

    End Sub


    Protected Function GetPreferredSuppliersIDs() As String

        Dim SupplierIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radOutputs.SelectedItems
            SupplierIDArray.Add(gridRow.Item("SupplierID").Text.ToString())
        Next

        Return String.Join(",", SupplierIDArray.ToArray())

    End Function


    Private Function Map() As Boolean

        Dim PreferredSuppliers() As String = GetPreferredSuppliersIDs.Split(",")

        If PreferredSuppliers.Length > 0 Then

            For i As Long = 0 To PreferredSuppliers.Length - 1

                Dim qry = "DELETE FROM tblPreferredSuppliers WHERE SupplierID = " & PreferredSuppliers(i) & "AND   SupplierCategoryID = " & cboSupplierCategory.SelectedValue

                db.ExecuteNonQuery(CommandType.Text, qry)

                qry = "INSERT tblPreferredSuppliers (SupplierID,SupplierCategoryID )   VALUES  (" & PreferredSuppliers(i) & ",  " & cboSupplierCategory.SelectedValue & ") "

                db.ExecuteNonQuery(CommandType.Text, qry)

            Next

        End If

        Return True

    End Function

    Protected Sub radOutputs_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radOutputs.NeedDataSource
        radOutputs.DataSource = Session("PreferredSuppliers")
    End Sub

    Private Sub radOutputs_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radOutputs.ItemCommand
        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radOutputs.Items(index)

            Select Case e.CommandName

                Case "Delete"

                    Dim qry = "DELETE FROM tblPreferredSuppliers WHERE SupplierID = " & Server.HtmlDecode(e.CommandArgument) & "AND   SupplierCategoryID = " & cboSupplierCategory.SelectedValue

                    db.ExecuteNonQuery(CommandType.Text, qry)

                    LoadGrid()

                    ShowMessage("Entry deselected successfully...", MessageTypeEnum.Information)

            End Select

        End If
    End Sub

    Private Sub radOutputs_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radOutputs.ItemDataBound

        If cboSupplierCategory.SelectedIndex > 0 Then

            If TypeOf e.Item Is GridDataItem Then

                Dim gridItem As GridDataItem = e.Item

                Dim btnImage As ImageButton = DirectCast(gridItem.FindControl("imgEdit"), ImageButton)

                Dim sql As String = "SELECT dbo.tblPreferredSuppliers.SupplierCategoryID, dbo.tblSuppliers.SupplierId, dbo.tblSuppliers.Supplier
                                FROM     dbo.tblPreferredSuppliers INNER JOIN   dbo.tblSuppliers ON dbo.tblPreferredSuppliers.SupplierID = dbo.tblSuppliers.SupplierId
                                WHERE  (dbo.tblPreferredSuppliers.SupplierCategoryID = " & cboSupplierCategory.SelectedValue & ")"



                ds = db.ExecuteDataSet(CommandType.Text, sql)

                If ds.Tables(0).Select("SupplierID = " & gridItem("SupplierID").Text).Length > 0 Then

                    Dim chkbx As CheckBox = DirectCast(gridItem("chkRowSelect").Controls(0), CheckBox)

                    chkbx.Enabled = False
                    chkbx.ToolTip = "Already mapped To selected Supplier CatCategory"
                    btnImage.Visible = True

                End If

            End If

        End If

    End Sub

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If Map() Then

            LoadGrid()

            ShowMessage("Process completed successfully", MessageTypeEnum.Information)

            'Dim audit As New UserAudit(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

            'audit.insertAuditEntry(Now, CookiesWrapper.thisUserID, "Mapped Suppliers to Selected Supplier Category", "Mapped Suppliers to Selected Supplier Category = ")

        Else

            ShowMessage("Error While saving...", MessageTypeEnum.Information)

        End If

    End Sub

    Protected Sub cboSupplierCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSupplierCategory.SelectedIndexChanged

        LoadGrid()

    End Sub

    Protected Sub chkShowSelectedOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSelectedOnly.CheckedChanged
        If cboSupplierCategory.SelectedIndex > 0 Then

            Dim sql As String = "SELECT dbo.tblPreferredSuppliers.SupplierCategoryID, dbo.tblSuppliers.SupplierId, dbo.tblSuppliers.Supplier
                                FROM     dbo.tblPreferredSuppliers INNER JOIN   dbo.tblSuppliers ON dbo.tblPreferredSuppliers.SupplierID = dbo.tblSuppliers.SupplierId
                                WHERE  (dbo.tblPreferredSuppliers.SupplierCategoryID = " & cboSupplierCategory.SelectedValue & ")"


            ds = db.ExecuteDataSet(CommandType.Text, sql)

        End If

        LoadGrid()
    End Sub
End Class