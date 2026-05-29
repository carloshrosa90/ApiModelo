using Microsoft.AspNetCore.Mvc;
using Modelo.Aplicacao.DTOs.Resposta.Autenticacao;
using Modelo.Dominio.Entidade;
using Modelo.Aplicacao.Interfaces;
using Modelo.Aplicacao.Utilitarios.Modelo;

namespace Modelo.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoServico _autenticacaoServico;

        public AutenticacaoController(IAutenticacaoServico autenticacaoServico)
        {
            _autenticacaoServico = autenticacaoServico;
        }

        /// <summary>
        /// Realiza a autenticação do usuário via OAuth 2.0
        /// </summary>
        /// <param name="login">Usuário e senha do usuário</param>
        /// <returns>Token de acesso e informações do usuário no formato OAuth 2.0</returns>
        /// <response code="200">Autenticação realizada com sucesso</response>
        /// <response code="401">Credenciais inválidas ou usuário sem acesso</response>
        /// <response code="400">Requisição inválida</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("token")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<AutenticacaoRespostaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<string>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<string>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<string>>), StatusCodes.Status500InternalServerError)]
        public IActionResult Token([FromBody] Login login)
        {
            try
            {
                var (sucesso, mensagem, resultado) = _autenticacaoServico.Autenticar(login);

                if (!sucesso)
                    return Unauthorized(ApiResposta<IEnumerable<string>>.ErroResposta("Falha no login", mensagem));

                return Ok(ApiResposta<AutenticacaoRespostaDto>.SuccessoResposta("Autenticação realizada com sucesso", resultado));

            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResposta<IEnumerable<string>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }

        /// <summary>
        /// Atualiza o token de acesso usando o refresh token
        /// </summary>
        /// <param name="configuracaoToken">Token de atualização</param>
        /// <returns>Novo token de atualização e refresh token no formato OAuth 2.0</returns>
        /// <response code="200">Token atualizado com sucesso</response>
        /// <response code="401">Token de atualização inválido ou expirado</response>
        /// <response code="400">Requisição inválida</response>
        /// <response code="500">Erro interno do servidor</response>
        [HttpPost("token/atualizar-token")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<AutenticacaoRespostaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<ConfiguracaoToken>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<ConfiguracaoToken>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<ConfiguracaoToken>>), StatusCodes.Status500InternalServerError)]
        public IActionResult AtualizarToken([FromBody] ConfiguracaoToken configuracaoToken)
        {
            try
            {
                var (successo, mensagem, resultado) = _autenticacaoServico.AtualizarToken(configuracaoToken);

                if (!successo)
                    return Unauthorized(ApiResposta<IEnumerable<AutenticacaoRespostaDto>>.ErroResposta("Falha no cadastro", mensagem));
              
                return Ok(ApiResposta<AutenticacaoRespostaDto>.SuccessoResposta("Autenticação realizada com sucesso", resultado));

            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResposta<IEnumerable<ApiResposta>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }
    }
}