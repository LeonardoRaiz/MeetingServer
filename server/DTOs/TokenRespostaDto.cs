namespace server.Dtos
{
    public class TokenRespostaDto
    {
        public string Token { get; set; }
        public DateTime DataExpiracao { get; set; }
        public string NomeUsuario { get; set; }
        public string EmailUsuario { get; set; }
    }
}