var getUrl = window.location;
var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];

var list, spl;

Sys.Net.WebRequestManager.add_invokingRequest(onInvoke);
Sys.Net.WebRequestManager.add_completedRequest(onComplete);

function onInvoke(sender, args) {
    $('#mdlProgress').modal('show');
}

function onComplete(sender, args) {
    $('#mdlProgress').modal('hide');
}

function pageUnload() {
    Sys.Net.WebRequestManager.remove_invokingRequest(onInvoke);
    Sys.Net.WebRequestManager.remove_completedRequest(onComplete);
}

function closeModal(pnl, modal) {
    $(pnl).css({ "display": "none" }); $find(modal).hide();
}

function openModal(pnl, modal) {
    $(pnl).css({ "display": "block" }); $find(modal).show();
}

function restartModal(pnl, modal, pnl1, modal1) {
    $(pnl).css({ "display": "none" }); $find(modal).hide();
    $(pnl1).css({ "display": "block" }); $find(modal1).show();
    return false;
}

function showConfirmModal(dialogs, uniqueID, message, tipo, swidth, sheight, btname) {
    switch (tipo) {
        case "exito": tipo = "<img src='../../Utilerias/valuati/images/exito.jpg' /><br /><br />"; break
        case "alerta": tipo = "<img src='../../Utilerias/valuati/images/alerta.jpg' /><br /><br />"; break
        case "error": tipo = "<img src='../../Utilerias/valuati/images/error.jpg' /><br /><br />"; break
        case "info": tipo = "<img src='../../Utilerias/valuati/images/info.jpg' /><br /><br />"; break
        default: break
    }
    $("#" + dialogs).html("<center><br /><table style='width:100%'><tr><td style='font-size:12px;font-family:@Arial Unicode MS; font-weight:bold;' align='center'>" + tipo + message + "</td></tr></table></center>").dialog({
        open: function () { $(".ui-dialog-titlebar-close").hide(); }, title: 'Valuati (Notificacion)', modal: true, width: swidth, height: sheight,
        'buttons': [{ id: 'id' + btname, text: btname, click: function () { __doPostBack(uniqueID, ''); $(this).dialog("close"); } }, { id: 'idRegresar', text: "Regresar", click: function () { $(this).dialog("close"); } }]
    });

    $("#" + dialogs).dialog('open');
    return false;
}

function eshowConfirmModal(dialogs, uniqueID, message, tipo, swidth, sheight, btname) {
    switch (tipo) {
        case "exito": tipo = "<img src='../Utilerias/valuati/images/exito.jpg' /><br /><br />"; break
        case "alerta": tipo = "<img src='../Utilerias/valuati/images/alerta.jpg' /><br /><br />"; break
        case "error": tipo = "<img src='../Utilerias/valuati/images/error.jpg' /><br /><br />"; break
        case "info": tipo = "<img src='../Utilerias/valuati/images/info.jpg' /><br /><br />"; break
        default: break
    }
    $("#" + dialogs).html("<center><br /><table style='width:100%'><tr><td style='font-size:12px;font-family:@Arial Unicode MS; font-weight:bold;' align='center'>" + tipo + message + "</td></tr></table></center>").dialog({
        open: function () { $(".ui-dialog-titlebar-close").hide(); }, title: 'Valuati (Notificacion)', modal: true, width: swidth, height: sheight,
        'buttons': [{ id: 'id' + btname, text: btname, click: function () { __doPostBack(uniqueID, ''); $(this).dialog("close"); } }, { id: 'idRegresar', text: "Regresar", click: function () { $(this).dialog("close"); } }]
    });

    $("#" + dialogs).dialog('open');
    return false;
}

function printMap(element, top, left, pad) {
    $("." + element).hover(function () {
        $("#p" + element).show();
        $("#p" + element).fadeIn(200);
        $("#p" + element).css({
            "position": "absolute",
            "top": top + '%',
            "left": left + '%',
            "padding": pad + '%',
            "display": 'block',
            "max-width": '100%',
            "height": 'auto;'
        })
    }, function () { $("#p" + element).hide(); }
    );

    return false;
}

