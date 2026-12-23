using AutoMapper;
using ClincManagment.DTOs.clinics;
using ClincManagment.Entites;
using ClinicManagment.Entites;

namespace ClincManagment.profile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            Mapclinic();
            Mappatient();
        }

        private void Mapclinic()
        {
            CreateMap<clinic, clinicdto>();
            CreateMap<createClinicDto, clinic>();
            CreateMap<updateClinicDto, clinic>();
        }
        private void Mappatient()
        {
            CreateMap<patient, patientdto>();
            CreateMap<createPatientDto, patient>();
            CreateMap<updatePatientDto, patient>();
        }

    }
}
