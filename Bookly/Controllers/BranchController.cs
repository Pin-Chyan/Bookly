using AutoMapper;

using Bookly.Entity.DTOs;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;

namespace Bookly.Controllers
{
    public class BranchController : ODataControllerBase<BranchDto, Branch>
    {
        public BranchController(IGenericService<Branch> service, IMapper mapper, IValidator<BranchDto> validator)
            : base(service, mapper, validator)
        {
        }

        [Authorize(Policy = "SuperuserOnly")]
        public override Task<IActionResult> Post([FromBody] BranchDto dto) => base.Post(dto);

        [Authorize(Policy = "SuperuserOrOperator")]
        public override Task<IActionResult> Put([FromRoute] long key, [FromBody] BranchDto dto) => base.Put(key, dto);

        [Authorize(Policy = "SuperuserOrOperator")]
        public override Task<IActionResult> Patch([FromRoute] long key, [FromBody] Delta<BranchDto> delta) => base.Patch(key, delta);

        [Authorize(Policy = "SuperuserOnly")]
        public override Task<IActionResult> Delete([FromRoute] long key) => base.Delete(key);
    }
}
