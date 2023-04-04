
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports BusinessLogic
Imports Telerik.Web.UI
Public Class IndicatorSegregatedTracking
    Inherits System.Web.UI.Page
    Protected db As Database = New DatabaseProviderFactory().Create(CookiesWrapper.thisConnectionName)
    Private objUrlEncoder As New Security.SpecialEncryptionServices.UrlServices.EncryptDecryptQueryString
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim con As String = db.ConnectionString

    Public parentValue As String = ""
    Public childValue As String = ""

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
        If Not IsPostBack Then
            If Not IsNothing(Request.QueryString("IndST")) Then
                Dim IndST As String = objUrlEncoder.Decrypt(Request.QueryString("IndST"))
                'CAST(ROUND(dbo.tblIndicatorTracking.Achievement,2,1) AS DECIMAL (9,2)) AS Achievement
                Dim qry As String = "SELECT  dbo.luIndicatorType.Description AS IndicatorType, dbo.tblIndicators.Name AS Indicator, " & _
                    " dbo.tblIndicatorTracking.Year, dbo.tblIndicatorTracking.Month, CAST(ROUND(dbo.tblIndicatorTracking.Target,2,1) AS DECIMAL (9,2)) AS Target," & _
                    " CAST(ROUND(dbo.tblIndicatorTracking.Achievement,2,1) AS DECIMAL (9,2)) AS Achievement, " & _
                    " dbo.tblOrganization.Name, dbo.tblOrganization.OrganizationID, dbo.tblIndicatorTracking.IndicatorID, dbo.tblIndicatorTracking.IndicatorTrackingID, " & _
                    "  dbo.tblIndicators.BaselineValue, dbo.tblIndicators.ProgramTargetValue FROM  dbo.tblIndicatorTracking INNER JOIN " & _
                      "       dbo.tblIndicators ON dbo.tblIndicatorTracking.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN " & _
                       "      dbo.luIndicatorType ON dbo.tblIndicators.IndicatorType = dbo.luIndicatorType.IndicatorTypeID INNER JOIN " & _
                        "     dbo.tblOrganization ON dbo.tblIndicatorTracking.OrganizationID = dbo.tblOrganization.OrganizationID " & _
              "  WHERE (dbo.tblIndicatorTracking.IndicatorTrackingID = '" & IndST & "')"

                obj.ConnectionString = con


                On Error Resume Next

                Dim ds As DataSet = obj.ExecuteDsQRY(qry)
                If ds.Tables(0).Rows.Count > 0 Then
                    With ds.Tables(0).Rows(0)
                        txtProject.Text = getProjectNameFromProjectID(objUrlEncoder.Decrypt(Request.QueryString("Prj")))
                        txtIndicator.Text = .Item("Indicator")
                        txtIndicatorType.Text = .Item("IndicatorType")
                        txtBaselineValue.Text = .Item("BaselineValue")
                        txtProgrammeTargetVal.Text = .Item("ProgramTargetValue")
                        ' txtDataCollectionFreq.Text = .Item("")
                        txtOrganization.Text = .Item("Name")
                        txtYear.Text = .Item("Year")
                        txtMonth.Text = .Item("Month")
                        'CAST(ROUND(I.Target,2,1) AS DECIMAL (9,2)) AS Target
                        'CAST(ROUND(I.Target,2,1) AS DECIMAL (9,2)) AS Target
                        txtTarget.Text = .Item("Target")
                        txtAchievement.Text = .Item("Achievement")
                        txtIndicatorId.Text = .Item("IndicatorID")

                    End With
                End If
            End If

            AddColumnNames()
            ' addTrackingColumbs()
            loadTrackingHistory()

        End If
    End Sub
    Private Function getProjectNameFromProjectID(ByVal projectId As Long) As String
        Dim qry As String = "SELECT   Name  FROM   dbo.tblProjects  WHERE  (Project = " & projectId & ")"

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)
        If Not IsNothing(ds) Then
            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item("Name")
            Else
                Return ""
            End If
        Else
            Return ""
        End If

    End Function

    Private Sub AddColumnNames()
        Dim qry As String = "SELECT DISTINCT TOP (100) PERCENT hierarchyOrderNumber, LabelName " & _
        " FROM  (" & DisaggregationCoreString() & ") AS AA  ORDER BY hierarchyOrderNumber DESC "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Select Case ds.Tables(0).Rows.Count
                Case 1
                    ' OneColumnDisaggregation(ds)
                    myTestForOneColumn(ds)
                Case 2
                    TwoColumnDisaggregation(ds)
                Case 3
                    ThreeColumnDisaggregation(ds)
                Case 4
                    FourColumnDisaggregation(ds)
                Case 5
                Case 6
                Case Else

            End Select



            'Dim dt As New DataTable
            'For ctr = 0 To ds.Tables(0).Rows.Count - 1
            '    dt.Columns.Add(ds.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
            'Next

            'Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            '    " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')"

            'obj.ConnectionString = con

            'Dim dstt As DataSet = obj.ExecuteDsQRY(sql)

            'If dstt.Tables(0).Rows.Count > 0 Then

            '    For ctrRow = 0 To 10
            '        For ctrCol = 0 To ds.Tables(0).Rows.Count
            '            Dim stt As String = dstt.Tables(0).Rows(0).Item("LabelValue")
            '            sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            '                           " WHERE  (LabelName = '" & dt.Columns(ctrCol).ColumnName & "')"
            '            Dim dx As DataSet = obj.ExecuteDsQRY(sql)

            '            If dx.Tables(0).Rows.Count > 0 Then
            '                stt = stt & "," & dx.Tables(0).Rows(0).Item("LabelValue")
            '            End If

            '            dt.Rows.Add(stt)
            '        Next
            '    Next
            'End If

            'radLabelValues.DataSource = dt
            'radLabelValues.DataBind()

            'Dim dst As DataSet = New DataSet
            'dst.Tables.Add(dt)

            'Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            '    " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')"

            'Dim dstt As DataSet = obj.ExecuteDsQRY(sql)
            'If dstt.Tables(0).Rows.Count > 0 Then
            '    ' Dim dtt As DataTable = New DataTable

            '    Dim stt As String = dstt.Tables(0).Rows(0).Item("LabelValue")
            '    For ctr = 1 To dstt.Tables(0).Rows.Count
            '        sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            '              " WHERE  (LabelName = '" & dt.Columns(ctr + 1).ColumnName & "')"

            '        For ctrRow = 1 To dstt.Tables(0).Rows.Count
            '            stt = stt & "," & dstt.Tables(0).Rows(ctrRow).Item("LabelValue")
            '        Next
            '        dt.Rows.Add(stt)
            '    Next
            'End If
        Else

        End If

    End Sub
    Private Function DisaggregationCoreString() As String

        Dim qry As String = "SELECT        TOP (100) PERCENT dbo.luIndicatorDisaggregationLabels.Description AS LabelName,  " & _
       " dbo.luIndicatorDisaggregationLabelValues.Description AS LabelValue,  " & _
          "  dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, dbo.tblIndicators.IndicatorID, " & _
          "  dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
          "  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID " & _
   " FROM            dbo.luIndicatorDisaggregationLabelValues INNER JOIN " & _
   " dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID =  " & _
   " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
    " dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN  " & _
   " dbo.tblIndicators ON dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorID = dbo.tblIndicators.IndicatorID INNER JOIN  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabelValues ON dbo.tblIndicators.IndicatorID =  " & _
   " dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorID AND  " & _
        "    dbo.tblIndicatorIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID = " & _
        "    dbo.tblIndicatorIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID And  " & _
       "     dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID = " & _
       "   dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID WHERE(dbo.tblIndicators.IndicatorID = " & txtIndicatorId.Text & ")  " & _
        "  ORDER BY dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber DESC"

        Return qry

    End Function
    Private Sub addRowData(ByVal ds As DataSet)
        Dim dt As DataTable = New DataTable
        dt.Rows.Add(2, 3, 4, 1, "gghbb")
    End Sub
    Private Sub addTrackingColumbs()
        'Dim templateColumn As New GridTemplateColumn()
        'templateColumn.HeaderText = "Achievements"
        'templateColumn.UniqueName = "Achievements"
        'templateColumn.DataField = "Achievements"
        'templateColumn.ItemTemplate = New MyTemplate(templateColumnName)
        'radLabelValues.MasterTableView.Columns.Add(templateColumn)


        Dim bfield As New GridTemplateColumn
        'Dim txtBox As New TextBox
        bfield.HeaderText = "Achievements"
        'bfield.ItemTemplate = txtBox
        ' radLabelValues.Columns.Add(bfield)
        '  radLabelValues.MasterTableView.Columns.Add(bfield)
        '{
        '       //Declare the bound field and allocate memory for the bound field.
        '       TemplateField bfield = new TemplateField();

        '       //Initalize the DataField value.
        '       bfield.HeaderTemplate = new GridViewTemplate(ListItemType.Header, col.ColumnName);

        '       //Initialize the HeaderText field value.
        '       bfield.ItemTemplate = new GridViewTemplate(ListItemType.Item, GridViewTemplate.ItemType.Textbox, col.ColumnName);

        '       //Add the newly created bound field to the GridView.
        '       grdProductFields.Columns.Add(bfield);
        '   }



        'templateColumn.HeaderText = templateColumnName
        'Dim boundColumn1 As New GridBoundColumn()
        'boundColumn1.DataField = "ContactName"
        'boundColumn1.UniqueName = "ConactName"
        'boundColumn1.HeaderText = "Bound Column"
        'Grid.MasterTableView.Columns.Add(templateColumn)



        '      private void CreateTemplateColumn(RadGrid Grid, string datafield, string headertext, int index)
        '    {
        '        GridTemplateColumn tmpColumn = new GridTemplateColumn();
        Dim tmpColumn As New GridTemplateColumn
        '        Grid.MasterTableView.Columns.AddAt(index, tmpColumn); //Add column before setting properties
        '  radLabelValues.MasterTableView.Columns.Add(tmpColumn)

        tmpColumn.HeaderText = "My Test"
        tmpColumn.UniqueName = "datafield"
        tmpColumn.DataField = "datafield"
        '  tmpColumn.ItemTemplate = Flags()
        '    }

    End Sub
    'Public Function Flags() As ITemplate
    '    Dim txtBox As New TextBox

    'End Function
    '{
    '    protected Image imgFlag;

    '    public void InstantiateIn(System.Web.UI.Control container)
    '    {
    '        imgFlag = new Image();
    '        imgFlag.ID = "imgFlag";
    '        imgFlag.ImageUrl = "~/images/document.gif";
    '        imgFlag.DataBinding += new EventHandler(imgFlag_DataBinding);
    '        container.Controls.Add(imgFlag);
    '    }
    '}





    '<telerik:GridTemplateColumn UniqueName="ADDCombo">
    '    <ItemTemplate>

    '    </ItemTemplate>
    '   </telerik:GridTemplateColumn>




    '    If (e.Item Is GridDataItem) Then
    '{
    '    GridDataItem item = e.Item as GridDataItem;

    '    //get data key
    '    string strID = item.GetDataKeyValue("ID").ToString();


    '    RadComboBox RadComboBox2 = new RadComboBox();
    '    // bind your combo here
    '    item["ADDCombo"].Controls.Add(RadComboBox2);
    '}



    '     protected void btnAddRecord_grdFlex_performInsert(object sender, EventArgs e)
    '{
    '    RadButton butt = sender as RadButton;

    '    foreach (GridDataItem dataItem in grdFlex.MasterTableView.Items)
    '    {

    '        RadTextBox textBox1 = (RadTextBox)(dataItem["Company"].FindControl("txtSubcomName"));
    '        RadTextBox textBox2 = (RadTextBox)(dataItem["FlexAcctCode"].FindControl("txtFlex"));
    '        RadComboBox ab= (RadComboBox)(dataItem["Company"].FindControl("cboCompany"));
    '        RadComboBox cd= (RadComboBox)(dataItem["FlexAcctCode"].FindControl("cboFlexAcctCode"));


    '    If (!String.IsNullOrEmpty(textBox1.Text)) Then
    '        {
    '            ab.Items.Insert(1, new RadComboBoxItem(textBox1.Text));
    '            ab.SelectedIndex = 0;
    '            textBox1.Text = String.Empty;
    '        }

    '        If (!String.IsNullOrEmpty(textBox2.Text)) Then
    '        {
    '            cd.Items.Insert(1, new RadComboBoxItem(textBox2.Text));
    '            cd.SelectedIndex = 0;
    '            textBox2.Text = String.Empty;
    '        }
    '    }
    '}



    '{
    '       //Declare the bound field and allocate memory for the bound field.
    '       TemplateField bfield = new TemplateField();

    '       //Initalize the DataField value.
    '       bfield.HeaderTemplate = new GridViewTemplate(ListItemType.Header, col.ColumnName);

    '       //Initialize the HeaderText field value.
    '       bfield.ItemTemplate = new GridViewTemplate(ListItemType.Item, GridViewTemplate.ItemType.Textbox, col.ColumnName);

    '       //Add the newly created bound field to the GridView.
    '       grdProductFields.Columns.Add(bfield);
    '   }

    Public Function target() As Long
        '  Dim sql As String = "SELECT        intTarget, achievement, comments FROM dbo.tbl_indicatorTrackingLabelSegregatedMonthly " & _
        '                  "WHERE        (indicatorTrackingId = 1) AND (labelId = 1) AND (parentId = 1) "


        '  sql = "SELECT IndicatorDisaggregationLabelID FROM "
        '  Dim qry As String = "SELECT        TOP (100) PERCENT dbo.luIndicatorDisaggregationLabels.Description AS LabelName,  " & _
        '" dbo.luIndicatorDisaggregationLabelValues.Description AS LabelValue,  " & _
        '   "  dbo.tblIndicatorIndicatorDisaggregationLabels.hierarchyOrderNumber, dbo.tblIndicators.IndicatorID, " & _
        '   "  dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID, " & _
        '   "  dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelValueID "

        '  Dim sql As String = "SELECT DISTINCT IndicatorDisaggregationLabelValueID FROM (" & DisaggregationCoreString() & ") AS AA " & _
        '     " WHERE  (LabelValue = '" & "Gokwe North" & "')  ORDER BY hierarchyOrderNumber DESC"




    End Function


    Private Sub OneColumnDisaggregation(ByVal dsColNames As DataSet)

        Dim masterIds As New DataTable

        masterIds.Columns.Add("ChildName", Type.[GetType]("System.String"))
        masterIds.Columns.Add("ChildId", Type.[GetType]("System.String"))
        masterIds.Columns.Add("ParentName", Type.[GetType]("System.String"))
        masterIds.Columns.Add("ParentId", Type.[GetType]("System.String"))
       

        Dim dt As New DataTable
        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber, IndicatorDisaggregationLabelValueID FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)
        Dim dtTree As New DataTable
        dtTree.Columns.Add("Ctr", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("ParentId", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("LabelValue", Type.[GetType]("System.String"))


        If dstt.Tables(0).Rows.Count > 0 Then
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
                '  dtTree.Rows.Add(ctrRow, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"), dstt.Tables(0).Rows(ctrRow).Item("IndicatorDisaggregationLabelValueID"))
                masterIds.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"), dstt.Tables(0).Rows(ctrRow).Item("IndicatorDisaggregationLabelValueID"), Nothing, Nothing)
                '  dtTree.Rows.Add(ctrTreeID, parentId, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
            Next
        End If

        bindDataToGrid(dt)

        With tvwReportsCategories

            .DataFieldID = "Ctr"
            .DataFieldParentID = "ParentId"
            .DataTextField = "LabelValue"
            .DataValueField = "IndicatorDisaggregationLabelValueID"
            .DataSource = masterIds
            .DataBind()
            .ExpandAllNodes()

        End With


        ' masterIds.Select("ChildName =")

    End Sub


    Private Sub TwoColumnDisaggregation(ByVal dsColNames As DataSet)

        Dim dt As New DataTable
        Dim dtTree As New DataTable
        Dim parentId As Integer
        Dim child As String = ""

        dtTree.Columns.Add("Ctr", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("ParentId", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("LabelValue", Type.[GetType]("System.String"))

        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)
        Dim ctrx As Integer = 24
        If dstt.Tables(0).Rows.Count > 0 Then
            Dim ctrTreeID As Integer = 0
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
                child = dstt.Tables(0).Rows(ctrRow).Item("LabelValue")

                dtTree.Rows.Add(ctrTreeID, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)
                ctrx = ctrx + 7
                If dstt2.Tables(0).Rows.Count > 0 Then
                    parentId = ctrTreeID
                    ctrTreeID = ctrTreeID + 1
                    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                        child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"), ctrx + 7, ctrRow + 13, "Test Comments" & ctrx - 9)
                        'dt.Rows.Add(Nothing, Nothing, Nothing, dx.Tables(0).Rows(ctrRow4).Item("LabelValue"), 4, 7, "Test Comments")
                        dtTree.Rows.Add(ctrTreeID, parentId, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
                        ctrTreeID = ctrTreeID + 1
                    Next
                End If
            Next

        End If

        bindDataToGrid(dt)


        With tvwReportsCategories

            .DataFieldID = "Ctr"
            .DataFieldParentID = "ParentId"
            .DataTextField = "LabelValue"
            .DataValueField = "LabelValue"
            .DataSource = dtTree
            .DataBind()
            .ExpandAllNodes()

        End With


    End Sub

    Private Sub ThreeColumnDisaggregation(ByVal dsColNames As DataSet)

        Dim dt As New DataTable
        Dim dtTreeView As New DataTable
        Dim dtTree As New DataTable
        Dim parentId As Integer
        Dim child As String = ""

        dtTree.Columns.Add("Ctr", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("ParentId", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("LabelValue", Type.[GetType]("System.String"))

        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)

        If dstt.Tables(0).Rows.Count > 0 Then
            Dim ctrTreeID As Integer = 0
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                child = dstt.Tables(0).Rows(ctrRow).Item("LabelValue")

                dtTree.Rows.Add(ctrTreeID, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC "

                Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)

                If dstt2.Tables(0).Rows.Count > 0 Then
                    parentId = ctrTreeID
                    ctrTreeID = ctrTreeID + 1
                    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))

                        child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                        dtTree.Rows.Add(ctrTreeID, parentId, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
                        ' ctrTreeID = ctrTreeID + 1

                        sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                                    " WHERE  (LabelName = '" & dt.Columns(2).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                        Dim dstt3 As DataSet = obj.ExecuteDsQRY(sql)

                        If dstt3.Tables(0).Rows.Count > 0 Then
                            parentId = ctrTreeID
                            ctrTreeID = ctrTreeID + 1
                            For ctrRow3 = 0 To dstt3.Tables(0).Rows.Count - 1
                                dt.Rows.Add(Nothing, Nothing, dstt3.Tables(0).Rows(ctrRow3).Item("LabelValue"))
                                child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                                dtTree.Rows.Add(ctrTreeID, parentId, dstt3.Tables(0).Rows(ctrRow3).Item("LabelValue"))

                                ctrTreeID = ctrTreeID + 1

                            Next
                        End If
                    Next
                End If
            Next
        End If

        bindDataToGrid(dt)

        With tvwReportsCategories

            .DataFieldID = "Ctr"
            .DataFieldParentID = "ParentId"
            .DataTextField = "LabelValue"
            .DataValueField = "LabelValue"
            .DataSource = dtTree
            .DataBind()
            .ExpandAllNodes()

        End With


    End Sub

    Private Sub FourColumnDisaggregation(ByVal dsColNames As DataSet)
        Dim dt As New DataTable
        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)

        If dstt.Tables(0).Rows.Count > 0 Then
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
                sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)

                If dstt2.Tables(0).Rows.Count > 0 Then
                    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
                        sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                                    " WHERE  (LabelName = '" & dt.Columns(2).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                        Dim dstt3 As DataSet = obj.ExecuteDsQRY(sql)

                        If dstt3.Tables(0).Rows.Count > 0 Then
                            For ctrRow3 = 0 To dstt3.Tables(0).Rows.Count - 1
                                dt.Rows.Add(Nothing, Nothing, dstt3.Tables(0).Rows(ctrRow3).Item("LabelValue"))
                                sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                                  " WHERE  (LabelName = '" & dt.Columns(3).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                                Dim dx As DataSet = obj.ExecuteDsQRY(sql)

                                If dx.Tables(0).Rows.Count > 0 Then
                                    For ctrRow4 = 0 To dx.Tables(0).Rows.Count - 1
                                        dt.Rows.Add(Nothing, Nothing, Nothing, dx.Tables(0).Rows(ctrRow4).Item("LabelValue"), 4, 7, "Test Comments")
                                    Next
                                End If

                            Next
                        End If
                    Next
                End If
            Next
        End If

        bindDataToGrid(dt)





    End Sub

    Private Sub FiveColumnDisaggregation()

    End Sub

    Private Sub bindDataToGrid(ByVal dt As DataTable)
        radTrackingX.DataSource = dt
        radTrackingX.DataBind()
    End Sub


    Protected Sub tvwReportsCategories_NodeClick(sender As Object, e As RadTreeNodeEventArgs) Handles tvwReportsCategories.NodeClick

        On Error Resume Next
        lblSelected.Text = ""

        parentValue = e.Node.ParentNode.Value
        childValue = e.Node.Value

        lblSelected.Text = parentValue & ": " & childValue

        txtParentValue.Text = parentValue
        txtChildValue.Text = childValue

        txtSegregatedTarget.Text = ""
        txtSegregatedAchievement.Text = ""
        txtComments.Text = ""

        Dim qry As String = ""


        If txtParentValue.Text = "" Then
            If txtChildValue.Text <> "" Then
                ' txtParentValue.Text = txtChildValue.Text
                qry = "SELECT [target], [achievement], comments FROM tblIndicatorSegregatedTracking " & _
                      " WHERE segregatedIndicatorTrackingId = " & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & _
                      " AND parentLabel = '" & childValue & "' AND  childLabel = '" & parentValue & "' "
            End If
        Else
            qry = "SELECT [target], [achievement], comments FROM tblIndicatorSegregatedTracking " & _
                       " WHERE segregatedIndicatorTrackingId = " & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & _
                       " AND parentLabel = '" & parentValue & "' AND  childLabel = '" & childValue & "' "
        End If


        obj.ConnectionString = con


        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            txtSegregatedTarget.Text = ds.Tables(0).Rows(0).Item("target")
            txtSegregatedAchievement.Text = ds.Tables(0).Rows(0).Item("achievement")
            txtComments.Text = ds.Tables(0).Rows(0).Item("comments")
        End If
        

        'Else
        '    qry = "SELECT [target], [achievement], comments FROM tblIndicatorSegregatedTracking " & _
        '                   " WHERE segregatedIndicatorTrackingId = " & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & _
        '                   " AND parentLabel = '" & parentValue & "' AND  childLabel = '" & childValue & "' "
        'End If


    End Sub


    '    CREATE TABLE tbl_indicatorTrackingLabelSegregatedMonthly
    '(
    '	entryId INT IDENTITY (1,1) NOT NULL,
    '	indicatorTrackingId INT NOT NULL,
    '	labelId INT NOT NULL,
    '	parentId INT null,
    '	intTarget numeric,
    '	achievement numeric,
    '	comments varchar(250)
    ') 

    Protected Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click


        If txtParentValue.Text = "" And txtChildValue.Text = "" Then
            ShowMessage("Select the node for which you would like to add/edit disaggregated tracking record.", MessageTypeEnum.Error)
            Exit Sub
        End If

        If txtSegregatedTarget.Text = "" Then
            ShowMessage("Invalid disaggregated target value.", MessageTypeEnum.Error)
            Exit Sub
        End If



        If txtParentValue.Text = "" And txtChildValue.Text <> "" Then
            txtParentValue.Text = txtChildValue.Text
            txtChildValue.Text = ""
        End If

        Dim qry As String = "DELETE FROM tblIndicatorSegregatedTracking WHERE segregatedIndicatorTrackingId =" & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & _
            "AND parentLabel ='" & txtParentValue.Text & "' AND childLabel ='" & txtChildValue.Text & "'"

        obj.ConnectionString = con
        obj.ExecuteNonQRY(qry)

        qry = "INSERT tblIndicatorSegregatedTracking (segregatedIndicatorTrackingId, parentLabel, childLabel," & _
            " [target], [achievement], comments) " & _
            " VALUES(" & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & ", '" & txtParentValue.Text & "' ,'" & txtChildValue.Text & "'," & Val(txtSegregatedTarget.Text) & "," & Val(txtSegregatedAchievement.Text) & ",'" & txtComments.Text & "') "

        If obj.ExecuteNonQRY(qry) = 1 Then
            ShowMessage("Indicator segregated tracking saved successfully...", MessageTypeEnum.Information)

            loadTrackingHistory()

        End If

    End Sub

    Private Sub loadTrackingHistory()

        Dim qry As String = ""

        If txtChildValue.Text = "" Then
            qry = "SELECT  dbo.tblIndicatorSegregatedTracking.parentLabel AS [First Category], dbo.tblIndicatorSegregatedTracking.childLabel AS [Second Category], " & _
                  " dbo.tblIndicatorSegregatedTracking.target AS Target, dbo.tblIndicatorSegregatedTracking.achievement AS Achievement, " & _
                  " dbo.tblIndicatorSegregatedTracking.comments AS Comments  FROM            dbo.tblIndicatorSegregatedTracking INNER JOIN " & _
                  " dbo.luIndicatorDisaggregationLabelValues ON dbo.tblIndicatorSegregatedTracking.parentLabel = dbo.luIndicatorDisaggregationLabelValues.Description " & _
                  " INNER JOIN  dbo.luIndicatorDisaggregationLabels ON dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
                  " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID  WHERE(dbo.tblIndicatorSegregatedTracking.segregatedIndicatorTrackingId = " & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & ")"

        Else
                qry = "SELECT  dbo.tblIndicatorSegregatedTracking.parentLabel AS [First Category], dbo.tblIndicatorSegregatedTracking.childLabel " & _
                                      " AS [Second Category], dbo.tblIndicatorSegregatedTracking.target AS Target, dbo.tblIndicatorSegregatedTracking.achievement AS " & _
                                      " Achievement, dbo.tblIndicatorSegregatedTracking.comments AS Comments FROM   dbo.tblIndicatorSegregatedTracking  INNER JOIN " & _
                                     " dbo.luIndicatorDisaggregationLabelValues ON dbo.tblIndicatorSegregatedTracking.parentLabel =" & _
                                     " dbo.luIndicatorDisaggregationLabelValues.Description INNER JOIN dbo.luIndicatorDisaggregationLabelValues AS " & _
                                     " luIndicatorDisaggregationLabelValues_1 ON dbo.tblIndicatorSegregatedTracking.childLabel = " & _
                                     " luIndicatorDisaggregationLabelValues_1.Description INNER JOIN dbo.luIndicatorDisaggregationLabels ON " & _
                                     " dbo.luIndicatorDisaggregationLabelValues.IndicatorDisaggregationLabelID = " & _
                                     " dbo.luIndicatorDisaggregationLabels.IndicatorDisaggregationLabelID INNER JOIN " & _
                                    " dbo.luIndicatorDisaggregationLabels AS luIndicatorDisaggregationLabels_1 ON " & _
                                     " luIndicatorDisaggregationLabelValues_1.IndicatorDisaggregationLabelID = luIndicatorDisaggregationLabels_1.IndicatorDisaggregationLabelID " & _
                                     " WHERE (dbo.tblIndicatorSegregatedTracking.segregatedIndicatorTrackingId = " & objUrlEncoder.Decrypt(Request.QueryString("IndST")) & ") "

        End If
       
        '(dbo.tblIndicatorSegregatedTracking.entryId = 1)

        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            radTrackin.DataSource = ds
            radTrackin.DataBind()
        End If

    End Sub

    Private Sub myTestForOneColumn(dsColNames As DataSet)

        Dim dt As New DataTable
        Dim dtTree As New DataTable
        Dim parentId As Integer
        Dim child As String = ""

        dtTree.Columns.Add("Ctr", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("ParentId", Type.[GetType]("System.Int32"))
        dtTree.Columns.Add("LabelValue", Type.[GetType]("System.String"))

        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
            " WHERE  (LabelName = '" & dt.Columns(0).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

        obj.ConnectionString = con

        Dim dstt As DataSet = obj.ExecuteDsQRY(sql)
        Dim ctrx As Integer = 24
        If dstt.Tables(0).Rows.Count > 0 Then
            Dim ctrTreeID As Integer = 0
            For ctrRow = 0 To dstt.Tables(0).Rows.Count - 1
                dt.Rows.Add(dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
                child = dstt.Tables(0).Rows(ctrRow).Item("LabelValue")

                '  dtTree.Rows.Add(ctrTreeID, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                dtTree.Rows.Add(ctrTreeID, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))

                'sql = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
                '    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                'Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)
                'ctrx = ctrx + 7
                'If dstt2.Tables(0).Rows.Count > 0 Then
                '    parentId = ctrTreeID
                '    ctrTreeID = ctrTreeID + 1
                '    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                '        child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                '        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"), ctrx + 7, ctrRow + 13, "Test Comments" & ctrx - 9)
                '        'dt.Rows.Add(Nothing, Nothing, Nothing, dx.Tables(0).Rows(ctrRow4).Item("LabelValue"), 4, 7, "Test Comments")
                '        dtTree.Rows.Add(ctrTreeID, parentId, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
                '        ctrTreeID = ctrTreeID + 1
                '    Next
                'End If
                ctrTreeID = ctrTreeID + 1
            Next

        End If

        bindDataToGrid(dt)


        With tvwReportsCategories

            .DataFieldID = "Ctr"
            .DataFieldParentID = "ParentId"
            .DataTextField = "LabelValue"
            .DataValueField = "LabelValue"
            .DataSource = dtTree
            .DataBind()
            .ExpandAllNodes()

        End With


    End Sub

End Class