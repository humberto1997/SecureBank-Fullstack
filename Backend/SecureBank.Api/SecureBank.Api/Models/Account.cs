using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SecureBank.Api.Models
{
    // Esta clase define cómo se verá la tabla de Cuentas en la base de datos
    public class Account
    {
        [Key] // Esto le dice a la base que este es el ID único (la llave primaria)
        public int Id { get; set; }

        // Aquí guardamos el pisto. El "decimal(18,2)" es para que acepte centavos correctamente
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        // Relación con el Usuario: Este ID nos dice a quién le pertenece esta cuenta
        public int UserId { get; set; }

        // Esta parte es para que Entity Framework sepa que esta cuenta está amarrada a un Usuario
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
    }
}