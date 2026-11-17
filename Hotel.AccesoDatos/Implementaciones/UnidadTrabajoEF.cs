using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel.AccesoDatos.Contexto;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.InterfazAD;

namespace Hotel.AccesoDatos.Implementaciones
{
    public class UnidadTrabajoEF : IUnidadTrabajoEF
    {
        private TiendaContext _Contexto { get; set; }
        private IConfiguration _configuration { get; set; }
        private IDbContextTransaction? _transaction;

        public IRepositorioAD<AcompanantesReserva> TAcompanantesReserva { get; private set; }
        public IRepositorioAD<CategoriasPlatillo> TCategoriasPlatillo { get; private set; }
        public IRepositorioAD<Cliente> TCliente { get; private set; }
        public IRepositorioAD<ConsumosAdicionale> TConsumosAdicionale { get; private set; }
        public IRepositorioAD<DetalleFactura> TDetalleFactura { get; private set; }
        public IRepositorioAD<DetallePedido> TDetallePedido { get; private set; }
        public IRepositorioAD<Factura> TFactura { get; private set; }
        public IRepositorioAD<Habitacione> THabitacione { get; private set; }
        public IRepositorioAD<Pago> TPago { get; private set; }
        public IRepositorioAD<PedidosRestaurante> TPedidosRestaurante { get; private set; }
        public IRepositorioAD<Platillo> TPlatillo { get; private set; }
        public IRepositorioAD<Reservacione> TReservacione { get; private set; }
        public IRepositorioAD<Role> TRole { get; private set; }
        public IRepositorioAD<Temporada> TTemporada { get; private set; }
        public IRepositorioAD<TiposHabitacion> TTiposHabitacion { get; private set; }
        public IRepositorioAD<Usuario> TUsuario { get; private set; }

        public UnidadTrabajoEF(TiendaContext Contexto, IConfiguration Configuration)
        {
            _Contexto = Contexto;
            _configuration = Configuration;
            TAcompanantesReserva = new RepositorioAD<AcompanantesReserva>(_Contexto);
            TCategoriasPlatillo = new RepositorioAD<CategoriasPlatillo>(_Contexto);
            TCliente = new RepositorioAD<Cliente>(_Contexto);
            TConsumosAdicionale = new RepositorioAD<ConsumosAdicionale>(_Contexto);
            TDetalleFactura = new RepositorioAD<DetalleFactura>(_Contexto);
            TDetallePedido = new RepositorioAD<DetallePedido>(_Contexto);
            TFactura = new RepositorioAD<Factura>(_Contexto);
            THabitacione = new RepositorioAD<Habitacione>(_Contexto);
            TPago = new RepositorioAD<Pago>(_Contexto);
            TPedidosRestaurante = new RepositorioAD<PedidosRestaurante>(_Contexto);
            TPlatillo = new RepositorioAD<Platillo>(_Contexto);
            TReservacione = new RepositorioAD<Reservacione>(_Contexto);
            TRole = new RepositorioAD<Role>(_Contexto);
            TTemporada = new RepositorioAD<Temporada>(_Contexto);
            TTiposHabitacion = new RepositorioAD<TiposHabitacion>(_Contexto);
            TUsuario = new RepositorioAD<Usuario>(_Contexto);
        }

        // Guardar los cambios en la base de datos (SaveChanges)
        public int Completar()
        {
            return _Contexto.SaveChanges();
        }

        // Inicia una transacción explícita de base de datos
        public void EmpezarTransaccion()
        {
            _transaction = _Contexto.Database.BeginTransaction();
        }

        // Confirma (Commit) la transacción activa
        public void CompletarTran()
        {
            try
            {
                _transaction?.Commit();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        // Revierte (Rollback) la transacción activa en caso de error
        public void RollBack()
        {
            try
            {
                _transaction?.Rollback();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        // Descarta los cambios pendientes rastreados por el ChangeTracker
        public void DiscardChanges()
        {
            foreach (var entry in _Contexto.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Reload();
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                }
            }
        }

        // Cierra la conexión física a la base de datos
        public void CerrarConexion()
        {
            _Contexto.Database.CloseConnection();
        }

        // Liberación de recursos (IDisposable)
        public void Dispose()
        {
            _transaction?.Dispose();
            _Contexto.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
