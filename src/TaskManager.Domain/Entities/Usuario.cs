using TaskManager.Domain.Exceptions;
using BC = BCrypt.Net;

namespace TaskManager.Domain.Entities
{
    public class Usuario : EntidadeBase
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; private set; }

        // Propriedade de navageção precisa ser tipo ICollection e ser inicializada
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        
        // Construtor de criação, recebe apenas 3 parametros e o restante cria de forma manual
        public Usuario(string nome, string email, string senha)
        {
            if(email.IsWhiteSpace())
            {
                throw new EmailOuSenhaInvalidoException("Email inválidos");
            }

            if(senha is null)
            {
                throw new EmailOuSenhaInvalidoException("Senha inválida");
            }

            if(nome.IsWhiteSpace())
            {
                throw new ArgumentException("Nome incorreto");
            }

            Nome = nome;
            Email = email;

            var hashSenha = BC.BCrypt.HashPassword(senha);

            Senha = hashSenha;
        }

        // Construtor de Response, recebe os parametros, mas não exibe dados sensiveis
        private Usuario(Guid id, bool ativo, DateTime dataCriacao, string nome, string email) : base(id, ativo, dataCriacao)
        {
            Nome = nome;
            Email = email;
        }

    }
}