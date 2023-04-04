<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ProjectView.ascx.vb" Inherits="WebSysME.ProjectView" %>
<%@ Register Src="~/Controls/Scheduler.ascx" TagName="SchedulerControl" TagPrefix="uc1" %>
<%@ Register Src="~/Controls/ProjectMeetingDetailsControl.ascx" TagName="ProjectMeetingControl" TagPrefix="uc2" %>
<%@ Register Src="~/Controls/ProcumentDetailsControl.ascx" TagName="ProcumentControl" TagPrefix="uc3" %>
<%@ Register Src="~/Controls/EvaluationDetailsControl.ascx" TagName="EvaluationControl" TagPrefix="uc4" %>
<%@ Register Src="~/Controls/TripsDetailsControl.ascx" TagName="TripDetailsControl" TagPrefix="uc5" %>
<%@ Register Src="~/Controls/ProjectGoal.ascx" TagName="ProjectGoalControl" TagPrefix="uc6" %>
<%@ Register Src="~/Controls/ProjectActivityDetailsControl.ascx" TagPrefix="uc7" TagName="ProjectActivityDetailsControl" %>
<%@ Register Src="~/Controls/ProjectObjectiveDetailsControl.ascx" TagPrefix="uc8" TagName="ucProjectObjectiveDetailsControl" %>
<%@ Register Src="~/Controls/ObjectiveOutcomesDetailsControl.ascx" TagPrefix="uc9" TagName="ucObjectiveOutcomesDetailsControl" %>
<%@ Register Src="~/Controls/ObjectiveOutputDetailsControl.ascx" TagPrefix="uc10" TagName="ucObjectiveOutputDetailsControl" %>
<%@ Register Src="~/Controls/OutputActivityDetailsControl.ascx" TagPrefix="uc11" TagName="ucOutputActivityDetailsControl" %>
<%@ Register Src="~/Controls/ProjectsControl.ascx" TagPrefix="uc12" TagName="ProjectsControl" %>
<%@ Register Src="~/Controls/ProjectGeoCoverageControl.ascx" TagPrefix="uc13" TagName="ucProjectGeoCoverageControl" %>
<%@ Register Src="~/Controls/IndicatorListingControl.ascx" TagPrefix="uc14" TagName="ucIndicatorListingControl" %>
<%@ Register Src="~/Controls/IndicatorTracking.ascx" TagPrefix="uc15" TagName="ucIndicatorTracking" %>
<%@ Register Src="~/Controls/ProjectObjectsMapping.ascx" TagPrefix="uc16" TagName="ucProjectObjectsMapping" %>
<%@ Register Src="~/Controls/ProjectDashboard.ascx" TagPrefix="uc17" TagName="ucProjectDashboard" %>
<%@ Register Src="~/Controls/IndiactorDetailsControl.ascx" TagPrefix="uc18" TagName="ucIndiactorDetailsControl" %>
<%@ Register Src="~/Controls/ProjectActivityDetailsMergedControls.ascx" TagPrefix="uc19" TagName="ucProjectActivityDetailsMergedControls" %>
<%@ Register Src="~/Controls/ProjectActiviesParticipationMatrixControl.ascx" TagPrefix="uc20" TagName="ucProjectActiviesParticipationMatrixControl" %>
<%@ Register Src="~/Controls/ProjectLibraryFilesControl.ascx" TagPrefix="uc21" TagName="ucProjectLibraryFilesControl" %>

<link href="../Styles/theLineStyleSheet.css" rel="stylesheet" />

