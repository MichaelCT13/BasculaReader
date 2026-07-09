
using System.IO.Ports;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BasculaReader.Configuration;
using BasculaReader.Interfaces;
using BasculaReader.Models;
using BasculaReader.Exceptions;


namespace BasculaReader.Services
{
    /* 
    =====================================================================================================
        Servicio que implementa la interfaz ISerialPortService para manejar la comunicación con la 
        báscula a través del puerto serie. 
    =====================================================================================================
    */
    public class SerialPortService : ISerialPortService
    {
        #region Campos privados

        private readonly ILogger<SerialPortService> _logger;
        private readonly BasculaOptions _options;

        private SerialPort? _serialPort;

        /// <summary>
        /// Objeto utilizado para sincronizar el acceso al puerto serial.
        /// </summary>
        private readonly object _lock = new();

        #endregion

        #region Propiedades
        /// <summary>
        /// Se ejecuta cuando se recibe un nuevo peso desde el indicador.
        /// </summary>
        public BasculaInfo InformacionActual { get; } = new();

        /// <summary>
        /// Establece la comunicación con el puerto serial.
        /// </summary>
        public BasculaStatus EstadoActual { get; } = new();

        /// <summary>
        /// Finaliza la comunicación con el puerto serial.
        /// </summary>
        public bool EstaConectado => EstadoActual.Conectada;

        #endregion

        #region Eventos
        /// <summary>
        /// Se desencadena cuando se recibe un nuevo peso desde el indicador.
        ///
        /// Este evento permite notificar a otros componentes de la aplicación
        /// que existe una nueva lectura disponible sin necesidad de realizar
        /// consultas periódicas al servicio.
        /// </summary>
        public event EventHandler<decimal>? PesoActualizado;

        #endregion

        #region Constructor

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="SerialPortService"/>.
        /// </summary>
        /// <param name="logger">
        /// Servicio encargado del registro de eventos de la aplicación.
        /// </param>
        /// <param name="options">
        /// Configuración del indicador de báscula obtenida desde appsettings.json.
        /// </param>
        public SerialPortService(
            ILogger<SerialPortService> logger,
            IOptions<BasculaOptions> options)
        {
            _logger = logger;
            _options = options.Value;
        }

        #endregion


        #region Metodos publicos
        /// <summary>
        /// Establece la comunicación con el puerto serial configurado.
        ///
        /// Durante su implementación realizará la apertura del puerto,
        /// validará la configuración del indicador e iniciará el proceso
        /// de lectura continua de los datos recibidos.
        /// </summary>
        /// <param name="cancellationToken">
        /// Token utilizado para cancelar la operación de conexión.
        /// </param>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de conexión.
        /// </returns>
        public Task ConectarAsync(CancellationToken cancellationToken) {
            cancellationToken.ThrowIfCancellationRequested();


            lock (_lock)
            {
                try
                {
                    if (EstaConectado)
                    {
                        _logger.LogInformation("El puerto serial {Puerto} ya se encuentra abierto", _options.Puerto);
                        return Task.CompletedTask;
                    }
                    if (!ExistePuerto()) {
                        ActualizarEstadoDesconectado("El puerto {Puerto} no existe.");

                        _logger.LogWarning(
                            "No se encontró el puerto serial {Puerto}.",
                            _options.Puerto);

                        return Task.CompletedTask;
                    }

                    _serialPort = CrearPuertoSerial();

                    _serialPort.Open();

                    ActualizarEstadoConectado();

                    _logger.LogInformation(
                        "Puerto serial {Puerto} conectado correctamente.",
                        _options.Puerto);

                }
                catch (UnauthorizedAccessException ex) {
                    _serialPort?.Dispose();
                    _serialPort = null;

                    ActualizarEstadoDesconectado("El puerto serial está siendo utilizado por otra aplicación.");

                    _logger.LogError(
                        ex,
                        "El puerto {Puerto} está ocupado.",
                        _options.Puerto);
                }
                catch (IOException ex)
                {
                    _serialPort?.Dispose();
                    _serialPort = null;

                    ActualizarEstadoDesconectado(
                        "Ocurrió un error de entrada o salida durante la comunicación.");

                    _logger.LogError(ex,
                        "Error de comunicación con el puerto serial.");
                }
                catch (Exception ex)
                {
                    _serialPort?.Dispose();
                    _serialPort = null;

                    ActualizarEstadoDesconectado(ex.Message);

                    _logger.LogError(
                        ex,
                        "Ocurrió un error al establecer la conexión con el puerto serial.");
                }
            
            }
             return Task.CompletedTask; 
        }

