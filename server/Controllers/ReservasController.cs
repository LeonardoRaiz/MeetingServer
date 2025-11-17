using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Interfaces;
using server.Models;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    [Authorize]
    public class ReservasController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReservasController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservaDetalheDto>>> GetReservas()
        {
            var reservas = await _unitOfWork.Reservas.GetAllAsync();
            var reservasDto = _mapper.Map<IEnumerable<ReservaDetalheDto>>(reservas);
            return Ok(reservasDto);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservaDetalheDto>> GetReserva(int id)
        {
            var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);
            if (reserva == null)
            {
                return NotFound(new { mensagem = "Reserva não encontrada." });
            }
            var reservaDto = _mapper.Map<ReservaDetalheDto>(reserva);
            return Ok(reservaDto);
        }
        
        [HttpPost]
        public async Task<ActionResult<ReservaDetalheDto>> CriarReserva([FromBody] ReservaSalvarDto reservaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            bool conflito = await _unitOfWork.Reservas.ExisteConflitoHorarioAsync(
                reservaDto.SalaId, // <-- MUDOU
                reservaDto.DataHoraInicio,
                reservaDto.DataHoraFim
            );

            if (conflito)
            {
                return BadRequest(new { mensagem = "Conflito de horário. Já existe uma reserva para esta sala neste período." });
            }

            var reserva = _mapper.Map<Reserva>(reservaDto);

            await _unitOfWork.Reservas.AddAsync(reserva);
            await _unitOfWork.CommitAsync();
            
            var reservaCriada = await _unitOfWork.Reservas.GetByIdAsync(reserva.Id);
            var reservaCriadaDto = _mapper.Map<ReservaDetalheDto>(reservaCriada);

            return CreatedAtAction(nameof(GetReserva), new { id = reservaCriadaDto.Id }, reservaCriadaDto);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarReserva(int id, [FromBody] ReservaSalvarDto reservaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var reservaDoBanco = await _unitOfWork.Reservas.GetByIdAsync(id);
            if (reservaDoBanco == null)
            {
                return NotFound(new { mensagem = "Reserva não encontrada para atualização." });
            }
            
            bool conflito = await _unitOfWork.Reservas.ExisteConflitoHorarioAsync(
                reservaDto.SalaId, // <-- MUDOU
                reservaDto.DataHoraInicio,
                reservaDto.DataHoraFim,
                id // Passa o ID da exceção
            );

            if (conflito)
            {
                return BadRequest(new { mensagem = "Conflito de horário. Já existe outra reserva para esta sala neste período." });
            }

            _mapper.Map(reservaDto, reservaDoBanco);

            _unitOfWork.Reservas.Update(reservaDoBanco);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarReserva(int id)
        {
            var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);
            if (reserva == null)
            {
                return NotFound(new { mensagem = "Reserva não encontrada." });
            }
            _unitOfWork.Reservas.Delete(reserva);
            await _unitOfWork.CommitAsync();
            return NoContent();
        }
    }
}