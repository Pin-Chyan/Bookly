using Bookly.Validations;

using FluentValidation;

namespace Bookly.Configurations
{
    public static class ValidationExtensions
    {
        public static IServiceCollection AddValidation(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<UserValidator>();

            return services;
        }
    }
}
