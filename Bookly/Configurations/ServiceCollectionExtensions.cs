using Bookly.Service.Interfaces;

using Bookly.Repository;
using Bookly.Service;

namespace Bookly.Configurations
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));

            services.AddScoped<ISlotService, SlotService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IScheduleService, ScheduleService>();

            return services;
        }
    }
}