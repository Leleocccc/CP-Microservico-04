using StackExchange.Redis;
using System.Text.Json;
using CP04.Models;

namespace CP04.Data
{
    public class RedisService
    {
        private readonly IDatabase _database;

        public RedisService(string connectionString)
        {
            var redis = ConnectionMultiplexer.Connect(connectionString);
            _database = redis.GetDatabase();
        }

        public async Task<Usuario> ObterUsuarioCacheAsync(string email)
        {
            var valor = await _database.StringGetAsync(email);
            if (valor.IsNullOrEmpty) return null;

            return JsonSerializer.Deserialize<Usuario>(valor);
        }

        public async Task SalvarUsuarioCacheAsync(Usuario usuario, TimeSpan expiracao)
        {
            var valor = JsonSerializer.Serialize(usuario);
            await _database.StringSetAsync(usuario.Email, valor, expiracao);
        }
    }
}