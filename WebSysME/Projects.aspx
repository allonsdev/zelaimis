<%@ Page Title="Projects" Language="vb" AutoEventWireup="false" CodeBehind="Projects.aspx.vb" Inherits="WebSysME.Projects"  MasterPageFile="~/Site.Master" MaintainScrollPositionOnPostback="true" %>
<%@ Register Src="~/Controls/ProjectsControl.ascx" TagName="ProjectsControl" TagPrefix="uc1" %>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <div>        
         <asp:LinkButton runat="server" ID="lnkBack" Text="<< Back to Projects List"></asp:LinkButton>     
    </div>
     <uc1:ProjectsControl ID="ucProjectControl" runat="server"  />
</asp:Content>
