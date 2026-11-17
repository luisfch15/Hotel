using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;

namespace Hotel.Dominio.DTO
{
    /// <summary>
    /// Perfil de mapeo entre Entidades (EF Core) y EntidadesTipadas (DTOs).
    /// Se implementa sin paquetes externos para cumplir con la regla de Dominio
    /// ("Cero dependencias externas") y la restricción de no instalar paquetes nuevos.
    /// </summary>
    public class AutoMapperProfile
    {
        public AutoMapperProfile()
        {
            // Si en el futuro se instala el paquete AutoMapper y la clase hereda de Profile:
            // CreateMap<AcompanantesReserva, ETAcompanantesReserva>().ReverseMap();
            // CreateMap<CategoriasPlatillo, ETCategoriasPlatillo>().ReverseMap();
            // CreateMap<Cliente, ETCliente>().ReverseMap();
            // CreateMap<ConsumosAdicionale, ETConsumosAdicionale>().ReverseMap();
            // CreateMap<DetalleFactura, ETDetalleFactura>().ReverseMap();
            // CreateMap<DetallePedido, ETDetallePedido>().ReverseMap();
            // CreateMap<Factura, ETFactura>().ReverseMap();
            // CreateMap<Habitacione, ETHabitacione>().ReverseMap();
            // CreateMap<Pago, ETPago>().ReverseMap();
            // CreateMap<PedidosRestaurante, ETPedidosRestaurante>().ReverseMap();
            // CreateMap<Platillo, ETPlatillo>().ReverseMap();
            // CreateMap<Reservacione, ETReservacione>().ReverseMap();
            // CreateMap<Role, ETRole>().ReverseMap();
            // CreateMap<Temporada, ETTemporada>().ReverseMap();
            // CreateMap<TiposHabitacion, ETTiposHabitacion>().ReverseMap();
            // CreateMap<Usuario, ETUsuario>().ReverseMap();
        }

        /// <summary>
        /// Mapea las propiedades coincidentes de un objeto origen a uno destino (Entidad <-> ETEntidad).
        /// </summary>
        public static TDestino Mapear<TOrigen, TDestino>(TOrigen origen)
            where TOrigen : class
            where TDestino : class, new()
        {
            if (origen == null)
                throw new ArgumentNullException(nameof(origen));

            var destino = new TDestino();
            var propsOrigen = typeof(TOrigen).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propsDestino = typeof(TDestino).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var propDest in propsDestino)
            {
                if (!propDest.CanWrite)
                    continue;

                var propOrig = Array.Find(propsOrigen, p =>
                    p.CanRead &&
                    string.Equals(p.Name, propDest.Name, StringComparison.Ordinal) &&
                    p.PropertyType == propDest.PropertyType);

                if (propOrig != null)
                {
                    propDest.SetValue(destino, propOrig.GetValue(origen));
                }
            }

            return destino;
        }
    }
}
