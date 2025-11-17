using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Interfaces;
using server.Models; 
using server.Services;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;
        
        public AuthController(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
        }

        [HttpPost("registrar")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegistroDto registroDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExistente = await _unitOfWork.Usuarios.GetByEmailAsync(registroDto.Email);
            if (usuarioExistente != null)
            {
                return BadRequest(new { mensagem = "Este email já está registado." });
            }
            
            var usuario = _mapper.Map<Usuario>(registroDto);
            usuario.SenhaHash = _authService.CriarSenhaHash(registroDto.Senha);
            await _unitOfWork.Usuarios.AddAsync(usuario);
            await _unitOfWork.CommitAsync();
            return CreatedAtAction(nameof(Registrar), new { id = usuario.Id }, 
                new { mensagem = "Usuário registado com sucesso!" });
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenRespostaDto), StatusCodes.Status200OK)] // Sucesso
        [ProducesResponseType(StatusCodes.Status401Unauthorized)] // Erro (não autorizado)
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuario = await _unitOfWork.Usuarios.GetByEmailAsync(loginDto.Email);
            if (usuario == null)
            {
                return Unauthorized(new { mensagem = "Email ou senha inválidos." });
            }
            
            bool senhaValida = _authService.VerificarSenhaHash(loginDto.Senha, usuario.SenhaHash);
            if (!senhaValida)
            {
                return Unauthorized(new { mensagem = "Email ou senha inválidos." });
            }
            string tokenString = _authService.GerarTokenJwt(usuario);

            var respostaToken = new TokenRespostaDto
            {
                Token = tokenString,
                DataExpiracao = DateTime.Now.AddHours(8), 
                NomeUsuario = usuario.Nome,
                EmailUsuario = usuario.Email
            };
            
            return Ok(respostaToken);
        }
    }
}