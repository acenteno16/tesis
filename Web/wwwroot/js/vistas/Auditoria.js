$(document).ready(function () {

    tablaAuditoria = $('#tbdata').DataTable({
        responsive: true,
        ajax: {
            url: '/Auditoria/Lista',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { "data": 'idAuditoria', searchable: false },
            { "data": 'usuario' },
            { "data": 'accion' },
            { "data": 'entidad' },
            { "data": 'idRegistro' },
            { "data": 'descripcion' },
            { "data": 'fechaRegistro' }
        ],
        order: [[0, 'desc']],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: '',
                filename: 'Reporte_Auditoria',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6]
                }
            }, 'pageLength'
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json'
        }
    });

    $("#cboAccion").on("change", function () {
        tablaAuditoria.column(2).search($(this).val()).draw();
    });

    $("#cboEntidad").on("change", function () {
        tablaAuditoria.column(3).search($(this).val()).draw();
    });
});
