<%@ Page Title="Strategic Implementation Tracker Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"  CodeBehind="StrategicImplementationTrackerDetails.aspx.vb" Inherits="WebSysME.StrategicImplementationTrackerDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
    .CustomHr {
    display: block;
    position: relative;
    padding: 0;
    margin: 8px auto;
    height: 0;
    width: 100%;
    max-height: 0;
    font-size: 1px;
    line-height: 0;
    clear: both;
    border-top: 1px solid #aaaaaa;
    border-bottom: 1px solid #ffffff;
        top: 0px;
        left: 0px;
        border-left-style: none;
        border-left-color: inherit;
        border-left-width: medium;
        border-right-style: none;
        border-right-color: inherit;
        border-right-width: medium;
    }  
   
 </style>

<div style="padding-left:2%">
<table cellpadding="2" cellspacing="0" border="0" style="width:100%"> 
	<tr> 
		<td colspan="3" class="PageTitle"><h4>Strategic Implementation Tracker</h4></td> 
	</tr>
     <tr><td colspan="3"><div class="CustomHr">.</div></td></tr>
     <tr> 
		<td colspan="3"> 
            		<asp:Panel id="pnlError" width="95%" runat="server" EnableViewState="False"><asp:label id="lblError" Width="100%" runat="server" CssClass="Error" EnableViewState="False"></asp:label></asp:Panel> 
     </td> 
	</tr>  
      <tr><td class="auto-style1">Year</td><td colspan="2" class="auto-style1"><asp:dropdownlist id="cboYear" runat="server" CssClass="form-control" ></asp:dropdownlist> </td></tr> 

      <tr><td>Quarter</td><td colspan="2"><asp:dropdownlist id="cboQuarter" runat="server" CssClass="form-control" AutoPostBack="false" >
          <asp:ListItem>--Select--</asp:ListItem>
          <asp:ListItem>Q1</asp:ListItem>
          <asp:ListItem>Q2</asp:ListItem>
          <asp:ListItem>Q3</asp:ListItem>
          <asp:ListItem>Q4</asp:ListItem>
          </asp:dropdownlist> </td></tr> 

     <tr><td>Strategic Objective</td><td colspan="2"><asp:dropdownlist id="cboStrategicObj" runat="server" CssClass="form-control" AutoPostBack="True" ></asp:dropdownlist> </td></tr> 

	<tr>
		<td class="auto-style4" >Goal Focus Area</td> 
      	<td colspan="2" class="auto-style4" ><asp:dropdownlist id="cboGoalFocusArea" runat="server" CssClass="form-control" AutoPostBack="false"></asp:dropdownlist> </td> 
	</tr>
    <tr>
		<td >Expected Results</td> 
      	<td colspan="2"><asp:dropdownlist id="cboExpectedResults" runat="server" CssClass="form-control" AutoPostBack="False"></asp:dropdownlist> </td> 
	</tr>
	<tr>
		<td class="auto-style4" >Key Output Performance Indicator</td> 
         	<td colspan="2" class="auto-style4"><asp:dropdownlist id="cboKeyOutputPerformanceIndicator" runat="server" CssClass="form-control" AutoPostBack="false"></asp:dropdownlist> </td> 
	</tr> 
     <tr><td>&nbsp</td></tr>
    <tr><td>P<b>rogress Update:</b></td><td></td></tr>
    
			          
                <tr><td>Progress update on Actual outputs delivered</td><td><asp:TextBox id="txtProgressUpdate" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td></tr>               
                 <tr>
                    <td class="auto-style2">Comments on the Quarterly Progress</td> <td class="auto-style2"><asp:TextBox id="txtCommentsOnQuarterlyProgress" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td><td class="auto-style2"></td>
                </tr>                 
                 <tr>
                     <td>Comments on Cumulative Progress</td><td><asp:TextBox id="txtCommentsOnCummulativeProgress" runat="server" CssClass="form-control" Width="619px"></asp:TextBox> </td>
                    <td>&nbsp;</td>
                </tr>                 
                 <tr> <td class="auto-style1">Status of Actual Outputs contribution to Output Perfomance for the Year</td> <td class="auto-style1"><asp:dropdownlist id="cboStatusOfActualOutputPerfForTheYear" runat="server" CssClass="form-control" AutoPostBack="true">
                     <asp:ListItem>--Select--</asp:ListItem>
                     <asp:ListItem>Outputs need close attention</asp:ListItem>
                     <asp:ListItem>Output results are on track</asp:ListItem>
                     <asp:ListItem>Output results are behind</asp:ListItem>
                     </asp:dropdownlist></td>
                   <td >
                      
                   </td></tr>                      
		
    <tr><td>&nbsp</td></tr>
    <tr>
        <td>
        </td><td>
             <table>
                           <tr>
                                 <td><asp:button id="cmdAddNewActivity" runat="server" Text="Save" CssClass="btn btn-default" Width="130px"></asp:button>
                        </td>
                    <td>
                        &nbsp;</td>
                    <td>
                       <asp:button id="cmdCancel" runat="server" Text="Cancel/Clear" CssClass="btn btn-default" Width="130px"></asp:button>
                    </td>
                           </tr>
                       </table>
             </td>
    </tr>  
    <tr>
        <td>
            &nbsp;
        </td>
    </tr>
	<tr>
        <td>&nbsp;</td>
    </tr>
    <tr><td>&nbsp</td>

	</tr>
	<tr> <td>&nbsp;</td>
		<td colspan="2"> 
            		<asp:HiddenField ID="hfTrackerID" runat="server" />
        </td> 
	</tr> 
	<tr> 
		<td colspan="3"> 
			<asp:TextBox id="txtOutputActivityID" runat="server" Visible="false"></asp:TextBox> 
			<asp:TextBox id="txtActivityID" runat="server" Visible="false"></asp:TextBox> 
		</td> 
	</tr> 
</table>
</div> 

</asp:Content>
