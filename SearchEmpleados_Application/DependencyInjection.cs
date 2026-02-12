using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace SearchEmpleados_Application
{
    /// <summary>
    /// Clase dedicada a inyectar dependencias necesarias del assembly
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Se agregan los validators de este assembly
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            return services;
        }
    }
}
