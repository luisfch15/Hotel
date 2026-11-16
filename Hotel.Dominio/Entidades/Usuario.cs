using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class Usuario
{
    public int Id { get; set; }

    public int RolId { get; set; }

    public int? ClienteId { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<ConsumosAdicionale> ConsumosAdicionales { get; set; } = new List<ConsumosAdicionale>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<PedidosRestaurante> PedidosRestaurantes { get; set; } = new List<PedidosRestaurante>();

    public virtual ICollection<Reservacione> Reservaciones { get; set; } = new List<Reservacione>();

    public virtual Role Rol { get; set; } = null!;
}
