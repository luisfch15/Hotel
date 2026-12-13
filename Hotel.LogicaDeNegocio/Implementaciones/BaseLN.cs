using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.InterfazAD;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Clase base para las implementaciones de lógica de negocio; centraliza la unidad de trabajo, el mapeo y el registro de eventos.
    /// </summary>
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
