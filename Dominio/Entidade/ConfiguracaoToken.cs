using Modelo.Dominio.Excecao;
using Modelo.Dominio.Interfaces;
using System.Text.Json.Serialization;

namespace Modelo.Dominio.Entidade
{
    public class ConfiguracaoToken
    {
        [JsonIgnore]
        public int? CodConfTokenApiCadastro { get; set; }
        
        [JsonIgnore]
        public int CodUsuario { get; set; }
        
        public string? VlrRefreshToken { get; set; } = string.Empty;

        [JsonIgnore]
        public DateTime? DatExpiraRefreshToken { get; set; }
        
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        public void ValidaAutenticacao(ConfiguracaoToken ConfiguracaoToken)
        {
            if (ConfiguracaoToken.CodConfTokenApiCadastro == null)
                throw new DominioException(string.Join(", ", "Autenticação inexistente"));
        }

        public void ValidaRefreshToken()
        {
            var erro = new List<string>();

            if (String.IsNullOrEmpty(VlrRefreshToken))
                erro.Add("Refresh-token inválido ou expirado. Refaça a autenticação pelo endpoint: /apiu/Autenticacao/token enviando o Login/Senha");

            if (erro.Any())
                throw new DominioException(string.Join(", ", erro));
        }

        public bool ValidaSeExpirou()
        {
            if (!DatExpiraRefreshToken.HasValue || DatExpiraRefreshToken <= DateTime.UtcNow)
            {
                return true;
            }
            return false;
        }
    }
}