using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class SlotMappingProfile : Profile
    {
        public SlotMappingProfile()
        {
            CreateMap<Slot, SlotDto>().ReverseMap();
        }
    }
}
