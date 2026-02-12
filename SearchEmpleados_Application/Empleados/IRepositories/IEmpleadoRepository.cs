using SearchEmpleados_Application.Common.DTOs;
using SearchEmpleados_Application.Empleados.DTOs;

namespace SearchEmpleados_Application.Empleados.Repositories
{
    public interface IEmpleadoRepository
    {
        Task<PagedResult<EmpleadoFilterItemDto>> GetEmpleadosAsync(EmpleadoSearchFilterRequest filtro);
    }
}
