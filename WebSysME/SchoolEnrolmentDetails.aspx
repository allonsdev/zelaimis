<%@ Page Title="School Enrolment Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SchoolEnrolmentDetails.aspx.vb" Inherits="WebSysME.SchoolEnrolmentDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div style="padding-left:2%">
     <h4>Enrolment and Attendance</h4>
              <table cellpadding="2" cellspacing="2" border="0" style="width:80%">
       <tr>
           <td colspan="4"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
       </tr>
         <tr>         
		<td >Name of School</td> 
        	<td ><asp:textbox id="txtSchoolName" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
  
        <td >School Type</td> 
        	<td ><asp:textbox id="txtSchoolType" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
    <tr> 
		<td >Province</td> 
        	<td ><asp:textbox id="txtProvince" runat="server" CssClass="form-control" Enabled="False" Width="350px"></asp:textbox> </td> 
	   <td >District</td> 
        	<td ><asp:textbox id="txtDistrict" runat="server" CssClass="form-control" Enabled="False" Width="300px"></asp:textbox> </td> 
	</tr> 
	<tr><td><asp:textbox id="txtSchoolID" runat="server" CssClass="form-control" Visible="false" Enabled="False"></asp:textbox></td></tr>
	<tr><td><br /></td></tr>
    <tr>
        <td colspan="4"><b>ENROLMENT DETAILS</b></td>
    </tr>
    <tr><td></td>
        <td colspan="3">
            <table>
                 <tr>
             <td>Year</td><td>Term</td><td>Grade/Standard</td><td>Tot. No. of Boys</td><td>Tot. No. of Girls</td><td>Boys Drop Outs</td><td>&nbsp;</td><td>Girls Drop Outs</td><td>&nbsp;</td><td>No. Prj Boys</td><td>No. of Prj Girls</td><td></td>
         </tr>
         <tr>
             <td>
                 <asp:DropDownList ID="cboYear" runat="server" CssClass="form-control" Width="100px">
                 </asp:DropDownList>
             </td>
             <td><asp:textbox id="txtTerm" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtStream" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtTotBoys" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtTotalGirls" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtBoysDO" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtBoysDOCause" runat="server" CssClass="form-control" Width="100px" Visible="False"></asp:textbox></td>
             <td><asp:textbox id="txtGirlsDO" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtGirlsDOCause" runat="server" CssClass="form-control" Width="100px" Visible="False"></asp:textbox></td>
             <td><asp:textbox id="txtProjectBoys" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>
             <td><asp:textbox id="txtProjectGirls" runat="server" CssClass="form-control" Width="100px"></asp:textbox></td>             
             <td > 
            	 <asp:button id="cmdSave" runat="server" Text="Save" CssClass="btn btn-detault"></asp:button> </td>
             <td>
                 <asp:button id="cmdClear" runat="server" Text="Clear/Cancel" CssClass="btn btn-detault"></asp:button>
             </td>
         </tr>
            </table>
        </td>
    </tr>
           <tr><td><br /></td></tr>
         <tr><td colspan="4"><b>ENROLMENT HISTORY</b></td></tr>
         <tr><td></td><td colspan="3">
                <telerik:RadGrid ID="radEnrolment" runat="server" Height="100%" 
                    CellPadding="0" Width="100%" AutoGenerateColumns="False">
                    <MasterTableView AllowFilteringByColumn="True" AllowPaging="True" 
                       AllowMultiColumnSorting="true" AllowSorting="true" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <Columns>
                            <telerik:GridButtonColumn CommandName="Editta" FilterControlAltText="Filter Editta column" HeaderText="Click to Edit" Text="Editta" UniqueName="Editta" Display="False">
                            </telerik:GridButtonColumn>
                            <telerik:GridButtonColumn CommandName="Delete" FilterControlAltText="Filter Delete column" Text="Delete" UniqueName="Delete">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="entryNumber" Display="False" FilterControlAltText="Filter entryNumber column" HeaderText="entryNumber" UniqueName="entryNumber">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="yYear" UniqueName="yYear" HeaderText="Year" FilterControlAltText="Filter yYear column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn FilterControlAltText="Filter tTerm column" HeaderText="Term" UniqueName="tTerm" DataField="tTerm">
                                <ColumnValidationSettings>
                                    <ModelErrorMessage Text="" />
                                </ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="tStream" UniqueName="tStream" HeaderText="Stream" FilterControlAltText="Filter tStream column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>                            
                            <telerik:GridBoundColumn DataField="totBoys" UniqueName="totBoys" HeaderText="Boys Total" FilterControlAltText="Filter totBoys column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="totGirls" UniqueName="totGirls" HeaderText="Girls Total" FilterControlAltText="Filter totGirls column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="BoysDropOuts" UniqueName="BoysDropOuts" HeaderText="Boys Drop Outs" FilterControlAltText="Filter BoysDropOuts column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="GirlsDropOuts" UniqueName="GirlsDropOuts" HeaderText="Girls Drop Outs" FilterControlAltText="Filter GirlsDropOuts column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="totPrjBoys" UniqueName="totPrjBoys" HeaderText="Prj Boys" FilterControlAltText="Filter totPrjBoys column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="totPrjGirls" UniqueName="totPrjGirls" HeaderText="Prj Girls" FilterControlAltText="Filter totPrjGirls column">
<ColumnValidationSettings>
<ModelErrorMessage Text=""></ModelErrorMessage>
</ColumnValidationSettings>
                            </telerik:GridBoundColumn>
                        </Columns>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <EditFormSettings>
                            <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                            </EditColumn>
                        </EditFormSettings>
                        <PagerStyle Position="Top" AlwaysVisible="true"/>
                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
             </td></tr>
        </table></div>
</asp:Content>
