using Bookly.Repository;
using Bookly.Service;
using Bookly.Service.Interfaces;

namespace Bookly.Configurations
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IUserContext, HttpUserContext>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<ISlotService, SlotService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IScheduleService, ScheduleService>();

            return services;
        }
    }
}
