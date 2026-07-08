using BasculaReader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasculaReader.Interfaces
{
    /*
    ======================================================================================================
    Interface para el servicio de la báscula se encarga de iniciar y detener la lectura de 
    datos de la báscula.

    Esta interfaz abstrae las operaciones necesarias para iniciar y finalizar la comunicación,
    así como exponer la información y el estado actual de la báscula independientemente del
    medio de comunicación utilizado.
    ======================================================================================================
    */
    public interface IBasculaService
    {
        /// <summary>
        /// Obtiene la información más reciente reportada por el indicador de báscula.
        /// </summary>
        BasculaInfo InformacionActual { get; }

        /// <summary>
        /// Obtiene el estado actual de la comunicación con el indicador.
        /// </summary>
        BasculaStatus EstadoActual { get; }

        /// <summary>
        /// Inicia el servicio de comunicación con la báscula.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token utilizado para cancelar la operación de inicio.
        /// </param>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de inicialización del servicio.
        /// </returns>
        Task IniciarAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Finaliza la comunicación con la báscula liberando los recursos utilizados.
        /// </summary>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de detención del servicio.
        /// </returns>
        Task DetenerAsync(CancellationToken cancellationToken);
    }
}
