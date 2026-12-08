using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infraestructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private TaskManagerContext _context;
        public UsuarioRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<bool> AddAsync(Usuario usuario, CancellationToken ct)
        {
            var adicionar = await _context.Usuarios.AddAsync(usuario, ct);
            return true;
        }

        public async Task<Usuario> GetAsync(Guid id, CancellationToken ct)
        {

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            
            if(usuario is null)
            {
                throw new ArgumentException("Não existe uma usuario com esse Id");
            }

            return usuario;

        }
    }
}