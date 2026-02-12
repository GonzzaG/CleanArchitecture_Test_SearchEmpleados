using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Application.Empleados.DTOs
{
    /// <summary>
    /// DTO del empleado obtenido en la consulta de empleados paginados
    /// </summary>
    public class EmpleadoFilterItemDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmpresaNombre { get; set; } = string.Empty;
        public DateTime? UltMovimientoFecha { get; set; }

    }
}