function iconToogle(x) {
    x.classList.toggle("change");

    if (x.classList == "center-block change")
        $("#menuToogle").css("display", "block");
    else
        $("#menuToogle").css("display", "none");
}



function myMap() {
    var mapProp = {
        center: new google.maps.LatLng(21.885365, -102.273089),
        zoom: 5
    };
    var map = new google.maps.Map(document.getElementById("googleMap"), mapProp);
}


//*********************************************************************************
function mayusculas(field) {
    //var appname = window.navigator.appName;
    //    try {
    var key = field.which || field.keyCode;

    if (key == "186") {
        return false;
    }
    if (key == "9") {
        field.focus();
        field.select();
    }
    else {
        if (key != "37" && key != "38" && key != "39" && key != "40" && key != "46" && key != "8" && key != "36" && key != "9") {
            var s = field.value
            s = s.toUpperCase();
            s = s.replace(/(Á|Ä)/gi, 'A');
            s = s.replace(/(É|Ë)/gi, 'E');
            s = s.replace(/(Í|Ï)/gi, 'I');
            s = s.replace(/(Ó|Ö)/gi, 'O');
            s = s.replace(/(Ú|Ü)/gi, 'U');
            s = s.replace(/(´´|´)/gi, '');

            field.value = s;

        }
        else {
            return false;
        }
    }
    //    }
    //    catch (ex) {
    //        var s = field.value
    //        s = s.toUpperCase();
    //        field.value = s;
    //    }
}

function SinAcentos(cadena) {
    var texto = cadena;
    var textosalida = texto.replace(/(Á|É|Í|Ó|Ú|Ä|Ë|Ï|Ö|Ü)/gi, '');
    //alert(textosalida);
    return textosalida;
}

//Valida CURP
function validarCURP(campo) {
    campo.value = campo.value.toUpperCase();
    var RegExPattern = /^([A-Z][A,E,I,O,U,X][A-Z]{2})(\d{2})((01|03|05|07|08|10|12)(0[1-9]|[12]\d|3[01])|02(0[1-9]|[12]\d)|(04|06|09|11)(0[1-9]|[12]\d|30))([M,H])(AS|BC|BS|CC|CS|CH|CL|CM|DF|DG|GT|GR|HG|JC|MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)([B,C,D,F,G,H,J,K,L,M,N,Ñ,P,Q,R,S,T,V,W,X,Y,Z]{3})([0-9,A-Z][0-9])$/;
    if ((campo.value.match(RegExPattern)) && (campo.value != '')) {
        //alert('CURP Correcta.');
    } else {
        alert('CURP Incorrecta.');
        campo.focus();
        campo.value = "";
    }
}
function soloLetras(e) {
    key = e.keyCode || e.which;
    tecla = String.fromCharCode(key).toLowerCase();
    letras = " áéíóúabcdefghijklmnñopqrstuvwxyz";
    especiales = [8, 37, 39, 46];

    tecla_especial = false
    for (var i in especiales) {
        if (key == especiales[i]) {
            tecla_especial = true;
            break;
        }
    }

    if (letras.indexOf(tecla) == -1 && !tecla_especial) {
        //return false;
        event.returnValue = false;
    }
}

//entero de 9 posiciones y 8 decimales (123456789.12345678)
function NumCheck(e, field) {
    key = e.keyCode ? e.keyCode : e.which
    // backspace
    if (key == 8) return true
    // 0-9
    if (key > 47 && key < 58) {
        if (field.value == "") return true
        regexp = /.[0-9]{8}$/
        return !(regexp.test(field.value))
    }
    // .
    if (key == 46) {
        if (field.value == "") return false
        regexp = /^[0-9]+$/
        return regexp.test(field.value)
    }
    // other key
    return false
}

function SoloNumeros(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode != 46)
        return false;

    return true;
}

function SoloDecimales(evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode == 46 && evt.srcElement.value.split('.').length > 1) {
        return false;
    }
    if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}