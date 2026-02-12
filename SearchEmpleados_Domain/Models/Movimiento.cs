using SearchEmpleados_Domain.Properties.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Domain.Entidades
{
    /// <summary>
    /// Representa al movimiento 
    /// </summary>
    public class Movimiento
    {
        #region Propiedades
        public int MovimientoId { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public Empleado Empleado { get; set; } = null!;
        #endregion

        #region Constructor
        public Movimiento(int movimientoId, int empleadoId, DateTime fecha, string tipo)
        {
            #region Validaciones
            if (movimientoId > 0)
                throw new Exception(ExceptionsMessages.Exception_Movimiento_FechaInvalid);

            if (empleadoId > 0)
                throw new Exception(ExceptionsMessages.Exception_EmpleadoIdInvalid);

            if (fecha > DateTime.Now)
                throw new Exception(ExceptionsMessages.Exception_Movimiento_FechaInvalid);
            #endregion

            MovimientoId = movimientoId;
            EmpleadoId = empleadoId;
            Fecha = fecha;
            Tipo = tipo;

        }

        private Movimiento() { }
        #endregion
    }
}
