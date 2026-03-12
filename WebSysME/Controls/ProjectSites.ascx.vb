Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Imports Telerik.Web.UI.Map
Public Class ProjectSites
    Inherits System.Web.UI.UserControl
    Private ReadOnly db As Microsoft.Practices.EnterpriseLibrary.Data.Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString

    Private DataTable As New DataTable()
    Private idList As New List(Of Integer)()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            loadSites()
            loadGrid()

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboSiteTypes

                .DataSource = objLookup.Lookup("luSiteTypes", "SiteTypeID", "SiteType").Tables(0)
                .DataValueField = "SiteTypeID"
                .DataTextField = "SiteType"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With
        End If

    End Sub
    Private Sub loadSites()

        With radMapPointObjects
            .MarkersCollection.Clear()
            .LayersDataSource = GetLayers()
            .DataSource = GetData()
            .DataBind()
        End With

    End Sub
    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        'cmdDelete

        Dim qry As String = "INSERT tblProjectSitesGISCoordinates (ProjectID,SiteType,SiteName, Longitude, Latitude )    
            values (" & objUrlEncoder.Decrypt(Request.QueryString("id")) & "," & cboSiteTypes.SelectedValue & ",'" & txtSiteName.Text & "', '" & txtLongitude.Text & "', '" & txtLatitude.Text & "' )"
        Try
            db.ExecuteNonQuery(CommandType.Text, qry)
            loadGrid()
            loadSites()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub loadGrid()
        Dim qry As String = "SELECT SiteType, SiteID,  SiteName, Longitude,Latitude   FROM  tblProjectSitesGISCoordinates "

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Session("ProjectSites") = ds

        With radProjectSites
            .DataSource = ds
            .DataBind()
        End With

        'tblProjectSitesGISCoordinates (ProjectID,SiteName, Longitude, Latitude ) 
    End Sub

    Private Function GetLayers() As IEnumerable
        Return New Object() {New With {
            .type = Telerik.Web.UI.Map.LayerType.Tile,
            .urlTemplate = "https://#= subdomain #.tile.openstreetmap.org/#= zoom #/#= x #/#= y #.png",
            .attribution = "&copy; <a href='https://osm.org/copyright' title='OpenStreetMap contributors' target='_blank'>OpenStreetMap contributors</a>.",
            .subdomains = "a,b,c",
            .maxZoom = "10",
            .minZoom = "1",
            .opacity = "1"
        }}
    End Function
    Private Function GetData() As DataSet

        Dim qry As String = "Select 'PinTarget' AS Shape,Title, Latitude AS locationLatitude, Longitude AS locationLongitude, [Description] AS tooltipTemplate  FROM tblProjectSitesGISCoordinates "

        qry = "SELECT 'PinTarget' AS Shape, SiteName AS Title, SiteName AS tooltipTemplate, Longitude AS locationLongitude, Latitude AS locationLatitude
               FROM   tblProjectSitesGISCoordinates"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, qry)

        Return ds

    End Function

    Private Sub radProjectSites_ItemCommand(sender As Object, e As GridCommandEventArgs) Handles radProjectSites.ItemCommand

        If e.CommandName = "cmdDelete" Then

            Dim index As Integer = Convert.ToInt32(e.Item.ItemIndex.ToString)
            Dim item As GridDataItem = radProjectSites.Items(index)
            Dim SiteID As Long = Server.HtmlDecode(item("SiteID").Text)

            Try

                Dim qry As String = "DELETE FROM tblProjectSitesGISCoordinates WHERE SiteID = " & SiteID

                db.ExecuteNonQuery(CommandType.Text, qry)

                loadSites()
                loadGrid()

            Catch ex As Exception

            End Try

        End If

    End Sub

    Protected Sub radProjectSites_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radProjectSites.NeedDataSource

        radProjectSites.DataSource = Session("ProjectSites")

    End Sub

    Protected Sub radButnNewSite_CheckedChanged(sender As Object, e As EventArgs) Handles radButnNewSite.CheckedChanged

    End Sub

    Protected Sub radButtonExistingSite_CheckedChanged(sender As Object, e As EventArgs) Handles radButtonExistingSite.CheckedChanged

    End Sub

    Private Sub radProjectSites_ItemDataBound(sender As Object, e As GridItemEventArgs) Handles radProjectSites.ItemDataBound
        'DataTable = radProjectSites.MasterTableView.ResolvedDataSourceView.ToTable()
        'Dim idList As New List(Of Integer)()

        '' Iterate through the rows in the DataTable and add the IDs to the list.
        'For Each row As DataRow In DataTable.Rows
        '    idList.Add((row("OriginalDataItem").Row("SiteID")))
        'Next

    End Sub
End Class