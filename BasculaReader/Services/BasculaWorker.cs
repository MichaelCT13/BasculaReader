using BasculaReader.Interfaces;

namespace BasculaReader
{
    /// <summary>
    /// Servicio hospedado responsable de administrar el ciclo de vida de la aplicación.
    ///
    /// Esta clase se ejecuta automáticamente al iniciar la aplicación y coordina el inicio
    /// y la finalización del servicio encargado de la comunicación con el indicador de báscula.
    ///
    /// Su responsabilidad se limita a controlar el ciclo de vida de la aplicación, delegando
    /// toda la lógica de negocio y comunicación serial a las clases correspondientes.
    /// </summary>
    public class BasculaWorker : BackgroundService
    {
        //Inyeccion de IBasculaService y ILogger<BasculaWorker> en el constructor
        private readonly IBasculaService _basculaService;
        private readonly ILogger<BasculaWorker> _logger;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="BasculaWorker"/>.
        /// </summary>
        /// <param name="basculaService">
        /// Servicio encargado de administrar la lógica de comunicación con la báscula.
        /// </param>
        /// <param name="logger">
        /// Servicio utilizado para registrar eventos y mensajes de la aplicación.
        /// </param>
        public BasculaWorker(IBasculaService basculaService, ILogger<BasculaWorker> logger)
        {
            _basculaService = basculaService;
            _logger = logger;
        }

        /// <summary>
        /// Ejecuta el servicio en segundo plano.
        ///
        /// Al iniciar la aplicación se establece la comunicación con la báscula y el
        /// servicio permanece activo hasta que la aplicación sea detenida.
        /// </summary>
        /// <param name="stoppingToken">
        /// Token utilizado para cancelar la ejecución del servicio.
        /// </param>
        /// <returns>
        /// Una tarea asincrónica que representa la ejecución del servicio.
        /// </returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Iniciando servicio de lectura de báscula...");

            await _basculaService.IniciarAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }


        /// <summary>
        /// Se ejecuta cuando la aplicación está por finalizar.
        ///
        /// Permite liberar los recursos utilizados por el servicio de comunicación
        /// antes de que el proceso termine.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token utilizado para cancelar la operación.
        /// </param>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de detención del servicio.
        /// </returns>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deteniendo servicio de lectura de báscula...");

            await _basculaService.DetenerAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }

    }
}
