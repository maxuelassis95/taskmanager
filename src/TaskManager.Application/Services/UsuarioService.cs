using TaskManager.Application.Interfaces;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services
{
    public class UsuarioService : IUsuarioService
    {

        public IUsuarioRepository _usuarioRepository { get; set; }

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<bool> AdicionarUsuarioAsync(Usuario usuario, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<Usuario> BuscarUsuarioAsync(Guid id, CancellationToken ct)
        {
            var usuario = await _usuarioRepository.GetAsync(id, ct);

            return usuario;
        }

        
    }
}