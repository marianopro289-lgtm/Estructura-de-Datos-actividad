// Completar automáticamente el asunto al consultar un servicio.
const asunto = document.getElementById('asunto');
document.querySelectorAll('[data-servicio]').forEach(enlace => {
    enlace.addEventListener('click', () => {
        asunto.value = enlace.dataset.servicio;
    });
});

// Demostración local del formulario: no se transmiten ni guardan datos.
const formulario = document.getElementById('formularioContacto');
const estado = document.getElementById('estadoFormulario');
formulario.addEventListener('submit', evento => {
    evento.preventDefault();
    if (!formulario.checkValidity()) {
        formulario.reportValidity();
        return;
    }
    estado.textContent = 'Los campos son válidos. Esta es una demostración académica; no se ha enviado ningún mensaje.';
    estado.classList.remove('d-none');
});
formulario.addEventListener('input', () => estado.classList.add('d-none'));

// Cerrar el menú móvil después de escoger una sección.
document.querySelectorAll('#menuPrincipal a').forEach(enlace => {
    enlace.addEventListener('click', () => {
        const menu = document.getElementById('menuPrincipal');
        if (menu.classList.contains('show') && window.bootstrap) {
            bootstrap.Collapse.getOrCreateInstance(menu, { toggle: false }).hide();
        }
    });
});