        /// <summary>
        /// Finaliza la comunicación con el indicador de báscula.
        ///
        /// Libera los recursos utilizados por el puerto serial y detiene
        /// cualquier proceso de lectura que se encuentre en ejecución.
        /// </summary>
        /// <returns>
        /// Una tarea asincrónica que representa el proceso de desconexión.
        /// </returns>
        public Task DesconectarAsync(CancellationToken cancellationToken) {

            cancellationToken.ThrowIfCancellationRequested();

            lock (_lock)
            {
                try
                {
                    if (_serialPort == null)
                    {
                        return Task.CompletedTask;
                    }

                    if (_serialPort.IsOpen)
                    {
                        _serialPort.Close();
                    }

                    _serialPort.Dispose();
                    _serialPort = null;

                    ActualizarEstadoDesconectado("Puerto serial desconectado.");

                    _logger.LogInformation(
                        "Puerto serial {Puerto} desconectado correctamente.",
                        _options.Puerto);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Ocurrió un error al desconectar el puerto serial {Puerto}.",
                        _options.Puerto);
                }

                return Task.CompletedTask;
            }

        }

        /// <summary>
        /// Inicia la lectura continua del indicador.
        /// </summary>
        public async Task IniciarLecturaAsync(CancellationToken cancellationToken)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                _logger.LogWarning(
                    "No es posible iniciar la lectura porque el puerto serial no está conectado.");

                return;
            }

            EstadoActual.Leyendo = true;

            _logger.LogInformation(
                "Iniciando lectura continua del indicador.");

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    string lectura = _serialPort.ReadLine();

                    if (string.IsNullOrWhiteSpace(lectura))
                    {
                        continue;
                    }

                    ProcesarLectura(lectura.Trim());
                }
                catch (TimeoutException)
                {
                    // Es normal cuando no llegan datos.
                }
                catch (IOException ex)
                {
                    ActualizarEstadoDesconectado(
                        "Se perdió la comunicación con el indicador.");

                    _logger.LogError(
                        ex,
                        "Se perdió la comunicación con el puerto {Puerto}.",
                        _options.Puerto);

                    await DesconectarAsync(cancellationToken);

                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error durante la lectura del puerto serial.");
                }

                await Task.Delay(20, cancellationToken);
            }

            EstadoActual.Leyendo = false;
        }

        #endregion

        
        #region Métodos privados

        /// <summary>
        /// Verifica si el puerto serial configurado existe en el equipo.
        /// </summary>
        /// <returns>
        /// <c>true</c> si el puerto existe; en caso contrario, <c>false</c>.
        /// </returns>
        private bool ExistePuerto()
        {
            var existe = SerialPort.GetPortNames().Any(port => port.Equals(_options.Puerto, StringComparison.OrdinalIgnoreCase));

            if (!existe)
            {
                _logger.LogWarning("El puerto serial {Puerto} no fue encontrado.", _options.Puerto);
            }

            return existe;
        }

        /// <summary>
        /// Crea y configura una instancia del puerto serial utilizando
        /// la configuración definida en el archivo appsettings.json.
        /// </summary>
        /// <returns>
        /// Una instancia configurada de <see cref="SerialPort"/>.
        /// </returns>
        private SerialPort CrearPuertoSerial()
        {
            return new SerialPort
            {
                PortName = _options.Puerto,
                BaudRate = _options.BaudRate,                
                DataBits = _options.DataBits,
                Parity = Enum.Parse<Parity>(_options.Parity),
                StopBits = Enum.Parse<StopBits>(_options.StopBits),
                ReadTimeout = _options.ReadTimeout,
                WriteTimeout = _options.WriteTimeout
            };
        }

        /// <summary>
        /// Actualiza el estado del servicio cuando la conexión con el indicador
        /// se establece correctamente.
        /// </summary>
        private void ActualizarEstadoConectado()
        {
            EstadoActual.Conectada = true;
            EstadoActual.PuertoAbierto = true;
            EstadoActual.Leyendo = false;
            EstadoActual.Mensaje = "Conectado correctamente.";

            InformacionActual.Puerto = _options.Puerto;
            InformacionActual.Marca = _options.Marca;
            InformacionActual.Modelo = _options.Modelo;
            InformacionActual.Conectada = true;
        }

        /// <summary>
        /// Actualiza el estado del servicio cuando ocurre un error de comunicación
        /// o el puerto serial deja de estar disponible.
        /// </summary>
        /// <param name="mensaje">
        /// Mensaje descriptivo del motivo de la desconexión.
        /// </param>
        private void ActualizarEstadoDesconectado(string mensaje)
        {
            EstadoActual.Conectada = false;
            EstadoActual.PuertoAbierto = false;
            EstadoActual.Leyendo = false;
            EstadoActual.Mensaje = mensaje;
            InformacionActual.Conectada = false;
        }

        /// <summary>
        /// Procesa una lectura recibida desde el indicador.
        /// </summary>
        /// <param name="lectura">
        /// Trama recibida desde el puerto serial.
        /// </param>
        private void ProcesarLectura(string lectura)
        {
            InformacionActual.UltimaLectura = DateTime.Now;
            InformacionActual.Conectada = true;


            _logger.LogInformation(
                "Trama recibida: {lectura}",
                lectura);

            
            // TODO:
            // Parsear la trama cuando se tenga el indicador.

            // TODO:
            // Actualizar InformacionActual.Peso

            // TODO:
            // Actualizar InformacionActual.Estable

            // TODO:
            // Disparar el evento PesoActualizado
        }

        #endregion

    }
}
