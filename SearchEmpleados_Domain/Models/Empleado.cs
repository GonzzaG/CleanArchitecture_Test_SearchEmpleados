using SearchEmpleados_Domain.Properties.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SearchEmpleados_Domain.Entidades
{
    /// <summary>
    /// Representa a la entidad Empleado
    /// </summary>
    public class Empleado
    {
        #region Propiedades
        public int EmpleadoId { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public bool Activo { get; private set; }
        public int EmpresaId { get; private set; }
        public Empresa Empresa { get; private set; } = null!;
        private readonly List<Movimiento> _movimientos = new();
        public IReadOnlyCollection<Movimiento> Movimientos => _movimientos;
        #endregion

        #region Constructor
        public Empleado(int empleadoId, string nombre, string email, int empresaId, bool activo)
        {
            #region Validaciones
            if (empleadoId <= 0)
                throw new Exception(ExceptionsMessages.Exception_EmpleadoIdInvalid);

            if (string.IsNullOrEmpty(nombre))
                throw new Exception(ExceptionsMessages.Exception_NombreInvalid);

            if (empresaId <= 0)
                throw new Exception(ExceptionsMessages.Exception_EmpresaIdInvalid);
            #endregion

            EmpleadoId = empleadoId;
            Nombre = nombre;
            Email = email;
            Activo = activo;
            EmpresaId = empresaId;
        }

        private Empleado() { }
        #endregion
    }
}