<table style="margin-left:2%">
    <tr>
        <td colspan="2"><h4 style="font-family:sans-serif">Project View</h4></td>
        <td><asp:TextBox ID="txtProjectID" runat="server" Visible="false"></asp:TextBox></td>
    </tr>
    <tr>
        <td colspan="2"><div class="CustomHr">.</div></td>
    </tr>
    <tr>
        <td colspan="2">  
           
            <asp:Label ID="lblProject" runat="server"  Font-Size="X-Large" Font-Bold="True" BackColor="#EEEEEE" Width="2000px" Height="40px"></asp:Label><br /></td>
    </tr>
    <tr>
        <td valign="top"> 
             <telerik:RadTreeView runat="Server" ID="radProjectTree" BackColor="White" Width="240px">
                    <Nodes>
                        <telerik:RadTreeNode runat="server" Text="Project Data Portal" AllowDrag="false"
                            AllowDrop="false" Expanded="true">
                            <Nodes>
                                <telerik:RadTreeNode runat="server" Text="Project Brief" Value="ProjectBrief">
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Project Goal" AllowDrop="False" Value="Goal">
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Geographical Coverage" Value="GeoCoverage">
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Project Dashboard" Value="ProjectDashboard">
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Object Mapping" Value="ObjectMapping">
                                </telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Project Logframe" Expanded="True" AllowDrop="False" Value="2999"><Nodes>
<telerik:RadTreeNode runat="server" Text="Objectives" Value="Objectives" AllowDrop="False"></telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Outcomes" Value="Outcomes" AllowDrop="False"></telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Outputs" Value="Outputs" AllowDrop="False"></telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Activities" Value="Activities" AllowDrop="False"></telerik:RadTreeNode>
</Nodes>
</telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="M&amp;E Framework" AllowDrop="False" Value="5999" Expanded="True"><Nodes>
<telerik:RadTreeNode runat="server" Text="Indicators" Value="5999" AllowDrop="False" Expanded="True"><Nodes>
    <telerik:RadTreeNode runat="server" Text="Add New Indicator" Value="AndNewIndicator">
    </telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Indicators Inventory" Value="Inventory"></telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Indicator Tracking" Value="Tracking" AllowDrop="False"></telerik:RadTreeNode>
</Nodes>
</telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Documentation" AllowDrop="False" Value="M&amp;E Plan Documents"></telerik:RadTreeNode>
</Nodes>
</telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Project Implementation" AllowDrag="false" Expanded="true" >
                                    <Nodes>
                                        <telerik:RadTreeNode runat="server" AllowDrop="False" Text="Project Schedule" Value="Schedule">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Activities Tracking" Value="ActivitiesTracking">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Activities Participation Matrix" Value="ActivitiesParticipationMatrix">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" AllowDrop="False" Text="Project Meetings" Value="Project Meetings">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Progress reports" Value="Progress Reports">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Trip Reports" Value="Project Trips">
                                        </telerik:RadTreeNode>
                                    </Nodes>
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Contacts" Expanded="true" AllowDrag="false">
                                    <Nodes>
                                         <telerik:RadTreeNode runat="server" Text="OrganizationalContacts" Value="OrganizationalContacts">
                                         </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="IndividualContacts" Value="IndividualContacts">
                                         </telerik:RadTreeNode>
                                    </Nodes>
                                </telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Beneficiaries" Expanded="True" AllowDrag="False"><Nodes>
<telerik:RadTreeNode runat="server" Text="Institutions/Organizations" Value="Organizations" Expanded="True" AllowDrag="False"></telerik:RadTreeNode>
    <telerik:RadTreeNode runat="server" Text="TertiaryInstitutions" Value="TertiaryInstitutions">
    </telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Schools" Value="Schools" Expanded="True" AllowDrag="False"></telerik:RadTreeNode>
    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Health Centers" Value="HealthCenters">
    </telerik:RadTreeNode>
<telerik:RadTreeNode runat="server" Text="Community Level" Expanded="True" AllowDrag="False" Value="Community">
</telerik:RadTreeNode>
    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Groups" Value="Groups">
    </telerik:RadTreeNode>
    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Households" Value="HouseHolds">
    </telerik:RadTreeNode>
    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Individual" Value="Individuals">
    </telerik:RadTreeNode>
