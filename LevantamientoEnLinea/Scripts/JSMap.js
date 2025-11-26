//----------------------------------------------------------------------------
//Descripcion:  Funciones para control map, ubicar direcciones en Google Map
//Fecha Creado: 03/07/2017
//Autor:        Fernando Gonzalez H
//----------------------------------------------------------------------------

$(window).ready(function () {
    // JSON
    var data = JSON.parse('[{"latlng":"[21.865799, -102.294193]" ,"lat":"21.865799", "lng": "-102.294193", "content":"Aguascalientes !"},{"latlng":"[21.865699, -102.294193]", "lat":"21.865699", "lng": "-102.294193","content":"Hospital Hidalgo", "options": {"icon": "http://maps.google.com/mapfiles/marker_green.png"}}]');

    var $map = $('.map');
    var adress = $('#hdnAdress').val();
    var lat = document.getElementById('hdnlat').value;
    var lng = document.getElementById('hdnlng').value;
    var center = [21.865799, -102.294193];
    if (lat > 0) {
        center = [lat, lng];
        GetCoord();
    }
    else
        Map();


    function GetCoord() {
        $map.gmap3({
            center: center,
            zoom: 16,
            mapTypeId: google.maps.MapTypeId.ROADMAP,
            mapTypeControl: true,
            mapTypeControlOptions: {
                style: google.maps.MapTypeControlStyle.DROPDOWN_MENU
            },
            navigationControl: true,
            scrollwheel: true,
            streetViewControl: true
        })
            .fit()
            .marker({
                position: center,
                icon: 'http://maps.google.com/mapfiles/marker_green.png'
            })
            .circle({
                center: center,
                radius: 100,
                fillColor: "#FFAF9F",
                strokeColor: "#FF512F"
            });
    } //Fin Funcion

    function Map() {
        $map.gmap3({
            center: center,
            zoom: 16,
            mapTypeId: google.maps.MapTypeId.ROADMAP,
            mapTypeControl: true,
            mapTypeControlOptions: {
                style: google.maps.MapTypeControlStyle.DROPDOWN_MENU
            },
            navigationControl: true,
            scrollwheel: true,
            streetViewControl: true
        })
            .fit()

    } //Fin Funcion

    function GetList() {
        $map.gmap3({
            center: center,
            zoom: 17,
            mapTypeId: google.maps.MapTypeId.ROADMAP,
            mapTypeControl: true,
            mapTypeControlOptions: {
                style: google.maps.MapTypeControlStyle.DROPDOWN_MENU
            },
            navigationControl: true,
            scrollwheel: true,
            streetViewControl: true
        })
            .fit()
        //Json Loop
        $.each(data, function (key, val) {
            var current_marker = new google.maps.LatLng(val.lat, val.lng);

            // Add marker
            $map.gmap3({
                action: 'addMarker',
                latLng: center
            });
        });
    } //Fin Funcion

    function GetJson() {
        $(function () {
            $.post('/json/', {
                json: markersJSON
            }, function (data) {
                $('#map').gmap3({
                    action: 'init',
                    options: {
                        'bounds': true,
                        'zoom': 5
                    }
                }, {
                    action: 'addMarkers',
                    markers: data
                });
            }, 'json');
        });
    } //Fin Funcion

    function Geocode() {
        e.preventDefault();
        GMaps.geocode({
            address: $('#hdnAdress').val(),
            callback: function (results, status) {
                if (status == 'OK') {
                    var latlng = results[0].geometry.location;
                    map.setCenter(latlng.lat(), latlng.lng());
                    map.addMarker({
                        lat: latlng.lat(),
                        lng: latlng.lng()
                    });
                }
            }
        });
    }
});       //Fin load


      



