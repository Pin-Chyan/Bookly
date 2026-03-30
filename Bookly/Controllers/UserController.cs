using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

namespace Bookly.Controllers
{
    public class UserController : ODataControllerBase<UserDto, User, long>
    {
        private readonly IMapper mapper;

        public UserController(IGenericService<User> service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override UserDto ToDto(User entity) => this.mapper.Map<UserDto>(entity);

        protected override User ToEntity(UserDto dto) => this.mapper.Map<User>(dto);
    }
}
