using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Api.Models
{
    [Table("Patients")]
    public class Patient
    {
        [Key] public int PatientId { get; set; }
        [Required][MaxLength(10)]  public string DocumentType   { get; set; } = string.Empty;
        [Required][MaxLength(20)]  public string DocumentNumber { get; set; } = string.Empty;
        [Required][MaxLength(80)]  public string FirstName      { get; set; } = string.Empty;
        [Required][MaxLength(80)]  public string LastName       { get; set; } = string.Empty;
        [Required]                 public DateTime BirthDate    { get; set; }
        [MaxLength(20)]            public string? PhoneNumber   { get; set; }
        [MaxLength(120)]           public string? Email         { get; set; }
        public DateTime CreatedAt { get; set; }

        // Inicializado para evitar NullReferenceException al acceder antes de cargar desde BD.
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    }
}
