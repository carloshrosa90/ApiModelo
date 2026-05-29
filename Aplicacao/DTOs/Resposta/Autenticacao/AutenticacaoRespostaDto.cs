
using Modelo.Aplicacao.DTOs.Resultado;

namespace Modelo.Aplicacao.DTOs.Resposta.Autenticacao
{
    public class AutenticacaoRespostaDto
    {
        public string? access_token { get; set; }
        public string? refresh_token { get; set; }
        public string? token_type { get; set; }
        public int? expires_in { get; set; }
        public string? scope { get; set; }
        public UsuarioDto? usuarioInfo { get; set; }
    }
}
