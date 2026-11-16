using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class PedidosRestaurante
{
    public int Id { get; set; }

    public string CodigoPedido { get; set; } = null!;

    public int ReservacionId { get; set; }

    public int? UsuarioSolicitanteId { get; set; }

    public DateTime FechaPedido { get; set; }

    public DateTime FechaHoraDeseada { get; set; }

    public string ModalidadPedido { get; set; } = null!;

    public bool EsRoomService { get; set; }

    public int? NumeroMesa { get; set; }

    public int CantidadComensales { get; set; }

    public string EstadoPedido { get; set; } = null!;

    public string? InstruccionesEspeciales { get; set; }

    public decimal Subtotal { get; set; }

    public decimal RecargoRoomService { get; set; }

    public decimal Total { get; set; }

    public bool CargadoAfolio { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Reservacione Reservacion { get; set; } = null!;

    public virtual Usuario? UsuarioSolicitante { get; set; }
}
