using CP04.Data;
using CP04.Models;

class Program
{
    static async Task Main(string[] args)
    {
        var mySqlService = new MySqlService(
            "Server=localhost;Database=lojaDB;User=root;Password=sua_senha;"
        );

        var redisService = new RedisService("localhost:6379");

        Console.Write("Digite o email do usuário: ");
        var email = Console.ReadLine();

        try
        {
            var usuario = await redisService.ObterUsuarioCacheAsync(email);

            if (usuario != null)
            {
                Console.WriteLine("Usuário encontrado no Redis!");
            }
            else
            {
                usuario = await mySqlService.BuscarUsuarioPorEmailAsync(email);

                if (usuario != null)
                {
                    Console.WriteLine("Usuário encontrado no MySQL, salvando no Redis...");
                    await redisService.SalvarUsuarioCacheAsync(usuario, TimeSpan.FromMinutes(15));
                    await mySqlService.AtualizarUltimoAcessoAsync(usuario.Id);
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }
            }
            Console.WriteLine($"ID: {usuario.Id}");
            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Email: {usuario.Email}");
            Console.WriteLine($"Último Acesso: {usuario.UltimoAcesso}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao processar sessão: {ex.Message}");
        }
    }
}