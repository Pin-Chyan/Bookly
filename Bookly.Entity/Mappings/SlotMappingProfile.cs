using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class SlotMappingProfile : Profile
    {
        public SlotMappingProfile()
        {
            CreateMap<Slot, SlotDto>();

            CreateMap<SlotDto, Slot>()
                .ForMember(dest => dest.Branch, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.Schedule, opt => opt.Ignore());
        }
    }
}
