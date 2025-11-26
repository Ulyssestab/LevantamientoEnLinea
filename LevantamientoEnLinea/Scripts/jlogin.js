
var Login = function () {
    var handleLogin = function () { }

    var handleForgetPassword = function () {
        $('#forget-password').click(function () {
            $('.login-form').hide();
            $('.forget-form').show();
        });

        $('#back-btn').click(function () {
            $('.login-form').show();
            $('.forget-form').hide();
        });
    }

    var handleRegister = function () {
        $('#register-btn').click(function () {
            $('.login-form').hide();
            $('.register-form').show();
        });

        $('#register-back-btn').click(function () {
            $('.login-form').show();
            $('.register-form').hide();
        });
    }

    return {
        init: function () {
            handleLogin();
            handleForgetPassword();
            handleRegister();
        }
    };
}();