$(document).ready(function () {

    var uri = '/api/auth';

    $('#loginForm').submit(function (event) {
        event.preventDefault();

        var username = $('#username').val();
        var password = $('#password').val();

        $.ajax({
            type: 'POST',
            url: uri + '/login',
            contentType: 'application/json',
            data: JSON.stringify({
                username: username,
                password: password
            }),
            success: function (response) {
                if (response.success)
                {
                    window.location.href = response.redirectUrl;
                    var token = response.token;
                    localStorage.setItem('accessToken', token);
                    localStorage.setItem('loginStatus', 'success');
                }
                else
                {
                    alert(response.message);
                }
            },
            error: function (error) {
                alert('Terjadi kesalahan: ' + error.responseText);
            }
        });
    });

    $('#registrationForm').submit(function (event) {
        event.preventDefault();

        var username = $('#newUsername').val();
        var password = $('#newPassword').val();
        var name = $('#name').val();
        var gender = $('#gender').val();
        var postData = {
            username: username,
            password: password,
            name: name,
            gender: gender
        };

        $.ajax({
            type: 'POST',
            url: uri + '/registration',
            data: JSON.stringify(postData),
            contentType: 'application/json',
            dataType: 'json',
            success: function (response) {
                alert("Registrasi Berhasil");
                $('#modalRegis').modal('hide');
            },
            error: function (error) {
                console.log(error);
                alert("Registrasi gagal : ", error)
            }
        });
    });

    $('#btnLogout').click(function () {
        $.ajax({
            type: 'POST',
            url: uri + '/logout',
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (data) {
                window.location.href = data.redirectUrl;
                localStorage.setItem('logoutStatus', 'success');
            },
            error: function (error) {
                console.error("Logout Error: ", error);
            }
        });
    });
});

function loginAlert() {
    Swal.fire({
        icon: 'success',
        title: 'Login Success!',
        text: 'You have been logged in!'
    })
}

function logoutAlert() {
    Swal.fire({
        icon: 'success',
        title: 'Logout Success!',
        text: 'You have been logged out!'
    })
}