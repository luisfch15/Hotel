using System;

namespace Hotel.Dominio.DTO
{
    public class ResumenOcupacionMesDTO
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public int TotalReservaciones { get; set; }
        public int TotalNoches { get; set; }
        public decimal IngresoEstimado { get; set; }
    }

    public class IngresoPeriodoDTO
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public int CantidadPagos { get; set; }
        public decimal TotalIngresos { get; set; }
    }

    public class PlatilloMasSolicitadoDTO
    {
        public int PlatilloId { get; set; }
        public string NombrePlatillo { get; set; } = string.Empty;
        public int CantidadTotalSolicitada { get; set; }
        public decimal MontoTotalGenerado { get; set; }
    }
}
