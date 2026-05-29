using Modelo.Aplicacao.DTOs.Resposta.Autenticacao;
using Modelo.Dominio.Entidade;

namespace Modelo.Aplicacao.Interfaces
{
    public interface IAutenticacaoServico
    {
        (bool sucesso, string mensagem, AutenticacaoRespostaDto resultado) Autenticar(Login login);

        (bool sucesso, string mensagem, AutenticacaoRespostaDto resultado) AtualizarToken(ConfiguracaoToken configuracaoToken);
    }
} 