using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETRole
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string TipoInterfaz { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

}
