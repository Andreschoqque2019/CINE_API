using Microsoft.EntityFrameworkCore;
using API_CINE.Data;
using API_CINE.Models;

namespace API_CINE.Repository;

public class RefreshTokenRepository(AppDbContext _contexto) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> ObtenerPorHashAsync(string hash)
        => await _contexto.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == hash);

    public async Task AgregarAsync(RefreshToken token)
    {
        _contexto.RefreshTokens.Add(token);
        await _contexto.SaveChangesAsync();
    }

    public async Task GuardarAsync() => await _contexto.SaveChangesAsync();
}
