using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Interfaces;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class SalasController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SalasController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaDto>>> GetSalas()
        {
            var salas = await _unitOfWork.Salas.GetAllAsync();
            var salasDto = _mapper.Map<IEnumerable<SalaDto>>(salas);
            
            return Ok(salasDto);
        }
        
    }
}