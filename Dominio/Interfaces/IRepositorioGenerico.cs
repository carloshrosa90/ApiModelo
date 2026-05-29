
namespace Modelo.Dominio.Interfaces
{
    public interface IRepositorioGenerico<T> where T : class
    {
        IEnumerable<T> Listar(T entity);

        T Cadastrar(T entity);

        T Editar(T entity);

        bool Excluir(T entity);
    }
} 