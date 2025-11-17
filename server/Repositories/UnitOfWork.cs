using server.Data;
using server.Interfaces;


namespace server.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IReservaRepository _reservaRepository;
        private IUsuarioRepository _usuarioRepository;
        private ISalaRepository _salaRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IReservaRepository Reservas
        {
            get
            {
                return _reservaRepository ??= new ReservaRepository(_context);
            }
        }

        public IUsuarioRepository Usuarios
        {
            get
            {
                return _usuarioRepository ??= new UsuarioRepository(_context);
            }
        }
        
        public ISalaRepository Salas
        {
            get
            {
                return _salaRepository ??= new SalaRepository(_context);
            }
        }
        
        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }
        
        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this); 
        }
    }
}