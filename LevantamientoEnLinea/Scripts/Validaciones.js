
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

//Para las validaciones de correo 
/*****************************************************************************************/

function validarEmail(control) {
    var contenedor = control.id;
    var quitar = contenedor.split('_').splice(-1).join('_').toString();
    var content = contenedor.replace(quitar, "")
    var texto = $('#' + content + 'txtmail').val();
    //var textoConfirma = $('#' + content + 'txtmailConfirma').val();
    var res1 = 0;
    var res2 = 0;
  
    var regex = /^[-\w.%+]{1,64}@(?:[A-Z0-9-]{1,63}\.){1,125}[A-Z]{2,63}$/i;

    if (!regex.test(texto)) {
        document.getElementById("resultado").innerHTML = "Correo con Formato no Valido";
        res1 = 1;
    } else {
        document.getElementById("resultado").innerHTML = "";
        res1 = 2;
    }

    if (!regex.test(textoConfirma)) {
        document.getElementById("resultadoFirma").innerHTML = "Correo con Formato no Valido";
        res2 = 1;
    } else {
        document.getElementById("resultadoFirma").innerHTML = "";
        res2 = 2;
    }
    //if (res1 == 2 || res2 == 2) {
    //    if (texto != textoConfirma) {
    //        Swal.fire({
    //            text: 'Los correos capturados no coninciden!',
    //        })
    //    }
    //}
}

function verPassword(control) {
    var contenedor = control.id;
    var quitar = contenedor.split('_').splice(-1).join('_').toString();
    var content = contenedor.replace(quitar, "")
    $('#verPassword').on('mousedown', function () {
        $('#' + content + 'txtpass').attr("type", "text");
    });

    $('#verPassword').on('mouseup mouseleave', function () {
        $('#' + content + 'txtpass').attr("type", "password");
    });
}