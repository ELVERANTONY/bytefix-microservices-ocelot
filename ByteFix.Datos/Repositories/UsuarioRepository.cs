using ByteFix.Datos.Data;
using ByteFix.Entidades.Entities;
using Microsoft.EntityFrameworkCore;

namespace ByteFix.Datos.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ByteFixContext _context;

    public UsuarioRepository(ByteFixContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo.ToLower());
    }

    public async Task AgregarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
