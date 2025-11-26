
    function OpenFoto(imagen) {
        var ofd = document.getElementById("fu_Archivo");
        var TF = document.getElementById("hdnFT");
        if (TF != null) {
            TF.value = imagen;
            ofd.click();
        }
    }
