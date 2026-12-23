using ClincManagment.DTOs.clinics;
using ClincManagment.services.interfaces;
using ClincManagment.Entites;
using ClincManagment.Repositores.interfaces;
using AutoMapper;
using ClinicManagment.Exceptions;

namespace ClincManagment.services.classes
{
    public class clinicService : IClinicservice
    {
        private readonly IGenericRepository<clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public clinicService(IGenericRepository<clinic> repository, IMapper mapper)
        {
            _clinicRepository = repository;
            _mapper = mapper;
        }


        public async Task<bool> ChangeStatusAsync(updateClinicStatusDto dto, int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic == null)
                return false;

            clinic.isActive = dto.isactive;
            
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }


        public async Task<clinicdto> CreateAsync(createClinicDto dto, CancellationToken ct = default)
        {
            if(await _clinicRepository.AnyAsync(c => c.name == dto.name, ct))
            {
                throw new ConflictException($"Clinic with the name {dto.name} already exists.");
            }

            var clinic = _mapper.Map<clinic>(dto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<clinicdto>(clinic);
        }


        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            
            if (clinic == null)
                return false;

            var result = await _clinicRepository.DeleteAsync(id , ct) > 0;
            return result;
        }


        public async Task<IEnumerable<clinicdto>> GetAllClinics(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<clinicdto>>(clinics);
        }


        public async Task<clinicdto?> GetClinicById(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            return _mapper.Map<clinicdto?>(clinic);
        }


        public async Task<bool> UpdateAsync(updateClinicDto dto, int id, CancellationToken ct = default)
        {
            if (await _clinicRepository.AnyAsync(c => c.name == dto.name, ct))
            {
                throw new ConflictException($"Clinic with the name {dto.name} already exists.");
            }
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic == null)
                return false;

            _mapper.Map(dto, clinic);
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}
