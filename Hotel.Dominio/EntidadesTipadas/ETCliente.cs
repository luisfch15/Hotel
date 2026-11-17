using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETCliente
{
    public int Id { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NumeroDocumento { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Nacionalidad { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Email { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string? TelefonoEmergencia { get; set; }

    public string? DireccionResidencia { get; set; }

    public string? PreferenciasHabitacion { get; set; }

    public bool EsClienteFrecuente { get; set; }

    public decimal PorcentajeDescuento { get; set; }

    public decimal TotalFacturadoAcumulado { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

}
