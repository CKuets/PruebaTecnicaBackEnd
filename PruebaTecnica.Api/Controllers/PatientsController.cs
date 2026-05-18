using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Services;

namespace PruebaTecnica.Api.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service) => _service = service;

        // GET /api/patients?page=1&pageSize=10&name=Carlos&documentNumber=123
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<PatientDto>>>> GetPatients(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? name = null, [FromQuery] string? documentNumber = null)
        {
            return Ok(await _service.GetPagedAsync(page, pageSize, name, documentNumber));
        }

        // GET /api/patients/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> GetPatientById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

        // POST /api/patients
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PatientDto>>> CreatePatient([FromBody] CreatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PatientDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var response = await _service.CreateAsync(dto);
            if (!response.Success) return BadRequest(response);

            return CreatedAtAction(nameof(GetPatientById), new { id = response.Data!.PatientId }, response);
        }

        // PUT /api/patients/1
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> UpdatePatient(int id, [FromBody] UpdatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PatientDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var response = await _service.UpdateAsync(id, dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        // DELETE /api/patients/1
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePatient(int id)
        {
            var response = await _service.DeleteAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

        // GET /api/patients/report?createdAfter=2024-01-01  (usa stored procedure)
        [HttpGet("report")]
        public async Task<ActionResult<ApiResponse<List<PatientDto>>>> GetReport([FromQuery] DateTime createdAfter)
        {
            return Ok(await _service.GetCreatedAfterAsync(createdAfter));
        }
    }
}
