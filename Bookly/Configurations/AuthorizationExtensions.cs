namespace Bookly.Configurations
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("SuperuserOnly", policy =>
                    policy.RequireRole("Superuser"));

                options.AddPolicy("SuperuserOrOperator", policy =>
                    policy.RequireRole("Superuser", "Operator"));
            });

            return services;
        }
    }
}