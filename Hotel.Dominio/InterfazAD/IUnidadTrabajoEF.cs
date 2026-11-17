using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.Entidades;

namespace Hotel.Dominio.InterfazAD
{
    public interface IUnidadTrabajoEF : IDisposable
    {
        IRepositorioAD<AcompanantesReserva> TAcompanantesReserva { get; }
        IRepositorioAD<CategoriasPlatillo> TCategoriasPlatillo { get; }
        IRepositorioAD<Cliente> TCliente { get; }
        IRepositorioAD<ConsumosAdicionale> TConsumosAdicionale { get; }
        IRepositorioAD<DetalleFactura> TDetalleFactura { get; }
        IRepositorioAD<DetallePedido> TDetallePedido { get; }
        IRepositorioAD<Factura> TFactura { get; }
        IRepositorioAD<Habitacione> THabitacione { get; }
        IRepositorioAD<Pago> TPago { get; }
        IRepositorioAD<PedidosRestaurante> TPedidosRestaurante { get; }
        IRepositorioAD<Platillo> TPlatillo { get; }
        IRepositorioAD<Reservacione> TReservacione { get; }
        IRepositorioAD<Role> TRole { get; }
        IRepositorioAD<Temporada> TTemporada { get; }
        IRepositorioAD<TiposHabitacion> TTiposHabitacion { get; }
        IRepositorioAD<Usuario> TUsuario { get; }

        int Completar();
        void CompletarTran();
        void EmpezarTransaccion();
        void RollBack();
        new void Dispose();
        void DiscardChanges();
        void CerrarConexion();
    }
}
