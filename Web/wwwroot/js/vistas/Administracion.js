//Modulo de Usuarios
//ListarUsuario

const MODELO_BASE =
{
    idUsuario:0,
    nombre:"",
    correo:"",
    telefono:"",
    idRol:0,
    esActivo:1,
    urlFoto:""
} 

let tablaData;
let tablaTipoCliente;

//documento listo
$(document).ready(function ()
{
    //para hacer solcitudes
    fetch("/Administracion/ListRoles").then(response => {
        return response.ok ? response.json() : Promise.reject(response)//si se devuelve la info de forma correcta retorna el json si no cancela la promesa
    }).then(responseJson => {
        //si existen elementos en el Json
        if (responseJson.length>0)
        {
            $("<option>").attr({ "value": "0", "disabled": "true" }).text("Seleccione Uno").appendTo("#cboRol");
            responseJson.forEach((item) => {
                $("#cboRol").append(
                    $("<option>").val(item.idRol).text(item.descripcion)
                )

            })
            
        }
    })


    //tabla de Usuarios
    tablaData=$('#tbdata').DataTable({
        responsive: true,
         "ajax": {
             "url": '/Administracion/ListUsers',
             "type": "GET",
             "datatype": "json"
         },
        "columns": [
            { "data": "idUsuario", "visible": false, "searchable": false },
            {
                "data": "urlFoto", render: function (data)
                {
                    return `<img style="height:60px" src=${data} class="rounded mx-auto d-block" />`

                }
            },
            { "data": "nombre" },
            { "data": "correo" },
            { "data": "telefono" },
            { "data": "nombreRol" },
            {
                "data": "esActivo", render: function (data) {
                    if (data == 1) {
                        return '<span class="badge badge-info"> Activo </span>';
                    } else {
                        return '<span class="badge badge-danger"> No Activo </span>';
                    }

                }
            },
            {
                "data": null,
                "render": function (data, type, row) {
                    let botones = '';

                    if (window.esAdmin && row.autenticadorConfigurado) {
                        botones += '<button class="btn btn-warning btn-reset2fa btn-sm mr-2" title="Restablecer 2FA"><i class="fas fa-shield-alt"></i></button>';
                    }

                    botones += '<button class="btn btn-primary btn-editar btn-sm mr-2"><i class="fas fa-pencil-alt"></i></button>' +
                        '<button class="btn btn-danger btn-eliminar btn-sm"><i class="fas fa-trash-alt"></i></button>';

                    return botones;
                },
                "orderable": false,
                "searchable": false,
                "width": "120px"
            }
        ],
        order: [[0, "desc"]],

        dom: "Bfrtip",
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: '',
                filename: 'Reporte Usuarios',
                exportOptions: {
                    columns: [2,3,4,5,6]
                }
            }, 'pageLength'
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        },
    })

    // tabla Tipo clientes
    tablaTipoCliente = $('#TipoClientTable').DataTable({
        responsive: true,
        ajax: {
            url: '/Administracion/ListTipoCliente',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { "data": 'id', visible: true, searchable: false },
            { "data": 'nombre' },
            { "data": 'descripcion' },
            {
                defaultContent:
                    '<button class="btn btn-primary btn-editar btn-sm mr-2"><i class="fas fa-pencil-alt"></i></button>' +
                    '<button class="btn btn-danger btn-eliminar btn-sm"><i class="fas fa-trash-alt"></i></button>',
                orderable: false,
                searchable: false
            }
        ],
        order: [[0, 'desc']],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: '',
                filename: 'Reporte_Tipo_Cliente',
                exportOptions: {
                    columns: [1, 2]
                }
            }, 'pageLength'
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json'
        }
    })
})




//crearUsuario y Editar Usuario

//valor por defecto si esta vacio el modelo
function MostrarModal(modelo = MODELO_BASE)
{
        $("#txtId").val(modelo.idUsuario)
        $("#txtNombre").val(modelo.nombre)
        $("#txtCorreo").val(modelo.correo)
        $("#txtTelefono").val(modelo.telefono),
        $("#cboRol").val(modelo.idRol == 0 ? $("#cboRol option:first").val() : modelo.idRol)
        $("#cboEstado").val(modelo.esActivo)
        $("#txtFoto").val("")
        $("#imgUsuario").attr("src",modelo.urlFoto)

        $("#modalData").modal("show")
}

$("#btnNuevo").click(function () {
    MostrarModal();
})


