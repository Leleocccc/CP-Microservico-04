using System;

namespace CP04.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime UltimoAcesso { get; set; }
    }
}