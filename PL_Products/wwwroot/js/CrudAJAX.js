
//Invoca mi metodo cuando mi DOM termino de cargar.
$(document).ready(function () { //click

    //Aqui mando a llamar a mi funcion
    GetAll();
});

function SaveProduct() {
    ProductID = $("#ProductID").val(); 

    console.log("Entro al SaveProduct");
    console.log(ProductID)
    if (ProductID < 1) {
        AddProduct();
    } else {
        UpdateProduct();
    }
}

function SelectProduct(ProductID) {
    //ProductID = $("#ProductID").val();

    console.log("Entro al SelectProduct");
    console.log(ProductID)
    if (ProductID > 0) {
        GetById(ProductID);
    } else {
    }
}

//Petición GetAll
function GetAll() {
    console.log('Hola desde JS File');

    $.ajaxSetup({
        beforeSend: () => {
            $('#tablaProducts').hide();
            $("#loading").show();
        },
        complete: () => {
            $("#loading").hide();
            $('#tablaProducts').show();
        }
    });

    $.ajax({
        type: 'GET',
        url: 'https://localhost:7137/api/Products/GetAll',
        //contentType: 'application/json;',
        dataType: 'json',
        success: function (result) { //200 OK 
            console.log('Entro al success');
            $('#tablaProducts tbody').empty();
            console.log(result);
            console.log('objects' + result.objects);

            $.each(result.objects, function (i, products) {

                var Filasdinamicas =
                    "<tr>" +
                    "<td>" + "<button class='btn btn-warning' onclick='SelectProduct(" + products.productID + ")' >" + "<img src='../pencil-square.svg'>" + "</img>" + 'Editar' + "</button>" + "</td>" +
                    //"<td>" + "<button class='btn btn-danger deletebtn'  onclick='Delete(" + products.productID + ")'  >" + "<img src='../trash.svg'>" + "</img>" + 'Eliminar' + "</button>" + "</td>" +
                    "<td>" + "<button class='btn btn-danger deletebtn'  data-product-id='" + products.productID + "'  >" + "<img src='../trash.svg'>" + "</img>" + 'Eliminar' + "</button>" + "</td>" +
                    "<td id='productID' class='text-center'>" + products.productID + "</td>" +
                    "<td class='text-center'>" + products.productName + "</td>" +
                    "<td class='text-center'>" + products.supplier.supplierID + "</td>" +
                    "<td class='text-center'>" + products.category.categoryID + "</td>" +
                    "<td class='text-center'>" + products.quantityPerUnit + "</td>" +
                    "<td class='text-center'>" + products.unitPrice + "</td>" +
                    "<td class='text-center'>" + products.unitsInStock + "</td>" +
                    "<td class='text-center'>" + products.unitsOnOrder + "</td>" +
                    "<td class='text-center'>" + products.reorderLevel + "</td>" +
                    "<td class='text-center'>" + products.discontinued + "</td>" +
                    "</tr>";

                console.log(Filasdinamicas);
                $("#tablaProducts tbody").append(Filasdinamicas);
            });
        },
        error: function (result) {
            alert('Error en la consulta.' + result.ErrorMessage);
        }
    });
}; //GetAll

//Peticíón GetById
function GetById(ProductID) {
    console.log('Hola desde JS File');

    $.ajax({
        type: 'GET',
        url: 'https://localhost:7137/api/Products/GetById/' + ProductID,
        //contentType: 'application/json;',
        dataType: 'json',
        success: function (result) { //200 OK 
            console.log('Entro al success getById');
            console.log(result);
            console.log('objects' + result.object);

            const userData = result.object;
            console.log(userData.productID);

            if (userData) {
                //Manda a llamar mi método y mapea los datos en el modal por el ID.
                cargarDatosFormulario(userData);

                //Guardo mi modal en una variable.
                const modal = new bootstrap.Modal(document.getElementById('staticBackdrop'));
                //Lo muestro ya con los datos cargados.
                modal.show();

                console.log('Datos cargados en el formulario.');
            } else {
                console.warn('El objeto de datos no se encontró en result.object o es nulo.');
            }
        },
        error: function (result) {
            alert('Error en la consulta.' + result.ErrorMessage);
        }
    });
}; //GetAll

//Petición Add
function AddProduct() {

    if (parseInt($("input[type='radio'][name='discontinued']:checked").val()) === 1) {
        var productDis = true

    } else {
        var productDis = false
    }

    //Mi json debe ser igual al Modelo que recibe mi servicio.

    var product = {
        productId: 0,
        productName: $('#ProductName').val(),
        supplier: {
            supplierID: parseInt($('#SupplierID').val()),
            "companyName": "",
            "suppliers": []
        },
        category: {
            categoryID: parseInt($('#CategoryID').val()),
            "categoryName": "",
            "categories": []
        },
        quantityPerUnit: $('#QuantityPerUnit').val(),

        // Usamos parseFloat para precios (money en SQL)
        unitPrice: parseFloat($('#UnitPrice').val()),
        unitsInStock: parseInt($('#UnitsInStock').val()),
        unitsOnOrder: parseInt($('#UnitsOnOrder').val()),
        reorderLevel: parseInt($('#ReorderLevel').val()),
        discontinued: productDis,
        productsList: []
    };

    console.log("JSON ENVIADO:", product);

    $.ajax({
        type: 'POST',
        url: 'https://localhost:7137/api/Products/Add',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(product),
        success: function (result) { //200 OK
            console.log('Entro al success');
            console.log(result);

            if (result.correct === true) {
                alert('Se agrego exitosamente el usuario.');

                //Eliminar datos del formulario
                eliminarDatosFormulario();

                GetAll();
            }

        },
        error: function (result) {
            alert('Error al agregar el usuario.' + result.ErrorMessage);
        }
    });

}; //AddProduct

