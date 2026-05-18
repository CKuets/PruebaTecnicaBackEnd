using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Api.Dtos
{
    public class MedicoDto
    {
        public int MedicoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
    }

    public class CreateMedicoDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [MaxLength(100)]
        public string Especialidad { get; set; } = string.Empty;
    }

    public class UpdateMedicoDto
    {
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [MaxLength(100)]
        public string? Especialidad { get; set; }
    }
}
