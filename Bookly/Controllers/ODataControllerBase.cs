using Bookly.Service.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace Bookly.Controllers
{
    public abstract class ODataControllerBase<TDtoEntity, TDbEntity, TKey> : ODataController
        where TDtoEntity : class, new()
        where TDbEntity : class, new()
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
        public virtual async Task<IActionResult> Get([FromRoute] TKey key)
        {
            var entity = await this.service.GetByIdAsync(Convert.ToInt64(key));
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

        public virtual async Task<IActionResult> Put([FromRoute] TKey key, [FromBody] TDtoEntity dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var updated = await this.service.UpdateAsync(Convert.ToInt64(key), ToEntity(dto));
            if (updated == null)
            {
                return NotFound();
            }

            return Updated(ToDto(updated));
        }

        public virtual async Task<IActionResult> Patch([FromRoute] TKey key, [FromBody] Delta<TDtoEntity> delta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existing = await this.service.GetByIdAsync(Convert.ToInt64(key));
            if (existing == null)
            {
                return NotFound();
            }

            var dto = ToDto(existing);
            delta.Patch(dto);
            
            var updated = await this.service.UpdateAsync(Convert.ToInt64(key), ToEntity(dto));
            if (updated == null)
            {
                return NotFound();
            }
            return Updated(ToDto(updated));
        }

        public virtual async Task<IActionResult> Delete([FromRoute] TKey key)
        {
            var removed = await service.RemoveAsync(Convert.ToInt64(key));
            if (!removed)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
