using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;

namespace Bookly.Controllers
{
    [Authorize(Policy = "SuperuserOrOperator")]
    public class ScheduleController : ODataControllerBase<ScheduleDto, Schedule>
    {
        public ScheduleController(IScheduleService service, IMapper mapper, IValidator<ScheduleDto> validator)
            : base(service, mapper, validator)
        {
        }
    }
}
