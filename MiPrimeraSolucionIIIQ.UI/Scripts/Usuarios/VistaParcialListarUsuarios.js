$(document).ready(function () {
    $("#abrirModal").click(function () {
        $.ajax({
            url: "/Usuario/VistaParcialListarUsuarios",
            data: { id: 0},
            type: "GET",
            success: function (respuesta) {
                $('#exampleModal .modal-body').html(respuesta);
                $('#exampleModal').modal('show');
            },
            error: function (xhr, status, error) {
                alert("Error al cargar el formulario: " + error);
            }
        });
    });
});