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
        public MedicosController(IMedicoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<MedicoDto>>>> GetAll() =>
            Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> GetById(int id)
        {
            var r = await _service.GetByIdAsync(id);
            return r.Success ? Ok(r) : NotFound(r);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> Create([FromBody] CreateMedicoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<MedicoDto>.Fail("Datos inválidos.",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var r = await _service.CreateAsync(dto);
            return r.Success ? CreatedAtAction(nameof(GetById), new { id = r.Data!.MedicoId }, r) : BadRequest(r);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<MedicoDto>>> Update(int id, [FromBody] UpdateMedicoDto dto)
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
