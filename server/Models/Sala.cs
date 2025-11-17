using System.ComponentModel.DataAnnotations;


namespace server.Models
{
    public class Sala
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(50, ErrorMessage = "O Nome da sala deve ter no máximo 50 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O campo Local é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Local deve ter no máximo 100 caracteres.")] 
        public string Local { get; set; } 

        [Required]
        public int Capacidade { get; set; }
        
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}