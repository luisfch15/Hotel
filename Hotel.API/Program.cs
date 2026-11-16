using Hotel.AccesoDatos.Contexto;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Cadena de conexión leída desde appsettings.json (fuera del código fuente)
var cadenaConexion = builder.Configuration.GetConnectionString("HotelDB")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'HotelDB' en appsettings.json.");

builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer(cadenaConexion));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
