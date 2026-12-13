namespace TaskManager.Application.DTOs
{
    public class UsuarioDTO
    {

        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }

    }
}