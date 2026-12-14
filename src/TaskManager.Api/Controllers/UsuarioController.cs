using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Interfaces;
using TaskManager.Application.DTOs.UsuarioDTOs;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class UsuarioController : ControllerBase
    {
        private IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> Post(UsuarioRequestDTO usuarioRequest, CancellationToken ct)
        {
            try
            {
                if(await _usuarioService.AdicionarUsuarioAsync(usuarioRequest,ct))
                {
                    return Ok("Usuario cadastrado com sucesso");
                }
            } 
            catch(Exception e)
            {
                Console.WriteLine($"Ocorreu um erro interno: {e.Message}");
            }

            return BadRequest("Erro ao cadastrar usuario");
        }

    }
}