using System;
using System.Collections.Generic;

namespace Hotel.Dominio.Entidades;

public partial class Reservacione
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public int ClienteId { get; set; }

    public int HabitacionId { get; set; }

    public int? TemporadaId { get; set; }

    public int? UsuarioRegistroId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int CantidadAdultos { get; set; }

    public int CantidadNinos { get; set; }

    public int CantidadHuespedes { get; set; }

    public int NochesHospedaje { get; set; }

    public string Estado { get; set; } = null!;

    public decimal TarifaBasePorNoche { get; set; }

    public decimal FactorTemporada { get; set; }

    public decimal RecargoFinDeSemana { get; set; }

    public decimal RecargoPersonasExtra { get; set; }

    public decimal DescuentoCliente { get; set; }

    public decimal SubtotalHospedaje { get; set; }

    public decimal TotalConsumosRestaurante { get; set; }

    public decimal TotalConsumosMinibarOtros { get; set; }

    public decimal AjustesAutorizados { get; set; }

    public decimal PorcentajeIva { get; set; }

    public decimal MontoIva { get; set; }

    public decimal CostoTotal { get; set; }

    public decimal PorcentajeAnticipo { get; set; }

    public decimal MontoAnticipoRequerido { get; set; }

    public decimal TotalPagado { get; set; }

    public decimal SaldoPendiente { get; set; }

    public DateTime? FechaHoraCheckInReal { get; set; }

    public DateTime? FechaHoraCheckOutReal { get; set; }

    public string? CodigoLlaveMagnetica { get; set; }

    public bool InspeccionHabitacionOk { get; set; }

    public string? ObservacionesCheckOut { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<AcompanantesReserva> AcompanantesReservas { get; set; } = new List<AcompanantesReserva>();

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<ConsumosAdicionale> ConsumosAdicionales { get; set; } = new List<ConsumosAdicionale>();

    public virtual Factura? Factura { get; set; }

    public virtual Habitacione Habitacion { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<PedidosRestaurante> PedidosRestaurantes { get; set; } = new List<PedidosRestaurante>();

    public virtual Temporada? Temporada { get; set; }

    public virtual Usuario? UsuarioRegistro { get; set; }
}
