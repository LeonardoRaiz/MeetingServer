using server.Models; // Precisamos do modelo 'Reserva'

namespace server.Interfaces
{
    public interface IReservaRepository : IRepository<Reserva>
    {
        Task<bool> ExisteConflitoHorarioAsync(
            int salaId, 
            DateTime dataHoraInicio, 
            DateTime dataHoraFim, 
            int? idExcecao = null);
    }
}