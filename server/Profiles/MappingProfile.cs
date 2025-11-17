using AutoMapper;
using server.Dtos;
using server.Models;

namespace server.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Reserva, ReservaDetalheDto>()
                .ForMember(dest => dest.Sala, opt => opt.MapFrom(src => src.Sala.Nome))
                .ForMember(dest => dest.Local, opt => opt.MapFrom(src => src.Sala.Local));
            
            CreateMap<ReservaSalvarDto, Reserva>();
            CreateMap<UsuarioRegistroDto, Usuario>();
            CreateMap<Sala, SalaDto>();
        }
    }
}