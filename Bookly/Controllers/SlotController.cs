using AutoMapper;
using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service;

namespace Bookly.Controllers
{
    public class SlotController : ODataControllerBase<SlotDto, Slot, long>
    {
        private readonly IMapper mapper;

        public SlotController(IGenericService<Slot> service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override SlotDto ToDto(Slot entity) => this.mapper.Map<SlotDto>(entity);

        protected override Slot ToEntity(SlotDto dto) => this.mapper.Map<Slot>(dto);
    }
}
