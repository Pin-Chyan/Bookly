using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

namespace Bookly.Controllers
{
    public class BranchController : ODataControllerBase<BranchDto, Branch, long>
    {
        private readonly IMapper mapper;

        public BranchController(IGenericService<Branch> service, IMapper mapper) : base(service)
        {
            this.mapper = mapper;
        }

        protected override BranchDto ToDto(Branch entity) => this.mapper.Map<BranchDto>(entity);

        protected override Branch ToEntity(BranchDto dto) => this.mapper.Map<Branch>(dto);
    }
}
