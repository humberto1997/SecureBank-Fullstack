using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureBank.Api.Data;
using SecureBank.Api.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Con esto obligamos a que el usuario esté logueado para usar cualquier cosa de aquí
public class BankController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BankController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("balance")]
    public async Task<ActionResult<object>> GetBalance()
    {
        // 1. Sacamos el ID del usuario que viene metido en el Token
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return Unauthorized();

        int userId = int.Parse(userIdClaim);

        // 2. Vamos a traer la cuenta de la base de datos usando ese ID
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.UserId == userId);

        if (account == null)
        {
            return NotFound(new { message = "El usuario no tiene una cuenta asignada." });
        }

        // Devolvemos el nombre y cuánto pisto tiene guardado
        return Ok(new
        {
            usuarioId = User.FindFirstValue(ClaimTypes.Name),
            saldo = account.Balance
        });
    }

    [HttpPost("transfer")]
    public async Task<ActionResult> Transfer(TransferDto request)
    {
        // Agarramos el ID de quien está mandando el dinero
        var fromUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var strategy = _context.Database.CreateExecutionStrategy();

        // Usamos una estrategia de ejecución por si falla la conexión a la base
        return await strategy.ExecuteAsync<ActionResult>(async () =>
        {
            // Empezamos una transacción para que, si algo falla, no se pierda el pisto
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Buscamos la cuenta de quien manda y el usuario que va a recibir
                var fromAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.UserId == fromUserId);
                var toUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.ToUsername);

                // Validaciones de seguridad para que no haya errores
                if (toUser == null) return BadRequest("El usuario destino no existe.");

                var toAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.UserId == toUser.Id);

                if (fromAccount == null || toAccount == null) return BadRequest("Error en las cuentas.");
                if (fromAccount.Balance < request.Amount) return BadRequest("Saldo insuficiente.");
                if (request.Amount <= 0) return BadRequest("Monto inválido.");

                // Hacemos el movimiento: le quitamos a uno y le sumamos al otro
                fromAccount.Balance -= request.Amount;
                toAccount.Balance += request.Amount;

                // Guardamos los cambios y cerramos la transacción
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = $"Transferencia de ${request.Amount} a {request.ToUsername} exitosa." });
            }
            catch (Exception ex)
            {
                // Si algo sale mal, echamos todo para atrás (Rollback)
                await transaction.RollbackAsync();
                return BadRequest($"Error en la transacción: {ex.Message}");
            }
        });
    }
}