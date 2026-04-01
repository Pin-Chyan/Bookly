using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class BookableServiceMappingProfile : Profile
    {
        public BookableServiceMappingProfile()
        {
            CreateMap<BookableService, BookableServiceDto>();

            CreateMap<BookableServiceDto, BookableService>()
                .ForMember(dest => dest.Branch, opt => opt.Ignore());
        }
    }
}
