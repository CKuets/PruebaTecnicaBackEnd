using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Api.Models
{
    [Table("Medicos")]
    public class Medico
    {
        [Key] public int MedicoId { get; set; }
        [Required][MaxLength(100)] public string Nombre       { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string Especialidad { get; set; } = string.Empty;

        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    }
}
