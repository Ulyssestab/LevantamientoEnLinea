

//var getUrl = window.location;
//var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[0];




function ConsultarCURP(control) {
    var contenedor = control.id;
    var quitar = contenedor.split('_').splice(-1).join('_').toString();
    var content = contenedor.replace(quitar, "");
    var fecha = $('#' + content + 'txtFechaNac').val();
    var nombre = $('#' + content + 'txtNombre').val();
    var paterno = $('#' + content + 'txtApP').val();
    var materno = $('#' + content + 'txtApM').val();
    var sexoSelect = $('select#' + content + 'ddlSexo option:selected').val();
    var sexo;
    if (sexoSelect == 1) {
        sexo = 'H';
    } else {
        sexo = 'M';
    }
    var entidad = $('select#' + content + 'ddlEstado option:selected').val();
    //var CURP = $('#' + content + 'txtCURP').val();
    //if (CURP == "" || CURP == "XX") {
    $.ajax({
        type: 'GET',
        url: baseUrl + '/WebService.asmx/getCURP',
        data: 'nombre=' + nombre + '&Primer=' + paterno + '&Segundo=' + materno + '&FechaNac=' + fecha + '&Sexo=' + sexo + '&Entidad=' + entidad + '',
        dataType: 'text',
        success: function (data) {
            //alert(data);
            var json = $.xml2json(data);
            var obj = jQuery.parseJSON(json);
            if (data != null) {
                $('#' + content + 'txtCURP').val(obj["CURP"]);
                validarInput(obj["CURP"]);
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            console.log(textStatus)
            console.log(errorThrown)
            $('#' + content + 'txtCURP').val("XX");
        }
    });

};


function ObtenerDatosCURP() {
    var CURP = $('#ctl00_main_txtCURP').val();
    if (CURP != null) {
        $.ajax({
            type: 'POST',
            url: baseUrl + '/WebService.asmx/getInfoCURP',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ 'CURP': CURP }),
            dataType: 'json',
            success: function (data) {
                $('#ctl00_main_lblObjeto').val(data.d);
                botonValida();

                if (data.d == "Sin datos") {
                    $('#ctl00_main_lblValido').val('vacio');
                    botonValida();
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
            }
        });

    } else {
        alert("Se debe capturar la CURP");
    }
};
function validarInput(input) {
    estatusCurp = 0;
    $('ctl00_main_estatusCurpValida').val(estatusCurp);
    var curp = document.getElementById("ctl00_main_txtCURP").value.toUpperCase();
    resultado = document.getElementById("estadoCurp"),
        valido = "No válido";

    if (curpValida(curp)) {
        estatusCurp = 1;
        valido = "Válido";
        resultado.classList.add("curpOk");
        $('#ctl00_main_estatusCurpValida').val(estatusCurp);
    } else {
        resultado.classList.remove("curpOk");
        $('#ctl00_main_estatusCurpValida').val(estatusCurp);
    }

    resultado.innerText = "Formato: " + valido;
}

//PARA LOS SERVICIOS DEL CIUDADANO
//funciona con el nuevo servicio
function ConsultarCURPCiudadano() {
    var nombre = $('#txtNombre').val();
    var paterno = $('#txtApP').val();
    var materno = $('#txtApM').val();
    var fecha = $('#txtFechaNac').val();
    var sexoSelect = $('select#ddlSexo option:selected').val();
    var sexo;
    if (sexoSelect == 1) {
        sexo = 'H';
    } else {
        sexo = 'M';
    }
    var entidad = $('select#ddlEstado option:selected').val();
    var CURP = $('#txtCURP').val();
    $.ajax({
        type: 'GET',
        url: baseUrl + '/WebService.asmx/getCURP',
        dataType: 'text',
        data: 'nombre=' + nombre + '&Primer=' + paterno + '&Segundo=' + materno + '&FechaNac=' + fecha + '&Sexo=' + sexo + '&Entidad=' + entidad + '',
        success: function (data) {
            var json = $.xml2json(data);
            var obj = jQuery.parseJSON(json);
            if (data != null) {
                $('#txtCURP').val(obj["CURP"]);
                validarInputCiudadano(obj["CURP"]);
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {

        }
    });
};
//funciona con el nuevo servicio
function ObtenerDatosCURPCiudadano() {
    var CURP = $('#txtCURP').val();
    if (CURP != null) {
        $.ajax({
            type: 'POST',
            url: baseUrl + '/WebService.asmx/getInfoCURP',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ 'CURP': CURP }),
            dataType: 'json',
            //data: "CURP=" + CURP + "",
            success: function (data) {
                $('#lblObjeto').val(data.d);
                botonValidaCiudadano();

                if (data.d == "Sin datos") {
                    $('#lblValido').val('vacio');
                    botonValidaCiudadano();
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
            }
        });

    } else {
        alert("Se debe capturar la CURP");
    }

};

function botonValidaCiudadano() {
    var botton = document.getElementById("btnValidaJSCiudadano");
    botton.click();
}

function botonValida() {
    var botton = document.getElementById("ctl00_main_btnValidaJS");
    botton.click();
}

//para la validacion de la informacion si contiene un formato valido
function validarInputCiudadano() {
    estatusCurp = 0;
    $('estatusCurpValida').val(estatusCurp);
    var curp = document.getElementById("txtCURP").value.toUpperCase();
    resultado = document.getElementById("estadoCurp"),
        valido = "No válido";

    if (curpValida(curp)) {
        estatusCurp = 1;
        valido = "Válido";
        resultado.classList.add("curpOk");
        $('#estatusCurpValida').val(estatusCurp);
    } else {
        resultado.classList.remove("curpOk");
        $('#estatusCurpValida').val(estatusCurp);
    }

    resultado.innerText = "Formato: " + valido;
}
function curpValida(curp) {
    var re = /^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0\d|1[0-2])(?:[0-2]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$/,
        validado = curp.match(re);
    if (!validado)  //Coincide con el formato general?
        return false;
    //Validar que coincida el dígito verificador
    function digitoVerificador(curp17) {
        //Fuente https://consultas.curp.gob.mx/CurpSP/
        var diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ",
            lngSuma = 0.0,
            lngDigito = 0.0;
        for (var i = 0; i < 17; i++)
            lngSuma = lngSuma + diccionario.indexOf(curp17.charAt(i)) * (18 - i);
        lngDigito = 10 - lngSuma % 10;
        if (lngDigito == 10)
            return 0;
        return lngDigito;
    }
    if (validado[2] != digitoVerificador(validado[1]))
        return false;
    return true; //Validado
}