$("#btnGuardar").click(function ()
{
    //validando campos
    const inputs = $("input.input-validar").serializeArray();//imputs con clase validar
    const inputs_sin_valor = inputs.filter((item) => item.value.trim() == "")//obtiene los inputs que estan vacios

    if (inputs_sin_valor.length > 0)
    {
        const mensaje = `Debe Completar el campo: "${inputs_sin_valor[0].name}"`;
        toastr.options.timeOut = 1300;          // 1.5 segundos
        toastr.options.extendedTimeOut = 500;
        toastr.error("", mensaje)
        $(`input[name="${inputs_sin_valor[0].name}"]`).focus();
        return;
    } 

    //validando rol
    const rolSeleccionado = $("#cboRol").val();

    if (rolSeleccionado === "0" || rolSeleccionado === null) {
        const mensaje = "Debe seleccionar un rol ";
        toastr.options.timeOut = 1300;
        toastr.options.extendedTimeOut = 500;
        toastr.error("", mensaje);
        $("#cboRol").focus();
        return;
    } 

    //validando campo foto
    const fotoInput = $("#txtFoto")[0];
    if (!fotoInput.files || fotoInput.files.length === 0) {
        const mensaje = "Debe seleccionar una foto";
        toastr.options.timeOut = 1300;
        toastr.options.extendedTimeOut = 500;
        toastr.error("", mensaje);
        $("#txtFoto").focus();
        return;
    }

    const modelo = structuredClone(MODELO_BASE)//copiando el modelobase

    modelo["idUsuario"] = parseInt($("#txtId").val())
    modelo["nombre"] = $("#txtNombre").val()
    modelo["correo"] = $("#txtCorreo").val()
    modelo["telefono"] = $("#txtTelefono").val()
    modelo["idRol"] = $("#cboRol").val()
    modelo["esActivo"] = $("#cboEstado").val()

    const inputFoto = document.getElementById("txtFoto")

    const formData = new FormData();


    formData.append("foto", inputFoto.files[0])//agregando la foto a la data
    formData.append("model", JSON.stringify(modelo))

    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    //creando un recurso 
    if (modelo.idUsuario == 0) {
        fetch("/Administracion/CreateUsers", {
            method: "POST",
            body: formData
        }).then(response => {

            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
        }).then(responseJson => {
            if (responseJson.estado) {

                tablaData.row.add(responseJson.objeto).draw(false)

                $("#modalData").modal("hide")
                swal("Listo!", "Usuario Creado", "success")
            } else {
                swal("Error!", responseJson.mensaje, "error")
            }
        })

    } else
    {
        fetch("/Administracion/UpdateUsers", {
            method: "PUT",
            body: formData
        }).then(response => {

            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
        }).then(responseJson => {
            if (responseJson.estado) {
                tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                filaSeleccionada = null;
                $("#modalData").modal("hide")
                swal("Listo!", "Usuario Editado", "success")
            } else {
                swal("Error!", responseJson.mensaje, "error")
            }
        })

    }
    
    
})


let filaSeleccionada;
$("#tbdata tbody").on("click", ".btn-editar", function () {

    if ($(this).closest("tr").hasClass("child")) {
        filaSeleccionada = $(this).closest("tr").prev();

    } else
    {
        filaSeleccionada = $(this).closest("tr");
    } 

    const data = tablaData.row(filaSeleccionada).data();

    MostrarModal(data);
}) 


//eliminarUsuario
$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila;
    if ($(this).closest("tr").hasClass("child")) {
        fila = $(this).closest("tr").prev();

    } else {
        fila = $(this).closest("tr");
    }

    const data = tablaData.row(fila).data();

    swal({
        title: "Esta Seguro?",
        text: `Eliminar al Usuario: ${data.nombre}`,
        type: "warning",
        showCancelButton: true,
        confirmButtonClass: "btn-danger",
        confirmButtonText: "Si,eliminar",
        cancelButtonText: "No,Cancelar",
        closeOnConfirm: false,
        closeOnCancel: true
    }, function (respuesta) {
        if (respuesta == true) {
            $(".showSweetAlert").LoadingOverlay("show");

            fetch(`/Administracion/Delete?idUsuario=${data.idUsuario}`, {
                method: "DELETE",
            }).then(response => {

                $(".showSweetAlert").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
            }).then(responseJson => {
                if (responseJson.estado) {
                    tablaData.row(fila).remove().draw()
                  
                    swal("Listo!", "Usuario Eliminado", "success")
                } else {
                    swal("Error!", responseJson.mensaje, "error")
                }
            })
        }
    }
    )
}) 





//restablecer 2FA (solo admin)
$("#tbdata tbody").on("click", ".btn-reset2fa", function () {
    let fila;
    if ($(this).closest("tr").hasClass("child")) {
        fila = $(this).closest("tr").prev();

    } else {
        fila = $(this).closest("tr");
    }

    const data = tablaData.row(fila).data();

    swal({
        title: "Restablecer 2FA?",
        text: `Se quitará el autenticador de: ${data.nombre}. En su próximo inicio de sesión deberá escanear el QR nuevamente.`,
        type: "warning",
        showCancelButton: true,
        confirmButtonClass: "btn-danger",
        confirmButtonText: "Si, restablecer",
        cancelButtonText: "No, cancelar",
        closeOnConfirm: false,
        closeOnCancel: true
    }, function (respuesta) {
        if (respuesta == true) {
            $(".showSweetAlert").LoadingOverlay("show");

            fetch(`/Administracion/Restablecer2FA?idUsuario=${data.idUsuario}`, {
                method: "POST",
            }).then(response => {

                $(".showSweetAlert").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.estado) {
                    swal("Listo!", "2FA restablecido", "success");
                    tablaData.ajax.reload(null, false);
                } else {
                    swal("Error!", responseJson.mensaje, "error");
                }
            }).catch(() => {
                swal("Error!", "No se pudo restablecer el 2FA", "error");
            });
        }
    });
})


