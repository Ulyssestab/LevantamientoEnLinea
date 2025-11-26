

function ResumenPeticionChartBar(Id, control, color) {
    try {
        var getUrl = window.location;
        var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];
        $.ajax({
            type: 'POST',
            url: baseUrl + '/WebService.asmx/ResumenPeticion',
            data: "{'Id': '" + Id + "'}",
            contentType: 'application/json; utf-8',
            dataType: 'json',
            success: function (data) {
                //Tipo de Chart
                if (data.d != null) {
                    new Morris.Bar({
                        element: control,
                        data: $.parseJSON(data.d),
                        xkey: 'D_estatus_apoyo',
                        ykeys: ['Value'],
                        labels: ['Total'],
                        //                        barColors: ['#FF3300', '#FF9933', '#99CC00', '#000000'],
                        //                         barColors: function(row, series, type) {
                        //                             if (row.label == "Positivo")
                        //                                 return "#99CC00";
                        //                             else if (row.label == "En Estudio")
                        //                                 return "#FF9933";
                        //                             else if (row.label == "Negativo")
                        //                                 return "#000000";
                        //                             else
                        //                                     return "#FF3300";
                        //                                                    },
                        barColors: function (row, series, type) {
                            var r = Math.floor(Math.random() * 255);
                            var g = Math.floor(Math.random() * 255);
                            var b = Math.floor(Math.random() * 255);
                            if (type === 'bar' && color === '') {
                                var red = Math.ceil(255 * row.y / this.ymax);
                                return 'rgb(' + r + ',' + g + ',' + b + ')';
                            }
                            else if (type === 'bar' && color != '') {
                                {
                                    if (color.length > 0)
                                        return color[row.x]
                                    else
                                        return color;
                                }
                            }
                            else {
                                return '#000';
                            }
                        },
                        fillOpacity: 0.4,
                        hideHover: 'auto',
                        resize: true
                    });
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
            }

        });
    }
    catch (err) {

    }
}

function ResumenPeticionChartPie(Id, control, color) {
    try {
        var getUrl = window.location;
        var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];
        $.ajax({
            type: 'POST',
            url: baseUrl + '/WebService.asmx/ResumenPeticion',
            data: "{'Id': '" + Id + "'}",
            contentType: 'application/json; utf-8',
            dataType: 'json',
            success: function (data) {
                //Tipo de Chart
                if (data.d != null) {
                    new Morris.Donut({
                        element: control,
                        data: $.parseJSON(data.d),
                        Colors: [color],
                        formatter: function (x, data) { return data.value + ""; },
                        resize: true
                    });
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
            }

        });
    }
    catch (err) {
        document.getElementById("demo").innerHTML = err.message;
    }
}

function ResumenPeticionChartLine(Id, control, color) {
try
{
    var getUrl = window.location;
    var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];
    $.ajax({
        type: 'POST',
        url: baseUrl + '/WebService.asmx/ResumenPeticion',
        data: "{'Id': '" + Id + "'}",
        contentType: 'application/json; utf-8',
        dataType: 'json',
        success: function (data) {
            //Tipo de Chart
            if (data.d != null) {
                new Morris.Line({
                    element: control,
                    data: $.parseJSON(data.d),
                    xkey: 'D_estatus_apoyo',
                    ykeys: ['Total'],
                    labels: ['Total'],
                    resize: true
                });
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
        }

    });
}
catch (err) {
    document.getElementById("demo").innerHTML = err.message;
}
}