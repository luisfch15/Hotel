using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class Role
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string TipoInterfaz { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
