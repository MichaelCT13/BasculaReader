using BasculaReader.Interfaces;
using BasculaReader.Models;

namespace BasculaReader.Services
{
    /*
    ========================================================================================================
        Este servicio se encarga de manejar la lógica relacionada con la báscula, incluyendo la lectura de 
        datos, el procesamiento de la información y la comunicación con otros componentes del sistema. 
        Implementa la interfaz IBasculaService para garantizar que se cumplan los contratos definidos 
        para las operaciones de la báscula.
    ========================================================================================================
    */
    public class BasculaService : IBasculaService
    {
        private readonly ISerialPortService _serialPortService;

        /// <summary>
        /// Obtiene la información más reciente de la báscula.
        /// </summary>
        public BasculaInfo InformacionActual => _serialPortService.InformacionActual;

        /// <summary>
        /// Obtiene el estado actual del servicio.
        /// </summary>
        public BasculaStatus EstadoActual => _serialPortService.EstadoActual;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="BasculaService"/>.
        /// </summary>
        /// <param name="serialPortService">
        /// Servicio encargado de administrar la comunicación con el puerto serial
        /// del indicador de báscula.
        /// </param>
        public BasculaService(ISerialPortService serialPortService)
        {
            _serialPortService = serialPortService;
        }

        /// <summary>
        /// Inicia el servicio de comunicación con la báscula despues de conectarse.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token utilizado para cancelar la operación.
        /// </param>
        public async Task IniciarAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    if (!_serialPortService.EstaConectado)
                    {
                        await _serialPortService.ConectarAsync(cancellationToken);
                    }

                    if (_serialPortService.EstaConectado)
                    {
                        await _serialPortService.IniciarLecturaAsync(cancellationToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception)
                {
                    // Los errores ya son registrados por SerialPortService.
                }

                // Espera antes de intentar reconectar.
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }

        /// <summary>
        /// Finaliza la comunicación con la báscula
        /// liberando los recursos utilizados.
        /// </summary>
        public async Task DetenerAsync(CancellationToken cancellationToken)
        {
            await _serialPortService.DesconectarAsync(cancellationToken);
        }
    }
}
