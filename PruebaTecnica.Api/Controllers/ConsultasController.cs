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
        public ConsultasController(IConsultaService service) => _service = service;

        // GET /api/consultas?page=1&pageSize=10&patientId=1&medicoId=2
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<ConsultaDto>>>> GetPaged(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] int? patientId = null, [FromQuery] int? medicoId = null) =>
            Ok(await _service.GetPagedAsync(page, pageSize, patientId, medicoId));

        // Esta ruta debe ir ANTES de {id:int} para que ASP.NET no interprete "by-patient" como un entero.
        // GET /api/consultas/by-patient/1
        [HttpGet("by-patient/{patientId:int}")]
        public async Task<ActionResult<ApiResponse<List<ConsultaDto>>>> GetByPatient(int patientId) =>
            Ok(await _service.GetByPatientIdAsync(patientId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> GetById(int id)
        {
            var r = await _service.GetByIdAsync(id);
            return r.Success ? Ok(r) : NotFound(r);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> Create([FromBody] CreateConsultaDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ConsultaDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var r = await _service.CreateAsync(dto);
            return r.Success ? CreatedAtAction(nameof(GetById), new { id = r.Data!.ConsultaId }, r) : BadRequest(r);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<ConsultaDto>>> Update(int id, [FromBody] UpdateConsultaDto dto)
        {
            var r = await _service.UpdateAsync(id, dto);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var r = await _service.DeleteAsync(id);
            return r.Success ? Ok(r) : NotFound(r);
        }
    }
}
