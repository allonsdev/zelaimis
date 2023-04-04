
Imports BusinessLogic
Imports Telerik.Web.UI
Imports SysPermissionsManager.Functionality
Imports Microsoft.Practices.EnterpriseLibrary.Data
Public Class IndicatorSegregationSetting
    Inherits System.Web.UI.UserControl
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        loadIndicators()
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

        loadLabelValues()

    End Sub

    Private Sub loadLabelValues()
        Dim sql As String = "SELECT TOP (100) PERCENT dbo.luIndicatorSegregationLabels.Description AS Label, " & _
            " dbo.luIndicatorSegregationLabelValues.Description AS LabelValue FROM  dbo.luIndicatorSegregationLabels INNER JOIN " & _
            " dbo.luIndicatorSegregationLabelValues ON dbo.luIndicatorSegregationLabels.IndicatorSegregationLabelID = " & _
            " dbo.luIndicatorSegregationLabelValues.IndicatorSegregationLabelID ORDER BY Label, LabelValue "

        With radLabelValues

            Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, sql)
            .DataSource = ds
            .DataBind()
        End With
    End Sub

End Class