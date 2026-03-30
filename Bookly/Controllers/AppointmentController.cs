using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

namespace Bookly.Controllers
{
    public class AppointmentController : ODataControllerBase<AppointmentDto, Appointment, long>
    {
        private readonly IMapper mapper;

        public AppointmentController(IAppointmentService service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override AppointmentDto ToDto(Appointment entity) => this.mapper.Map<AppointmentDto>(entity);

        protected override Appointment ToEntity(AppointmentDto dto) => this.mapper.Map<Appointment>(dto);
    }
}
