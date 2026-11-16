using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class ConsumosAdicionale
{
    public int Id { get; set; }

    public int ReservacionId { get; set; }

    public int? UsuarioRegistroId { get; set; }

    public string Concepto { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public virtual Reservacione Reservacion { get; set; } = null!;

    public virtual Usuario? UsuarioRegistro { get; set; }
}
