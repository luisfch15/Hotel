using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETFactura
{
    public int Id { get; set; }

    public string NumeroFactura { get; set; } = null!;

    public int ReservacionId { get; set; }

    public int ClienteId { get; set; }

    public int? UsuarioEmisorId { get; set; }

    public DateTime FechaEmision { get; set; }

    public decimal SubtotalHospedaje { get; set; }

    public decimal SubtotalRestaurante { get; set; }

    public decimal SubtotalConsumosAdicionales { get; set; }

    public decimal DescuentoTotal { get; set; }

    public decimal PorcentajeIva { get; set; }

    public decimal MontoIva { get; set; }

    public decimal TotalFactura { get; set; }

    public string EstadoFactura { get; set; } = null!;

    public List<ETDetalleFactura> DetalleFacturas { get; set; } = new List<ETDetalleFactura>();
}
