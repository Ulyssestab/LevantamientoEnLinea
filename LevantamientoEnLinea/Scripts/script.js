var camposT="";
var CampoDep ="";
function ocultaMenu() {///funcion para mostrar/ocultar el menu
    var div = document.getElementById("ctl00_dMenu");
    var boton = document.getElementById("ctl00_btnOculta");
    var visible = (div.style.display != "none");

    var strTooltip1 = "Mostrar menu";
    var strTooltip2 = "Ocultar menu";


    if (visible) {
        div.style.display = "none";         
        boton.className = "botonMenuA";
    }
    else {
        div.style.display = "block";
        boton.className = "botonMenuC";
    }
}

function Cambiar(sender, e) {///funcion para desplegar el modalpopupextender
    try {
        $find('ctl00_ContentPlaceHolder1_editaCatalogo').show();
    }
    catch (e) {
    }
}

function cambiaEstatus(idPuesto,obj)
{
    if(obj.options[obj.selectedIndex].value =="2")
    {
        try {
            var lId=document.getElementById('ctl00_ContentPlaceHolder1_txtId')
            var drec=document.getElementById('ctl00_ContentPlaceHolder1_dRechazo')
            drec.style.display="block";
            lId.value=idPuesto;
            $find('ctl00_ContentPlaceHolder1_editaCatalogo').show();
        }
        catch (e) {
        }     
    }   
}
//function CambiarClick(sender, e) {
//    try {
//        var elemento = document.getElementById('ContentPlaceHolder1_Apartado_B1_btnValida');
//        elemento.click();
//    }
//    catch (e) {
//    }
//}


function generaPost() {///funcion para forzar la generacion de un un post durante la ejecucion cuando esta se solicite
    var forma = document.getElementById("aspnetForm");
    try
    {
        var endDate = document.getElementById("ctl00_ContentPlaceHolder1_txtEnddate");
        endDate.value="";
    }
    catch (e) {
    }
    forma.submit();
}

function generaPost1() {///funcion para forzar la generacion de un un post durante la ejecucion cuando esta se solicite
    var forma = document.getElementById("aspnetForm");
    forma.submit();
}

function obtenid()
{
}

//function alerta(titulo, texto) {
//var fondo = document.createElement('div');
//      fondo.style.backgroundImage = "url(../Imagenes/aviso.jpg)";
//      fondo.style.position = "absolute";
//      fondo.style.width = "100%";
//      fondo.style.height = "100%";
//      fondo.style.top = "0px";
//      fondo.style.left = "0px";
//      fondo.style.verticalAlign = "middle";
//      fondo.align = "center";

//var ventana = document.createElement('div');
//      ventana.style.width = "200px";
//      ventana.style.margin = "5px";
//      ventana.style.border = "solid 1px #999999";
//      ventana.style.backgroundColor = "#FFFFFF";

//      var barraTitulo = document.createElement('div');
//         barraTitulo.style.backgroundColor = "#e2e3e5";
//         barraTitulo.innerHTML = titulo;
//      
//      var contenido = document.createElement('div');
//         contenido.style.padding = "5px";
//         contenido.innerHTML = texto;
//      
//      var cerrar = document.createElement('div');
//         cerrar.style.padding = "5px";

//var boton = document.createElement('input');
//            boton.type = "button";
//            boton.value = "Aceptar";
//            boton.onclick = function() {
//               fondo.style.visibility = "hidden";
//            }
//ventana.appendChild (barraTitulo);
//      ventana.appendChild (contenido);
//      ventana.appendChild (cerrar);
//      
//   fondo.appendChild (ventana);
//   document.body.appendChild(fondo);

//return true;
//}         

function obtenMunicio(sender, e)///funcion para obtener los municpios en las pantallas de generacion dinamica
{
    var elemento = document.getElementById('ctl00_ContentPlaceHolder1_btnClick');
    elemento.click();  
}   

function guardaEquipo(sender,e)///funcion para sincornizar los datos que se ejecutan del lado del cliente con los del servidor en la captura de equipos
{
    var elemento = document.getElementById('ctl00_ContentPlaceHolder1_imgGuardar');
    var txtx= document.getElementById('txtidentificador');
    elemento.click();  
}

