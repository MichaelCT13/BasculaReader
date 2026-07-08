using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasculaReader.Models
{
    /*
    ======================================================================================================
    Clase para recibir la informacion de la bascula, como el peso, unidad, marca, modelo, puerto, etc.
    ======================================================================================================
    */
    public class BasculaInfo
    {
        /// <summary>
        /// Peso actual reportado por el indicador.
        /// </summary>
        public decimal Peso { get; set; }

        /// <summary>
        /// Unidad de medida utilizada por el indicador.
        /// Ejemplo: kg, g o lb.
        /// </summary>
        public string Unidad { get; set; } = "kg";

        /// <summary>
        /// Indica si existe comunicación con el indicador.
        /// </summary>
        public bool Conectada { get; set; }

        /// <summary>
        /// Indica si el peso reportado es estable.
        /// </summary>
        public bool Estable { get; set; }

        /// <summary>
        /// Marca del indicador.
        /// </summary>
        public string Marca { get; set; } = string.Empty;

        /// <summary>
        /// Modelo del indicador.
        /// </summary>
        public string Modelo { get; set; } = string.Empty;

        /// <summary>
        /// Puerto serial utilizado por el indicador.
        /// </summary>
        public string Puerto { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora de la última lectura recibida.
        /// </summary>
        public DateTime UltimaLectura { get; set; }
    }
}
