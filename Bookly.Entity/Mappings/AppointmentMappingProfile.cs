using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class AppointmentMappingProfile : Profile
    {
        public AppointmentMappingProfile()
        {
            CreateMap<Appointment, AppointmentDto>().ReverseMap();
        }
    }
}
