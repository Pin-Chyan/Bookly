using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;

namespace Bookly.Controllers
{
    [Authorize(Policy = "SuperuserOrOperator")]
    public class ServiceController : ODataControllerBase<BookableServiceDto, BookableService>
    {
        private readonly IMapper mapper;

        public ServiceController(IGenericService<BookableService> service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override BookableServiceDto ToDto(BookableService entity) => this.mapper.Map<BookableServiceDto>(entity);

        protected override BookableService ToEntity(BookableServiceDto dto) => this.mapper.Map<BookableService>(dto);
    }
}
