using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class Temporada
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public decimal FactorMultiplicador { get; set; }

    public decimal SobretasaFinDeSemana { get; set; }

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Reservacione> Reservaciones { get; set; } = new List<Reservacione>();
}
