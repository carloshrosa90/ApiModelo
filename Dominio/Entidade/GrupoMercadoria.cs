

using Modelo.Dominio.Excecao;

namespace Modelo.Dominio.Entidade
{
    public class GrupoMercadoria
    {
        public int? CodGrupoMercadoria { get; set; }
        public string? NomGrupoMercadoria { get; set; }
        public bool? StaAtivo { get; set; }
    
        public void Validar()
        {
            var erros = new List<string>();

            // Validação do nome do grupo
            if (string.IsNullOrWhiteSpace(NomGrupoMercadoria))
                erros.Add("Nome do grupo de mercadoria é obrigatório");
            else if (NomGrupoMercadoria.Length < 2)
                erros.Add("Nome do grupo de mercadoria deve ter pelo menos 2 caracteres");
          
            // Validação do status
            if (StaAtivo == null)
                erros.Add("Status do grupo de mercadoria é obrigatório");
       
            // Se houver erros, lança exceção de domínio
            if (erros.Any())
                throw new DominioException($"Grupo de mercadoria inválido: {string.Join("; ", erros)}");
        }
    }
}
