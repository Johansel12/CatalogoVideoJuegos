/*
 * Inicio de sesión.
 * Valida que los campos no estén vacíos y envía las credenciales a /api/auth/login.
 */
document.addEventListener('DOMContentLoaded', async () => {
    // Si ya hay una sesión activa, ir directo al catálogo
    const sesion = await fetch('/api/auth/sesion');
    if (sesion.ok) {
        window.location.href = 'index.html';
        return;
    }

    document.getElementById('formulario-login').addEventListener('submit', iniciarSesion);
});

function mostrarMensajeLogin(texto, tipo) {
    const mensaje = document.getElementById('mensaje-login');
    mensaje.textContent = texto;
    mensaje.className = `mensaje ${tipo}`;
}

async function iniciarSesion(evento) {
    evento.preventDefault();

    const usuario = document.getElementById('usuario').value.trim();
    const contrasena = document.getElementById('contrasena').value;

    if (usuario === '' || contrasena === '') {
        mostrarMensajeLogin('Debe ingresar el usuario y la contraseña.', 'error');
        return;
    }

    const respuesta = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ usuario, contrasena })
    });

    if (!respuesta.ok) {
        let texto = 'No se pudo iniciar sesión.';
        try {
            const datos = await respuesta.json();
            if (datos.errors) texto = Object.values(datos.errors).flat().join('\n');
            else if (datos.mensaje) texto = datos.mensaje;
        } catch { /* respuesta sin JSON */ }
        mostrarMensajeLogin(texto, 'error');
        return;
    }

    mostrarMensajeLogin('Inicio de sesión exitoso. Redirigiendo...', 'exito');
    window.location.href = 'index.html';
}
