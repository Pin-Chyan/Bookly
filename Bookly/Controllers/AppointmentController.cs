using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

namespace Bookly.Controllers
{
    public class AppointmentController : ODataControllerBase<AppointmentDto, Appointment>
    {
        public AppointmentController(IAppointmentService service, IMapper mapper, IValidator<AppointmentDto> validator)
            : base(service, mapper, validator)
        {
        }
    }
}
