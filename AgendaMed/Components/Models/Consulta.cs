using System.ComponentModel.DataAnnotations;

namespace AgendaMed.Components.Models
{
    // Consulta liga as outras duas tabelas: cada consulta é de um Paciente com um Médico
    public class Consulta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a data e a hora.")]
        public DateTime? DataHora { get; set; }

        [MaxLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
        public string? Observacoes { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione o paciente.")]
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione o médico.")]
        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }
    }
}
