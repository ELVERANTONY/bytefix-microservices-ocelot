using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ByteFix.Datos.Repositories;
using ByteFix.Entidades.DTOs;
using ByteFix.Entidades.Entities;
using ByteFix.Entidades.Exceptions;
using Microsoft.IdentityModel.Tokens;

namespace ByteFix.Negocio.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly JwtOpciones _jwt;

    public AuthService(IUsuarioRepository usuarioRepository, JwtOpciones jwt)
    {
        _usuarioRepository = usuarioRepository;
        _jwt = jwt;
    }

    public async Task RegistrarAsync(RegistroDto dto)
    {
        var existente = await _usuarioRepository.ObtenerPorCorreoAsync(dto.Correo);
        if (existente != null)
        {
            throw new ReglaNegocioException($"Ya existe un usuario con el correo '{dto.Correo}'.");
        }

        var usuario = new Usuario
        {
            Correo = dto.Correo.Trim().ToLower(),
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave),
            Rol = "Tecnico", // El servidor decide el rol por defecto en el registro público
            FechaRegistro = DateTime.UtcNow
        };

        await _usuarioRepository.AgregarAsync(usuario);
        await _usuarioRepository.GuardarCambiosAsync();
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarioRepository.ObtenerPorCorreoAsync(dto.Correo);
        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash))
        {
            return null; // Login 401 si el correo no existe o si la clave es incorrecta
        }

        return GenerarToken(usuario);
    }

    private TokenDto GenerarToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim("rol", usuario.Rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Clave));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expira = DateTime.UtcNow.AddMinutes(_jwt.Minutos);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: _jwt.Emisor,
            audience: _jwt.Audiencia,
            claims: claims,
            expires: expira,
            signingCredentials: creds
        );

        return new TokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor),
            Expiracion = expira
        };
    }
}
