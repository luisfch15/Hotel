using System;
using System.Collections.Generic;
using Hotel.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Hotel.AccesoDatos.Contexto;

public partial class TiendaContext : DbContext
{
    public TiendaContext()
    {
    }

    public TiendaContext(DbContextOptions<TiendaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcompanantesReserva> AcompanantesReservas { get; set; }

    public virtual DbSet<CategoriasPlatillo> CategoriasPlatillos { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<ConsumosAdicionale> ConsumosAdicionales { get; set; }

    public virtual DbSet<DetalleFactura> DetalleFacturas { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Habitacione> Habitaciones { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<PedidosRestaurante> PedidosRestaurantes { get; set; }

    public virtual DbSet<Platillo> Platillos { get; set; }

    public virtual DbSet<Reservacione> Reservaciones { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Temporada> Temporadas { get; set; }

    public virtual DbSet<TiposHabitacion> TiposHabitacions { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    // La cadena de conexión ya no está en el código fuente:
    // se lee de Hotel.API/appsettings.json ("ConnectionStrings:HotelDB")
    // y se inyecta mediante AddDbContext en Hotel.API/Program.cs.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcompanantesReserva>(entity =>
        {
            entity.ToTable("AcompanantesReserva");

            entity.Property(e => e.Apellidos).HasMaxLength(100);
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.NumeroDocumento).HasMaxLength(30);
            entity.Property(e => e.TipoDocumento).HasMaxLength(20);

            entity.HasOne(d => d.Reservacion).WithMany(p => p.AcompanantesReservas)
                .HasForeignKey(d => d.ReservacionId)
                .HasConstraintName("FK_Acompanantes_Reservaciones");
        });

        modelBuilder.Entity<CategoriasPlatillo>(entity =>
        {
            entity.ToTable("CategoriasPlatillo");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriasPlatillo_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CategoriasPlatillo_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => new { e.NumeroDocumento, e.Email, e.Apellidos, e.Nombres }, "IX_Clientes_Busqueda");

            entity.HasIndex(e => e.Email, "UQ_Clientes_Email").IsUnique();

            entity.HasIndex(e => e.NumeroDocumento, "UQ_Clientes_NumeroDocumento").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Clientes_Activo");
            entity.Property(e => e.Apellidos).HasMaxLength(100);
            entity.Property(e => e.DireccionResidencia).HasMaxLength(250);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())", "DF_Clientes_FechaRegistro");
            entity.Property(e => e.Nacionalidad).HasMaxLength(60);
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.NumeroDocumento).HasMaxLength(30);
            entity.Property(e => e.PorcentajeDescuento).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PreferenciasHabitacion).HasMaxLength(250);
            entity.Property(e => e.Telefono).HasMaxLength(30);
            entity.Property(e => e.TelefonoEmergencia).HasMaxLength(30);
            entity.Property(e => e.TipoDocumento).HasMaxLength(20);
            entity.Property(e => e.TotalFacturadoAcumulado).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<ConsumosAdicionale>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Consumos_Activo");
            entity.Property(e => e.Cantidad).HasDefaultValue(1, "DF_Consumos_Cantidad");
            entity.Property(e => e.Concepto).HasMaxLength(60);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())", "DF_Consumos_Fecha");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Reservacion).WithMany(p => p.ConsumosAdicionales)
                .HasForeignKey(d => d.ReservacionId)
                .HasConstraintName("FK_ConsumosAdicionales_Reservaciones");

            entity.HasOne(d => d.UsuarioRegistro).WithMany(p => p.ConsumosAdicionales)
                .HasForeignKey(d => d.UsuarioRegistroId)
                .HasConstraintName("FK_ConsumosAdicionales_Usuarios");
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.Property(e => e.Cantidad).HasDefaultValue(1, "DF_DetalleFacturas_Cant");
            entity.Property(e => e.CategoriaServicio).HasMaxLength(40);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Factura).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.FacturaId)
                .HasConstraintName("FK_DetalleFacturas_Facturas");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.Property(e => e.ComentariosPlatillo).HasMaxLength(200);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Pedido).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_DetallePedidos_Pedidos");

            entity.HasOne(d => d.Platillo).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.PlatilloId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallePedidos_Platillos");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasIndex(e => e.NumeroFactura, "UQ_Facturas_Numero").IsUnique();

            entity.HasIndex(e => e.ReservacionId, "UQ_Facturas_Reservacion").IsUnique();

            entity.Property(e => e.DescuentoTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstadoFactura)
                .HasMaxLength(20)
                .HasDefaultValue("Pagada", "DF_Facturas_Estado");
            entity.Property(e => e.FechaEmision).HasDefaultValueSql("(sysdatetime())", "DF_Facturas_Fecha");
            entity.Property(e => e.MontoIva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MontoIVA");
            entity.Property(e => e.NumeroFactura).HasMaxLength(40);
            entity.Property(e => e.PorcentajeIva)
                .HasDefaultValue(16.00m, "DF_Facturas_PorcIVA")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("PorcentajeIVA");
            entity.Property(e => e.SubtotalConsumosAdicionales).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SubtotalHospedaje).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SubtotalRestaurante).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalFactura).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Facturas_Clientes");

            entity.HasOne(d => d.Reservacion).WithOne(p => p.Factura)
                .HasForeignKey<Factura>(d => d.ReservacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Facturas_Reservaciones");

            entity.HasOne(d => d.UsuarioEmisor).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.UsuarioEmisorId)
                .HasConstraintName("FK_Facturas_Usuarios");
        });

        modelBuilder.Entity<Habitacione>(entity =>
        {
            entity.HasIndex(e => new { e.EstadoOperativo, e.Activo, e.TipoHabitacionId }, "IX_Habitaciones_Estado_Tipo");

            entity.HasIndex(e => e.Numero, "UQ_Habitaciones_Numero").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Habitaciones_Activo");
            entity.Property(e => e.EstadoOperativo)
                .HasMaxLength(30)
                .HasDefaultValue("Disponible", "DF_Habitaciones_Estado");
            entity.Property(e => e.ListaAmenidades).HasMaxLength(300);
            entity.Property(e => e.Numero).HasMaxLength(15);
            entity.Property(e => e.Observaciones).HasMaxLength(250);
            entity.Property(e => e.TieneWifi6).HasDefaultValue(true, "DF_Habitaciones_Wifi6");

            entity.HasOne(d => d.TipoHabitacion).WithMany(p => p.Habitaciones)
                .HasForeignKey(d => d.TipoHabitacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habitaciones_TiposHabitacion");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasIndex(e => e.NumeroComprobante, "UQ_Pagos_NumeroComprobante").IsUnique();

            entity.Property(e => e.EstadoPago)
                .HasMaxLength(20)
                .HasDefaultValue("Confirmado", "DF_Pagos_Estado");
            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysdatetime())", "DF_Pagos_FechaPago");
            entity.Property(e => e.MetodoPago).HasMaxLength(40);
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NumeroComprobante).HasMaxLength(40);
            entity.Property(e => e.Observaciones).HasMaxLength(250);
            entity.Property(e => e.ReferenciaTransaccion).HasMaxLength(100);
            entity.Property(e => e.TipoComprobante)
                .HasMaxLength(30)
                .HasDefaultValue("Recibo", "DF_Pagos_TipoComp");

            entity.HasOne(d => d.Reservacion).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.ReservacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pagos_Reservaciones");

            entity.HasOne(d => d.UsuarioRegistro).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.UsuarioRegistroId)
                .HasConstraintName("FK_Pagos_Usuarios");
        });

        modelBuilder.Entity<PedidosRestaurante>(entity =>
        {
            entity.ToTable("PedidosRestaurante");

            entity.HasIndex(e => new { e.ReservacionId, e.EstadoPedido, e.FechaPedido }, "IX_PedidosRestaurante_Consulta");

            entity.HasIndex(e => e.CodigoPedido, "UQ_PedidosRestaurante_Codigo").IsUnique();

            entity.Property(e => e.CantidadComensales).HasDefaultValue(1, "DF_Pedidos_Comensales");
            entity.Property(e => e.CargadoAfolio)
                .HasDefaultValue(true, "DF_Pedidos_CargadoFolio")
                .HasColumnName("CargadoAFolio");
            entity.Property(e => e.CodigoPedido).HasMaxLength(30);
            entity.Property(e => e.EsRoomService).HasDefaultValue(true, "DF_Pedidos_EsRoomService");
            entity.Property(e => e.EstadoPedido)
                .HasMaxLength(30)
                .HasDefaultValue("Recibido", "DF_Pedidos_Estado");
            entity.Property(e => e.FechaPedido).HasDefaultValueSql("(sysdatetime())", "DF_Pedidos_FechaPedido");
            entity.Property(e => e.InstruccionesEspeciales).HasMaxLength(300);
            entity.Property(e => e.ModalidadPedido)
                .HasMaxLength(30)
                .HasDefaultValue("Room Service", "DF_Pedidos_Modalidad");
            entity.Property(e => e.RecargoRoomService).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Reservacion).WithMany(p => p.PedidosRestaurantes)
                .HasForeignKey(d => d.ReservacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidosRestaurante_Reservaciones");

            entity.HasOne(d => d.UsuarioSolicitante).WithMany(p => p.PedidosRestaurantes)
                .HasForeignKey(d => d.UsuarioSolicitanteId)
                .HasConstraintName("FK_PedidosRestaurante_Usuarios");
        });

        modelBuilder.Entity<Platillo>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Platillos_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.Disponible).HasDefaultValue(true, "DF_Platillos_Disponible");
            entity.Property(e => e.ImagenUrl).HasMaxLength(300);
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Platillos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Platillos_Categorias");
        });

        modelBuilder.Entity<Reservacione>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.Estado, e.FechaInicio, e.FechaFin }, "IX_Reservaciones_Cliente_Fechas");

            entity.HasIndex(e => new { e.HabitacionId, e.Estado, e.FechaInicio, e.FechaFin }, "IX_Reservaciones_Disponibilidad");

            entity.HasIndex(e => e.Codigo, "UQ_Reservaciones_Codigo").IsUnique();

            entity.Property(e => e.AjustesAutorizados).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CantidadAdultos).HasDefaultValue(1, "DF_Reservaciones_Adultos");
            entity.Property(e => e.CantidadHuespedes).HasDefaultValue(1, "DF_Reservaciones_Huespedes");
            entity.Property(e => e.Codigo).HasMaxLength(30);
            entity.Property(e => e.CodigoLlaveMagnetica).HasMaxLength(50);
            entity.Property(e => e.CostoTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoCliente).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente Pago", "DF_Reservaciones_Estado");
            entity.Property(e => e.FactorTemporada)
                .HasDefaultValue(1.00m, "DF_Reservaciones_FactorTemp")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())", "DF_Reservaciones_FechaReg");
            entity.Property(e => e.MontoAnticipoRequerido).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoIva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MontoIVA");
            entity.Property(e => e.NochesHospedaje).HasDefaultValue(1, "DF_Reservaciones_Noches");
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.ObservacionesCheckOut).HasMaxLength(300);
            entity.Property(e => e.PorcentajeAnticipo)
                .HasDefaultValue(30.00m, "DF_Reservaciones_PorcAnticipo")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PorcentajeIva)
                .HasDefaultValue(16.00m, "DF_Reservaciones_PorcIVA")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("PorcentajeIVA");
            entity.Property(e => e.RecargoFinDeSemana).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RecargoPersonasExtra).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaldoPendiente).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SubtotalHospedaje).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TarifaBasePorNoche).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalConsumosMinibarOtros).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalConsumosRestaurante).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalPagado).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Reservaciones)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservaciones_Clientes");

            entity.HasOne(d => d.Habitacion).WithMany(p => p.Reservaciones)
                .HasForeignKey(d => d.HabitacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservaciones_Habitaciones");

            entity.HasOne(d => d.Temporada).WithMany(p => p.Reservaciones)
                .HasForeignKey(d => d.TemporadaId)
                .HasConstraintName("FK_Reservaciones_Temporadas");

            entity.HasOne(d => d.UsuarioRegistro).WithMany(p => p.Reservaciones)
                .HasForeignKey(d => d.UsuarioRegistroId)
                .HasConstraintName("FK_Reservaciones_Usuarios");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Roles_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Roles_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.TipoInterfaz).HasMaxLength(30);
        });

        modelBuilder.Entity<Temporada>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Temporadas_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.FactorMultiplicador)
                .HasDefaultValue(1.00m, "DF_Temporadas_Factor")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.SobretasaFinDeSemana)
                .HasDefaultValue(10.00m, "DF_Temporadas_FinSemana")
                .HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<TiposHabitacion>(entity =>
        {
            entity.ToTable("TiposHabitacion");

            entity.HasIndex(e => e.Nombre, "UQ_TiposHabitacion_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TiposHab_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.Nombre).HasMaxLength(60);
            entity.Property(e => e.PrecioBasePorNoche).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RecargoPersonaExtra).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(e => e.ClienteId, "UQ_Usuarios_ClienteId")
                .IsUnique()
                .HasFilter("([ClienteId] IS NOT NULL)");

            entity.HasIndex(e => e.Email, "UQ_Usuarios_Email").IsUnique();

            entity.HasIndex(e => e.NombreUsuario, "UQ_Usuarios_NombreUsuario").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Usuarios_Activo");
            entity.Property(e => e.Apellidos).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())", "DF_Usuarios_FechaRegistro");
            entity.Property(e => e.NombreUsuario).HasMaxLength(50);
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Telefono).HasMaxLength(30);

            entity.HasOne(d => d.Cliente).WithOne(p => p.Usuario)
                .HasForeignKey<Usuario>(d => d.ClienteId)
                .HasConstraintName("FK_Usuarios_Clientes");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuarios_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
