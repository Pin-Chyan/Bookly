using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookly.Controllers
{
    [Authorize(Policy = "SuperuserOrOperator")]
    public class ServiceController : ODataControllerBase<BookableServiceDto, BookableService>
    {
        public ServiceController(IGenericService<BookableService> service, IMapper mapper, IValidator<BookableServiceDto> validator)
            : base(service, mapper, validator)
        {
        }

        [Authorize]
        public override Task<IActionResult> Get() => base.Get();
    }
}
