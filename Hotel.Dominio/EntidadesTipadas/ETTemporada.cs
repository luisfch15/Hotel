using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETTemporada
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public decimal FactorMultiplicador { get; set; }

    public decimal SobretasaFinDeSemana { get; set; }

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

}
