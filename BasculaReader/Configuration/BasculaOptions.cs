using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasculaReader.Configuration
{
    /*
    =======================================================================================================
        BasculaOptions contiene la configuración de la báscula, incluyendo el nombre, 
        marca, modelo, puerto de comunicación, velocidad de transmisión (BaudRate), bits de datos, 
        paridad, bits de parada, tiempos de espera para lectura y escritura, opciones de reconexión 
        automática y detección automática del puerto.

        Los valores se obtienen desde el archivo appsettings.json mediante el patrón Options.
    =======================================================================================================
    */
    public class BasculaOptions
    {
        /// <summary>
        /// Nombre descriptivo de la báscula.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Marca del indicador de báscula.
        /// Se utiliza únicamente con fines informativos.
        /// </summary>
        public string Marca { get; set; }

        /// <summary>
        /// Modelo del indicador de báscula.
        /// Se utiliza únicamente con fines informativos.
        /// </summary>
        public string Modelo { get; set; }

        /// <summary>
        /// Puerto serial donde se encuentra conectado el indicador.
        /// Ejemplo: COM3.
        /// </summary>
        public string Puerto { get; set; }

        /// <summary>
        /// Velocidad de transmisión del puerto serial (Baud Rate).
        /// </summary>
        public int BaudRate { get; set; }

        /// <summary>
        /// Número de bits de datos utilizados por la comunicación serial.
        /// </summary>
        public int DataBits { get; set; }

        /// <summary>
        /// Tipo de paridad configurada para la comunicación serial.
        /// </summary>
        public string Parity { get; set; }

        /// <summary>
        /// Número de bits de parada utilizados por el puerto serial.
        /// </summary>
        public string StopBits { get; set; }

        /// <summary>
        /// Tiempo máximo de espera para operaciones de lectura.
        /// </summary>
        public int ReadTimeout { get; set; }

        /// <summary>
        /// Tiempo máximo de espera para operaciones de escritura.
        /// </summary>
        public int WriteTimeout { get; set; }

        /// <summary>
        /// Indica si la aplicación intentará reconectarse automáticamente
        /// cuando la comunicación con el indicador se pierda.
        /// </summary>
        public bool AutoReconnect { get; set; }

        /// <summary>
        /// Tiempo de espera entre cada intento de reconexión.
        /// </summary>
        public int ReconnectIntervalSeconds { get; set; }

        /// <summary>
        /// Tiempo máximo permitido sin recibir información del indicador
        /// antes de considerar la comunicación como perdida.
        /// </summary>
        public int TiempoSinLecturaSegundos { get; set; }

        /// <summary>
        /// Indica si la aplicación intentará localizar automáticamente
        /// el puerto serial donde se encuentra conectado el indicador.
        /// </summary>
        public bool DetectarPuertoAutomaticamente { get; set; }
    }
}
