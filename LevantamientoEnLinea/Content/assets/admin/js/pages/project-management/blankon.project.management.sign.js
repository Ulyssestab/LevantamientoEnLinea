var BlankonSignProjectManagement = function () {

    return {

        // =========================================================================
        // CONSTRUCTOR APP
        // =========================================================================
        init: function (p) {
            BlankonSignProjectManagement.signBackstretch(p);
        },

        // =========================================================================
        // BACKSTRETCH
        // =========================================================================
        signBackstretch: function (p) {
            // Duration is the amount of time in between slides,
            // and fade is value that determines how quickly the next image will fade in

            var list;
            switch (p) {
                default:
                    list = ['images/graf_tc1.jpg',
                        'images/graf_tc2.jpg',
                        'images/graf_tc3.jpg']

                    break;
            }

            $.backstretch(list, {duration: 5000, fade: 750});
        }

    };

}();

function GetParameterValues(param) {
    var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < url.length; i++) {
        var urlparam = url[i].split('=');
        if (urlparam[0] == param) {
            return urlparam[1];
        }
    }
}

// Call main app init
//BlankonSignProjectManagement.init();
BlankonSignProjectManagement.init(GetParameterValues('p'));
