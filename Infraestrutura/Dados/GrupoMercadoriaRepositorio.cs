using System.Data;
using Dapper;
using Modelo.Dominio.Entidade;
using Modelo.Dominio.Interfaces;

namespace Modelo.Infraestrutura.Dados
{

    public class GrupoMercadoriaRepositorio : IGrupoMercadoriaRepository
    {
        private readonly IUnidadeDeTrabalho _unitOfWork;

    
        public GrupoMercadoriaRepositorio(IUnidadeDeTrabalho unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void SetTransaction(IDbTransaction? transaction)
        {
            // A transação é gerenciada pelo UnidadeDeTrabalho
        }

        public GrupoMercadoria Cadastrar(GrupoMercadoria grupoMercadoria)
        {
            var sql = @"
                INSERT INTO tblCadGrupoMercadorias (nomGrupoMercadoria, staAtivo) 
                VALUES (@nomGrupoMercadoria, @staAtivo);
                SELECT codGrupoMercadoria, nomGrupoMercadoria, staAtivo 
                FROM tblCadGrupoMercadorias 
                WHERE codGrupoMercadoria = SCOPE_IDENTITY()";

            return _unitOfWork._conexao.QueryFirst<GrupoMercadoria>(sql, grupoMercadoria, _unitOfWork._transacao);
        }

        public IEnumerable<GrupoMercadoria> Listar(GrupoMercadoria grupoMercadoria)
        {
            var sql = @"
                SELECT codGrupoMercadoria, nomGrupoMercadoria, staAtivo 
                FROM tblCadGrupoMercadorias 
                WHERE (@codGrupoMercadoria IS NULL OR codGrupoMercadoria = @codGrupoMercadoria)
                AND (@nomGrupoMercadoria IS NULL OR nomGrupoMercadoria LIKE '%' + @nomGrupoMercadoria + '%')
                AND (@staAtivo IS NULL OR staAtivo = @staAtivo)
                ORDER BY nomGrupoMercadoria";

            return _unitOfWork._conexao.Query<GrupoMercadoria>(sql, grupoMercadoria, _unitOfWork._transacao);
        }

        public GrupoMercadoria Editar(GrupoMercadoria grupoMercadoria)
        {
            var sql = @"
                UPDATE tblCadGrupoMercadorias 
                SET nomGrupoMercadoria = @nomGrupoMercadoria, 
                staAtivo = @staAtivo 
                WHERE codGrupoMercadoria = @codGrupoMercadoria;
                SELECT codGrupoMercadoria, nomGrupoMercadoria, staAtivo 
                FROM tblCadGrupoMercadorias 
                WHERE codGrupoMercadoria = @codGrupoMercadoria";

            return _unitOfWork._conexao.QueryFirst<GrupoMercadoria>(sql,grupoMercadoria,transaction: _unitOfWork._transacao);
        }

        public bool Excluir(GrupoMercadoria grupoMercadoria)
        {
            var sql = @"
                UPDATE tblCadGrupoMercadorias 
                SET staAtivo = 0 
                WHERE codGrupoMercadoria = @codGrupoMercadoria;
                SELECT codGrupoMercadoria, nomGrupoMercadoria, staAtivo 
                FROM tblCadGrupoMercadorias 
                WHERE codGrupoMercadoria = @codGrupoMercadoria";

            _unitOfWork._conexao.QueryFirst<GrupoMercadoria>(sql, grupoMercadoria, transaction: _unitOfWork._transacao);
            return true;
        }
    }
}