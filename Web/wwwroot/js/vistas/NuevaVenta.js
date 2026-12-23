
let valorImpuesto = 0;

// Selecciona "Factura" en el combo de tipo de documento de venta
function SeleccionarFacturaPorDefecto() {
    const opcionFactura = $("#cboTipoDocumentoVenta option").filter(function () {
        return $(this).text().trim().toLowerCase() === "factura";
    });
    if (opcionFactura.length > 0) {
        $("#cboTipoDocumentoVenta").val(opcionFactura.val());
    }
}

$(document).ready(function () {

    $("#txtSubTotal").val("0.00");
    $("#txtIGV").val("0.00");
    $("#txtTotal").val("0.00");

    //obteniendo tipos de documentos de venta
    fetch("/Venta/ObtenerTipoDocumentos").then(response => {
        return response.ok ? response.json() : Promise.reject(response)//si se devuelve la info de forma correcta retorna el json si no cancela la promesa
    }).then(responseJson => {
        //si existen elementos en el Json
        if (responseJson.length > 0) {
            
            responseJson.forEach((item) => {
                $("#cboTipoDocumentoVenta").append(
                    $("<option>").val(item.idTipoDocumentoVenta).text(item.descripcion)
                )
            })

            // Dejar "Factura" seleccionada por defecto al cargar el módulo
            SeleccionarFacturaPorDefecto();

        }
    })


    //obteniendo datos del negocio
    fetch("/Administracion/GetNegocio").then(response => {
        return response.ok ? response.json() : Promise.reject(response)//si se devuelve la info de forma correcta retorna el json si no cancela la promesa
    }).then(responseJson => {
        if (responseJson.estado)
        {
            const d = responseJson.objeto;

            $("#inputGroupSubTotal").text(`Sub Total-${d.simboloMoneda}`);
            $("#inputGroupIGV").text(`IGV(${d.porcentajeImpuesto}%)-${d.simboloMoneda}`);
            $("#inputGroupTotal").text(`Total-${d.simboloMoneda}`);

            valorImpuesto = parseFloat(d.porcentajeImpuesto);//almacena el valor del impuesto

        }
    })

    $("#cboBuscarCliente").select2({
        ajax: {
            url: "/Clientes/FindCliente",
            dataType: 'json',
            contentType: 'application/json; charset=utf-8',
            delay: 250,//tiempo de busqueda que demora
            data: function (params) {
                return {
                    busqueda: params.term, // search term
                };
            },
            processResults: function (data) {
                console.log(data)
                return {
                    results: data.map((item) =>
                    (
                        {
                            id: item.id,
                            text: item.nombre,
                            nombre: item.nombre,
                            documento: item.documento,
                            numeroRuc: item.numeroRuc,
                            correo: item.correo,
                            telefono: item.telefono,
                            direccion: item.direccion,
                            fechaRegistro: item.fechaRegistro,
                            activo: item.activo,
                            tipoCliente: item.tipoCliente
                        }
                    ))

                };
            },

        },
        language: "es",
        placeholder: 'Buscar cliente',
        minimumInputLength: 1,
        templateResult: formatoResultadosCliente,
    });

    //filtrando productos en el select2
    $("#cboBuscarProducto").select2({
        ajax: {
            url: "/Venta/ObtenerProductos",
            dataType: 'json',
            contentType: 'application/json; charset=utf-8',
            delay: 250,//tiempo de busqueda que demora
            data: function (params) {
                return {
                    busqueda: params.term, // search term
                };
            },
            processResults: function (data) {
                
                return {
                    results: data.map((item) =>
                    (
                        {
                            id: item.idProducto,
                            text: item.descripcion,
                            marca: item.marca,
                            categoria: item.categoria,
                            urlImagen: item.urlImagen,
                            precio: parseFloat(item.precio),
                            stock: item.stock,

                        }
                    ))
                    
                };
            },
           
        },
        language: "es",
        placeholder: 'Buscar Producto',
        minimumInputLength: 1,
        templateResult: formatoResultados,
    });

});

