using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Hotel.AccesoDatos.Contexto;
using Hotel.AccesoDatos.Implementaciones;
using Hotel.Dominio.DTO;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.LogicaDeNegocio.Implementaciones;

// Configuración regional global en colones costarricenses (₡)
var culturaCR = new CultureInfo("es-CR");
culturaCR.NumberFormat.CurrencySymbol = "₡";
CultureInfo.DefaultThreadCurrentCulture = culturaCR;
CultureInfo.DefaultThreadCurrentUICulture = culturaCR;

var builder = WebApplication.CreateBuilder(args);

// Controladores REST sin validación implícita estricta para propiedades de navegación opcionales
builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger (paquete Swashbuckle.AspNetCore)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cadena de conexión leída desde appsettings.json (fuera del código fuente)
var cadenaConexion = builder.Configuration.GetConnectionString("HotelDB")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'HotelDB' en appsettings.json.");

builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer(cadenaConexion));

// AutoMapper (perfil AutoMapperProfile de Hotel.Dominio)
builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile));

// Unidad de trabajo
builder.Services.AddScoped<IUnidadTrabajoEF, UnidadTrabajoEF>();

// Lógica de negocios
builder.Services.AddScoped<IAcompanantesReservaLN, AcompanantesReservaLN>();
builder.Services.AddScoped<ICategoriasPlatilloLN, CategoriasPlatilloLN>();
builder.Services.AddScoped<IClienteLN, ClienteLN>();
builder.Services.AddScoped<IConsumosAdicionaleLN, ConsumosAdicionaleLN>();
builder.Services.AddScoped<IDetalleFacturaLN, DetalleFacturaLN>();
builder.Services.AddScoped<IDetallePedidoLN, DetallePedidoLN>();
builder.Services.AddScoped<IFacturaLN, FacturaLN>();
builder.Services.AddScoped<IHabitacioneLN, HabitacioneLN>();
builder.Services.AddScoped<IPagoLN, PagoLN>();
builder.Services.AddScoped<IPedidosRestauranteLN, PedidosRestauranteLN>();
builder.Services.AddScoped<IPlatilloLN, PlatilloLN>();
builder.Services.AddScoped<IReservacioneLN, ReservacioneLN>();
builder.Services.AddScoped<IRoleLN, RoleLN>();
builder.Services.AddScoped<ITemporadaLN, TemporadaLN>();
builder.Services.AddScoped<ITiposHabitacionLN, TiposHabitacionLN>();
builder.Services.AddScoped<IUsuarioLN, UsuarioLN>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
