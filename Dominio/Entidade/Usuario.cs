using Modelo.Dominio.Excecao;

namespace Modelo.Dominio.Entidade
{
    public class Usuario
    {
        public int CodUsuario { get; set; }
        public string? NomUsuario { get; set; } 
        public int CodCliente { get; set; }
        public bool StaAcesso { get; set; } = false;
        public bool StaAtivo { get; set; } = false;
        public string? NomEmail { get; set; }
        public string? CodTelefone { get; set; }



        public void Validar()
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(NomUsuario) || NomUsuario.Length < 2)
                erros.Add("Usuário deve conter pelo menos 2 caracteres.");

            if (StaAcesso == false)
                erros.Add("Usuário não tem acesso.");

            if (StaAtivo == false)
                erros.Add("Usuário inativo.");

            if (erros.Any())
                erros.Add("Usuário existente, mas sem acesso.");
        }
    }
}