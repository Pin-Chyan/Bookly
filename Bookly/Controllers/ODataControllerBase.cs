using AutoMapper;
using AutoMapper.QueryableExtensions;

using Bookly.Constants;
using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace Bookly.Controllers
{
    [Authorize]
    public abstract class ODataControllerBase<TDtoEntity, TDbEntity> : ODataController
        where TDtoEntity : class, new()
        where TDbEntity : class, IEntity, new()
    {
        protected readonly IGenericService<TDbEntity> service;
        private readonly IMapper mapper;
        private readonly IValidator<TDtoEntity> validator;

        protected ODataControllerBase(IGenericService<TDbEntity> service, IMapper mapper, IValidator<TDtoEntity> validator)
        {
            this.service   = service;
            this.mapper    = mapper;
            this.validator = validator;
        }

        protected virtual TDtoEntity ToDto(TDbEntity entity) => this.mapper.Map<TDtoEntity>(entity);

        protected virtual TDbEntity ToEntity(TDtoEntity dto) => this.mapper.Map<TDbEntity>(dto);

        [EnableQuery]
        public virtual async Task<IActionResult> Get()
        {
            var entities = await this.service.GetAllAsync();
            var dtos = await entities.ProjectTo<TDtoEntity>(mapper.ConfigurationProvider).ToListAsync();

            return Ok(dtos.AsQueryable());
        }

        [EnableQuery]
        public virtual async Task<IActionResult> Get([FromRoute] long key)
        {
            var entity = await this.service.GetByIdAsync(key);
            if (entity == null)
            {
                return NotFound();
            }

            return Ok(ToDto(entity));
        }

        public virtual async Task<IActionResult> Post([FromBody] TDtoEntity dto)
        {
            if (dto == null)
            {
                return BadRequest("Request body is required.");
            }

            var validation = await this.validator.ValidateAsync(dto, options => options.IncludeRuleSets(RuleSets.Create));

            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }

            var created = await this.service.AddAsync(ToEntity(dto));
            return Created(ToDto(created));
        }

        public virtual async Task<IActionResult> Put([FromRoute] long key, [FromBody] TDtoEntity dto)
        {
            if (dto == null)
            {
                return BadRequest("Request body is required.");
            }

            var validation = await this.validator.ValidateAsync(dto, options => options.IncludeRuleSets(RuleSets.Update));

            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }

            var updated = await this.service.UpdateAsync(key, ToEntity(dto));
            if (updated == null)
            {
                return NotFound();
            }

            return Updated(ToDto(updated));
        }

        public virtual async Task<IActionResult> Patch([FromRoute] long key, [FromBody] Delta<TDtoEntity> delta)
        {
            var existing = await this.service.GetByIdAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            var dto = ToDto(existing);
            delta.Patch(dto);

            var validation = await this.validator.ValidateAsync(dto, options => options.IncludeRuleSets(RuleSets.Update));

            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }

            var updated = await this.service.UpdateAsync(key, ToEntity(dto));
            if (updated == null)
            {
                return NotFound();
            }

            return Updated(ToDto(updated));
        }

        public virtual async Task<IActionResult> Delete([FromRoute] long key)
        {
            var removed = await this.service.RemoveAsync(key);
            if (!removed)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
