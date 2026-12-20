using ClincManagment.DTOs.clinics;
using Microsoft.AspNetCore.Routing.Matching;

namespace ClincManagment.services.interfaces
{
    public interface IClinicservice
    {
        Task<IEnumerable<clinicdto>> GetAllClinics(CancellationToken ct = default);
        Task<clinicdto?> GetClinicById(int id, CancellationToken ct = default);
        Task<clinicdto> CreateAsync(createClinicDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(updateClinicDto dto, int id, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(updateClinicStatusDto dto, int id, CancellationToken ct = default);

    }
}
