namespace SecureBank.Api.Models
{
    // Este objeto sirve para recibir los datos cuando alguien quiere mandar pisto
    public class TransferDto
    {
        // El nombre de usuario de la persona que va a recibir el dinero
        public string ToUsername { get; set; } = string.Empty;

        // La cantidad de dinero que se va a transferir
        public decimal Amount { get; set; }
    }
}