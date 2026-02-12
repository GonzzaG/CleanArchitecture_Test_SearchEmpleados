using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Application.Common.Exceptions
{
    /// <summary>
    /// Clase que representa una excepcion de negocio
    /// </summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
