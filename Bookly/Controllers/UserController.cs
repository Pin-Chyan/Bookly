using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using AutoMapper;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookly.Controllers
{
    public class UserController : ODataControllerBase<UserDto, User>
    {
        public UserController(IGenericService<User> service, IMapper mapper, IValidator<UserDto> validator)
            : base(service, mapper, validator)
        {
        }

        protected override User ToEntity(UserDto dto)
        {
            var user = base.ToEntity(dto);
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
