using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Api.Models
{
    [Table("Consultas")]
    public class Consulta
    {
        [Key] public int ConsultaId { get; set; }
        [Required] public int PatientId { get; set; }
        [Required] public int MedicoId  { get; set; }
        [Required] public DateTime FechaConsulta { get; set; }
        [Required][MaxLength(200)] public string Diagnostico { get; set; } = string.Empty;
        [Required][Column(TypeName = "decimal(18,2)")] public decimal ValorConsulta { get; set; }

        [ForeignKey(nameof(PatientId))]
        public Patient Patient { get; set; } = null!;  // null! porque EF Core garantiza que se carga en los queries.

        [ForeignKey(nameof(MedicoId))]
        public Medico Medico { get; set; } = null!;
    }
}
