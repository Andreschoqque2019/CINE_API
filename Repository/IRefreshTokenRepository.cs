using API_CINE.Models;

namespace API_CINE.Repository;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObtenerPorHashAsync(string hash);
    Task AgregarAsync(RefreshToken token);
    Task GuardarAsync();
}
