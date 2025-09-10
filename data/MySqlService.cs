using System.Data;
using MySql.Data.MySqlClient;
using Dapper;
using CP04.Models;

namespace CP04.Data
{
    public class MySqlService
    {
        private readonly string _connectionString;

        public MySqlService(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new MySqlConnection(_connectionString);

        public async Task<Usuario> BuscarUsuarioPorEmailAsync(string email)
        {
            using var conn = Connection;
            string sql = "SELECT * FROM usuarios WHERE email = @Email LIMIT 1;";
            return await conn.QueryFirstOrDefaultAsync<Usuario>(sql, new { Email = email });
        }

        public async Task AtualizarUltimoAcessoAsync(int id)
        {
            using var conn = Connection;
            string sql = "UPDATE usuarios SET UltimoAcesso = @UltimoAcesso WHERE Id = @Id;";
            await conn.ExecuteAsync(sql, new { UltimoAcesso = DateTime.UtcNow, Id = id });
        }
    }
}