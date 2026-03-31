using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class AppointmentService : GenericService<Appointment>, IAppointmentService
    {
        private readonly IUserContext userContext;

        public AppointmentService(IGenericRepository<Appointment> repository, IUserContext userContext)
            : base(repository)
        {
            this.userContext = userContext;
        }

        public override async Task<Appointment> AddAsync(Appointment entity)
        {
            if (this.userContext.IsClient)
            {
                entity.ClientId = this.userContext.UserId;
            }

            return await base.AddAsync(entity);
        }
    }
}
