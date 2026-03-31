using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookly.Controllers
{
    public class UserController : ODataControllerBase<UserDto, User>
    {
        private readonly IMapper mapper;

        public UserController(IGenericService<User> service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override UserDto ToDto(User entity) => this.mapper.Map<UserDto>(entity);

        protected override User ToEntity(UserDto dto)
        {
            var user = this.mapper.Map<User>(dto);
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            return user;
        }

        [AllowAnonymous]
        public override Task<IActionResult> Post([FromBody] UserDto dto) => base.Post(dto);
    }
}
