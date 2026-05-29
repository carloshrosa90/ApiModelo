using Modelo.Dominio.Entidade;

namespace Modelo.Aplicacao.Interfaces
{
    public interface IGrupoMercadoriaServico
    {
        (bool sucesso, string mensagem, IEnumerable<GrupoMercadoria> resultado) Listar(GrupoMercadoria grupoMercadoria);

        (bool sucesso, string mensagem, GrupoMercadoria resultado) Cadastrar(GrupoMercadoria request);

        (bool sucesso, string mensagem, GrupoMercadoria resultado) Editar(GrupoMercadoria request);
        
        (bool sucesso, string mensagem, bool resultado) Excluir(GrupoMercadoria grupoMercadoria);
    }
}