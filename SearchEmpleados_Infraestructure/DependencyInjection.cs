using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SearchEmpleados_Application.Empleados.Repositories;
using SearchEmpleados_Application.Empleados.Services;
using SearchEmpleados_Infraestructure.Context;
using SearchEmpleados_Infraestructure.Properties.Resources;
using SearchEmpleados_Infraestructure.Repositories.Empleados;

namespace SearchEmpleados_Infraestructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services, string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException(ExceptionsMessages.Exception_ConnectionString_Empty);

            services.AddDbContext<AppDbContext>(
                options =>
                    options.UseSqlServer(connectionString));

            services.AddScoped<IEmpleadoService, EmpleadoService>();
            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

            return services;
        }
    }
}
