<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="PVActivityDetailsMergedMerged.ascx.vb" Inherits="WebSysME.PVActivityDetailsMergedMerged" %>
<%@ Register Src="~/Controls/ProjectActivityDetailsControl.ascx" TagPrefix="uc1" TagName="ProjectActivityDetailsControl" %>
<%@ Register Src="~/Controls/ProjectActivityDetailsMergedControls.ascx" TagPrefix="uc1" TagName="ProjectActivityDetailsMergedControls" %>
<div>
     <uc1:ProjectActivityDetailsControl runat="server" ID="ProjectActivityDetailsControl" />
</div>
<div>
    <uc1:ProjectActivityDetailsMergedControls runat="server" ID="ProjectActivityDetailsMergedControls"  Visible="false"/>
</div>
