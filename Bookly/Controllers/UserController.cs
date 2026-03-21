using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service;

namespace Bookly.Controllers
{
    public class UserController : ODataControllerBase<UserDto, User, int>
    {
        private readonly IMapper _mapper;

        public UserController(IGenericService<User> service, IMapper mapper) : base(service)
        {
            _mapper = mapper;
        }

        protected override UserDto ToDto(User entity) => _mapper.Map<UserDto>(entity);

        protected override User ToEntity(UserDto dto) => _mapper.Map<User>(dto);
    }
}
