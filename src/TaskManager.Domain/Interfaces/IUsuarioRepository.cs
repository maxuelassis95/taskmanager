using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        public Task<bool> AddAsync(Usuario usuario, CancellationToken ct);
        public Task<Usuario> GetAsync(Guid id, CancellationToken ct);
        //public Task<IEnumerable<Usuario>> GetAllAsync(CancellationToken ct);        
        //public Task<IEnumerable<Usuario>> FilterAsync(Expression<Func<Usuario, bool>> predicated, CancellationToken ct);
    }
}