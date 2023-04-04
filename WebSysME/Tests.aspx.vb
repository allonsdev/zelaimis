
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Telerik.Web.UI
Public Class Tests
    Inherits System.Web.UI.Page
    Dim obj As New leeCommonsClass(CookiesWrapper.thisConnectionName)
    Dim db As Database = obj.Database
    Dim con As String = db.ConnectionString

    Private Sub Tests_Init(sender As Object, e As EventArgs) Handles Me.Init
       
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        AddColumnNames()
        addTrackingColumbs()

        ' LoadCombo(cboMonth, "luMonths", "Description", "MonthID")
        Dim strSQL As String = "SELECT Description, MonthID FROM luMonths ORDER BY MonthID"

        Dim ds As DataSet = db.ExecuteDataSet(CommandType.Text, strSQL)

        With cboMonth
            .DataSource = ds
            .DataValueField = "MonthId"
            .DataTextField = "Description"
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With


        Dim yYear As Integer = Year(Now)

        For ctr = yYear To (yYear + 5)
            cboYear.Items.Add(ctr)
        Next

        cboYear.Items.Insert(0, New ListItem(String.Empty, String.Empty))
        cboYear.SelectedIndex = 0



    End Sub


    Public Sub LoadCombo(ByVal cboCombo As DropDownList, ByVal Table As String, ByVal TextField As String, ByVal ValueField As String)

        Dim objLookup As New BusinessLogic.CommonFunctions

        With cboCombo

            .DataSource = objLookup.Lookup(Table, ValueField, TextField).Tables(0)
            .DataValueField = ValueField
            .DataTextField = TextField
            .DataBind()

            .Items.Insert(0, New ListItem(String.Empty, String.Empty))
            .SelectedIndex = 0

        End With

    End Sub
    Private Sub AddColumnNames()
        Dim qry As String = "SELECT DISTINCT TOP (100) PERCENT hierarchyOrderNumber, LabelName " & _
        " FROM  (" & DisaggregationCoreString() & ") AS AA  ORDER BY hierarchyOrderNumber DESC "

        obj.ConnectionString = con
        Dim ds As DataSet = obj.ExecuteDsQRY(qry)

        If ds.Tables(0).Rows.Count > 0 Then
            Select Case ds.Tables(0).Rows.Count
                Case 1
                    OneColumnDisaggregation(ds)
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
       "   dbo.tblIndicatorIndicatorDisaggregationLabelValues.LabelValueID WHERE(dbo.tblIndicators.IndicatorID = 41)  " & _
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




    Private Sub OneColumnDisaggregation(ByVal dsColNames As DataSet)
        Dim dt As New DataTable
        For ctr = 0 To dsColNames.Tables(0).Rows.Count - 1
            dt.Columns.Add(dsColNames.Tables(0).Rows(ctr).Item("LabelName"), Type.[GetType]("System.String"))
        Next

        dt.Columns.Add("Year", Type.[GetType]("System.String"))
        dt.Columns.Add("Month", Type.[GetType]("System.String"))
        dt.Columns.Add("Target", Type.[GetType]("System.String"))
        dt.Columns.Add("Achievement", Type.[GetType]("System.String"))
        dt.Columns.Add("Comments", Type.[GetType]("System.String"))

        Dim sql As String = "SELECT DISTINCT LabelValue, hierarchyOrderNumber FROM (" & DisaggregationCoreString() & ") AS AA " & _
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
                dtTree.Rows.Add(ctrRow, Nothing, dstt.Tables(0).Rows(ctrRow).Item("LabelValue"))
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

        dt.Columns.Add("Year", Type.[GetType]("System.String"))
        dt.Columns.Add("Month", Type.[GetType]("System.String"))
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
                    " WHERE  (LabelName = '" & dt.Columns(1).ColumnName & "')  ORDER BY hierarchyOrderNumber DESC"

                Dim dstt2 As DataSet = obj.ExecuteDsQRY(sql)

                If dstt2.Tables(0).Rows.Count > 0 Then
                    parentId = ctrTreeID
                    ctrTreeID = ctrTreeID + 1
                    For ctrRow2 = 0 To dstt2.Tables(0).Rows.Count - 1
                        child = dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue")
                        dt.Rows.Add(Nothing, dstt2.Tables(0).Rows(ctrRow2).Item("LabelValue"))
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

        dt.Columns.Add("Year", Type.[GetType]("System.String"))
        dt.Columns.Add("Month", Type.[GetType]("System.String"))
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

        dt.Columns.Add("Year", Type.[GetType]("System.String"))
        dt.Columns.Add("Month", Type.[GetType]("System.String"))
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
                                        dt.Rows.Add(Nothing, Nothing, Nothing, dx.Tables(0).Rows(ctrRow4).Item("LabelValue"))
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
        radLabelValues.DataSource = dt
        radLabelValues.DataBind()
    End Sub

    'Protected Sub radLabelValues_NeedDataSource(sender As Object, e As GridNeedDataSourceEventArgs) Handles radLabelValues.NeedDataSource

    'End Sub
End Class