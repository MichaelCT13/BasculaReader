using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasculaReader.Exceptions
{
    /// <summary>
    /// Representa un error relacionado con la comunicación
    /// o el funcionamiento del indicador de báscula.
    /// </summary>
    public class BasculaException : Exception
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="BasculaException"/>.
        /// </summary>
        public BasculaException()
        {
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="BasculaException"/>
        /// con un mensaje descriptivo.
        /// </summary>
        /// <param name="message">
        /// Mensaje que describe el error.
        /// </param>
        public BasculaException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="BasculaException"/>
        /// con un mensaje descriptivo y una excepción interna.
        /// </summary>
        /// <param name="message">
        /// Mensaje que describe el error.
        /// </param>
        /// <param name="innerException">
        /// Excepción original que provocó el error.
        /// </param>
        public BasculaException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
