//dotnet new webapi -o MiApi
//http://localhost:5048/swagger/index.html
//dotnet new apicontroller --name AlumnosController --output Controllers
//dotnet new apicontroller --name SaludoController --output Controllers
//dotnet new apicontroller --name ContadorController --output Controllers
//mkdir Services
//dotnet new class -n ISaludoService -o Services
//dotnet new class -n ContadorService -o Services

/*
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
*/

//http://localhost:5048/scalar
using System.Net.NetworkInformation;
using MiApi;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container
builder.Services.AddControllers();

//lo va a mandar a llamar cada vez que lo va a solicitar, cada que vez que lo solicita lo manda a llamr
//se manda a llamar al momento del constructor
builder.Services.AddTransient<ISaludoService, SaludoService>();
//builder.Services.AddTransient<IContadorService, ContadorService>(); //se llama al servicio las veces que se llama, se construyen nuevos valores
//builder.Services.AddScoped<IContadorService, ContadorService>(); //en este se llama una sola vez al servicio y asi se mostrarian 2 numeros iguales, si es dentro de las misma llamada, si se vuelve a llamar se onctruye solo uhn servicio
//builder.Services.AddSingleton<IContadorService, ContadorService>(); //parecido al Scoped, pero aqui en le momenot que se llama se queda ahi y no se mueven los datos, son iguales, siemore igual en todas la peticiones

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); // Reemplaza AddSwaggerGen()

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Reemplaza UseSwagger()
    app.MapScalarApiReference(); // Reemplaza UseSwaggerUI()
}

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
