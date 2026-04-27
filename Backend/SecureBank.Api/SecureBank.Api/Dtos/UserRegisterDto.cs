namespace SecureBank.Api.Dtos
{
    // Este objeto sirve para capturar los datos cuando alguien se registra por primera vez
    public class UserRegisterDto
    {
        // El nombre de usuario que el cliente quiere usar
        public required string Username { get; set; }

        // El correo electrónico para contactar al usuario
        public required string Email { get; set; }

        // La contraseña que el usuario elija (después la encriptamos en el controlador)
        public required string Password { get; set; }
    }
}