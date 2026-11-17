using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETUsuario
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

}
