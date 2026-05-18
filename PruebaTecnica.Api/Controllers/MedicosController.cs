// =====================================================================
// MedicosController.cs — Controlador HTTP de médicos.
// Expone el CRUD completo en /api/medicos.
// Sigue el mismo patrón que PatientsController.
// =====================================================================

using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Services;

namespace PruebaTecnica.Api.Controllers
{
    [ApiController]
    [Route("api/medicos")]
    public class MedicosController : ControllerBase
    {
        private readonly IMedicoService _service;

        public MedicosController(IMedicoService service)
        {
            _service = service;
        }

        // GET /api/medicos — Lista todos los médicos (sin paginación, son pocos registros).
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<MedicoDto>>>> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response); // HTTP 200
        }

        // GET /api/medicos/1 — Obtiene un médico por ID.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            if (!response.Success) return NotFound(response); // HTTP 404
            return Ok(response);                              // HTTP 200
        }

        // POST /api/medicos — Crea un nuevo médico.
        [HttpPost]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> Create([FromBody] CreateMedicoDto dto)
        {
            // Valida las Data Annotations del DTO antes de pasar al servicio.
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<MedicoDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var response = await _service.CreateAsync(dto);
            if (!response.Success) return BadRequest(response); // HTTP 400

            // HTTP 201 Created con header Location apuntando al nuevo recurso.
            return CreatedAtAction(nameof(GetById), new { id = response.Data!.MedicoId }, response);
        }

        // PUT /api/medicos/1 — Actualiza nombre y/o especialidad de un médico.
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> Update(int id, [FromBody] UpdateMedicoDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            if (!response.Success) return BadRequest(response); // HTTP 400 (404 lo retorna el servicio en Success=false)
            return Ok(response); // HTTP 200
        }

        // DELETE /api/medicos/1 — Elimina un médico (falla si tiene consultas asociadas).
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            if (!response.Success) return NotFound(response); // HTTP 404
            return Ok(response); // HTTP 200
        }
    }
}
