using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class Factura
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

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Reservacione Reservacion { get; set; } = null!;

    public virtual Usuario? UsuarioEmisor { get; set; }
}
