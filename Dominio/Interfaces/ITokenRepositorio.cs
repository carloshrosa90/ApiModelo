

using Modelo.Dominio.Entidade;

namespace Modelo.Dominio.Interfaces
{
    public interface ITokenRepositorio : IRepositorioGenerico<ConfiguracaoToken>
    {
        ConfiguracaoToken ConsultarPorRefreshToken(string refreshToken);
        ConfiguracaoToken ConsultarPorUsuario(int codUsuario);
    }
} 