</Nodes>
</telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Library" Expanded="false" AllowDrag="false">
                                    <Nodes>
                                        <telerik:RadTreeNode runat="server" Text="All Files" Value="Library" >
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Pictures" Expanded="true" AllowDrag="false" Value="Pictures">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Audio" Expanded="true" AllowDrag="false" Value="Audio">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Video" Expanded="true" AllowDrag="false" Value="Video">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Monitoring Surveys">
                                            <Nodes>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Rapid Assessments" Value="Rapid Assessments">
                                                </telerik:RadTreeNode>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Key Informant Interviews" Value="Key Informant Interviews">
                                                </telerik:RadTreeNode>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Focus Group Discussions" Value="Focus Group Discussions">
                                                </telerik:RadTreeNode>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Case Studies" Value="Case Studies">
                                                </telerik:RadTreeNode>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Success Stories" Value="Success Stories">
                                                </telerik:RadTreeNode>
                                                <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Most Significant Change" Value="Most Significant Change">
                                                </telerik:RadTreeNode>
                                            </Nodes>
                                        </telerik:RadTreeNode>
                                    </Nodes>
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="GIS" Expanded="true" AllowDrag="false">
                                    <Nodes>
                                        <telerik:RadTreeNode runat="server" Text="Project Sites" Expanded="true" AllowDrag="false" Value="ProjectSites">
                                        </telerik:RadTreeNode>
                                        <telerik:RadTreeNode runat="server" Text="Project Areas" Expanded="true" AllowDrag="false" Value="ProjectAreas">
                                        </telerik:RadTreeNode>
                                    </Nodes>
                                </telerik:RadTreeNode>
                                <telerik:RadTreeNode runat="server" Text="Project Close Out" AllowDrag="False" Expanded="True">
                                        <Nodes>
                                            <telerik:RadTreeNode runat="server" Text="Assessments" Value="Evaluation" AllowDrag="False" Expanded="True">
                                                <Nodes>
                                                    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="MidTerm Evaluation" Value="MidTermEvaluation">
                                                    </telerik:RadTreeNode>
                                                    <telerik:RadTreeNode runat="server" AllowDrag="False" Expanded="True" Text="Final Evaluation" Value="FinalEvaluation">
                                                    </telerik:RadTreeNode>
                                                </Nodes>
                                            </telerik:RadTreeNode>
                                        </Nodes>
                                        <Nodes>
                                            <telerik:RadTreeNode runat="server" AllowDrop="False" Text="Contacts" Value="Contacts">
                                            </telerik:RadTreeNode>
                                            <telerik:RadTreeNode runat="server" AllowDrop="False" Text="Activity Assignments" Value="Assignments">
                                            </telerik:RadTreeNode>
                                        </Nodes>
                                        </telerik:RadTreeNode>
                            </Nodes>
                        </telerik:RadTreeNode>
                    </Nodes>
                </telerik:RadTreeView>



        </td>
            <td valign="top" style="margin-left:2%">
                <br /><br />
       <asp:Label ID="lblSelectedPageTitle" runat="server" Width="100%" Font-Size="Large" ForeColor="#336699"></asp:Label>      <br /><br />     
          
                        <telerik:RadGrid ID="radFileListing" runat="server" GridLines="None" Height="100%" 
                     AllowFilteringByColumn="True" CellPadding="0" Width="100%">
                    <MasterTableView AutoGenerateColumns="False" AllowPaging="True" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
                            <telerik:GridBoundColumn DataField="FileID" UniqueName="FileID" HeaderText="FileID"
                                Display="false">                            
                            </telerik:GridBoundColumn>
                             <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath" Display="false" >
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="LinkButton" Text="Edit Details" UniqueName="column"
                                CommandName="View">
                            </telerik:GridButtonColumn>                            
                            <telerik:GridBoundColumn DataField="Title" UniqueName="Title" HeaderText="Title">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="FileType" UniqueName="FileType" HeaderText="FileType">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Author" UniqueName="Author" HeaderText="Author">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="AuthorOrganization" UniqueName="AuthorOrganization" HeaderText="AuthorOrganization">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Date" UniqueName="DateUploaded" HeaderText="DateUploaded">
                            </telerik:GridBoundColumn>
                            <telerik:GridButtonColumn ButtonType="PushButton" Text="Download" UniqueName="column"
                                CommandName="Download" ButtonCssClass="btn btn-default">
                            </telerik:GridButtonColumn>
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
                    </MasterTableView>
                    <ClientSettings >
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                <telerik:RadGrid ID="radListing" runat="server" GridLines="None" Height="100%" 
                     AllowFilteringByColumn="True" CellPadding="0" Width="100%">
                    <MasterTableView AutoGenerateColumns="True" AllowPaging="True" PagerStyle-Mode="NextPrevNumericAndAdvanced">
                        <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                        <Columns>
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
                    </MasterTableView>
                    <ClientSettings >
                    </ClientSettings>
                    <FilterMenu EnableImageSprites="False">
                    </FilterMenu>
                </telerik:RadGrid>
                <table style="width:1300px"><tr><td>                    
                <uc1:SchedulerControl ID="ucSchedulerControl" runat="server"  Visible="false" />
                <uc2:ProjectMeetingControl ID="ucProjectMeetingControl" runat="server"  Visible="false"/>
                <uc3:ProcumentControl ID="ucProcumentControl" runat="server"  Visible="false"/>
                <uc4:EvaluationControl ID="ucEvaluationControl" runat="server"  Visible="false"/>
                <uc5:TripDetailsControl ID="ucTripDetailsControl" runat="server"  Visible="false"/>
                <uc6:ProjectGoalControl ID="ucProjectGoalControl"  runat="server"  Visible="false"/>
                <uc7:ProjectActivityDetailsControl runat="server" ID="ProjectActivityDetailsControl" visible="false"  />
                <uc8:ucProjectObjectiveDetailsControl runat="server" ID="ucProjectObjectiveDetailsControl" Visible="false" />
                <uc9:ucObjectiveOutcomesDetailsControl runat="server" ID="ucObjectiveOutcomesDetailsControl" Visible="false"/>
                <uc10:ucObjectiveOutputDetailsControl runat="server" ID="ucObjectiveOutputDetailsControl" Visible="false"/>
                <uc11:ucOutputActivityDetailsControl runat="server" ID="ucOutputActivityDetailsControl" Visible="false"/>
                <uc12:ProjectsControl runat="server" ID="ProjectsControl" Visible="false"/>
                    <uc13:ucProjectGeoCoverageControl runat="server" ID="ucProjectGeoCoverageControl" Visible="false"/>
                    <uc14:ucIndicatorListingControl runat="server" ID="ucIndicatorListingControl" Visible="false"/>
                    <uc15:ucIndicatorTracking runat="server" id="ucIndicatorTracking" Visible="false"   />
                    <uc16:ucProjectObjectsMapping runat="server" ID="ucProjectObjectsMapping"   Visible="false" />
                    <uc17:ucProjectDashboard runat="server" ID="ucProjectDashboard" Visible="false"/>
                    <uc18:ucIndiactorDetailsControl runat="server" ID="ucIndiactorDetailsControl" Visible="false" />
                    <uc19:ucProjectActivityDetailsMergedControls runat="server" ID="ucProjectActivityDetailsMergedControls"  Visible="false"/>
                    <uc20:ucProjectActiviesParticipationMatrixControl runat="server" ID="ucProjectActiviesParticipationMatrixControl" visible =" false"/>
                    <uc21:ucProjectLibraryFilesControl runat="server" ID="ucProjectLibraryFilesControl"  Visible="false" />
                </td></tr></table>
            </td>
        </tr>

    </table>
