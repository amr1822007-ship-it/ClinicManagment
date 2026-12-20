using AutoMapper;
using ClincManagment.DTOs.clinics;
using ClincManagment.Entites;
namespace ClincManagment.profile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<clinic, clinicdto>();
            CreateMap<createClinicDto, clinic>();
            CreateMap<updateClinicDto, clinic>();
        }

    }
}
