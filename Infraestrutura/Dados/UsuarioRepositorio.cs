using System.Data;
using Dapper;
using Modelo.Aplicacao.Utilitario.Helpers;
using Modelo.Dominio.Entidade;
using Modelo.Dominio.Interfaces;

namespace Modelo.Infraestrutura.Dados
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
        private readonly IIpHelper _ipHelper;

        public UsuarioRepositorio(IUnidadeDeTrabalho unitOfWork, IIpHelper ipHelper)
        {
            _unidadeDeTrabalho = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _ipHelper = ipHelper ?? throw new ArgumentNullException(nameof(ipHelper));
        }

        public void SetTransaction(IDbTransaction? transaction)
        {
            // A transação é gerenciada pelo UnidadeDeTrabalho
        }

        public IEnumerable<Usuario> ListarPorLogin(Login login)
        {
            var sql = "StpCalUsuariosLogin";
            return _unidadeDeTrabalho._conexao.Query<Usuario>(sql, new { codCpf = login.Usuario, pwdLoginUsuario = login.Senha, codIp = _ipHelper?.ObterIpCliente() ?? string.Empty }, transaction: _unidadeDeTrabalho._transacao);
        }
    
        public IEnumerable<Usuario> Listar(Usuario usuario)
        {
            var sql = "";
            return _unidadeDeTrabalho._conexao.Query<Usuario>( sql,usuario,transaction: _unidadeDeTrabalho._transacao );
        }

        public Usuario Cadastrar(Usuario usuario)
        {
            var sql = "";
            return  _unidadeDeTrabalho._conexao.QueryFirst(sql, usuario, _unidadeDeTrabalho._transacao);
        }

        public Usuario Editar(Usuario usuario)
        {
            var sql = "";
            return _unidadeDeTrabalho._conexao.QueryFirst<Usuario>(sql, usuario, _unidadeDeTrabalho._transacao);
        }

        public bool Excluir(Usuario usuario)
        {
            var sql = "";
            return _unidadeDeTrabalho._conexao.QueryFirst(sql, usuario, _unidadeDeTrabalho._transacao 
            );
        }
    }
} 