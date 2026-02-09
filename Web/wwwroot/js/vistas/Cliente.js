$(document).ready(function () {


    tablaTipoCliente = $('#tbdata').DataTable({
        responsive: true,
        ajax: {
            url: '/Clientes/ListCliente',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { "data": 'id', visible: true, searchable: false },
            { "data": 'nombre' },
            { "data": 'documento' },
            { "data": 'numeroRuc' },
            { "data": 'correo' },
            { "data": 'telefono' },
            { "data": 'direccion' },
            { "data": 'fechaRegistro', visible: false },
            { "data": 'activo', visible: false },
            { "data": 'idTipoCliente', visible: false },
            { "data": 'tipoCliente' },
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
                filename: 'Reporte_Cliente',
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

function MostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idUsuario)
    $("#txtNombre").val(modelo.nombre)
    $("#txtCorreo").val(modelo.correo)
    $("#txtTelefono").val(modelo.telefono),
    $("#cboRol").val(modelo.idRol == 0 ? $("#cboRol option:first").val() : modelo.idRol)
    $("#cboEstado").val(modelo.esActivo)
    $("#txtFoto").val("")
    $("#imgUsuario").attr("src", modelo.urlFoto)
    $("#modalData").modal("show")
}

const Tipo_Cliente =
{
    id: 0,
    nombre: "",
    descripcion: "",
} 

const Cliente =
{
    idCliente: 0,
    nombre: "",
    documento: "",
    numeroRuc: "",
    correo: "",
    telefono: "",
    direccion: "",
    fechaRegistro: "",
    activo: false,
    tipoCliente: Tipo_Cliente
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

    const data = tablaData.row(fila).data();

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

    modelo["id"] = parseInt($("#txtIdTipoCliente").val())
    modelo["nombre"] = $("#txtNombre").val()
    modelo["descripcion"] = $("#txtDescripcion").val()

    const formData = new FormData();

    formData.append("modelo", JSON.stringify(modelo))

    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    //creando un recurso 
    if (modelo.id == 0) {
        fetch("/Administracion/CreateTipoCliente", {
            method: "POST",
            body: formData
        }).then(response => {

            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response)//si se devuelve la respuesta retorna el json si no cancela la promesa
        }).then(responseJson => {
            if (responseJson.estado) {

                tablaData.row.add(responseJson.objeto).draw(false)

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
