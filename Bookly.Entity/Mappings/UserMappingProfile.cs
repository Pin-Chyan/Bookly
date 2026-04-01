using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;

namespace Bookly.Entity.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserDto>();

            CreateMap<UserDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Branch, opt => opt.Ignore());
        }
    }
}
