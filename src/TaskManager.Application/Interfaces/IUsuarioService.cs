using TaskManager.Domain.Entities;
using TaskManager.Application.DTOs.UsuarioDTOs;

namespace TaskManager.Application.Interfaces
{
    public interface IUsuarioService
    {
        public Task<bool> AdicionarUsuarioAsync(UsuarioRequestDTO usuario, CancellationToken ct);
        public Task<Usuario> BuscarUsuarioAsync(Guid id, CancellationToken ct);
    }
}