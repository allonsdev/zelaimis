<%@ Page Title ="WebForm" Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebSysME.WebForm1" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN"
  "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Google Maps JavaScript API Example</title>
    <script type="text/javascript" src="http://maps.googleapis.com/maps/api/js?key=AIzaSyChG4AWVaeXDwoVijnPh4GWb6Znx1sQ3zE&sensor=false"></script>
    <script type="text/javascript">
        function initMap() {
            var map = new google.maps.Map(document.getElementById('map'), {
                zoom: 7,
                center: {
                    lat: -17.8251657,
                    lng: 31.03350999999998
                }
            });
            var geocoder = new google.maps.Geocoder();

            document.getElementById('geolocate').addEventListener('click', function () {
                geocodeAddress(geocoder, map);
            });
        }

        function geocodeAddress(geocoder, resultsMap) {
            var address = document.getElementById('street').value + ' ' +
              document.getElementById('zip').value + ' ' +
              document.getElementById('city').value;

            geocoder.geocode({
                'address': address
            }, function (results, status) {
                if (status === google.maps.GeocoderStatus.OK) {
                    resultsMap.setCenter(results[0].geometry.location);

                    document.getElementById('lat').value = results[0].geometry.location.lat();
                    document.getElementById('lng').value = results[0].geometry.location.lng();

                    var marker = new google.maps.Marker({
                        map: resultsMap,
                        position: results[0].geometry.location,
                        draggable: true
                    });
                    google.maps.event.addListener(marker, 'dragend', function (evt) {
                        document.getElementById('lat').value = this.getPosition().lat();
                        document.getElementById('lng').value = this.getPosition().lng();
                    });

                    resultsMap.setZoom(17);
                    resultsMap.panTo(marker.position);
                } else {
                    alert('Geocode was not successful for the following reason: ' + status);
                }
            });
        }
        google.maps.event.addDomListener(window, 'load', initMap);
    </script>
    <style type="text/css">
        html,
        body,
        #map {
            width: 90%;
            height: 80%;
        }
    </style>
</head>
<body>
    <div>
        <input type="button" id="geolocate" value="geolocate" />
        <input id="street" value="Eastlea" />
        <input id="city" value="Harare" />
        <br />
        <input id="zip" value="" />
        <br />
        <input id="lat" />
        <input id="lng" />
    </div>

    <div id="map"></div>
</body>
</html>
