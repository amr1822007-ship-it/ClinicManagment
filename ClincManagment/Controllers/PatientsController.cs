using ClincManagment.profile;
using ClinicManagment.DTOs.patients;
using ClinicManagment.services.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<patientDto>>> GetAllPatients(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllPatients(ct));
        }



        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<patientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<patientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var createdPatient = await _patientService.CreateAsync(dto, ct);
            if (createdPatient == null)
            {
                return Conflict();
            }
            return CreatedAtAction(nameof(GetById), new { id = createdPatient.id }, createdPatient);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<patientDto>> Update(int id, UpdatepatientDto dto, CancellationToken ct)
        {
            var patient = await _patientService.UpdateAsync(id, dto, ct);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }



        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _patientService.DeleteAsync(id, ct);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
