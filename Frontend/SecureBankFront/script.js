// 1. CONFIGURACIÓN: Dirección donde corre tu API de .NET
const API_URL = "https://localhost:7280/api"; 

// Variable para controlar si el usuario está viendo el Login o el Registro
let isRegisterMode = false;

/**
 * Cambia la interfaz entre el modo de Inicio de Sesión y Creación de Cuenta.
 * Modifica los textos de los títulos, botones y muestra/oculta campos.
 */
function toggleAuthMode() {
    isRegisterMode = !isRegisterMode;
    const title = document.getElementById('main-title');
    const btn = document.getElementById('btn-auth');
    const emailGroup = document.getElementById('email-group');
    const toggleMsg = document.getElementById('toggle-msg');
    const toggleLink = document.getElementById('toggle-link');
    const message = document.getElementById('message');

    message.innerText = ""; 

    if (isRegisterMode) {
        title.innerText = "Crear Cuenta";
        btn.innerText = "Registrarme";
        emailGroup.style.display = "block";
        toggleMsg.innerText = "¿Ya tienes cuenta?";
        toggleLink.innerText = "Inicia sesión";
    } else {
        title.innerText = "Secure Bank";
        btn.innerText = "Entrar";
        emailGroup.style.display = "none";
        toggleMsg.innerText = "¿No tienes cuenta?";
        toggleLink.innerText = "Regístrate aquí";
    }
}

/**
 * Función principal que decide si ejecutar la lógica de login o de registro
 * dependiendo del estado de la interfaz.
 */
async function handleAuth() {
    if (isRegisterMode) {
        await register();
    } else {
        await login();
    }
}

/**
 * Envía las credenciales al servidor para validar el acceso.
 * Si es correcto, guarda el token JWT en el almacenamiento local.
 */
async function login() {
    const userInput = document.getElementById('username').value;
    const passInput = document.getElementById('password').value;
    const message = document.getElementById('message');

    try {
        const response = await fetch(`${API_URL}/Auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username: userInput, password: passInput })
        });

        if (response.ok) {
            // El servidor nos devuelve el token como texto plano
            const token = await response.text();
            
            // Guardamos el token para usarlo en futuras peticiones protegidas
            localStorage.setItem('bankToken', token); 
            
            message.innerText = "¡Acceso concedido!";
            message.style.color = "#28a745";

            // Pasamos a la vista del panel principal (Dashboard)
            showDashboard();
        } else {
            message.innerText = "Credenciales incorrectas.";
            message.style.color = "#d93025";
        }
    } catch (error) {
        message.innerText = "Error: El servidor no responde.";
        message.style.color = "#d93025";
    }
}

/**
 * Envía los datos del nuevo usuario a la API para crear una cuenta.
 */
async function register() {
    const userInput = document.getElementById('username').value;
    const emailInput = document.getElementById('email').value;
    const passInput = document.getElementById('password').value;
    const message = document.getElementById('message');

    try {
        const response = await fetch(`${API_URL}/Auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ 
                username: userInput, 
                email: emailInput,
                password: passInput 
            })
        });

        if (response.ok) {
            message.style.color = "#28a745";
            message.innerText = "¡Registro exitoso! Ya puedes entrar.";
            // Cambiamos automáticamente al modo login después de un breve retraso
            setTimeout(toggleAuthMode, 1500); 
        } else {
            const error = await response.text();
            message.style.color = "#d93025";
            message.innerText = error || "Error en el registro.";
        }
    } catch (error) {
        message.innerText = "Error de conexión.";
    }
}

/**
 * Gestiona el cambio visual al panel del banco y solicita el saldo actual
 * enviando el token de seguridad.
 */
async function showDashboard() {
    const token = localStorage.getItem('bankToken');
    if (!token) return;

    // Ocultamos el formulario de acceso y mostramos la sección del banco
    const authSection = document.getElementById('auth-section') || document.getElementById('auth-form');
    if(authSection) authSection.style.display = 'none';
    
    document.getElementById('dashboard').style.display = 'block';
    document.getElementById('message').innerText = ""; 

    try {
        const response = await fetch(`${API_URL}/Bank/balance`, {
            method: 'GET',
            headers: { 
                // Incluimos el token en la cabecera para que la API nos autorice
                'Authorization': `Bearer ${token}` 
            }
        });

        if (response.ok) {
            const data = await response.json();
            // Mostramos el nombre de usuario y el saldo con formato de moneda
            document.getElementById('user-display').innerText = data.usuarioId; 
            document.getElementById('balance-display').innerText = `$${data.saldo.toLocaleString('es-ES', { minimumFractionDigits: 2 })}`;
        }
    } catch (error) {
        console.error("Error al cargar saldo:", error);
    }
}

/**
 * Procesa el envío de dinero de un usuario a otro.
 */
async function transferir() {
    const toUser = document.getElementById('destinatario').value;
    const amount = document.getElementById('monto').value;
    const token = localStorage.getItem('bankToken');
    const msg = document.getElementById('transfer-message');
    const btn = document.getElementById('btn-transfer');

    // Validación básica de campos vacíos
    if (!toUser || !amount) {
        msg.innerText = "Completa todos los campos.";
        msg.style.color = "#d93025";
        return;
    }

    // Feedback visual de carga
    btn.innerText = "Procesando...";
    btn.disabled = true;

    try {
        const response = await fetch(`${API_URL}/Bank/transfer`, {
            method: 'POST',
            headers: { 
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ 
                toUsername: toUser, 
                amount: parseFloat(amount) 
            })
        });

        const result = await response.json();

        if (response.ok) {
            msg.innerText = "¡Transferencia exitosa!";
            msg.style.color = "#28a745";
            // Limpiamos los campos del formulario
            document.getElementById('destinatario').value = "";
            document.getElementById('monto').value = "";
            // Refrescamos el saldo visualmente tras la operación
            setTimeout(showDashboard, 1500); 
        } else {
            msg.innerText = "Error: " + (result.message || "No se pudo realizar.");
            msg.style.color = "#d93