using SearchEmpleados_Application.Common.DTOs;
using SearchEmpleados_Application.Common.Exceptions;
using SearchEmpleados_Application.Empleados.DTOs;
using SearchEmpleados_Application.Empleados.Repositories;
using SearchEmpleados_Application.Properties.Resources;

namespace SearchEmpleados_Application.Empleados.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository _repository;

        public EmpleadoService(IEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public Task<PagedResult<EmpleadoFilterItemDto>> GetEmpleadosAsync(EmpleadoSearchFilterRequest filtro)
        {
            #region Validaciones
            if (filtro.EmpresaId.HasValue && filtro.EmpresaId <= 0)
                throw new BusinessException(ExceptionsMessages.ExceptionBusiness_EmpresaIdInvalid);

            #endregion

            return _repository.GetEmpleadosAsync(filtro);
        }

    }
}
