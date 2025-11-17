using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Necessário para as validações

namespace server.Models
{
    /// <summary>
    /// Representa uma reserva de sala de reunião.
    /// </summary>
    public class Reserva
    {
        // Chave primária automática para o banco de dados
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O campo Responsável é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Responsável deve ter no máximo 100 caracteres.")]
        public string Responsavel { get; set; }

        [Required(ErrorMessage = "A Data/Hora de Início é obrigatória.")]
        public DateTime DataHoraInicio { get; set; }

        [Required(ErrorMessage = "A Data/Hora de Fim é obrigatória.")]
        public DateTime DataHoraFim { get; set; }

        // --- Campos Opcionais (Café) --- 

        public bool IncluiCafe { get; set; }

        // O '?' indica que estes campos podem ser nulos (opcionais)
        public int? QuantidadeCafe { get; set; } 

        [StringLength(200, ErrorMessage = "A Descrição do Café deve ter no máximo 200 caracteres.")]
        public string? DescricaoCafe { get; set; }
        
        [Required(ErrorMessage = "É obrigatório selecionar uma sala.")]
        public int SalaId { get; set; } 


        [ForeignKey("SalaId")]
        public Sala Sala { get; set; } 
    }
}