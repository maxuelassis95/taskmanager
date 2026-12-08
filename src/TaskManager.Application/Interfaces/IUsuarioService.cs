using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces
{
    public interface IUsuarioService
    {
        public Task<bool> AdicionarUsuarioAsync(Usuario usuario, CancellationToken ct);
        public Task<Usuario> BuscarUsuarioAsync(Guid id, CancellationToken ct);
    }
}