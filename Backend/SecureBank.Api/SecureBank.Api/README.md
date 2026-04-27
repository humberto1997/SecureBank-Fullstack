# SecureBank - Sistema Bancario Fullstack

SecureBank es una aplicación web de simulación bancaria que permite a los usuarios registrarse, iniciar sesión de forma segura y realizar transferencias de saldo en tiempo real. Este proyecto demuestra la integración de una API robusta en .NET con una interfaz moderna en JavaScript.

## 🚀 Características Principales

* **Autenticación Segura:** Registro e inicio de sesión utilizando **JWT (JSON Web Tokens)**.
* **Seguridad de Datos:** Las contraseñas se almacenan mediante **hashing con HMACSHA512**.
* **Gestión de Cuentas:** Cada usuario recibe automáticamente una cuenta con un saldo inicial de regalo al registrarse.
* **Transferencias Protegidas:** Implementación de **transacciones atómicas** para asegurar la integridad de los fondos durante los movimientos de dinero.
* **Interfaz Dinámica:** Dashboard interactivo que consume la API sin recargar la página.

## 🛠️ Tecnologías Utilizadas

### Backend
* **C# / .NET 8:** Lenguaje y framework principal de la API.
* **Entity Framework Core:** ORM para la gestión de la base de datos.
* **SQL Server:** Motor de base de datos relacional.
* **JWT Bearer:** Para la autorización y seguridad de los endpoints.

### Frontend
* **JavaScript (Vanilla):** Lógica del lado del cliente y consumo de API.
* **HTML5 & CSS3:** Estructura y diseño visual moderno.

## 📋 Requisitos Previos

1.  **SDK de .NET 8.0** o superior.
2.  **SQL Server / SQL Express**.
3.  **Visual Studio 2022** (recomendado).

## ⚙️ Configuración e Instalación

1.  **Clonar el repositorio:**
    ```bash
    git clone [https://github.com/humberto1997/SecureBank.git](https://github.com/TU_USUARIO/SecureBank.git)
    ```

2.  **Configurar la Base de Datos:**
    Abre el archivo `appsettings.json` en la carpeta del Backend y ajusta tu cadena de conexión:
    ```json
    "DefaultConnection": "Server=TU_SERVIDOR;Database=SecureBankDB;Trusted_Connection=True;..."
    ```

3.  **Aplicar Migraciones:**
    Desde la consola de administración de paquetes o la terminal en la raíz del backend, ejecuta:
    ```bash
    dotnet ef database update
    ```

4.  **Ejecutar el Proyecto:**
    * Inicia el Backend desde Visual Studio.
    * Abre el archivo `index.html` en tu navegador favorito.

## 🛡️ Seguridad
Este proyecto fue diseñado con fines educativos. Los tokens JWT se almacenan en `localStorage` y las contraseñas utilizan un esquema de cifrado asimétrico para garantizar que nunca se guarden en texto plano.