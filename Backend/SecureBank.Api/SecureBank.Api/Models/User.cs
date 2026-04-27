namespace SecureBank.Api.Models
{
    // Esta clase define la tabla de Usuarios en la base de datos
    public class User
    {
        // El número único que identifica a cada usuario
        public int Id { get; set; }

        // El nombre que el usuario eligió para entrar al sistema
        public string Username { get; set; } = string.Empty;

        // La clave ya encriptada (en forma de bytes) para que nadie la vea
        public byte[] PasswordHash { get; set; } = new byte[0];

        // La "llave" secreta que sirve para verificar la encriptación
        public byte[] PasswordSalt { get; set; } = new byte[0];

        // El correo electrónico que el usuario registró
        public string Email { get; set; } = string.Empty;
    }
}