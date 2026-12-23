using ClinicManagment.DTOs.patients;
namespace ClinicManagment.services.interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<patientDto>> GetAllPatients(CancellationToken ct = default);
        Task<patientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<patientDto?> CreateAsync(CreatePatientDto patient, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatepatientDto patient, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
