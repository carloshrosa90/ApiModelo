using System.Data;
using Microsoft.Data.SqlClient;
using Modelo.Aplicacao.Utilitario.Helpers;
using Modelo.Dominio.Interfaces;

namespace Modelo.Infraestrutura.Dados
{
    public class UnidadeDeTrabalho : IUnidadeDeTrabalho
    {
        public IDbConnection _conexao { get; }

        public IDbTransaction? _transacao { get; private set; }

        public IUsuarioRepositorio UsuarioRepository { get; private set; }

        public ITokenRepositorio ConfiguracaoTokenRepository { get; private set; }

        public IGrupoMercadoriaRepository GrupoMercadoriaRepository { get; private set; }

        public UnidadeDeTrabalho(SqlConnection connection, IIpHelper ipHelper)
        {
            _conexao = connection ?? throw new ArgumentNullException(nameof(connection));

            // Inicializa os repositórios com a conexão compartilhada e transação inicial (null)
            // Todos os repositórios compartilham a mesma conexão para otimizar recursos
            //FichaPessoaRepository = new FichaPessoaRepository(_conexao, _transacao);
            UsuarioRepository = new UsuarioRepositorio(this, ipHelper);
            ConfiguracaoTokenRepository = new TokenRepositorio(this);
            GrupoMercadoriaRepository = new GrupoMercadoriaRepositorio(this);
        }

        public void IniciarTansacao()
        {
            if (_conexao.State != System.Data.ConnectionState.Open)
                _conexao.Open();

            _transacao = _conexao.BeginTransaction();

            AtualizaTransacaoRepositorio();
        }

        public void ConfirmarTransacao()
        {
            try
            {
                if (_transacao != null)
                    _transacao.Commit();
            }
            catch
            {
                Reverter();
                throw;
            }
            finally
            {
                FinalizaTransacao();
            }
        }

        public void Reverter()
        {
            try
            {
                _transacao?.Rollback();
            }
            finally
            {
                FinalizaTransacao();
            }
        }

        public void FecharConexao()
        {
            if (_conexao?.State == System.Data.ConnectionState.Open)
            {
                _conexao.Close();
            }
        }

        /// <summary>
        /// Atualiza a transação em todos os repositórios para que usem a transação compartilhada.
        /// Este método é chamado quando uma nova transação é iniciada.
        /// </summary>
        private void AtualizaTransacaoRepositorio()
        {

            if (UsuarioRepository is UsuarioRepositorio usuarioRepo)
                usuarioRepo.SetTransaction(_transacao);

            if (ConfiguracaoTokenRepository is TokenRepositorio configRepo)
                configRepo.SetTransaction(_transacao);

            if (GrupoMercadoriaRepository is GrupoMercadoriaRepositorio grupoRepo)
                grupoRepo.SetTransaction(_transacao);
        }

        private void FinalizaTransacao()
        {
            _transacao?.Dispose();
            _transacao = null;
        }

        public void Dispose()
        {
            FinalizaTransacao();
            FecharConexao();
            _conexao?.Dispose();
        }
    }
}