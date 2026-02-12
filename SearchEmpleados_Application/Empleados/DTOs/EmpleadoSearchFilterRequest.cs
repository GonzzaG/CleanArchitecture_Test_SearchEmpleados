using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Application.Empleados.DTOs
{
    /// <summary>
    /// DTO que representa la query con los filtros de busqueda de empleados paginados
    /// </summary>
    public class EmpleadoSearchFilterRequest
    {
        /// <summary>
        /// Propiedad (Nombre o email) por la que se filtrará en la consulta
        /// </summary>
        public string? Q { get; set; }

        /// <summary>
        /// Filtrar por id de la empresa
        /// </summary>
        public int? EmpresaId { get; set; }

        public int Page { get; set; } = 1;

        /// <summary>
        /// Cantidad de resultados en la consulta que se obtendrá
        /// <remarks>Por default se establece en 20</remarks>
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
