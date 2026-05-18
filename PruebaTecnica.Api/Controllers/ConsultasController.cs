// =====================================================================
// ConsultasController.cs — Controlador HTTP de consultas médicas.
// Expone CRUD completo en /api/consultas, más un endpoint especial
// para consultar por paciente (/by-patient/{id}).
// =====================================================================

using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Services;

namespace PruebaTecnica.Api.Controllers
{
    [ApiController]
    [Route("api/consultas")]
    public class ConsultasController : ControllerBase
    {
        private readonly IConsultaService _service;

        public ConsultasController(IConsultaService service)
        {
            _service = service;
        }

        // GET /api/consultas?page=1&pageSize=10&patientId=1&medicoId=2
        // Lista paginada; los filtros patientId y medicoId son opcionales.
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<ConsultaDto>>>> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? patientId = null,
            [FromQuery] int? medicoId = null)
        {
            var response = await _service.GetPagedAsync(page, pageSize, patientId, medicoId);
            return Ok(response); // HTTP 200
        }

        // GET /api/consultas/by-patient/1
        // Endpoint especializado que devuelve todas las consultas de un paciente (sin paginar).
        // El frontend lo usa en la vista de detalle del paciente para mostrar su historial.
        // IMPORTANTE: esta ruta debe registrarse ANTES de {id:int} para que ASP.NET Core
        // no confunda "by-patient" con un entero.
        [HttpGet("by-patient/{patientId:int}")]
        public async Task<ActionResult<ApiResponse<List<ConsultaDto>>>> GetByPatient(int patientId)
        {
            var response = await _service.GetByPatientIdAsync(patientId);
            return Ok(response); // HTTP 200
        }

        // GET /api/consultas/1 — Obtiene una consulta específica por ID.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if (!response.Success) return NotFound(response); // HTTP 404
            return Ok(response);                              // HTTP 200
        }

        // POST /api/consultas — Registra una nueva consulta médica.
        // Valida que existan tanto el paciente como el médico.
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> Create([FromBody] CreateConsultaDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ConsultaDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var response = await _service.CreateAsync(dto);
            if (!response.Success) return BadRequest(response); // HTTP 400

            // HTTP 201 Created con header Location apuntando a GET /api/consultas/{id}.
            return CreatedAtAction(nameof(GetById), new { id = response.Data!.ConsultaId }, response);
        }

        // PUT /api/consultas/1 — Actualiza parcialmente una consulta (médico, fecha, diagnóstico, valor).
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> Update(int id, [FromBody] UpdateConsultaDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            if (!response.Success) return BadRequest(response); // HTTP 400
            return Ok(response); // HTTP 200
        }

        // DELETE /api/consultas/1 — Elimina una consulta por ID.
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            if (!response.Success) return NotFound(response); // HTTP 404
            return Ok(response); // HTTP 200
        }
    }
}
