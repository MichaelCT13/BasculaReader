
using BasculaReader.Models;

namespace BasculaReader.Interfaces
{
    /*
    =========================================================================================================
        Interface que define los métodos y propiedades que debe implementar el servicio de puerto serie para 
        interactuar con la báscula. 
        Esta interfaz permite obtener información de la báscula, 
        su estado, y manejar eventos relacionados con la actualización del peso.
        
        Las implementaciones de esta interfaz son responsables de establecer la conexión,
        recibir la información enviada por el indicador, administrar el estado de la comunicación
        y notificar cuando exista una nueva lectura de peso disponible.
    =========================================================================================================
    */
    public interface ISerialPortService
    {

        /// <summary>
        /// Obtiene la información más reciente recibida desde el indicador de báscula.
        /// </summary>
        BasculaInfo InformacionActual { get; }


        /// <summary>
        /// Obtiene el estado actual de la comunicación con el indicador.
        /// </summary>
        BasculaStatus EstadoActual { get; }

        /// <summary>
        /// Indica si actualmente existe una conexión activa con el indicador de báscula.
        /// </summary>
        bool EstaConectado { get; }

        /// <summary>
        /// Se produce cuando el indicador reporta una nueva lectura de peso.
        ///
        /// El parámetro del evento representa el peso recibido desde el indicador.
        /// </summary>
        event EventHandler<decimal>? PesoActualizado;

        /// <summary>
        /// Establece la comunicación con el puerto serial configurado.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token utilizado para cancelar la operación de conexión.
        /// </param>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de conexión al indicador.
        /// </returns>
        Task ConectarAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Finaliza la comunicación con el puerto serial liberando los recursos utilizados.
        /// </summary>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de desconexión.
        /// </returns>
        Task DesconectarAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Inicia el proceso de lectura continua del puerto serial.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token para cancelar la operación.
        /// </param>
        Task IniciarLecturaAsync(CancellationToken cancellationToken);
    }
}
