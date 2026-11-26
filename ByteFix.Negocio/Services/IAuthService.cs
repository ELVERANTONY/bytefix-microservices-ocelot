using ByteFix.Entidades.DTOs;

namespace ByteFix.Negocio.Services;

public interface IAuthService
{
    Task RegistrarAsync(RegistroDto dto);
    Task<TokenDto?> LoginAsync(LoginDto dto);
}
