
using Modelo.Dominio.Entidade;

namespace Modelo.Dominio.Interfaces
{
    public interface IUsuarioRepositorio : IRepositorioGenerico<Usuario>
    {
        IEnumerable<Usuario> ListarPorLogin(Login login);
    }
} 