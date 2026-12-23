using ClincManagment.DTOs.clinics;
using ClincManagment.services.interfaces;
using ClinicManagment.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClincManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class clinicsController : ControllerBase
    {
        private readonly IClinicservice _clinicservice;
        public clinicsController(IClinicservice clinicservice)
        {
            _clinicservice = clinicservice;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<clinicdto>>> GetAll(CancellationToken ct)
        {
            var clinics = await _clinicservice.GetAllClinics(ct);
            return Ok(clinics);
        }



        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<clinicdto>> GetClinicById(int id, CancellationToken ct)
        {
            var clinic = await _clinicservice.GetClinicById(id, ct);
            if (clinic == null)
            {
                return NotFound();
            }
            return Ok(clinic);
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<clinicdto>> Create(createClinicDto dto, CancellationToken ct)
        {
            try
            {
                var clinic = await _clinicservice.CreateAsync(dto, ct);
                return CreatedAtAction(nameof(GetClinicById), new { id = clinic.id }, clinic);
            }
            catch(ConflictException ex)
            {
                return Problem(ex.Message , null , ex.StatusCode);
            }
            catch(Exception ex)
            {
                throw;
            }
        }



        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, updateClinicDto dto, CancellationToken ct)
        {
            try
            {
                return await _clinicservice.UpdateAsync(dto , id , ct) ? NoContent() : NotFound();
            }
            catch(ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return await _clinicservice.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }



        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id,updateClinicStatusDto dto, CancellationToken ct)
        {
            return await _clinicservice.ChangeStatusAsync(dto , id, ct) ? NoContent() : NotFound();
        }
    }
}
