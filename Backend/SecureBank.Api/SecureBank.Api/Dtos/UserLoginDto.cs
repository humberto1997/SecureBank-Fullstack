namespace SecureBank.Api.Dtos
{
    // Este objeto es el que recibe los datos cuando el usuario intenta iniciar sesión
    public class UserLoginDto
    {
        // El nombre de usuario que ponen en la cajita del login
        public required string Username { get; set; }

        // La clave que el usuario escribe para entrar
        public required string Password { get; set; }
    }
}