using Microsoft.EntityFrameworkCore;
using SecureBank.Api.Models;

namespace SecureBank.Api.Data
{
    // Esta clase es la que manda a llamar a la base de datos
    public class ApplicationDbContext : DbContext
    {
        // El constructor configura la conexión usando las opciones que definimos en el Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Esta es la tabla donde se guardan todos los usuarios (nombres, claves encriptadas, etc.)
        public DbSet<User> Users { get; set; }

        // Esta es la tabla de las cuentas, donde guardamos el saldo de cada quien
        public DbSet<Account> Accounts { get; set; }
    }
}