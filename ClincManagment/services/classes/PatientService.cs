using AutoMapper;
using ClincManagment.Repositores.interfaces;
using ClinicManagment.DTOs.patients;
using ClinicManagment.Entites;
using ClinicManagment.Exceptions;
using ClinicManagment.services.interfaces;

namespace ClinicManagment.services.classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<patient> _patientRepository; 
        private readonly IMapper _mapper;
        public PatientService(IGenericRepository<patient> patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<patientDto?> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if(await _patientRepository.AnyAsync(p => p.Phone == dto.Phone , ct))
            {
                throw new ConflictException($"Patient with this phone number {dto.Phone} already exists.");
            }

            var patient = _mapper.Map<patient>(dto);
            await _patientRepository.AddAsync(patient, ct);
            return _mapper.Map<patientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);
            if (patient == null) return false;
            await _patientRepository.DeleteAsync(patient, ct);
            return true;
        }

        public async Task<IEnumerable<patientDto>> GetAllPatients(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);
            
            return _mapper.Map<IEnumerable<patientDto>>(patients);
        }

        public async Task<patientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);
            if (patient == null)
                return null;
            
            return _mapper.Map<patientDto?>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatepatientDto dto, CancellationToken ct = default)
        {
            var Patient = _patientRepository.GetById(id, ct).Result;

            if(Patient == null) return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
            {
                throw new ConflictException($"Patient with this phone number {dto.Phone} already exists.");
            }

            _mapper.Map(dto, Patient);
            await _patientRepository.UpdateAsync(Patient, ct);
            return true;
        }
    }
}
