

using Modelo.Aplicacao.Interfaces;
using Modelo.Dominio.Entidade;
using Modelo.Dominio.Interfaces;

namespace Modelo.Aplicacao.Servico
{
    public class GrupoMercadoriaServico : IGrupoMercadoriaServico
    {
        private readonly IGrupoMercadoriaRepository _grupoMercadoriaRepository;
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

        public GrupoMercadoriaServico(IUnidadeDeTrabalho unitOfWork, IGrupoMercadoriaRepository grupoMercadoriaRepository)
        {
            _grupoMercadoriaRepository = grupoMercadoriaRepository;
            _unidadeDeTrabalho = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public (bool sucesso, string mensagem, IEnumerable<GrupoMercadoria> resultado) Listar(GrupoMercadoria grupoMercadoria)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                var grupos = _grupoMercadoriaRepository.Listar(grupoMercadoria);

                if (!grupos.Any())
                {
                    _unidadeDeTrabalho.Reverter();
                    return (false, "Nenhum grupo de mercadoria encontrado", Enumerable.Empty<GrupoMercadoria>());
                }

                _unidadeDeTrabalho.ConfirmarTransacao();

                return (true, "Consulta realizada com sucesso", grupos);

            }
            catch (Exception ex)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno ao consultar grupos de mercadoria: {ex.Message}", Enumerable.Empty<GrupoMercadoria>());
            }
        }

        public (bool sucesso, string mensagem, GrupoMercadoria resultado) Cadastrar(GrupoMercadoria grupoMercadoria)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                grupoMercadoria.Validar();

                var grupoAdicionado = _grupoMercadoriaRepository.Cadastrar(grupoMercadoria);

                _unidadeDeTrabalho.ConfirmarTransacao();

                return (true, "Grupo de mercadoria cadastrado com sucesso", grupoAdicionado);
            }
            catch (Exception ex)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno ao cadastrar grupo de mercadoria: {ex.Message}", new GrupoMercadoria { });
            }
        }

        public (bool sucesso, string mensagem, GrupoMercadoria resultado) Editar(GrupoMercadoria grupoMercadoria)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                grupoMercadoria.Validar();

                var grupoAtualizado = _grupoMercadoriaRepository.Editar(grupoMercadoria);

                _unidadeDeTrabalho.ConfirmarTransacao();

                return (true, "Consulta realizada com sucesso", grupoAtualizado);
            }
            catch (Exception ex)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno ao editar grupo de mercadoria: {ex.Message}", new GrupoMercadoria { });
            }
        }

        public (bool sucesso, string mensagem, bool resultado) Excluir(GrupoMercadoria grupoMercadoria)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                if (_grupoMercadoriaRepository.Excluir(grupoMercadoria) == false)
                    return (false, "Grupo de mercadoria não foi excluído.", false);

                _unidadeDeTrabalho.ConfirmarTransacao();

                return (true, "Grupo de mercadoria excluído com sucesso", true);
            }
            catch (Exception ex)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno ao excluir grupo de mercadoria: {ex.Message}", false);
            }
        }
    }
}