namespace TaskManager.Domain.Entities
{
    public class EntidadeBase
    {
        public Guid Id { get; private set; }
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }

        //Construtor de Request, monta o id e outros dados que não vem da request de forma manual.
        //Quem decide o construtor que vai ser usado? é na declaração do objeto, tudo depende dos parametros da declaração.
        protected EntidadeBase()
        {
            Id = new Guid();
            Ativo = false;
            DataCriacao = DateTime.Now;
        }

        //Construtor de Response, recebe da entidade id, ativo e dataCriacao
        protected EntidadeBase(Guid id, bool ativo, DateTime dataCriacao)
        {
            Id = id;
            Ativo = ativo;
            DataCriacao = dataCriacao;
        }
    }
}