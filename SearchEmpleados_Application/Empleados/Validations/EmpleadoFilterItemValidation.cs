using FluentValidation;
using SearchEmpleados_Application.Empleados.DTOs;

namespace SearchEmpleados_Application.Empleados.Validations
{

    /// <summary>
    /// Clase dedicada a validar los inputs en la busqueda de un listado de empleados filtrados
    /// </summary>
    public class EmpleadoFilterItemValidation : AbstractValidator<EmpleadoSearchFilterRequest>
    {
        public EmpleadoFilterItemValidation()
        {
            // Validar EmpleadoId > 0 cuando EmpleadoId No es nulo
            RuleFor(e => e.EmpresaId)
                .GreaterThan(0)
                .When(e => e.EmpresaId.HasValue);

            // Validar Page > 0
            RuleFor(x => x.Page)
                .GreaterThan(0);

            // Validar 0 < Page size < 100
            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                .LessThanOrEqualTo(100);

        }
    }
}
