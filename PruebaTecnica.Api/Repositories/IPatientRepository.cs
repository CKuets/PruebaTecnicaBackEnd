// =====================================================================
// IPatientRepository.cs — Interfaz (contrato) del repositorio de pacientes.
// Define QUÉ operaciones de datos existen, sin decir CÓMO se implementan.
// Esto permite usar Moq en los tests sin tocar la base de datos real.
// =====================================================================

using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public interface IPatientRepository
    {
        // Devuelve una página de pacientes aplicando filtros opcionales de nombre y documento.
        Task<PagedResult<Patient>> GetPagedAsync(int page, int pageSize, string? name, string? documentNumber);

        // Busca un paciente por su clave primaria. Retorna null si no existe.
        Task<Patient?> GetByIdAsync(int id);

        // Busca por la combinación única (tipo + número de documento).
        // Se usa para validar duplicados antes de crear o actualizar.
        Task<Patient?> GetByDocumentAsync(string documentType, string documentNumber);

        // Inserta un nuevo paciente en la BD y retorna la entidad con el ID asignado.
        Task<Patient> CreateAsync(Patient patient);

        // Actualiza los datos de un paciente existente en la BD.
        Task UpdateAsync(Patient patient);

        // Elimina físicamente el paciente de la BD (cascada hacia Consultas).
        Task DeleteAsync(Patient patient);

        // Llama al stored procedure sp_GetPatientsCreatedAfter para el reporte/exportación.
        // Devuelve todos los pacientes registrados a partir de la fecha indicada.
        Task<List<Patient>> GetCreatedAfterAsync(DateTime date);
    }
}