/* tipo de cliente */

const Tipo_Cliente =
{
    id: 0,
    nombre: "",
    descripcion: "",
    activo: false,
} 

function MostrarModalTipoCliente(modelo = Tipo_Cliente) {
    $("#txtIdTipoCliente").val(modelo.id)
    $("#txtNombre").val(modelo.nombre)
    $("#txtDescripcion").val(modelo.descripcion)
    $("#modalData").modal("show")
}

// editar
let TipoClienteSeleccionado;
$("#TipoClientTable tbody").on("click", ".btn-editar", function () {
    TipoClienteSeleccionado = $(this).closest("tr");
    const data = tablaTipoCliente.row(TipoClienteSeleccionado).data();
    MostrarModalTipoCliente(data);
}) 

// eliminar
$("#TipoClientTable tbody").on("click", ".btn-eliminar", function () {
    let fila;
    if ($(this).closest("tr").hasClass("child")) {
        fila = $(this).closest("tr").prev();

    } else {
        fila = $(this).closest("tr");
    }

    const data = tablaTipoCliente.row(fila).data();

    swal({
        title: "Esta Seguro?",
        text: `Eliminar el tipo de cliente: ${data.nombre}`,
        type: "warning",
        showCancelButton: true,
        confirmButtonClass: "btn-danger",
        confirmButtonText: "Si,eliminar",
        cancelButtonText: "No,Cancelar",
        closeOnConfirm: false,
        closeOnCancel: true
    }, function (respuesta) {
        if (respuesta == true) {
            $(".showSweetAlert").LoadingOverlay("show");

            fetch(`/Administracion/DeleteTipoCliente?id=${data.id}`, {
                method: "DELETE",
            }).then(response => {

                $(".showSweetAlert").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
            }).then(responseJson => {
                if (responseJson.estado) {
                    tablaTipoCliente.row(fila).remove().draw()

                    swal("Listo!", "Tipo de cliente eliminado", "success")
                } else {
                    swal("Error!", responseJson.mensaje, "error")
                }
            })
        }
    }
    )
}) 

$("#btnNuevoTipoCliente").click(function () {
    MostrarModalTipoCliente();
})

// editar y crear
$("#btnGuardarTipoCliente").click(function () {
    //validando campos
    const inputs = $("input.input-validar").serializeArray();//imputs con clase validar
    const inputs_sin_valor = inputs.filter((item) => item.value.trim() == "")//obtiene los inputs que estan vacios

    if (inputs_sin_valor.length > 0) {
        const mensaje = `Debe Completar el campo: "${inputs_sin_valor[0].name}"`;
        toastr.options.timeOut = 1300;          // 1.5 segundos
        toastr.options.extendedTimeOut = 500;
        toastr.error("", mensaje)
        $(`input[name="${inputs_sin_valor[0].name}"]`).focus();
        return;
    }

   
    const modelo = structuredClone(Tipo_Cliente)//copiando el modelobase

    let id = parseInt($("#txtIdTipoCliente").val());
    modelo["id"] = id == 0 ? null : id
    modelo["nombre"] = $("#txtNombre").val()
    modelo["descripcion"] = $("#txtDescripcion").val()
    modelo["activo"] = true;

    const formData = new FormData();

    formData.append("modelo", JSON.stringify(modelo))

    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    //creando un recurso 
    if (modelo.id == 0 || modelo.id == null) {
        const formDataCreated = new FormData();
        formDataCreated.append("Id", modelo.id);
        formDataCreated.append("Nombre", modelo.nombre);
        formDataCreated.append("Descripcion", modelo.descripcion);
        formDataCreated.append("Activo", modelo.activo.toString());

        fetch("/Administracion/CreateTipoCliente", {
            method: "POST",
            body: formDataCreated
        }).then(response => {

            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
        }).then(responseJson => {
            if (responseJson.estado) {

                tablaTipoCliente.row.add(responseJson.objeto).draw(false)

                $("#modalData").modal("hide")
                swal("Listo!", "Tipo de cliente creado", "success")
            } else {
                swal("Error!", responseJson.mensaje, "error")
            }
        })

    } else {
        fetch("/Administracion/UpdateTipoCliente", {
            method: "PUT",
            body: formData
        }).then(response => {

            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
        }).then(responseJson => {
            if (responseJson.estado) {
                tablaTipoCliente.row(TipoClienteSeleccionado).data(responseJson.objeto).draw(false);
                TipoClienteSeleccionado = null;
                $("#modalData").modal("hide")
                swal("Listo!", "Tipo de cliente editado", "success")
            } else {
                swal("Error!", responseJson.mensaje, "error")
            }
        })

    }

})
