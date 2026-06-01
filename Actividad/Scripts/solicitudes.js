// solicitudes.js - TechHelp Soluciones TI

var solicitudIdActual = null;

document.addEventListener('DOMContentLoaded', function () {
    cargarSolicitudes();
    configurarContador();
    document.getElementById('formSolicitud').addEventListener('submit', enviarSolicitud);
});

function cargarSolicitudes() {
    fetch(apiUrl)
        .then(function (res) { return res.json(); })
        .then(function (data) { renderizarTabla(data); })
        .catch(function () { mostrarMensaje('No se pudo cargar el historial.', 'error'); });
}

function enviarSolicitud(e) {
    e.preventDefault();

    var nombre = document.getElementById('nombreCompleto').value.trim();
    var correo = document.getElementById('correo').value.trim();

    if (!nombre) {
        mostrarMensaje('El nombre completo es obligatorio.', 'error');
        document.getElementById('nombreCompleto').focus();
        return;
    }

    if (!correo) {
        mostrarMensaje('El correo institucional es obligatorio.', 'error');
        document.getElementById('correo').focus();
        return;
    }

    var solicitud = {
        nombreCompleto: nombre,
        correo: correo,
        areaSolicitanteId: parseInt(document.getElementById('areaSolicitanteId').value),
        tipoProblemaId: parseInt(document.getElementById('tipoProblemaId').value),
        prioridadId: parseInt(document.getElementById('prioridadId').value),
        descripcion: document.getElementById('descripcion').value.trim(),
        fechaSolicitud: document.getElementById('fechaSolicitud').value
    };

    if (solicitud.descripcion.length < 10) {
        mostrarMensaje('La descripci\u00f3n debe tener al menos 10 caracteres.', 'error');
        return;
    }

    fetch(apiUrl, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(solicitud)
    })
        .then(function (res) {
            if (res.status === 201 || res.ok) return res.json();
            return res.json().then(function (err) { throw err; });
        })
        .then(function () {
            mostrarMensaje('\u2713 Solicitud registrada correctamente.', 'exito');
            document.getElementById('formSolicitud').reset();
            document.getElementById('contadorDesc').textContent = '0 / 500';
            cargarSolicitudes();
        })
        .catch(function (err) {
            console.error(err);
            mostrarMensaje('Error al registrar la solicitud. Verifique los datos.', 'error');
        });
}

function renderizarTabla(solicitudes) {
    var tbody = document.getElementById('cuerpoTabla');

    if (!solicitudes || solicitudes.length === 0) {
        tbody.innerHTML = '<tr><td colspan="9" class="sin-datos">No hay solicitudes registradas.</td></tr>';
        return;
    }

    tbody.innerHTML = solicitudes.map(function (s) {
        var badgeClass = s.estadoSolicitud === 'Resuelto' ? 'badge-verde' :
            s.estadoSolicitud === 'En proceso' ? 'badge-amarillo' : 'badge-gris';
        var fecha = s.fechaSolicitud ? s.fechaSolicitud.substring(0, 10) : '-';
        var desc = s.descripcion && s.descripcion.length > 50
            ? s.descripcion.substring(0, 50) + '...' : (s.descripcion || '-');

        return '<tr>' +
            '<td>' + s.id + '</td>' +
            '<td>' + (s.nombreCompleto || '-') + '</td>' +
            '<td>' + (s.areaSolicitante || '-') + '</td>' +
            '<td>' + (s.tipoProblema || '-') + '</td>' +
            '<td>' + (s.prioridad || '-') + '</td>' +
            '<td title="' + (s.descripcion || '') + '">' + desc + '</td>' +
            '<td>' + fecha + '</td>' +
            '<td><span class="badge ' + badgeClass + '">' + (s.estadoSolicitud || '-') + '</span></td>' +
            '<td>' +
            '<button class="btn-accion btn-editar" onclick="abrirModal(' + s.id + ',' + s.estadoSolicitudId + ')">\u270E Estado</button> ' +
            '<button class="btn-accion btn-eliminar" onclick="eliminarSolicitud(' + s.id + ')">\uD83D\uDDD1 Eliminar</button>' +
            '</td>' +
            '</tr>';
    }).join('');
}

function abrirModal(id, estadoActual) {
    solicitudIdActual = id;
    document.getElementById('modalId').textContent = id;
    document.getElementById('selectEstado').value = estadoActual;
    document.getElementById('modalEstado').style.display = 'flex';
}

function cerrarModal() {
    document.getElementById('modalEstado').style.display = 'none';
    solicitudIdActual = null;
}

function confirmarEstado() {
    var nuevoEstado = parseInt(document.getElementById('selectEstado').value);

    fetch(apiUrl + '/' + solicitudIdActual + '/estado', {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ estadoSolicitudId: nuevoEstado })
    })
        .then(function (res) { if (res.ok) return res.json(); throw new Error(); })
        .then(function () {
            mostrarMensaje('\u2713 Estado actualizado correctamente.', 'exito');
            cerrarModal();
            cargarSolicitudes();
        })
        .catch(function () {
            mostrarMensaje('No se pudo actualizar el estado.', 'error');
            cerrarModal();
        });
}

function eliminarSolicitud(id) {
    if (!confirm('\u00BFEst\u00E1 seguro de eliminar la solicitud #' + id + '?')) return;

    fetch(apiUrl + '/' + id, { method: 'DELETE' })
        .then(function (res) { if (res.ok) return res.json(); throw new Error(); })
        .then(function () {
            mostrarMensaje('\u2713 Solicitud #' + id + ' eliminada.', 'exito');
            cargarSolicitudes();
        })
        .catch(function () {
            mostrarMensaje('No se pudo eliminar la solicitud.', 'error');
        });
}

function mostrarMensaje(texto, tipo) {
    var div = document.getElementById('mensaje');
    div.className = 'mensaje ' + tipo;
    div.innerHTML = texto;
    div.style.display = 'block';
    setTimeout(function () { div.style.display = 'none'; }, 5000);
}

function configurarContador() {
    var textarea = document.getElementById('descripcion');
    var contador = document.getElementById('contadorDesc');
    if (textarea && contador) {
        textarea.addEventListener('input', function () {
            contador.textContent = textarea.value.length + ' / 500';
        });
    }
}