Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class ProjectListing
    Inherits System.Web.UI.UserControl

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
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

            LoadContextMenu()

            'If Request.QueryString("op") = "v" Then 'Status 0: Archived - 1: Active

            '    LoadGrid(0)
            '    lblStatus.Text = "Archived"
            '    lblStatus.ForeColor = Drawing.Color.Red

            'Else

            '    LoadGrid(1)
            '    lblStatus.Text = "Active Projects"
            '    lblStatus.ForeColor = Drawing.Color.Green

            'End If


            LoadGrid(0)


            With cboActiveStatus
                Dim qry As String = " SELECT ProjectActiveStatusID, [Description] FROM luProjectActiveStatus "

                obj.ConnectionString = con

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)

                .DataSource = ds
                .DataValueField = "ProjectActiveStatusID"
                .DataTextField = "Description"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With



        End If

    End Sub

    Public Sub LoadGrid(ByVal StatusID As Int16)

        Session("Projects") = Nothing

        Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet = objProjects.GetAllProjects(StatusID)

        With radProjectListing

            .DataSource = ds
            .DataBind()

            Session("Projects") = .DataSource

        End With

    End Sub

    Private Sub LoadContextMenu()

        Dim objMenu As New BusinessLogic.Menu(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        Dim ds As DataSet = objMenu.GetContextMenu()
        Session("Menu") = ds

        With radMContextMenu

            .DataSource = ds
            .DataTextField = "MenuName"
            .DataValueField = "MenuID"
            .DataFieldID = "MenuID"
            .DataFieldParentID = "ParentID"

            .DataBind()

            .AppendDataBoundItems = True

        End With

    End Sub

    Private Sub radProjectListing_DetailTableDataBind(sender As Object, e As Telerik.Web.UI.GridDetailTableDataBindEventArgs) Handles radProjectListing.DetailTableDataBind
        'Try
        '    Dim dataItem As Telerik.Web.UI.GridDataItem = CType(e.DetailTableView.ParentItem, Telerik.Web.UI.GridDataItem)
        '    Dim objProjects As New BusinessLogic.Projects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)
        '   Dim ds As DataSet = objProjects.GetAllCountryProjects(dataItem.GetDataKeyValue("Project"))

        '    If e.DetailTableView.Name = "dsDetails" Then
        '        e.DetailTableView.DataSource = ds
        '    End If
        'Catch ex As Exception

        'End Try
    End Sub

    Private Sub radProjectListing_ItemCommand(sender As Object, e As Telerik.Web.UI.GridCommandEventArgs) Handles radProjectListing.ItemCommand

        If TypeOf e.Item Is GridDataItem Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectListing.Items(index)

            Dim ProjectID As Long = Server.HtmlDecode(item("Project").Text)

            If e.CommandName = "ViewEdit" Then

                If Not SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddOrEditProjects) Then

                    ShowMessage("You are not authorised to Add/Edit Project details!", MessageTypeEnum.Error)

                Else

                    Response.Redirect("~/Projects.aspx?id=" & objUrlEncoder.Encrypt(ProjectID))

                End If

            ElseIf e.CommandName = "GeoCoverage" Then

                '    Response.Redirect("~/ProjectGeoCoverage.aspx?id=" & objUrlEncoder.Encrypt(ProjectID))
                Response.Redirect("~/ProjectGeographicalCoverage.aspx?id=" & objUrlEncoder.Encrypt(ProjectID))
                '

            ElseIf e.CommandName = "PrjFiles" Then

                Response.Redirect("~/ProjectFiles.aspx?id=" & objUrlEncoder.Encrypt(ProjectID))

            ElseIf e.CommandName = "OpenProject" Then

                Response.Redirect("~/ProjectView.aspx?id=" & objUrlEncoder.Encrypt(ProjectID))

            End If

        End If


        'If TypeOf e.Item Is GridDataItem Then
        '    If e.CommandName = "ViewPrjDetails" Then
        '        Dim item As GridDataItem = DirectCast(e.Item, GridDataItem)
        '        Dim value = item.GetDataKeyValue("Project")

        '        Dim firstDetail As GridTableView = radProjectListing.MasterTableView.Items(0).ChildItem.NestedTableViews(0)

        '        ' firstDetail.AccessKey(1)
        '        'For Each x As GridDataItem In firstDetail.Items

        '        'Next

        '        ' childItem["ColumnUniqueName"].Text
        '        ' Dim tt As String = childItem.GetDataKeyValue("Project")

        '        Dim z As String = firstDetail.Items(0).KeyValues(1)

        '    End If
        'End If


        'For Each childItem As GridDataItem In radProjectListing.SelectedItems

        'Next

        '         foreach (GridDataItem childItem in item.ChildItem.NestedTableViews[0].Items)
        '         {
        '             string value= childItem["ColumnUniqueName"].Text;
        '         }

        'Dim nestedTableView as GridTableView = CType(RadGrid1.MasterTableView.Items(0), GridDataItem).ChildItem.NestedTableViews(0) 
        'Dim parentItem As GridDataItem = CType(childItem.OwnerTableView.ParentItem, GridDataItem)
        '------------------------------------
        '    Sub LoopHierarchyRecursive(ByVal gridTableView As GridTableView)
        '    For Each nestedViewItem As GridNestedViewItem In gridTableView.GetItems(GridItemType.NestedView)
        '        'you should skip the items if not expanded, or tables not bound
        '        If nestedViewItem.NestedTableViews.Length > 0 Then
        '            'now you can access: nestedViewItem.NestedTableViews(0).Items, which will be the DataItems of this nested table
        '            'then make recursive call
        '            LoopHierarchyRecursive(nestedViewItem.NestedTableViews(0))
        '            ' above [0] stands for the first table in the hierarchy, since Telerik RadGrid supports multiple tables at a level
        '        End If
        '    Next
        'End Sub
        '------------------------------------------
        'Dim firstDetail As GridTableView = RadGrid1.MasterTableView.Items(0).ChildItem.NestedTableViews(0)
        'If e.CommandName = "ViewPrjDetails" Then

        '                Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
        '                Dim item As GridDataItem = radProjectListing.Items(index)

        '                Dim CountryProjectId As Long = Server.HtmlDecode(item("countryProjectId").Text)

        '                '  Response.Redirect("~/SupplierDetails.aspx?SuppId=" & objUrlEncoder.Encrypt(SupplierID))

        '                Dim dd As GridDataItem = e.Item
        '                Dim pp As GridDataItem

        '                For Each pp In dd.ChildItem.inde
        '.item.ChildItem.NestedTableViews[0].Items

        '                Next

        '                GridDataItem item = (GridDataItem)e.Item;
        '         foreach (GridDataItem childItem in item.ChildItem.NestedTableViews[0].Items)
        '         {
        '             string value= childItem["ColumnUniqueName"].Text;
        '         }


        '            End If

        '            End If


    End Sub
    Private Sub radProjectListing_NeedDataSource(sender As Object, e As Telerik.Web.UI.GridNeedDataSourceEventArgs) Handles radProjectListing.NeedDataSource

        radProjectListing.DataSource = Session("Projects")

    End Sub

    Private Sub radMContextMenu_ItemClick(sender As Object, e As Telerik.Web.UI.RadMenuEventArgs) Handles radMContextMenu.ItemClick

        Dim radGridClickedRowIndex As Integer
        radGridClickedRowIndex = Convert.ToInt32(Request.Form("radGridClickedRowIndex"))

        Dim griddataitem As Telerik.Web.UI.GridDataItem = radProjectListing.Items.Item(radGridClickedRowIndex)
        Dim mID As String = griddataitem.GetDataKeyValue("Project").ToString()
        Dim MenuID As Long = txtMenuID.Text

        Dim ds As DataSet = Session("Menu")

        Dim rows As DataRow() = ds.Tables(0).Select("MenuID=" & e.Item.Value)

        Dim row As DataRow = rows(0)

        Dim RedirectURL As String = row("URL").ToString

        'Dim dv As DataView = ds.Tables(0).DefaultView

        'dv.RowFilter = "MenuID=" & MenuID

        'Dim RedirectURL As String = dv.Table.Rows(0)("URL").ToString

        If RedirectURL <> DBNull.Value.ToString Then

            If RedirectURL <> "" Then

                Response.Redirect(RedirectURL & "?id=" & objUrlEncoder.Encrypt(mID))

            End If

        End If

    End Sub

    Protected Sub cmdAddNew_Click(sender As Object, e As EventArgs) Handles cmdAddNew.Click


        If Not SystemInitialization.EnforceUserFunctionalitySecurity(FunctionalityEnum.AddOrEditProjects) Then

            ShowMessage("You are not authorised to Add/Edit Project details!", MessageTypeEnum.Error)

        Else
            Response.Redirect("~/Projects.aspx")
        End If




    End Sub

    Protected Sub cboActiveStatus_SelectedIndexChanged(sender As Object)

    End Sub

    Protected Sub cboActiveStatus_SelectedIndexChanged1(e As EventArgs)

    End Sub

    Protected Sub cboActiveStatus_SelectedIndexChanged2(sender As Object, e As EventArgs) Handles cboActiveStatus.SelectedIndexChanged
        LoadGrid(Val(cboActiveStatus.SelectedValue))
    End Sub

End Class