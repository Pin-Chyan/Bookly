using Bookly.Entity.Models;
using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace Bookly.Controllers
{
    [Authorize]
    public abstract class ODataControllerBase<TDtoEntity, TDbEntity> : ODataController
        where TDtoEntity : class, new()
        where TDbEntity : class, IEntity, new()
    {
        protected readonly IGenericService<TDbEntity> service;

        protected ODataControllerBase(IGenericService<TDbEntity> service)
        {
            this.service = service;
        }

        protected abstract TDtoEntity ToDto(TDbEntity entity);

        protected abstract TDbEntity ToEntity(TDtoEntity dto);

        [EnableQuery]
        public virtual async Task<IActionResult> Get()
        {
            var entities = await this.service.GetAllAsync();

            return Ok(entities.Select(ToDto).AsQueryable());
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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await this.service.AddAsync(ToEntity(dto));

            return Created(ToDto(created));
        }

        public virtual async Task<IActionResult> Put([FromRoute] long key, [FromBody] TDtoEntity dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existing = await this.service.GetByIdAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            var dto = ToDto(existing);
            delta.Patch(dto);
            
            var updated = await this.service.UpdateAsync(key, ToEntity(dto));
            if (updated == null)
            {
                return NotFound();
            }
            return Updated(ToDto(updated));
        }

        public virtual async Task<IActionResult> Delete([FromRoute] long key)
        {
            var removed = await service.RemoveAsync(key);
            if (!removed)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
