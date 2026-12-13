using System.Globalization;

namespace TaskManager.Application.DTOs.UsuarioDTOs
{
    public class UsuarioResponseDTO
    {

        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }

    }
}