function formatoResultadosCliente(data) {
    if (data.loading)
        return data.text;

    var contenedor = $(
        `<table width="100%">
            <tr>
                <td>
                    <p style="font-weight: bolder;margin:2px">${data.text}</p>
                    <p style="margin:2px">${data.documento}</p>
                </td>
            </tr>
        </table>`
    );
    return contenedor;
}

function formatoResultados(data)
{
    if (data.loading)
        return data.text;

    var contenedor = $(
        `<table width="100%">
            <tr>
                <td style="width:60px">
                    <img style="heigth:60px;width:60px;margin-right:10px" src="${data.urlImagen}"/>
                </td>

                <td>
                    <p style="font-weight: bolder;margin:2px">${data.marca}</p>
                    <p style="margin:2px">${data.text}</p>
                </td>
            </tr>
        </table>`
    );
    return contenedor;
}

$("#btnNuevoCliente").on("click", function () {
    window.location.href = "/Clientes/index";
})

//cargar el foco al abrir el select2
$(document).on("select2:open", function () {
    document.querySelector(".select2-search__field").focus();
})


let productosParaVenta = [];
//cuando se selecciona un producto del select
$("#cboBuscarProducto").on("select2:select", function (e) {
    const data = e.params.data;//obteniendo datos del producto seleccionado
    let produdctoEncontrado = productosParaVenta.filter(p => p.idProducto === data.id);//buscando si el producto ya fue agregado al detalle de venta
    if (produdctoEncontrado.length > 0)
    {
        $("#cboBuscarProducto").val("").trigger("change");
        const mensaje = `El producto ya fue agregado al detalle de la venta`;
        toastr.options.timeOut = 1300;          // 1.5 segundos
        toastr.options.extendedTimeOut = 500;
        toastr.warning("", mensaje)
        return false;
    }

    swal({
        title: data.marca,
        text: data.text + "\n" + "stock: " + data.stock,
        imageUrl: data.urlImagen,
        type:"input",
        showCancelButton: true,
        closeOnConfirm: false,
        inputPlaceholder: "Ingrese la Cantidad",
    }, function (cantidad) {
        if (cantidad === false) return false;
        if (cantidad === "") {
            toastr.warning("", "Necesita ingresar la cantidad");
            return false;
        }
        if (isNaN(parseInt(cantidad))) {
            toastr.warning("", "Ingrese un valor numérico válido");
            return false;
        }
        if (cantidad > data.stock) {
            toastr.warning("", "La cantidad ingresada no puede se mayor a lo que se encuentra registrado en stock");
            return false;    
        }

        //obtjeto producto para agregar al detalle de venta osea al array productosParaVenta para la tabla y la venta
        let producto = {
            idProducto: data.id,
            marcaProducto: data.marca,
            descripcionProducto: data.text,
            categoriaProducto: data.categoria,
            cantidad: parseInt(cantidad),
            precio: data.precio.toString(),
            total: (parseFloat(cantidad) * data.precio).toString()
        }

        productosParaVenta.push(producto);

        MostrarPrecioProductos();
        $("#cboBuscarProducto").val("").trigger("change");
        swal.close(); 
    }
    )
});

let idClienteSeleccionado = 0;
$("#cboBuscarCliente").on("select2:select", function (e) {
    const data = e.params.data; 
    idClienteSeleccionado = data.id;
})

