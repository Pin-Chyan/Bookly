using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

namespace Bookly.Controllers
{
    public class ScheduleController : ODataControllerBase<ScheduleDto, Schedule, long>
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
