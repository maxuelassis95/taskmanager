using TaskManager.Application.Interfaces;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Application.DTOs.UsuarioDTOs;

namespace TaskManager.Application.Services
{
    public class UsuarioService : IUsuarioService
    {

        public IUsuarioRepository _usuarioRepository { get; set; }

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<bool> AdicionarUsuarioAsync(UsuarioRequestDTO usuarioRequest, CancellationToken ct)
        {

            var novoUsuario = new Usuario(usuarioRequest.Nome, usuarioRequest.Email, usuarioRequest.Senha);

            var resposta = await _usuarioRepository.AddAsync(novoUsuario, ct);

            return resposta;
        }

        public async Task<Usuario> BuscarUsuarioAsync(Guid id, CancellationToken ct)
        {
            var usuario = await _usuarioRepository.GetAsync(id, ct);

            return usuario;
        }

        
    }
}