///Guarda los valores que se van a utilizar para actualizar las tablas
function gurdaValorObejto(campo,obj,tipo)
{
    var campoHidden = document.getElementById("ctl00_ContentPlaceHolder1_hiUpdate");
    
    ///Busca el nombre del hidden
    if (campoHidden != null) {
        ///Si se checó el elemento agrega el valor al final de la cadena
        if ((campoHidden.value == null)||(campoHidden.value == '')) {
            campoHidden.setAttribute('value', '');
        }
        if (campoHidden.value != null && campoHidden.value.indexOf("," + campo+"="+obj.value+ ",") < 0) {
			///para validar que no se trata del primer elemento:
            var arreglo = campoHidden.value.split(",");
            for (var i = 0, max = arreglo.length; i < max; i++) {
                if (arreglo[i] != campo+"=") {
					var ban = 1;
                }
                else {
                    ban = 1;
					if (campoHidden.getAttribute("value") != null) {///elimina elementos repetidos de la cadena
						campoHidden.setAttribute("value", campoHidden.getAttribute("value").replace(campo+"="+ ',', ''));
                    }
                }
            }
            
            if (ban == 1) {///agrega los campos a actualizar a ala cadena
				campoHidden.setAttribute("value", campoHidden.getAttribute("value") + campo+"='"+obj.value + "',");
			}
		}
	}
}   //if campoHidden

function guardaId(idEquipo)
{
    var campoHidden = document.getElementById("ctl00_ContentPlaceHolder1_hiId");
    campoHidden.setAttribute("value",idEquipo.value);
}

//limpia la variable para la validacion de los campos a actualizar
function limpiCadena()
{
    var campoHidden = document.getElementById("ctl00_ContentPlaceHolder1_hiUpdate");
    campoHidden.setAttribute("value","");
}
//calcula el total de los porcentajes asignados a las dependencias para validar que sea = 100%
function sumaTotal(objeto)
{
    var arreglo = objeto.id.split("_");
    var tVariable = document.getElementById(arreglo[0]+"_"+arreglo[1]+"_"+arreglo[2]+"_"+arreglo[3]+"_lblTexto");
    var total = document.getElementById("ctl00_ContentPlaceHolder1_txtTotal");
                                         
    t= parseInt(total.value)+parseInt(objeto.value);
    t=t-parseInt(tVariable.innerText);
    tVariable.innerText=objeto.value;
    total.value = t;
}

function asignaPorcentaje(total)
{
    var vTotal = document.getElementById("ctl00_ContentPlaceHolder1_txtTotal");
    vTotal.value=total;
}

function getFile()
{
   document.getElementById("ctl00_ContentPlaceHolder1_File1").click();
   var file = "";
   if(document.getElementById("ctl00_ContentPlaceHolder1_txtArchivo").value == "")
        file = document.getElementById("ctl00_ContentPlaceHolder1_File1").value; 
   else
        file = document.getElementById("ctl00_ContentPlaceHolder1_txtArchivo").value + "\r\n" + document.getElementById("ctl00_ContentPlaceHolder1_File1").value;
   document.getElementById("ctl00_ContentPlaceHolder1_txtArchivo").value = file ;
}


function limpiaCheck(chbCampo,elemento,elementoE) {
    var forma = document.getElementById("aspnetForm");
    for (i = 0; ele = forma.elements[i]; i++) {
        if (ele.type == "checkbox") {
            if((ele.id.indexOf(elemento)> -1)&&(chbCampo.id!=ele.id))
            {
                ele.checked = false;
            }
            if(ele.id.indexOf(elementoE)>-1)
            {
                ele.checked=false;
            }
        }
    }
}

function asignaUsuario(idUsuario)
{
    campoHidden = document.getElementById("ctl00_ContentPlaceHolder1_hiUsuario");
    campoHidden.value=idUsuario;
}

