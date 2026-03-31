using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class ScheduleMappingProfile : Profile
    {
        public ScheduleMappingProfile()
        {
            CreateMap<Schedule, ScheduleDto>();

            CreateMap<ScheduleDto, Schedule>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}
