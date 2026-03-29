using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class AppointmentService : GenericService<Appointment>, IAppointmentService
    {
        public AppointmentService(IGenericRepository<Appointment> repository)
            : base(repository)
        {
        }
    }
}
