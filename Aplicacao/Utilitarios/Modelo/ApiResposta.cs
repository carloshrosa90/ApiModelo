using System.Text.Json.Serialization;

namespace Modelo.Aplicacao.Utilitarios.Modelo
{
    public class ApiResposta<T>
    {
        [JsonPropertyName("Sucesso")]
        public bool Successo { get; set; }

        [JsonPropertyName("Erro")]
        public List<string> Erro { get; set; } = new List<string>();

        [JsonPropertyName("Mensagem")]
        public string Messagem { get; set; } = string.Empty;

        [JsonPropertyName("Dados")]
        public T? Dado { get; set; }

        [JsonPropertyName("DataHora")]
        public DateTime DataHora { get; set; } = DateTime.UtcNow;

        public ApiResposta()
        {
        }

        public ApiResposta(bool sucesso, string mensagem, T? dado = default)
        {
            Successo = sucesso;
            Messagem = mensagem;
            Dado = dado;
        }

        public static ApiResposta<T> SuccessoResposta(string mesagem, T? dado = default)
        {
            return new ApiResposta<T>(true, mesagem, dado);
        }

        public static ApiResposta<T> ErroResponse(string messagem, List<string>? erro = null)
        {
            var resposta = new ApiResposta<T>(false, messagem);
            if (erro != null)
            {
                resposta.Erro.AddRange(erro);
            }
            return resposta;
        }

        public static ApiResposta<T> ErroResposta(string messagem, string erro)
        {
            var resposta = new ApiResposta<T>(false, messagem);
            resposta.Erro.Add(erro);
            return resposta;
        }

        public void AdicionarErro(string erro)
        {
            if (!string.IsNullOrEmpty(erro))
            {
                Erro.Add(erro);
            }
        }

        public void AdicionarErros(IEnumerable<string> erros)
        {
            if (erros != null)
            {
                Erro.AddRange(erros.Where(e => !string.IsNullOrEmpty(e)));
            }
        }
    }

    public class ApiResposta : ApiResposta<object>
    {
        public ApiResposta() : base()
        {
        }

        public ApiResposta(bool successo, string messagem) : base(successo, messagem)
        {
        }

        public static ApiResposta SuccessoResposta(string messagem)
        {
            return new ApiResposta(true, messagem);
        }

        public static ApiResposta ErroResposta(string messagem, List<string>? errors = null)
        {
            var resposta = new ApiResposta(false, messagem);
            if (errors != null)
            {
                resposta.Erro.AddRange(errors);
            }
            return resposta;
        }
    }
} 