using SearchEmpleados_Application.Common.DTOs;
using SearchEmpleados_Application.Empleados.DTOs;

namespace SearchEmpleados_Application.Empleados.Services
{
    public interface IEmpleadoService
    {
        Task<PagedResult<EmpleadoFilterItemDto>> GetEmpleadosAsync(EmpleadoSearchFilterRequest filtro);
    }
}
