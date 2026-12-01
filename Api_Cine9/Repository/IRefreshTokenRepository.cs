using Api_Cine9.Models;

namespace Api_Cine9.Repository;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObtenerPorHashAsync(string hash);
    Task AgregarAsync(RefreshToken token);
    Task GuardarAsync();
}
