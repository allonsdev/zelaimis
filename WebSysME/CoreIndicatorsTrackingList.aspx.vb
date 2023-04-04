Public Class CoreIndicatorsTrackingList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim objTracking As New BusinessLogic.Indiactor(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

        With radIndicatorsTracking

            .DataSource = objTracking.GetCoreIndicatorTracking
            .DataBind()

        End With

        Dim sql As String = "SELECT  CT.Year, CT.Quarter, CT.Month, CT.IndicatorID, P.Name AS Project, CI.Name AS Indicator,CAST(ROUND((CT.Target),2,1) AS DECIMAL (9,2)) AS Target, CAST(ROUND((CT.Achievement),2,1) AS DECIMAL (9,2)) AS Achievement, " & _
            " CAST(ROUND(((CT.Target/CT.Achievement)*100),2,1) AS DECIMAL (9,2)) AS [%Achievement], CT.Comments FROM    dbo.tblCoreIndicatorTracking AS CT INNER JOIN " & _
            " dbo.tblProjects AS P ON CT.ProjectID = P.Project INNER JOIN  dbo.tblCoreIndicators AS CI ON CT.IndicatorID = CI.IndicatorID " & _
            " ORDER BY CT.Year DESC, CT.Quarter, CT.Month "


    End Sub

End Class