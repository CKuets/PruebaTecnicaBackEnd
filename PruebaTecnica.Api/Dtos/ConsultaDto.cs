using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Api.Dtos
{
    public class ConsultaDto
    {
        public int ConsultaId { get; set; }
        public int PatientId { get; set; }
        public int MedicoId { get; set; }
        public string MedicoNombre { get; set; } = string.Empty;
        public string MedicoEspecialidad { get; set; } = string.Empty;
        public DateTime FechaConsulta { get; set; }
        public string Diagnostico { get; set; } = string.Empty;
        public decimal ValorConsulta { get; set; }
    }

    public class CreateConsultaDto
    {
        [Required(ErrorMessage = "El paciente es obligatorio.")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "El médico es obligatorio.")]
        public int MedicoId { get; set; }

        [Required(ErrorMessage = "La fecha de la consulta es obligatoria.")]
        public DateTime FechaConsulta { get; set; }

        [Required(ErrorMessage = "El diagnóstico es obligatorio.")]
        [MaxLength(200)]
        public string Diagnostico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El valor de la consulta es obligatorio.")]
        [Range(0, 9999999999999999.99, ErrorMessage = "El valor debe ser positivo.")]
        public decimal ValorConsulta { get; set; }
    }

    public class UpdateConsultaDto
    {
        public int? MedicoId { get; set; }
        public DateTime? FechaConsulta { get; set; }

        [MaxLength(200)]
        public string? Diagnostico { get; set; }

        [Range(0, 9999999999999999.99)]
        public decimal? ValorConsulta { get; set; }
    }
}
