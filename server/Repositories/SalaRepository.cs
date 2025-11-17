using server.Data;
using server.Interfaces;
using server.Models;

namespace server.Repositories
{
    public class SalaRepository : Repository<Sala>, ISalaRepository
    {
        public SalaRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}