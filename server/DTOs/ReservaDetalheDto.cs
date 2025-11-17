namespace server.Dtos
{
    public class ReservaDetalheDto
    {
        public int Id { get; set; }
        public string Local { get; set; } 
        public string Sala { get; set; } 
        public string Responsavel { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public DateTime DataHoraFim { get; set; }
        public bool IncluiCafe { get; set; }
        public int? QuantidadeCafe { get; set; } 
        public string? DescricaoCafe { get; set; }
    }
}