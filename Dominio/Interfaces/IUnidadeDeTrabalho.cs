using System.Data;

namespace Modelo.Dominio.Interfaces
{
    public interface IUnidadeDeTrabalho : IDisposable
    {
        IDbConnection _conexao { get; }

        IDbTransaction? _transacao { get; }
        
        void IniciarTansacao();

        void ConfirmarTransacao();

        void Reverter();

        void FecharConexao();
    }
} 


