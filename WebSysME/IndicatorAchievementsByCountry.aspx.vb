
Imports BusinessLogic
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI

Imports System

Imports System.Web.UI.WebControls

Imports Telerik.Web.UI.HtmlChart.Enums
Imports Telerik.Web.UI.HtmlChart

Imports Universal.CommonFunctions
Public Class IndicatorAchievementsByCountry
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

            With cboProject

                .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With


            Dim ctr As Integer = 0

            For ctr = 2015 To 2025
                cboYear.Items.Add(ctr)
            Next

        End If

    End Sub


    Private Sub LoadIndicatorTracking()
        Dim ds As DataSet = New DataSet

        '   RadHtmlChart1.PlotArea.Series.Clear()

        Try
            ds = dsTrackingDataset(Val(cboYear.Text))

            If ds.Tables(0).Rows.Count > 0 Then
                '  lblIndicator.Text = ds.Tables(0).Rows(0).Item("IndicatorID")

                With RadHtmlChart4
                    .DataSource = ds
                    .DataBind()
                    .PlotArea.XAxis.TitleAppearance.Text = "Country"
                    .PlotArea.YAxis.TitleAppearance.Text = "Indicator Value"

                    '  loadLineChart()
                End With
            Else
                ' BindChartToEmptyString(RadHtmlChart4)
            End If
        Catch ex As Exception
            ' BindChartToEmptyString(RadHtmlChart4)
        End Try
    End Sub

    Private Function dsTrackingDataset(yYear As Long) As DataSet

        Dim qry As String = "SELECT dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.Target AS AnnualTarget, " & _
                           " SUM(dbo.tblIndicatorTracking.Achievement) AS CumulativeAchievement, dbo.luCountries.CountryName " & _
                           " FROM    dbo.tblIndicatorTracking INNER JOIN  dbo.luCountries ON dbo.tblIndicatorTracking.Country = dbo.luCountries.CountryID " & _
                            " WHERE(dbo.tblIndicatorTracking.IndicatorID = " & Val(txtFirstName.Text) & ") " & _
                            " GROUP BY dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.Target, dbo.luCountries.CountryName "
        Return db.ExecuteDataSet(qry)

    End Function

End Class