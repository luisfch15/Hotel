using Microsoft.Extensions.Configuration;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para pagos, ingresos por periodo y emisión/consulta de facturas.
    /// </summary>
    public class PagoFacturaControlador : ApiClientBase
    {
        public PagoFacturaControlador(IConfiguration configuration) : base(configuration) { }

        public Task<Result<IEnumerable<ETPago>>> ListarPagosAsync()
            => GetAsync<IEnumerable<ETPago>>("Pago/Listar");

        public Task<Result<IEnumerable<ETPago>>> ObtenerPagosPorReservacionAsync(int reservacionId)
            => PostAsync<IEnumerable<ETPago>>("Pago/Obtener", new ETPago { ReservacionId = reservacionId });

        public Task<Result<ETPago>> RegistrarPagoAsync(ETPago pago)
            => PostAsync<ETPago>("Pago/Insertar", pago);

        public Task<Result<IEnumerable<IngresoPeriodoDTO>>> IngresosPorPeriodoAsync(DateTime? inicio = null, DateTime? fin = null)
        {
            var partes = new List<string>();
            if (inicio.HasValue) partes.Add($"fechaInicio={Uri.EscapeDataString(inicio.Value.ToString("yyyy-MM-dd"))}");
            if (fin.HasValue) partes.Add($"fechaFin={Uri.EscapeDataString(fin.Value.ToString("yyyy-MM-dd"))}");
            var ruta = partes.Count > 0 ? $"Pago/IngresosPorPeriodo?{string.Join("&", partes)}" : "Pago/IngresosPorPeriodo";
            return GetAsync<IEnumerable<IngresoPeriodoDTO>>(ruta);
        }

        public Task<Result<IEnumerable<ETFactura>>> ListarFacturasAsync()
            => GetAsync<IEnumerable<ETFactura>>("Factura/Listar");

        public Task<Result<ETFactura>> EmitirFacturaAsync(ETFactura factura)
            => PostAsync<ETFactura>("Factura/Insertar", factura);
    }
}
