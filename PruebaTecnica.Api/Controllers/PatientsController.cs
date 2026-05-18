// =====================================================================
// PatientsController.cs — Controlador HTTP de pacientes.
// Responsabilidad: recibir el request HTTP, extraer parámetros,
// llamar al servicio y traducir el resultado a un código HTTP correcto.
// NO contiene lógica de negocio; esa vive en PatientService.
// =====================================================================

using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Services;

namespace PruebaTecnica.Api.Controllers
{
    // [ApiController] habilita validación automática de ModelState,
    // binding de parámetros y respuestas 400 automáticas ante modelos inválidos.
    [ApiController]
    // [Route] define el prefijo de URL para todos los endpoints de este controlador.
    [Route("api/patients")]
    public class PatientsController : ControllerBase
    {
        // Se inyecta la interfaz, no la clase concreta, para facilitar los tests con mocks.
        private readonly IPatientService _service;

        public PatientsController(IPatientService service)
        {
            _service = service;
        }

        /// <summary>Lista pacientes con paginación y filtros opcionales.</summary>
        // GET /api/patients?page=1&pageSize=10&name=Carlos&documentNumber=123456
        // [FromQuery] extrae cada parámetro de la query string de la URL.
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<PatientDto>>>> GetPatients(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? name = null,
            [FromQuery] string? documentNumber = null)
        {
            var response = await _service.GetPagedAsync(page, pageSize, name, documentNumber);
            return Ok(response); // HTTP 200
        }

        /// <summary>Obtiene un paciente por su ID.</summary>
        // GET /api/patients/1
        // {id:int} es una restricción de ruta: solo acepta enteros.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> GetPatientById(int id)
        {
            var response = await _service.GetByIdAsync(id);

            // Si el servicio indica que no se encontró, retorna HTTP 404.
            if (!response.Success)
                return NotFound(response);

            return Ok(response); // HTTP 200
        }

        /// <summary>Crea un nuevo paciente. Valida duplicados y fecha de nacimiento.</summary>
        // POST /api/patients  (body JSON: CreatePatientDto)
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PatientDto>>> CreatePatient(
            [FromBody] CreatePatientDto dto) // [FromBody] deserializa el JSON del body.
        {
            // ModelState.IsValid verifica que el DTO cumple las Data Annotations
            // (Required, MaxLength, etc.) antes de llegar al servicio.
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PatientDto>.Fail("Datos inválidos.",
                    ModelState.Values
                        .SelectMany(v => v.Errors)   // Aplana todos los errores.
                        .Select(e => e.ErrorMessage)  // Extrae solo el mensaje de texto.
                        .ToList()));

            var response = await _service.CreateAsync(dto);

            if (!response.Success)
                return BadRequest(response); // HTTP 400

            // HTTP 201 Created: incluye el header Location apuntando al nuevo recurso.
            return CreatedAtAction(
                nameof(GetPatientById),              // Nombre del action que devuelve el recurso.
                new { id = response.Data!.PatientId }, // Parámetro de ruta del action de arriba.
                response);
        }

        /// <summary>Actualiza parcialmente un paciente (solo los campos enviados).</summary>
        // PUT /api/patients/1  (body JSON: UpdatePatientDto con campos opcionales)
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> UpdatePatient(
            int id,
            [FromBody] UpdatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PatientDto>.Fail("Datos inválidos.",
                    ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()));

            var response = await _service.UpdateAsync(id, dto);

            if (!response.Success)
                return BadRequest(response); // HTTP 400 (no 404, porque el error puede ser de validación)

            return Ok(response); // HTTP 200
        }

        /// <summary>Elimina un paciente y sus consultas asociadas.</summary>
        // DELETE /api/patients/1
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePatient(int id)
        {
            var response = await _service.DeleteAsync(id);

            if (!response.Success)
                return NotFound(response); // HTTP 404

            return Ok(response); // HTTP 200
        }

        /// <summary>Retorna pacientes creados a partir de una fecha (usa stored procedure).</summary>
        // GET /api/patients/report?createdAfter=2024-01-01
        // Este endpoint sirve tanto para el reporte como para la exportación CSV del frontend.
        [HttpGet("report")]
        public async Task<ActionResult<ApiResponse<List<PatientDto>>>> GetReport(
            [FromQuery] DateTime createdAfter)
        {
            var response = await _service.GetCreatedAfterAsync(createdAfter);
            return Ok(response); // HTTP 200
        }
    }
}
