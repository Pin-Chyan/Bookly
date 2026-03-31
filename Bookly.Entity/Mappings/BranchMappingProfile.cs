using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class BranchMappingProfile : Profile
    {
        public BranchMappingProfile()
        {
            CreateMap<Branch, BranchDto>();

            CreateMap<BranchDto, Branch>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}
