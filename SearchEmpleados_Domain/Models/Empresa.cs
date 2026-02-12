using SearchEmpleados_Domain.Properties.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Domain.Entidades
{
    /// <summary>
    /// Representa a la entidad Empresa
    /// </summary>
    public class Empresa
    {
        #region Propiedades
        public int EmpresaId { get; private set; }
        public string NombreEmpresa { get; private set; } = string.Empty;

        private readonly List<Empleado> _empleados = new();
        public IReadOnlyCollection<Empleado> Empleados => _empleados;
        #endregion

        #region Constructor
        public Empresa(int empresaId, string nombreEmpresa)
        {
            #region Validaciones
            if (empresaId <= 0)
                throw new Exception(ExceptionsMessages.Exception_EmpresaIdInvalid);

            if (string.IsNullOrWhiteSpace(nombreEmpresa))
                throw new Exception(ExceptionsMessages.Exception_NombreEmpresaInvalid);
            #endregion

            EmpresaId = empresaId;
            NombreEmpresa = nombreEmpresa;
        }

        private Empresa() { }
        #endregion

        #region Metodos publicos
        public void AgregarEmpleado(Empleado empleado)
        {
            _empleados.Add(empleado);   
        }
        #endregion
    }
}
