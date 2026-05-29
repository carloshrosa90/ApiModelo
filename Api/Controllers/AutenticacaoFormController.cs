using Microsoft.AspNetCore.Mvc;
using Modelo.Aplicacao.DTOs.Resposta.Autenticacao;
using Modelo.Aplicacao.Interfaces;
using Modelo.Aplicacao.Utilitarios.Modelo;
using Modelo.Dominio.Entidade;

namespace Modelo.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AutenticacaoFormController : ControllerBase
    {
        private readonly IAutenticacaoServico _authServico;

        public AutenticacaoFormController(IAutenticacaoServico authServico)
        {
            _authServico = authServico ?? throw new ArgumentNullException(nameof(authServico));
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
        [Consumes("application/x-www-form-urlencoded")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(AutenticacaoRespostaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResposta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta), StatusCodes.Status500InternalServerError)]
        public IActionResult Token([FromForm] Login login)
        {
            try
            {
                var (sucesso, mensagem, resultado) = _authServico.Autenticar(login);

                if (!sucesso)
                    return StatusCode(StatusCodes.Status401Unauthorized, ApiResposta<IEnumerable<Login>>.ErroResposta("Autenticação nao autorizada", string.Empty));

                return Ok(resultado);
            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResposta<IEnumerable<Login>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }

        // <summary>
        // Atualiza o token de acesso usando o refresh token
        // </summary>
        // <param name="configuracaoToken">Token de atualização</param>
        // <returns>Novo token de atualização e refresh token no formato OAuth 2.0</returns>
        // <response code="200">Token atualizado com sucesso</response>
        // <response code="401">Token de atualização inválido ou expirado</response>
        // <response code="400">Requisição inválida</response>
        // <response code="500">Erro interno do servidor</response>
        //[HttpPost("token/atualizar-token")]
        //[Consumes("application/x-www-form-urlencoded")]
        //[Produces("application/json")]
        //[ProducesResponseType(typeof(ApiResposta), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(ErroRespostaApi), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(ErroRespostaApi), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(ErroRespostaApi), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizarToken([FromForm] ConfiguracaoToken configuracaoToken)
        //{
        //    try
        //    {
        //        var (sucesso, mensagem, retorno) = _authServico.AtualizarToken(configuracaoToken);

        //        if (!sucesso)
        //            return Unauthorized(new ErroRespostaApi { Mensagem = mensagem });

        //        return Ok(retorno);
        //    }
        //    catch (Exception excecao)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ApiResposta<IEnumerable<Login>>.ErroResposta("Erro interno do servidor", excecao.Message));
        //    }
        //}
    }
}