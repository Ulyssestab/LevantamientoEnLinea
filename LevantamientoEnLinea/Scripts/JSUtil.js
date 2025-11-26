
function confirmDelete(sender, msg) {
    if ($(sender).attr("confirmed") == "true") { return true; }
   var d = bootbox.confirm({
        message: msg,//"Una vez que haya elegido la opción “Eliminar”, ya no podrá efectuar ningún cambio a su información. \n \n ¿Desea continuar?",
        buttons: {
            confirm: {
                label: 'Si',
                className: 'btn btn-success'
            },
            cancel: {
                label: 'No',
                className: 'btn btn-closed'
            }
        }
        , callback: function (confirmed) {
            if (confirmed) {
                console.log(confirmed + "..");
                $(sender).attr('confirmed', confirmed);
                sender.click();
            } else {
                console.log(confirmed + ".");
            }
        }
    });
    d.find('.modal-dialog').addClass('modal-dialog-centered');
    return false;
}

function confirm(sender, msg) {
    if ($(sender).attr("confirmed") == "true") { return true; }
   var d=  bootbox.confirm({
        message: msg, //"Una vez que haya elegido la opción “Eliminar”, ya no podrá efectuar ningún cambio a su información. \n \n ¿Desea continuar?",
        centerVertical: true,
        buttons: {
            confirm: {
                label: 'Si',
                className: 'btn btn-success'
            },
            cancel: {
                label: 'No',
                className: 'btn btn-closed'
            }
        }
        , callback: function (confirmed) {
            if (confirmed) {
                console.log(confirmed + "..");
                $(sender).attr('confirmed', confirmed);
                sender.click();
            } else {
                console.log(confirmed + ".");
            }
        }
    });
    d.find('.modal-dialog').addClass('modal-dialog-centered');
    return false;
}

function CalculaTotalCiudadanos() {

    var botton = document.getElementById("ctl00_main_btnCalcula");
    botton.click();

}




//$(document).ready(function () {
//    var d = bootbox.alert({
//        message: '"+cleanMessage+"',
//        buttons: {
//            ok: {
//                label: '<i class=\\fa fa- check\\></i> Aceptar'
//            }
//    }
//    });
//    d.find('.modal-dialog').addClass('modal-dialog-centered');
   
//});

/*$(function () { var d = bootbox.alert({ message: '"+cleanMessage+"',buttons: { ok: {label: '<i class=\\fa fa- check\\></i> Aceptar'} } }); d.find('.modal-dialog').addClass('modal-dialog-centered');});*/