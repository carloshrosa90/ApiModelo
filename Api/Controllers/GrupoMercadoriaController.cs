using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Modelo.Aplicacao.Interfaces;
using Modelo.Aplicacao.Utilitarios.Modelo;
using Modelo.Dominio.Entidade;

namespace Modelo.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class GrupoMercadoriaController : ControllerBase
    {
        private readonly IGrupoMercadoriaServico _grupoMercadoriaServico;

        public GrupoMercadoriaController(IGrupoMercadoriaServico grupoMercadoriaService)
        {
            _grupoMercadoriaServico = grupoMercadoriaService;
        }

        /// <summary>
        /// Consulta grupos de mercadoria. Se o nome não for informado, retorna todos os grupos.
        /// </summary>
        /// <param name="grupoMercadoria"></param>
        /// <response code="200">Retorna a lista de grupos de mercadoria encontrados</response>
        /// <response code="400">Se houver erro na requisição ou nenhum grupo for encontrado</response>
        /// <response code="500">Se ocorrer um erro interno no servidor</response>
        [HttpGet("listar")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status500InternalServerError)]
        public IActionResult Listar([FromQuery] GrupoMercadoria grupoMercadoria)
        {
            try
            {
                var (sucesso, mensagem, retorno) = _grupoMercadoriaServico.Listar(grupoMercadoria);

                if (!sucesso)
                    return BadRequest(ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Falha na consulta de grupos de mercadoria", mensagem));

                return Ok(ApiResposta<IEnumerable<GrupoMercadoria>>.SuccessoResposta("Consulta de grupos de mercadoria realizada com sucesso", retorno));
            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }

        /// <summary>
        /// Cadastra um novo grupo de mercadoria
        /// </summary>
        /// <param name="grupoMercadoria">Dados do grupo de mercadoria a ser cadastrado</param>
        /// <response code="200">Retorna o grupo de mercadoria cadastrado</response>
        /// <response code="400">Se houver erro na requisição ou dados inválidos</response>
        /// <response code="500">Se ocorrer um erro interno no servidor</response>
        [HttpPost("cadastrar")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status500InternalServerError)]
        public IActionResult Cadastrar([FromBody] GrupoMercadoria grupoMercadoria)
        {
            try
            {
                var (sucesso, mesagem, resultado) = _grupoMercadoriaServico.Cadastrar(grupoMercadoria);

                if (!sucesso)
                    return BadRequest(ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Falha no cadastro", mesagem));

                return Ok(ApiResposta<GrupoMercadoria>.SuccessoResposta("Grupo de mercadoria cadastrado com sucesso", resultado));
            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }

        /// <summary>
        /// Edita um grupo de mercadoria existente
        /// </summary>
        /// <param name="grupoMercadoria">Dados a serem atualizados</param>
        /// <response code="200">Retorna o grupo de mercadoria atualizado</response>
        /// <response code="400">Se houver erro na requisição, dados inválidos ou grupo não encontrado</response>
        /// <response code="500">Se ocorrer um erro interno no servidor</response>
        [HttpPut("editar")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status500InternalServerError)]
        public IActionResult Editar([FromBody] GrupoMercadoria grupoMercadoria)
        {
            try
            {
                var (sucesso, messagem, resultado) = _grupoMercadoriaServico.Editar(grupoMercadoria);

                if (!sucesso)
                    return BadRequest(ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Falha na edição", messagem));

                return Ok(ApiResposta<GrupoMercadoria>.SuccessoResposta("Grupo de mercadoria editado com sucesso", resultado));
            }
            catch (Exception excecao)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Erro interno do servidor", excecao.Message));
            }
        }

        /// <summary>
        /// Exclui logicamente um grupo de mercadoria (altera o status para inativo)
        /// </summary>
        /// <param name="grupoMercadoria">Código do grupo de mercadoria a ser excluído</param>
        /// <response code="200">Retorna o grupo de mercadoria excluído</response>
        /// <response code="400">Se houver erro na requisição ou dados inválidos</response>
        /// <response code="500">Se ocorrer um erro interno no servidor</response>
        [HttpDelete("excluir")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<GrupoMercadoria>>), StatusCodes.Status500InternalServerError)]
        public IActionResult Excluir([FromBody] GrupoMercadoria grupoMercadoria)
        {
            try
            {
                var (sucesso, mensagem, resultado) = _grupoMercadoriaServico.Excluir(grupoMercadoria);

                if (!sucesso)
                    return BadRequest(ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta("Falha na exclusão", mensagem));

                return Ok(ApiResposta<bool>.SuccessoResposta("Grupo de mercadoria excluído com sucesso",  resultado));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ApiResposta<IEnumerable<GrupoMercadoria>>.ErroResposta($"Erro interno do servidor", ex.Message));
            }
        }
    }
}
