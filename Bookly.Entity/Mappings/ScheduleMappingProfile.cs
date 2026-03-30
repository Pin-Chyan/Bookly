using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class ScheduleMappingProfile : Profile
    {
        public ScheduleMappingProfile()
        {
            CreateMap<Schedule, ScheduleDto>().ReverseMap();
        }
    }
}
