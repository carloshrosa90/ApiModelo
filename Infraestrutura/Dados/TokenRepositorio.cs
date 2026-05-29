using System.Data;
using Dapper;
using Microsoft.Extensions.Primitives;
using Modelo.Dominio.Entidade;
using Modelo.Dominio.Interfaces;
using Modelo.Utilitarios.Enum;

namespace Modelo.Infraestrutura.Dados
{
    public class TokenRepositorio : ITokenRepositorio
    {
        private readonly IUnidadeDeTrabalho _unitOfWork;

        public TokenRepositorio(IUnidadeDeTrabalho unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public void SetTransaction(IDbTransaction? transaction)
        {
            // A transação é gerenciada pelo UnidadeDeTrabalho
        }

        public ConfiguracaoToken ConsultarPorRefreshToken(string refreshToken)
        {
            try
            {
                var sql = "stpCalConfTokenApiCadastro";
                var result = _unitOfWork._conexao.QueryFirstOrDefault<ConfiguracaoToken>( sql, new { vlrRefreshToken = refreshToken, operacao = TipoOperacaoCrudEnum.SELELECIONAR_TOKEN_ATUALIZACAO.GetHashCode()}, transaction: _unitOfWork._transacao);

                if (result != null)
                    return result;

                return new ConfiguracaoToken { };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ConfiguracaoToken ConsultarPorUsuario(int codUsuario)
        {
            var sql = "stpCalConfTokenApiCadastro";

            var result = _unitOfWork._conexao.QueryFirstOrDefault<ConfiguracaoToken>( sql, new { CodUsuario = codUsuario, operacao = TipoOperacaoCrudEnum.SELECIONAR_TODOS.GetHashCode()}, transaction: _unitOfWork._transacao
            );

            if (result != null)
                return result;

            return new ConfiguracaoToken { };
        }

        public async Task Salvar(ConfiguracaoToken configuracaoToken)
        {
            var sql = "stpCalConfTokenApiCadastro";

            await _unitOfWork._conexao.ExecuteAsync( sql, new { operacao = TipoOperacaoCrudEnum.INSERIR.GetHashCode(), configuracaoToken.CodUsuario, configuracaoToken.VlrRefreshToken, configuracaoToken.DatExpiraRefreshToken}, transaction: _unitOfWork._transacao
            );
        }

        public async Task Atualizar(ConfiguracaoToken configuracaoToken)
        {
            var sql = "stpCalConfTokenApiCadastro";

            await _unitOfWork._conexao.ExecuteAsync(sql, new { operacao = TipoOperacaoCrudEnum.ATUALUZAR.GetHashCode(),configuracaoToken.CodUsuario, configuracaoToken.VlrRefreshToken, configuracaoToken.DatExpiraRefreshToken }, transaction: _unitOfWork._transacao
            );
        }

        public async Task Deletar(int codUsuario)
        {
            var sql = "stpCalConfTokenApiCadastro";

            await _unitOfWork._conexao.ExecuteAsync(sql, new { operacao = TipoOperacaoCrudEnum.DELETAR.GetHashCode(),CodUsuario = codUsuario},transaction: _unitOfWork._transacao
            );
        }

        public IEnumerable<ConfiguracaoToken> Listar(ConfiguracaoToken entity)
        {
            var sql = "stpCalConfTokenApiCadastro";

            return _unitOfWork._conexao.Query<ConfiguracaoToken>(sql, new {vlrRefreshToken = entity.VlrRefreshToken, operacao = TipoOperacaoCrudEnum.SELELECIONAR_TOKEN_ATUALIZACAO.GetHashCode()},transaction: _unitOfWork._transacao
            );

        }

        public ConfiguracaoToken Cadastrar(ConfiguracaoToken entity)
        {
            var sql = "stpCalConfTokenApiCadastro";

            var retorno = _unitOfWork._conexao.QueryFirst<ConfiguracaoToken>(sql, new {operacao = TipoOperacaoCrudEnum.INSERIR.GetHashCode(), codUsuario = entity.CodUsuario, vlrRefreshToken = entity.VlrRefreshToken,datExpiraRefreshToken = entity.DatExpiraRefreshToken},transaction: _unitOfWork._transacao);

            if (retorno == null)
                return new ConfiguracaoToken { };

            return retorno;
        }

        public ConfiguracaoToken Editar(ConfiguracaoToken configuracaoToken)
        {
            var sql = "stpCalConfTokenApiCadastro";
            return _unitOfWork._conexao.QueryFirst<ConfiguracaoToken>( sql, new { operacao = TipoOperacaoCrudEnum.ATUALUZAR.GetHashCode(), CodUsuario = configuracaoToken.CodUsuario, vlrRefreshToken = configuracaoToken.VlrRefreshToken,datExpiraRefreshToken = configuracaoToken.DatExpiraRefreshToken },transaction: _unitOfWork._transacao);
        }

        public bool Excluir(ConfiguracaoToken configuracaoToken)
        {
            var sql = "stpCalConfTokenApiCadastro";

            return _unitOfWork._conexao.QueryFirst<bool>(sql, new { operacao = TipoOperacaoCrudEnum.DELETAR.GetHashCode(), CodUsuario = configuracaoToken?.Usuario?.CodUsuario }, transaction: _unitOfWork._transacao);
        }
    }
}