using System.Data;
using Microsoft.Data.SqlClient;
namespace Modelo.Infraestrutura.Dados
{
    public class DbConexaoFactory
    {
        private readonly string _connectionString;

        public DbConexaoFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CriarConexao()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
