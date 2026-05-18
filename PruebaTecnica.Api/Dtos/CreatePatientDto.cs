using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Api.Dtos
{
    // DTO para creación de pacientes.
    // Campos obligatorios: DocumentType, DocumentNumber, FirstName, LastName, BirthDate.
    public class CreatePatientDto
    {
        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El tipo de documento no puede superar 10 caracteres.")]
        public string DocumentType { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El número de documento no puede superar 20 caracteres.")]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [MaxLength(80, ErrorMessage = "El apellido no puede superar 80 caracteres.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime BirthDate { get; set; }

        [MaxLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        public string? PhoneNumber { get; set; }

        [MaxLength(120, ErrorMessage = "El email no puede superar 120 caracteres.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        public string? Email { get; set; }
    }
}
