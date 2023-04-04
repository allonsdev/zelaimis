
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Public Class SchoolsToProjectMapping
    Inherits System.Web.UI.Page
    
    Private dsDocuments As DataSet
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            Dim objLookup As New BusinessLogic.CommonFunctions

            With cboProjects

                .DataSource = objLookup.Lookup("tblProjects", "Project", "Name").Tables(0)
                .DataValueField = "Project"
                .DataTextField = "Name"
                .DataBind()

                .Items.Insert(0, New ListItem(String.Empty, String.Empty))
                .SelectedIndex = 0

            End With

            LoadGrid()


        End If

    End Sub


    Private Sub LoadGrid()

        Dim sql As String = "SELECT  TOP (100) PERCENT dbo.tblSchools.SchoolID AS ObjectID, dbo.tblSchools.Name AS School, " & _
                            " dbo.luCountries.CountryName AS Country, dbo.tblDistricts.Name AS District " & _
                            " FROM  dbo.tblProvinces INNER JOIN  dbo.tblDistricts ON dbo.tblProvinces.ProvinceID =" & _
                            " dbo.tblDistricts.ProvinceID INNER JOIN dbo.tblWards ON dbo.tblDistricts.DistrictID = " & _
                            " dbo.tblWards.DistrictID INNER JOIN dbo.tblSchools ON dbo.tblWards.WardID = dbo.tblSchools.WardID INNER JOIN " & _
                            " dbo.luCountries ON dbo.tblProvinces.CountryID = dbo.luCountries.CountryID " & _
                            " WHERE  dbo.luCountries.CountryID IN (SELECT [CountryId] FROM [dbo].[tblStaffMemberCountries] WHERE [UserId] = " & CookiesWrapper.thisUserID & _
                            ") ORDER BY Country, District, School "

        If sql <> "" Then

            With radObjects

                .DataSource = db.ExecuteDataSet(CommandType.Text, sql).Tables(0)
                .DataBind()

                ' ViewState("mObjects") = .DataSource

            End With

        End If

    End Sub

    Protected Sub radObjects_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radObjects.NeedDataSource
        LoadGrid()
    End Sub


    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If cboProjects.Text = "" Then
            ShowMessage("Please select the Project, it cannot be empty.", MessageTypeEnum.Error)
            Exit Sub
        End If

        If Map() Then

            ShowMessage("Schools mapped successfully to Project", MessageTypeEnum.Information)

        Else

            ShowMessage("Error saving ...", MessageTypeEnum.Error)

        End If
    End Sub

    Protected Function GetSelectedObjectIDs() As String

        Dim ObjectIDArray As New List(Of String)

        For Each gridRow As Telerik.Web.UI.GridDataItem In radObjects.SelectedItems
            ObjectIDArray.Add(gridRow.Item("ObjectID").Text.ToString())
        Next

        Return String.Join(",", ObjectIDArray.ToArray())

    End Function

    Private Function Map() As Boolean

        Dim mObject() As String = GetSelectedObjectIDs.Split(",")
        Dim qry As String = ""
        If mObject.Length > 0 Then

            For i As Long = 0 To mObject.Length - 1

                qry = "INSERT tblProjectSchools (ProjectId,SchoolId) VALUES (" & cboProjects.SelectedValue & "," & mObject(i) & " )"
                Try
                    db.ExecuteNonQuery(CommandType.Text, qry)
                Catch
                End Try
                'Dim objObjects As New BusinessLogic.ProjectObjects(CookiesWrapper.thisConnectionName, CookiesWrapper.thisUserID)

                'With objObjects

                '    .ObjectTypeID = cboProjects.SelectedValue
                '    .ObjectID = 

                '    If cboProjects.SelectedIndex > 0 Then

                '        .ProjectID = cboProjects.SelectedValue

                '    Else

                '        Return False

                '    End If

                '    If Not .Save Then

                '        log.Error("Error saving...")
                '        Return False

                '    End If

                'End With

            Next

        End If

        Return True

    End Function
End Class