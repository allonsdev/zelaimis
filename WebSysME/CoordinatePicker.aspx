<%@ Page Title="Coordinate Picker" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CoordinatePicker.aspx.vb" Inherits="WebSysME.CoordinatePicker" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   
  
<script type="text/javascript" src="http://maps.googleapis.com/maps/api/js?sensor=false"></script>
<script type="text/javascript">
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(function (p) {
            var LatLng = new google.maps.LatLng(-17.824, 31.053);
            var mapOptions = {
                center: LatLng,
                zoom: 13,
                mapTypeId: google.maps.MapTypeId.ROADMAP,
                disableDoubleClickZoom: true
            };
            var map = new google.maps.Map(document.getElementById("dvMap"), mapOptions);
            var marker = new google.maps.Marker({
                position: LatLng,
                map: map,
                title: "<div style = 'height:60px;width:200px'><b>Your location:</b><br />Latitude: " + p.coords.latitude + "<br />Longitude: " + p.coords.longitude
            });
            google.maps.event.addListener(marker, "click", function (e) {
                var infoWindow = new google.maps.InfoWindow();
                infoWindow.setContent(marker.title);
                infoWindow.open(map, marker);
            });
            marker.addListener('click', function (event) {
                document.getElementById("lat").value = event.latLng.lat();
                document.getElementById("lon").value = event.latLng.lng();
            });
            google.maps.event.addListener(map, 'dblclick', function (event) {
                var marker = new google.maps.Marker({
                    position: event.latLng,
                    map: map,
                    title: event.latLng.lat() + ', ' + event.latLng.lng(),
                    draggable: true

                });

                marker.addListener('click', function () {
                    document.getElementById("lat").value = event.latLng.lat();
                    document.getElementById("lon").value = event.latLng.lng();

                });
            });
        });
    } else {
        alert('Geo Location feature is not supported in this browser.');
    }
</script>
    <div style="text-align:center; align-content:center">
          <table style="text-align:center">
              <tr>
                  <td>
                        <div id="dvMap" style="width: 500px; height: 500px"></div>
  
            <body onload="load()" onunload="GUnload()">
                    <br /><br />
      
      
                <div id="latclicked">            
                     <input id="lat" type="text" runat="server"/>
                </div>
               <div id="longclicked"><input id="lon" type="text" runat="server"/></div>
              <div id="map" style="width: 500px; height: 300px"></div>
          </body>

                  </td>
              </tr>
          </table>
     </div>
</asp:Content>