//Petición Update
function UpdateProduct() {

    if (parseInt($("input[type='radio'][name='discontinued']:checked").val()) === 1) {
        var productDis = true

    } else {
        var productDis = false
    }

    //Mi json debe ser igual al Modelo que recibe mi servicio.

    var product = {
        productId: parseInt($('#ProductID').val()),
        productName: $('#ProductName').val(),
        supplier: {
            supplierID: parseInt($('#SupplierID').val()),
            "companyName": "",
            "suppliers": []
        },
        category: {
            categoryID: parseInt($('#CategoryID').val()),
            "categoryName": "",
            "categories": []
        },
        quantityPerUnit: $('#QuantityPerUnit').val(),

        // Usamos parseFloat para precios (money en SQL)
        unitPrice: parseFloat($('#UnitPrice').val()),
        unitsInStock: parseInt($('#UnitsInStock').val()),
        unitsOnOrder: parseInt($('#UnitsOnOrder').val()),
        reorderLevel: parseInt($('#ReorderLevel').val()),
        discontinued: productDis,
        productsList: []
    };

    console.log("JSON ENVIADO Update:", product);

    $.ajax({
        type: 'PUT',
        url: 'https://localhost:7137/api/Products/Update',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(product),
        success: function (result) { //200 OK
            console.log('Entro al success Update');
            console.log(result);

            if (result.correct === true) {
                alert('Se actualizo exitosamente el usuario.');

                //Guardo mi modal en una variable.
                const modal = new bootstrap.Modal(document.getElementById('staticBackdrop'));
                //Lo oculto ya con los datos cargados.
                modal.hide();

                //Elimino datos del formulario.
                eliminarDatosFormulario();
                
                GetAll();
            }

        },
        error: function (result) {
            alert('Error al Actualizar el usuario.' + result.ErrorMessage);
        }
    });

}; //AddProduct

//Petición Delete
function Delete(ProductID) {
    console.log('Delete');
    console.log(ProductID);

}; //Delete

//Delete

//Asegura que el código se ejecute cuando el HTML esté listo.
//$(document).ready()
$(document).ready(function () {

    //Asegura que el evento funcione en elementos creados dinámicamente(como las filas de tu tabla).
    // $(document).on
    $(document).on('click', 'button.deletebtn', function () {

        console.log('click detectado');

        const ProductID = $(this).data('product-id');
        console.log(ProductID);

        // Almacenar la referencia a la fila para eliminarla visualmente después del éxito del AJAX
        const rowElement = $(this).closest('tr');

        if (confirm("Are you sure you want to delete this register?")) {

            $.ajax({
                type: 'DELETE',
                url: 'https://localhost:7137/api/Products/Delete/' + ProductID,
                dataType: 'json',
                success: function (result) { //200 OK 
                    console.log('Entro al success');
                    console.log("El resultado de eliminar es:", result.correct);
                    rowElement.remove();

                    alert("Se elimino correctamente el registro.");
                },
                error: function (result) {
                    alert('Error en la eliminación del producto. El registro NO fue borrado.' + result.ErrorMessage);
                }
            });
        } else {
            console.log("Entro al else");
        }
    });

});

//Cargo los datos a mi modal
function cargarDatosFormulario(data) {
    // Mapeo los valores mediante los IDs.

    // 1. Campos ocultos/ID
    if ($("#ProductID").length) {
        $("#ProductID").val(data.productID || '');
    }

    if ($("#ProductName").length) {
        $("#ProductName").val(data.productName || '');
    }

    if ($("#SupplierID").length) {
        $("#SupplierID").val(data.supplier.supplierID || '');
    }

    if ($("#CategoryID").length) {
        $("#CategoryID").val(data.category.categoryID || '');
    }

    if ($("#QuantityPerUnit").length) {
        $("#QuantityPerUnit").val(data.quantityPerUnit || '');
    }

    if ($("#UnitPrice").length) {
        $("#UnitPrice").val(data.unitPrice || '');
    }

    if ($("#UnitsInStock").length) {
        $("#UnitsInStock").val(data.unitsInStock || '');
    }

    if ($("#UnitsOnOrder").length) {
        $("#UnitsOnOrder").val(data.unitsOnOrder || '');
    }

    if ($("#ReorderLevel").length) {
        $("#ReorderLevel").val(data.reorderLevel || '');
    }
    
    //RadioButton
    if (data.discontinued === true) {
        $("#discontinued1").prop('checked', true);
    } else {
        $("#discontinued2").prop('checked', true);

    }

}

//Funcion Eliminar Datos del Formulario.
function eliminarDatosFormulario() {

    const formElement = document.getElementById("productsForm");
    formElement.reset();
}