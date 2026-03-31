using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

namespace Bookly.Controllers
{
    public class SlotController : ODataControllerBase<SlotDto, Slot>
    {
        public SlotController(ISlotService service, IMapper mapper, IValidator<SlotDto> validator)
            : base(service, mapper, validator)
        {
        }
    }
}
