using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.InterfazAD;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    public abstract class BaseLN<T>
    {
        protected readonly IUnidadTrabajoEF _unidadDeTrabajo;
        protected readonly IMapper _mapper;
        protected readonly ILogger<T> _logger;

        protected BaseLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<T> logger)
        {
            _unidadDeTrabajo = unidadDeTrabajo;
            _mapper = mapper;
            _logger = logger;
        }
    }
}
