using System.ComponentModel.DataAnnotations;

namespace server.Dtos
{
    public class ReservaSalvarDto
    {
        [Required(ErrorMessage = "O campo Responsável é obrigatório.")]
        [StringLength(100)]
        public string Responsavel { get; set; }

        [Required(ErrorMessage = "A Data/Hora de Início é obrigatória.")]
        public DateTime DataHoraInicio { get; set; }

        [Required(ErrorMessage = "A Data/Hora de Fim é obrigatória.")]
        public DateTime DataHoraFim { get; set; }
        
        public bool IncluiCafe { get; set; }
        public int? QuantidadeCafe { get; set; }
        [StringLength(200)]
        public string? DescricaoCafe { get; set; }
        
        [Required(ErrorMessage = "É obrigatório selecionar uma sala.")]
        public int SalaId { get; set; }
    }
}