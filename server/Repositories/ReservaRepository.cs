using Microsoft.EntityFrameworkCore; 
using server.Data;
using server.Interfaces;
using server.Models;


namespace server.Repositories
{
    public class ReservaRepository : Repository<Reserva>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public override async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Sala) 
                .ToListAsync();
        }
        
        public override async Task<Reserva?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Sala) 
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> ExisteConflitoHorarioAsync(
            int salaId,
            DateTime dataHoraInicio, 
            DateTime dataHoraFim, 
            int? idExcecao = null)
        {
            var query = _dbSet
                .Where(r => r.SalaId == salaId); 
            
            if (idExcecao.HasValue)
            {
                query = query.Where(r => r.Id != idExcecao.Value);
            }
            
            bool existeConflito = await query.AnyAsync(r =>
                r.DataHoraInicio < dataHoraFim && 
                r.DataHoraFim > dataHoraInicio   
            );

            return existeConflito;
        }
    }
}