

using BasculaReader;
using BasculaReader.Configuration;
using BasculaReader.Interfaces;
using BasculaReader.Services;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// Configuración de Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Services.AddSerilog();

// Configuración
//Registros de Servicio para inyeccion de dependencias
builder.Services.Configure<BasculaOptions>(
    builder.Configuration.GetSection("Bascula"));

// Servicios
builder.Services.AddSingleton<ISerialPortService, SerialPortService>();
builder.Services.AddSingleton<IBasculaService, BasculaService>();

// Worker
builder.Services.AddHostedService<BasculaWorker>();

var host = builder.Build();

try
{
    Log.Information("Iniciando BasculaReader...");

    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación finalizó inesperadamente.");
}
finally
{
    Log.CloseAndFlush();
}
