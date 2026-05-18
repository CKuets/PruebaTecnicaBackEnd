namespace PruebaTecnica.Api.Dtos
{
    // DTO de salida — evita exponer la entidad directamente al cliente.
    public class PatientDto
    {
        public int PatientId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
