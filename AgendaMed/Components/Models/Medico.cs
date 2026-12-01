using System.ComponentModel.DataAnnotations;

namespace AgendaMed.Components.Models
{
    public class Medico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 letras.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "Informe o CRM.")]
        [RegularExpression(@"^\d{4,6}/[A-Z]{2}$", ErrorMessage = "Use o formato 123456/RO.")]
        public string Crm { get; set; } = "";

        [Required(ErrorMessage = "Informe a especialidade.")]
        [MaxLength(50, ErrorMessage = "A especialidade deve ter no máximo 50 caracteres.")]
        public string Especialidade { get; set; } = "";

        // Um médico atende várias consultas
        public List<Consulta> Consultas { get; set; } = new();
    }
}
