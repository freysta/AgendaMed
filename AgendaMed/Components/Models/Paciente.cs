using System.ComponentModel.DataAnnotations;
using AgendaMed.Components.Models.Validations;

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
        [CpfValido]
        public string Cpf { get; set; } = "";

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [MaxLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe o telefone.")]
        [RegularExpression(@"\A\([0-9]{2}\) [0-9]{4,5}-[0-9]{4}\z", ErrorMessage = "Informe o DDD e o telefone com no mínimo 10 e no máximo 11 números.")]
        public string Telefone { get; set; } = "";

        // Um paciente tem várias consultas
        public List<Consulta> Consultas { get; set; } = new();
    }
}
