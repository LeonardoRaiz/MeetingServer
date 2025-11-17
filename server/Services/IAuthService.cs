using server.Models;

namespace server.Services
{
    public interface IAuthService
    {
        string CriarSenhaHash(string senha);
        bool VerificarSenhaHash(string senha, string hash);
        string GerarTokenJwt(Usuario usuario);
    }
}