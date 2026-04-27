using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureBank.Api.Data;
using SecureBank.Api.Dtos;
using SecureBank.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SecureBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserRegisterDto request)
        {
            // Primero chequeamos que el nombre de usuario no esté ya ocupado
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest("El usuario ya existe.");
            }

            // Usamos HMACSHA512 para encriptar la clave de forma segura
            using var hmac = new HMACSHA512();

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                // Guardamos la clave como un hash para no tenerla en texto plano
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password)),
                PasswordSalt = hmac.Key
            };

            // Guardamos el nuevo usuario en la base de datos
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // --- REGALO DE BIENVENIDA ---
            // Le creamos su cuenta de un solo y le regalamos los 500 pesos para que empiece
            var newAccount = new Account
            {
                UserId = user.Id,
                Balance = 500.00m
            };

            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();

            return Ok("¡Usuario registrado y cuenta creada con $500 de regalo!");
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(UserLoginDto request)
        {
            // Buscamos si el usuario existe en la base
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                return BadRequest("Usuario o contraseña incorrectos.");
            }

            // Comparamos la clave que puso con el hash que tenemos guardado
            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password));

            // Revisamos cada byte para ver si de verdad coinciden
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i])
                {
                    return BadRequest("Usuario o contraseña incorrectos.");
                }
            }

            // Si todo sale bien, le mandamos el token para que entre
            return Ok(CreateToken(user));
        }

        // Esta función arma el token JWT
        private string CreateToken(User user)
        {
            // Metemos los datos del usuario en el token (ID y nombre)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };

            // Agarramos la clave secreta que pusimos en el appsettings
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("AppSettings:Token").Value!));

            // Definimos cómo vamos a firmar el token
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            // Configuramos el token: quién es, cuánto va a durar y la firma
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1), // Vence en un día
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Lo regresamos ya convertido en texto
            return tokenHandler.WriteToken(token);
        }
    }
}