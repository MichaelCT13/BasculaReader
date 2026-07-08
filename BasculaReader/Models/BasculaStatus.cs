using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasculaReader.Models
{
    /* 
    ======================================================================================================
    Clase para recibir el estado operativo de la bascula, como si esta conectada, si el puerto esta 
    abierto, si esta leyendo, mensaje de error, reintentos y ultima lectura 
    ======================================================================================================
     */
    public class BasculaStatus
    {
        /// <summary>
        /// Indica si la báscula se encuentra conectada.
        /// </summary>
        public bool Conectada { get; set; }

        /// <summary>
        /// Indica si el puerto serial está abierto.
        /// </summary>
        public bool PuertoAbierto { get; set; }

        /// <summary>
        /// Indica si actualmente se están recibiendo datos.
        /// </summary>
        public bool Leyendo { get; set; }

        /// <summary>
        /// Describe el estado actual de la comunicación.
        /// </summary>
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>
        /// Número de intentos de reconexión realizados.
        /// </summary>
        public int Reintentos { get; set; }

        /// <summary>
        /// Fecha y hora de la última lectura recibida.
        /// </summary>
        public DateTime? UltimaLectura { get; set; }

    }
}
