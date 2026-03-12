<%@ Page Title="Test5" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Test5.aspx.vb" Inherits="WebSysME.Test5" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script>
         function myMap() {
             var mapOptions = {
                 center: new google.maps.LatLng(51.5, -0.12),
                 zoom: 10,
                 mapTypeId: google.maps.MapTypeId.HYBRID
             }
             var map = new google.maps.Map(document.getElementById("map"), mapOptions);
         }
     </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://maps.googleapis.com/maps/api/js?callback=myMap"></script> 
    <div id="map" style="width:400px;height:400px"></div>

</asp:Content>
