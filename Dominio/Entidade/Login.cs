using Modelo.Dominio.Excecao;
using System.ComponentModel.DataAnnotations;

namespace Modelo.Dominio.Entidade
{
    public class Login
    {
        public string Usuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;

        public void Validar()
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(Usuario))
                erros.Add("Usuário é obrigatório");
            else if (Usuario.Length < 2 )
                erros.Add("Usuário deve conter pelo menos 2 caracteres.");

            if (string.IsNullOrWhiteSpace(Senha))
                erros.Add("senha é obrigatório");
            else if (Senha.Length < 2)
                erros.Add("senha deve conter pelo menos 2 caracteres");

            if (erros.Any())
            {
                throw new DominioException($"{string.Join("; ", erros)}");
            }
        }
    }
}
