var uri = '/api/products';
var token = localStorage.getItem('accessToken');

$(document).ready(function () {
    var products = $('#products');

    $('#addProductForm').submit(function (event) {
        event.preventDefault();

        var productName = $('#productName').val();
        var productCategory = $('#productCategory').val();
        var productPrice = $('#productPrice').val();
        var productPhoto = $('#productPhoto')[0].files[0];
        var formData = new FormData();
        formData.append('Name', productName);
        formData.append('Category', productCategory);
        formData.append('Price', parseFloat(productPrice));
        formData.append('Photo', productPhoto);

        $.ajax({
            type: 'POST',
            url: uri + '/create',
            data: formData,
            processData: false,
            contentType: false,
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (response) {
                alert("Data berhasil ditambahkan");
                $('#modalAdd').modal('hide');
            },
            error: function (error) {
                console.log(error);
                alert("Data gagal ditambahkan : ", error)
            }
        });
    });



    $('#btn').click(function () {
        $.ajax({
            type: 'GET',
            url: uri + '/get',
            dataType: 'json',
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (data) {
                products.empty();
                $.each(data, function (index, product) {
                    var price = product.price.toLocaleString('id-ID', { style: 'currency', currency: 'IDR' });
                    var display = product.name + ' : ' + price;
                    products.append('<li>' + display + '</li>');
                    products.append('<input type="button" class="btn btn-primary btnDetail" value="Detail" data-toggle="modal" data-target="#modalDetail" data-id="' + product.id + '"/>');
                    products.append('<input type="button" class="btn btn-warning btnUpdate" value="Update" data-toggle="modal" data-target="#modalUpdate" data-id="' + product.id + '"/>');
                    products.append('<input type="button" class="btn btn-danger btnDelete" value="Delete" data-id="' + product.id + '"/>');
                });
            }
        });
    });

    $('#btnClear').click(function () {
        products.empty();
    });

    $(products).on('click', '.btnUpdate', function () {
        var dataId = $(this).data('id');

        $.ajax({
            type: 'GET',
            url: uri + '/get/' + dataId,
            dataType: 'json',
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (data) {
                console.log(data.name);
                $('#updateData').html(`
                    <form id="updateProductForm" enctype="multipart/form-data" data-id=${dataId}>
                        <div class="form-group">
                            <label for="name">Name:</label>
                            <input type="text" class="form-control" id="updateName" value="${data.name}">
                        </div>
                        <div class="form-group">
                            <label for="cat">Category:</label>
                            <input type="text" class="form-control" id="updateCategory" value="${data.category}">
                        </div>
                        <div class="form-group">
                            <label for="pwd">Price:</label>
                            <input type="number" class="form-control" id="updatePrice" value=${data.price}>
                        </div>
                        <div class="form-group">
                            <label for="photo">Photo:</label>
                            <input type="file" class="form-control" id="updatePhoto">
                        </div>
                        <button type="submit" class="btn btn-primary">Update Product</button>
                    </form>`);

                $('#updateProductForm').submit(function (event) {
                    event.preventDefault();

                    var productName = $('#updateName').val();
                    var productCategory = $('#updateCategory').val();
                    var productPrice = $('#updatePrice').val();
                    var productPhoto = $('#updatePhoto')[0].files[0];

                    var formData = new FormData();
                    formData.append('Name', productName);
                    formData.append('Category', productCategory);
                    formData.append('Price', parseFloat(productPrice));
                    formData.append('Photo', productPhoto);

                    $.ajax({
                        type: 'PUT',
                        url: uri + '/update/' + dataId,
                        data: formData,
                        processData: false,
                        contentType: false,
                        headers: { 'Authorization': 'Bearer ' + token },
                        success: function (response) {
                            alert("Data berhasil diupdate");
                            $('#modalUpdate').modal('hide');
                        },
                        error: function (error) {
                            alert("Data gagal diupdate : ", JSON.stringify(error));
                        }
                    });
                });
            },
            error: function (error) {
                console.log('Gagal udate data produk:', error);
            }
        });
    });

    $(products).on('click', '.btnDetail', function () {
        var dataId = $(this).data('id');

        $.ajax({
            type: 'GET',
            url: uri + '/get/' + dataId,
            dataType: 'json',
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (data) {
                $('#detailData').html(`
                        <p>Nama Produk: ${data.name}</p>
                        <p>Kategori: ${data.category}</p>
                        <p>Harga: ${data.price.toLocaleString('id-ID', { style: 'currency', currency: 'IDR' })}</p>`);

                var img = $('<img />', {
                    src: data.photo,
                    alt: 'Foto Produk',
                    style: 'max-width: 100%;'
                });
                $('#detailData').append(img);
            },
            error: function (error) {
                console.log('Gagal mengambil data produk:', error);
            }
        });
    });

    $(products).on('click', '.btnDelete', function () {
        var dataId = $(this).data('id');

        $.ajax({
            type: 'DELETE',
            url: uri + '/delete/' + dataId,
            dataType: 'json',
            headers: { 'Authorization': 'Bearer ' + token },
            success: function (data) {
                alert("Data berhasil dihapus");
            },
            error: function (error) {
                alert('Gagal menghapus data produk: ', error);
            }
        });
    });
});

function formatItem(item) {
    return item.name + ': IDR ' + item.price.toLocaleString('id-ID', { style: 'currency', currency: 'IDR' });
}

function getByID() {
    var id = $('#prodID').val();
    var headers = { 'Authorization': 'Bearer ' + token };

    $.ajax({
        url: uri + '/get/' + id,
        method: 'GET',
        headers: headers,
        success: function (data) {
            $('#product').text(formatItem(data));
        },
        error: function (jqXHR, textStatus, err) {
            $('#product').text('Error: ' + err);
        }
    })
}