using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETTiposHabitacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int CapacidadAdultos { get; set; }

    public int CapacidadNinos { get; set; }

    public decimal PrecioBasePorNoche { get; set; }

    public decimal RecargoPersonaExtra { get; set; }

    public bool Activo { get; set; }

}
