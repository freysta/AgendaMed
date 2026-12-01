using System.ComponentModel.DataAnnotations;

namespace AgendaMed.Components.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 letras.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "Informe o CPF.")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "Use o formato 000.000.000-00.")]
        public string Cpf { get; set; } = "";

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [MaxLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe o telefone.")]
        [RegularExpression(@"^\(\d{2}\) \d{4,5}-\d{4}$", ErrorMessage = "Use o formato (00) 00000-0000.")]
        public string Telefone { get; set; } = "";

        // Um paciente tem várias consultas
        public List<Consulta> Consultas { get; set; } = new();
    }
}
