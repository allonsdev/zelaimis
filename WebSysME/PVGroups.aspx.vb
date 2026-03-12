Imports Microsoft.Practices.EnterpriseLibrary.Data

Public Class PVGroups
    Inherits System.Web.UI.Page

    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Private db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ProjectID As String = objUrlEncoder.Decrypt(Request.QueryString("id"))

        Dim sql As String = "SELECT GroupName, G.Description, GroupSize  FROM tblGroups G inner join tblProjectObjects PO "
        sql &= " on G.GroupID = PO.ObjectID INNER JOIN luObjectTypes OT on OT.ObjectTypeID = PO.ObjectTypeID "
        sql &= " WHERE PO.ProjectID = " & ProjectID & " AND OT.Description = 'Group'"

        LoadRadListing(sql)

    End Sub

    Private Sub LoadRadListing(ByVal sql As String)

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)

        With radListing

            .DataSource = ds.Tables(0)
            .DataBind()
            .Rebind()

            ViewState("MyRadList") = .DataSource

        End With

    End Sub


End Class