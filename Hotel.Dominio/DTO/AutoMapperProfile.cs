using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;

namespace Hotel.Dominio.DTO
{
    /// <summary>
    /// Perfil de AutoMapper con los mapeos bidireccionales entre entidades de EF Core y entidades tipadas (ET*).
    /// </summary>
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<AcompanantesReserva, ETAcompanantesReserva>().ReverseMap();
            CreateMap<CategoriasPlatillo, ETCategoriasPlatillo>().ReverseMap();
            CreateMap<Cliente, ETCliente>().ReverseMap();
            CreateMap<ConsumosAdicionale, ETConsumosAdicionale>().ReverseMap();
            CreateMap<DetalleFactura, ETDetalleFactura>().ReverseMap();
            CreateMap<DetallePedido, ETDetallePedido>().ReverseMap();
            CreateMap<Factura, ETFactura>().ReverseMap();
            CreateMap<Habitacione, ETHabitacione>().ReverseMap();
            CreateMap<Pago, ETPago>().ReverseMap();
            CreateMap<PedidosRestaurante, ETPedidosRestaurante>().ReverseMap();
            CreateMap<Platillo, ETPlatillo>().ReverseMap();
            CreateMap<Reservacione, ETReservacione>().ReverseMap();
            CreateMap<Role, ETRole>().ReverseMap();
            CreateMap<Temporada, ETTemporada>().ReverseMap();
            CreateMap<TiposHabitacion, ETTiposHabitacion>().ReverseMap();
            CreateMap<Usuario, ETUsuario>().ReverseMap();
        }
    }
}
