var getUrl = window.location;
var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[0];

function Clear() {
    window.setTimeout(abrirURL, 10000); // 10 segundos
};
function abrirURL() {
    //Abrir URL que necesites
    window.location.assign(baseUrl + "/UI/Ciudadano/Login.aspx");
};

var Myflag = false;
function Confirmar(e) {
    if (Myflag == false) {
        Swal.fire({
            text: 'Se Enviará una Notificación a tu Correo',
            showCancelButton: true,
            confirmButtonText: 'Si',
            cancelButtonText: 'Cancelar',
            closeOnConfirm: true
        }).then((result) => {
            if (result.value) {
                Myflag = true;
                e.click()
                console.log("pedo");
            };
        });
        return false;
    } else {
        Myflag = false;
        return true;
    }

}

function llamaMdlPasos() {
    $(function () { $('#MdlPasos').modal('show'); });
}




$(document).ready(function () {   
    /*llamaMdlPasos();*/
    //para los otros modales
    if ($('#modalpasos').is(':visible')) {
        $('body').css('overflow', 'hidden');
    }
    $("#closed").click(function () {
        $('body').css('overflow', 'auto');
    });

    if ($('#ModalPanel').is(':visible')) {
        $('body').css('overflow', 'hidden');
        myModal.hide();
    }
    $("#btnEnviar").click(function () {
        $('body').css('overflow', 'auto');
    });

});

