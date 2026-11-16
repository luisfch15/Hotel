using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class AcompanantesReserva
{
    public int Id { get; set; }

    public int ReservacionId { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NumeroDocumento { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public bool EsMenorEdad { get; set; }

    public virtual Reservacione Reservacion { get; set; } = null!;
}
