

using BasculaReader;
using BasculaReader.Configuration;
using BasculaReader.Interfaces;
using BasculaReader.Models;
using BasculaReader.Services;

var builder = Host.CreateApplicationBuilder(args);

//Registros de Servicio para inyeccion de dependencias
builder.Services.Configure<BasculaOptions>(
    builder.Configuration.GetSection("Bascula"));

builder.Services.AddSingleton<ISerialPortService, SerialPortService>();
builder.Services.AddSingleton<IBasculaService, BasculaService>();

builder.Services.AddHostedService<BasculaWorker>();

var host = builder.Build();
host.Run();
