namespace server.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IReservaRepository Reservas { get; }
        IUsuarioRepository Usuarios { get; }
        ISalaRepository Salas { get; } 
        Task<int> CommitAsync();
    }
}