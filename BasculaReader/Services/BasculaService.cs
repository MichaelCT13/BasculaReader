using BasculaReader.Interfaces;
using BasculaReader.Models;
using BasculaReader.Configuration;
using Microsoft.Extensions.Options;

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
        private readonly ILogger<BasculaService> _logger;

        private readonly BasculaOptions _options;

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
        public BasculaService(ISerialPortService serialPortService, ILogger<BasculaService> logger, IOptions<BasculaOptions> options)
        {
            _serialPortService = serialPortService;
            _logger = logger;
            _options = options.Value;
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
                        _logger.LogInformation("Intentando conectar con el indicador...");
                        await _serialPortService.ConectarAsync(cancellationToken);
                    }

                    if (_serialPortService.EstaConectado)
                    {
                        _logger.LogInformation("Iniciando lectura del indicador...");
                        await _serialPortService.IniciarLecturaAsync(cancellationToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                           ex,
                           "Ocurrió un error en el servicio de comunicación con la báscula.");
                }

                _logger.LogInformation(
                            "Reintentando conexión en {Segundos} segundos...",
                            _options.ReconnectIntervalSeconds);

                if (!_options.AutoReconnect)
                {
                    _logger.LogInformation(
                        "La reconexión automática se encuentra deshabilitada.");

                    break;
                }

                // Espera antes de intentar reconectar.
                await Task.Delay(
                        TimeSpan.FromSeconds(_options.ReconnectIntervalSeconds),
                        cancellationToken);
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
