using System;
using System.Collections.Generic;

namespace Hotel.Dominio.EntidadesTipadas;

public partial class ETPlatillo
{
    public int Id { get; set; }

    public int CategoriaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int TiempoPreparacionMinutos { get; set; }

    public string? ImagenUrl { get; set; }

    public bool Disponible { get; set; }

    public bool Activo { get; set; }

}