function MostrarPrecioProductos() {
    let total = 0;
    let igv = 0;
    let subTotal = 0;
    let porcentajeImpuesto = valorImpuesto / 100;
    let totalIva = 0;

    $("#tbProducto tbody").html("");//limpiando el tbody

    productosParaVenta.forEach((item, index) => {
        total = total + (parseFloat(item.precio) * parseFloat(item.cantidad));
        $("#tbProducto tbody").append(
            $("<tr>").append(
                $("<td>").append(
                    $("<button>").addClass("btn btn-sm btn-danger btn-eliminar btn-sm").append(
                        $("<i>").addClass("fas fa-trash-alt")
                    ).data("idProducto", item.idProducto)
                ),
                $("<td>").text(item.descripcionProducto),
                $("<td>").text(item.cantidad),
                $("<td>").text(parseFloat(item.precio).toFixed(2) + "C$"),
                $("<td>").text(parseFloat(item.total).toFixed(2) + "C$")

            )

        )
    })

    subTotal = total;
    igv = subTotal * porcentajeImpuesto;
    totalIva = subTotal + igv;

    $("#txtSubTotal").val(subTotal.toFixed(2));
    $("#txtIGV").val(igv.toFixed(2));
    $("#txtTotal").val(totalIva.toFixed(2));


}


//funcionalidad boton eliminar en el detalle de venta
$(document).on("click","button.btn-eliminar", function () {
    const _idProducto = $(this).data("idProducto")

    productosParaVenta = productosParaVenta.filter(p => p.idProducto != _idProducto);//devuelve todos los productos menos el que se desea eliminar u omitir

    MostrarPrecioProductos();
})


$("#btnTerminarVenta").on("click", function ()
{
    if (productosParaVenta.length < 1)//validando que existan productos en el detalle de venta
    {
        const mensaje = `Debe de ingresar productos`;
        toastr.options.timeOut = 1300;          // 1.5 segundos
        toastr.options.extendedTimeOut = 500;
        toastr.warning("", mensaje)
        return false;
    }

    //creando el objeto para mandarlo al endpoint
    const vmDetalleVEnta = productosParaVenta;

    const venta = {
        idTipoDocumentoVenta: $("#cboTipoDocumentoVenta").val(),
        documentoCliente: $("#txtDocumentoCliente").val(),
        nombreCliente: $("#txtNombreCliente").val(),
        subTotal: $("#txtSubTotal").val(),
        impuestoTotal: $("#txtIGV").val(),
        total: $("#txtTotal").val(),
        detalleVenta: vmDetalleVEnta,
        idCliente: idClienteSeleccionado
    }
    console.log(venta);
    $("#btnTerminarVenta").LoadingOverlay("show");


    fetch("/Venta/RegistrarVenta", {
        method: "POST",
        headers: { "Content-Type": "application/json;charset=utf-8" },
        body: JSON.stringify(venta),
    }).then(response => {
        $("#btnTerminarVenta").LoadingOverlay("hide");
        return response.ok ? response.json() : Promise.reject(response)//si se devuelve la info de forma correcta retorna el json si no cancela la promesa
    }).then(responseJson => {
        if (responseJson.estado) {
            productosParaVenta = [];//limpiando el array de productos para nueva venta
            MostrarPrecioProductos();
            $("#txtDocumentoCliente").val("")
            $("#txtNombreCliente").val("")
            SeleccionarFacturaPorDefecto()
            $("#cboBuscarCliente").val($("#cboBuscarCliente option:first").val())

            const numeroVenta = responseJson.objeto.numeroVenta;

            swal({
                title: "Venta Registrada!",
                html: true,
                text: `Numero Venta: <strong>${numeroVenta}</strong><br/><br/>` +
                    `<a href="/Venta/MostrarPDFVenta?numeroVenta=${numeroVenta}" target="_blank" class="btn btn-primary btn-sm" style="margin:3px;">Imprimir A4</a>` +
                    `<a href="/Venta/TicketVenta?numeroVenta=${numeroVenta}" target="_blank" class="btn btn-info btn-sm" style="margin:3px;">Ticket 80mm</a>`,
                type: "success",
                confirmButtonText: "Cerrar"
            })

        } else {
            swal("Error!", "No se pudo registrar la venta", "error")
        }
    })

})