function calculaTotal(obj,campos)
{
    camposT=campos;
    total =0;
    var arreglo = campos.split("|");
    for (var i = 0, max = arreglo.length; i < max; i++) {
        var subArreglo = arreglo[i].split(":");
        if(subArreglo[2]=="CALCULO")
        {
            total=0;
            var cOper = subArreglo[3].split(",");
            for(var j = 0, max1 = cOper.length; j < max1; j++) {
                valor=document.getElementById("ctl00_ContentPlaceHolder1_txt"+cOper[j]);
                calculo=document.getElementById("ctl00_ContentPlaceHolder1_txt"+subArreglo[0]);
                if(j==0)
                {
                    calculo.value="0";
                }
                if(valor.value=="")
                {
                    valor.value="0";
                }
                if(calculo.value=="")
                {
                    calculo.value="0";
                }
                if(subArreglo[1]=="IVA")
                {
                    total = parseFloat(calculo.value) + parseFloat(valor.value);
                    total=total*0.16;
                }
                else
                {
                    total = parseFloat(calculo.value) + parseFloat(valor.value);
                }
                calculo.value= total;
            }
        }
    }
}

function guardaFactura()
{
    campos=camposT;
    if(campos!="")
    {
        arreglo = campos.split("|");
        subArreglo = arreglo[arreglo.length-1].split(":");
        id_tserv=document.getElementById("ctl00_ContentPlaceHolder1_ddlServicio").value;
        id_prov=document.getElementById("ctl00_ContentPlaceHolder1_ddlProveedor").value;
        id_folio_fact=document.getElementById("ctl00_ContentPlaceHolder1_txtFactura").value;
        id_equipo=document.getElementById("ctl00_ContentPlaceHolder1_ddlIdentificador").value;
        fecha_emision=document.getElementById("ctl00_ContentPlaceHolder1_txtFEmision").value;
        fecha_pago=document.getElementById("ctl00_ContentPlaceHolder1_txtFPago").value;
        importe_total=document.getElementById("ctl00_ContentPlaceHolder1_txt"+subArreglo[0]).value;
        anio=document.getElementById("ctl00_ContentPlaceHolder1_txtAnio").value;
        mes=document.getElementById("ctl00_ContentPlaceHolder1_ddlMes").value;
        SAIS.WebService.GuardaFactura(id_tserv, id_prov, id_folio_fact, id_equipo, fecha_emision, fecha_pago,importe_total,anio,mes,insertaDetalle,'M');
    }
}

function insertaDetalle(idFactura)
{
    camposT=campos;
    if(camposT!="")
    {
        total =0;
        var arregloDep = CampoDep.split("|");
        var arreglo = campos.split("|");
        for (j=0, maxDep=arregloDep.length; j<maxDep; j++)
        {
            arregloD=arregloDep[j].split(":");
            for (var i = 0, max = arreglo.length; i < max; i++) {
                var subArreglo = arreglo[i].split(":");
                importe =parseFloat(document.getElementById("ctl00_ContentPlaceHolder1_txt"+subArreglo[0]).value)*(arregloD[1]/100);
                id_tserv=document.getElementById("ctl00_ContentPlaceHolder1_ddlServicio").value;
                id_tserv=document.getElementById("ctl00_ContentPlaceHolder1_ddlServicio").value;
                id_prov=document.getElementById("ctl00_ContentPlaceHolder1_ddlProveedor").value;
                id_dep=arregloD[0];
                anio=document.getElementById("ctl00_ContentPlaceHolder1_txtAnio").value;
                mes=document.getElementById("ctl00_ContentPlaceHolder1_ddlMes").value;
                SAIS.WebService.GuardaDetalleFactura(idFactura,subArreglo[0],importe,id_dep,id_tserv,id_prov,anio,mes);
            }
        }
    }
}

function asignaDep(campoDep)
{
    CampoDep=campoDep;
}

function checkFolio(objeto) {
    var forma = document.getElementById("aspnetForm");
    for (i = 0; ele = forma.elements[i]; i++) {
        if (ele.type == "checkbox") {
            ele.checked = objeto.checked;
        }
    }
}

function abreHTML(URL, width, height) {
    //var X = getbrowserwidth() / 2;
    popup = window.open(URL, '_blank', ' toolbar = yes, location = yes, directories = no, status = no, menubar = yes, scrollbars = yes, resizable = yes, copyhistory = no' +
            'width=' + width + ' ' +
            'height=' + height + ' ' +
            'top=' + ((window.screenTop) - 100) + ' ' + // +(X - (height/2))) + ' ' +
            'left=' + ((window.screenLeft) + 50)//+ (X - (width+50)))
            )

    popup.focus()
    return false;
}

function invocar()
{
    onInvoke();
}

function completar()
{
    onComplete();
}