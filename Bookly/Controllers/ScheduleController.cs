using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;

namespace Bookly.Controllers
{
    [Authorize(Policy = "SuperuserOrOperator")]
    public class ScheduleController : ODataControllerBase<ScheduleDto, Schedule>
    {
        private readonly IMapper mapper;

        public ScheduleController(IScheduleService service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override ScheduleDto ToDto(Schedule entity) => this.mapper.Map<ScheduleDto>(entity);

        protected override Schedule ToEntity(ScheduleDto dto) => this.mapper.Map<Schedule>(dto);
    }
}
