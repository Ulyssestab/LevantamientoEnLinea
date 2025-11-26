$(document).ready(function () {
    $($.fn.dataTable.tables(true)).DataTable().columns.adjust();

        $('table.paginacion').DataTable({
            "scrollY": "45vh",
            "scrollCollapse": true,
            "stateSave": true,
            "language": {
                "url": "http://cdn.datatables.net/plug-ins/1.10.15/i18n/Spanish.json"
            }
        });
        $('table.paginacion-top').DataTable({
            "dom": '<"top">t<"bottom"lp><"clear">',
            "scrollY": "45vh",
            "scrollCollapse": true,
            "stateSave": true,
            "language": {
                "url": "http://cdn.datatables.net/plug-ins/1.10.15/i18n/Spanish.json"
            }
        });
        $('table.paginacion-simple').DataTable({
            "dom": '<"top">rt<"bottom"p><"clear">',
            "scrollY": "45vh",
            "scrollCollapse": true,
            "stateSave": true,
            "language": {
                "url": "http://cdn.datatables.net/plug-ins/1.10.15/i18n/Spanish.json"
            }
        });
});