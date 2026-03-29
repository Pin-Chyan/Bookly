using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class SlotService : GenericService<Slot>, ISlotService
    {
        public SlotService(IGenericRepository<Slot> repository) : base(repository)
        {
        }
    }
}
