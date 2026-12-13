using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Gestión del menú del restaurante (platillos y categorías) y monitoreo de la cola de comandas en tiempo real.
    /// Utilizada por Administrador (control total) y Cocina (consulta y avance de estados de comandas).
    /// </summary>
    public partial class FrmPlatillos : Form
    {
        private readonly RestauranteControlador _restCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly HabitacionControlador _habCtrl;
        private readonly ClienteControlador _cliCtrl;
        private readonly SesionActual _sesion;

        private List<ETCategoriasPlatillo> _categorias = new();
        private List<ETPlatillo> _platillos = new();
        private List<ETPedidosRestaurante> _pedidos = new();
        private List<ETPedidosRestaurante> _pedidosFiltrados = new();
        private Dictionary<int, ETReservacione> _reservasPorId = new();
        private Dictionary<int, ETHabitacione> _habitacionesPorId = new();
        private Dictionary<int, ETCliente> _clientesPorId = new();

        private int _platilloId;
        private ETPlatillo? _platilloSeleccionado;
        private int _categoriaId;
        private int _pedidoSeleccionadoId;
        private int _ultimosRecibidos = -1;
        private bool _cargando;
        private bool _ocupado;

        public FrmPlatillos(
            RestauranteControlador restCtrl,
            ReservacionControlador resCtrl,
            HabitacionControlador habCtrl,
            ClienteControlador cliCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _restCtrl = restCtrl;
            _resCtrl = resCtrl;
            _habCtrl = habCtrl;
            _cliCtrl = cliCtrl;
            _sesion = sesion;

            cboFiltroEstado.SelectedIndex = 0;

            if (_sesion.EsCocina)
            {
                tabControl.SelectedTab = tabComandas;
                tabComandas.Text = "Comandas de Cocina";
                // El personal de cocina consulta el catálogo pero solo Admin administra menú/categorías
                btnGuardar.Enabled = false;
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
                btnGuardarCat.Enabled = false;
                btnActualizarCat.Enabled = false;
                btnEliminarCat.Enabled = false;
            }
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            _ocupado = false;
            if (IsDisposed) return;
            pnlLoading.Visible = false;
            Cursor = Cursors.Default;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrAutoRefresco.Stop();
            base.OnFormClosing(e);
        }

        private async void FrmPlatillos_Load(object? sender, EventArgs e)
        {
            await CargarTodoAsync(silencioso: false);
            if (!IsDisposed)
                tmrAutoRefresco.Enabled = chkAutoRefresco.Checked;
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarTodoAsync(silencioso: false);
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarPlatilloAsync(true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarPlatilloAsync(false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => LimpiarPlatillo();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarPlatilloAsync();
        private async void btnGuardarCat_Click(object? sender, EventArgs e) => await GuardarCategoriaAsync(true);
        private async void btnActualizarCat_Click(object? sender, EventArgs e) => await GuardarCategoriaAsync(false);
        private void btnLimpiarCat_Click(object? sender, EventArgs e) => LimpiarCategoria();
        private async void btnEliminarCat_Click(object? sender, EventArgs e) => await EliminarCategoriaAsync();
        private async void btnEnCocina_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("En Cocina");
        private async void btnEnCamino_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("En Camino");
        private async void btnEntregado_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("Entregado");
        private async void btnCancelar_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("Cancelado");

        private void cboFiltroEstado_SelectedIndexChanged(object? sender, EventArgs e) => AplicarFiltroComandas();
        private void txtBuscarComanda_TextChanged(object? sender, EventArgs e) => AplicarFiltroComandas();

        private void chkAutoRefresco_CheckedChanged(object? sender, EventArgs e)
        {
            tmrAutoRefresco.Enabled = chkAutoRefresco.Checked;
        }

        private async void tmrAutoRefresco_Tick(object? sender, EventArgs e)
        {
            if (IsDisposed || _ocupado || _cargando || !Visible) return;
            await RefrescarSoloComandasAsync();
        }

        private void dgvPlatillos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _platillos.Count)
                SeleccionarPlatillo(_platillos[e.RowIndex]);
        }

        private void dgvCategorias_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _categorias.Count)
                SeleccionarCategoria(_categorias[e.RowIndex]);
        }

        private void dgvPedidos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null || dgvPedidos.CurrentRow.Index < 0 || dgvPedidos.CurrentRow.Index >= _pedidosFiltrados.Count)
            {
                MostrarDetalleComanda(null);
                return;
            }

            var ped = _pedidosFiltrados[dgvPedidos.CurrentRow.Index];
            _pedidoSeleccionadoId = ped.Id;
            MostrarDetalleComanda(ped);
        }

        private void dgvPedidos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _pedidosFiltrados.Count) return;

            var estado = _pedidosFiltrados[e.RowIndex].EstadoPedido ?? string.Empty;
            var fila = dgvPedidos.Rows[e.RowIndex];

            if (estado.Equals("Recibido", StringComparison.OrdinalIgnoreCase) || estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(120, 53, 15);
            }
            else if (estado.Equals("En Cocina", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
            }
            else if (estado.Equals("En Camino", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(237, 233, 254);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(76, 29, 149);
            }
            else if (estado.Equals("Entregado", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
            }
            else if (estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        /// <summary>
        /// Carga catálogo gastronómico, comandas y referencias de reservas/habitaciones para la vista operativa.
        /// </summary>
        private async Task CargarTodoAsync(bool silencioso, bool forzar = false)
        {
            if (_cargando && !forzar) return;
            _cargando = true;
            try
            {
                if (!silencioso) MostrarCarga("Cargando menú y comandas...");
                var tCat = _restCtrl.ListarCategoriasAsync();
                var tPla = _restCtrl.ListarPlatillosAsync();
                var tPed = _restCtrl.ListarPedidosAsync();
                var tRes = _resCtrl.ListarAsync();
                var tHab = _habCtrl.ListarAsync();
                var tCli = _cliCtrl.ListarAsync();
                await Task.WhenAll(tCat, tPla, tPed, tRes, tHab, tCli);
                if (IsDisposed) return;

                if (!silencioso && (!tPla.Result.Success || !tPed.Result.Success || !tCat.Result.Success))
                {
                    var err = !tPed.Result.Success ? tPed.Result.Error : (!tPla.Result.Success ? tPla.Result.Error : tCat.Result.Error);
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudieron cargar todos los datos del restaurante." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _categorias = tCat.Result.Data?.ToList() ?? new();
                _platillos = tPla.Result.Data?.ToList() ?? new();
                _pedidos = OrdenarColaCocina(tPed.Result.Data ?? Enumerable.Empty<ETPedidosRestaurante>());
                _reservasPorId = (tRes.Result.Data ?? Enumerable.Empty<ETReservacione>()).ToDictionary(r => r.Id);
                _habitacionesPorId = (tHab.Result.Data ?? Enumerable.Empty<ETHabitacione>()).ToDictionary(h => h.Id);
                _clientesPorId = (tCli.Result.Data ?? Enumerable.Empty<ETCliente>()).ToDictionary(c => c.Id);

                cboCategoria.DataSource = null;
                cboCategoria.DataSource = _categorias;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "Id";

                dgvPlatillos.DataSource = _platillos.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    Categoria = _categorias.FirstOrDefault(c => c.Id == p.CategoriaId)?.Nombre ?? $"#{p.CategoriaId}",
                    Precio = p.Precio.ToString("C2"),
                    PrepMin = $"{p.TiempoPreparacionMinutos} min",
                    Disponible = p.Disponible ? "Sí" : "No",
                    p.Activo
                }).ToList();

                dgvCategorias.DataSource = _categorias.Select(c => new
                {
                    c.Id,
                    c.Nombre,
                    Descripción = string.IsNullOrWhiteSpace(c.Descripcion) ? "—" : c.Descripcion,
                    Platillos = _platillos.Count(p => p.CategoriaId == c.Id),
                    Activa = c.Activo ? "Sí" : "No"
                }).ToList();

                ActualizarContadoresYAviso(notificarNuevos: false);
                AplicarFiltroComandas();
            }
            catch (Exception ex)
            {
                if (!silencioso && !IsDisposed)
                    MessageBox.Show($"Error al cargar el restaurante: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cargando = false;
                if (!silencioso) OcultarCarga();
            }
        }

        // Actualización periódica en segundo plano de las comandas para detectar nuevos pedidos sin recargar el catálogo
        private async Task RefrescarSoloComandasAsync()
        {
            if (_cargando) return;
            _cargando = true;
            try
            {
                var tPed = _restCtrl.ListarPedidosAsync();
                var tRes = _resCtrl.ListarAsync();
                await Task.WhenAll(tPed, tRes);
                if (IsDisposed) return;

                if (tPed.Result.Success && tPed.Result.Data != null)
                {
                    _pedidos = OrdenarColaCocina(tPed.Result.Data);
                    if (tRes.Result.Success && tRes.Result.Data != null)
                        _reservasPorId = tRes.Result.Data.ToDictionary(r => r.Id);

                    ActualizarContadoresYAviso(notificarNuevos: true);
                    AplicarFiltroComandas();
                }
            }
            catch
            {
                // Auto-refresco silencioso
            }
            finally
            {
                _cargando = false;
            }
        }

        // Ordena la cola priorizando pedidos activos (Recibido, En Cocina, En Camino) por hora deseada de entrega
        private static List<ETPedidosRestaurante> OrdenarColaCocina(IEnumerable<ETPedidosRestaurante> pedidos)
        {
            static int Prioridad(string? estado) => (estado ?? string.Empty).ToLowerInvariant() switch
            {
                "recibido" or "pendiente" => 0,
                "en cocina" => 1,
                "en camino" => 2,
                "entregado" => 3,
                _ => 4
            };

            return pedidos
                .OrderBy(p => Prioridad(p.EstadoPedido))
                .ThenBy(p => Prioridad(p.EstadoPedido) <= 2 ? p.FechaHoraDeseada : DateTime.MaxValue)
                .ThenByDescending(p => p.FechaPedido)
                .ToList();
        }

        private void ActualizarContadoresYAviso(bool notificarNuevos)
        {
            int recibidos = _pedidos.Count(p =>
                string.Equals(p.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase));
            int enCocina = _pedidos.Count(p => string.Equals(p.EstadoPedido, "En Cocina", StringComparison.OrdinalIgnoreCase));
            int enCamino = _pedidos.Count(p => string.Equals(p.EstadoPedido, "En Camino", StringComparison.OrdinalIgnoreCase));

            lblResumenCola.Text = $"Recibidos: {recibidos}  |  En Cocina: {enCocina}  |  En Camino: {enCamino}";

            if (notificarNuevos && _ultimosRecibidos >= 0 && recibidos > _ultimosRecibidos)
            {
                lblUltimaAct.ForeColor = Color.FromArgb(180, 83, 9);
                lblUltimaAct.Text = $"¡Nuevo pedido recibido! ({DateTime.Now:HH:mm:ss})";
            }
            else
            {
                lblUltimaAct.ForeColor = Color.FromArgb(100, 116, 139);
                lblUltimaAct.Text = $"Actualizado: {DateTime.Now:HH:mm:ss}";
            }

            _ultimosRecibidos = recibidos;
        }

        private string ObtenerDestinoCorto(ETPedidosRestaurante p)
        {
            if (p.EsRoomService)
            {
                if (_reservasPorId.TryGetValue(p.ReservacionId, out var res) &&
                    _habitacionesPorId.TryGetValue(res.HabitacionId, out var hab))
                {
                    return $"Hab. #{hab.Numero}";
                }
                return "Room Service";
            }

            return p.NumeroMesa.HasValue && p.NumeroMesa.Value > 0
                ? $"Mesa #{p.NumeroMesa.Value}"
                : "Salón";
        }

        private string ObtenerNombreHuesped(ETPedidosRestaurante p)
        {
            if (_reservasPorId.TryGetValue(p.ReservacionId, out var res) &&
                _clientesPorId.TryGetValue(res.ClienteId, out var cli))
            {
                return $"{cli.Nombres} {cli.Apellidos}".Trim();
            }
            return $"Reserva #{p.ReservacionId}";
        }

        private void AplicarFiltroComandas()
        {
            var filtroEstado = cboFiltroEstado.SelectedItem?.ToString() ?? "Activos (Pendientes)";
            var texto = txtBuscarComanda.Text.Trim();

            IEnumerable<ETPedidosRestaurante> query = _pedidos;

            if (filtroEstado.StartsWith("Activos", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p =>
                    !string.Equals(p.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(p.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase));
            }
            else if (!filtroEstado.Equals("Todos", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => string.Equals(p.EstadoPedido, filtroEstado, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(texto))
            {
                query = query.Where(p =>
                    (p.CodigoPedido ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerDestinoCorto(p).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerNombreHuesped(p).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (p.InstruccionesEspeciales ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            _pedidosFiltrados = query.ToList();

            var prevId = _pedidoSeleccionadoId;
            dgvPedidos.SelectionChanged -= dgvPedidos_SelectionChanged;
            dgvPedidos.DataSource = _pedidosFiltrados.Select(p => new
            {
                Codigo = p.CodigoPedido,
                Destino = ObtenerDestinoCorto(p),
                Huesped = ObtenerNombreHuesped(p),
                HoraDeseada = p.FechaHoraDeseada.ToString("HH:mm"),
                Items = (p.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>()).Sum(d => d.Cantidad),
                Estado = p.EstadoPedido,
                Total = p.Total.ToString("C2")
            }).ToList();

            int idxSeleccionar = _pedidosFiltrados.FindIndex(p => p.Id == prevId);
            if (idxSeleccionar < 0 && _pedidosFiltrados.Count > 0) idxSeleccionar = 0;

            if (idxSeleccionar >= 0 && idxSeleccionar < dgvPedidos.Rows.Count)
            {
                dgvPedidos.ClearSelection();
                dgvPedidos.Rows[idxSeleccionar].Selected = true;
                dgvPedidos.CurrentCell = dgvPedidos.Rows[idxSeleccionar].Cells[0];
                _pedidoSeleccionadoId = _pedidosFiltrados[idxSeleccionar].Id;
                MostrarDetalleComanda(_pedidosFiltrados[idxSeleccionar]);
            }
            else
            {
                MostrarDetalleComanda(null);
            }
            dgvPedidos.SelectionChanged += dgvPedidos_SelectionChanged;
        }

        private void MostrarDetalleComanda(ETPedidosRestaurante? ped)
        {
            if (ped == null)
            {
                lblDetCodigo.Text = "Detalle de la Comanda";
                lblDetDestino.Text = "Selecciona un pedido de la cola para ver los platillos a preparar.";
                lblDetTiempos.Text = string.Empty;
                lblDetInstrucciones.BackColor = Color.FromArgb(248, 250, 252);
                lblDetInstrucciones.ForeColor = Color.FromArgb(71, 85, 105);
                lblDetInstrucciones.Text = "Instrucciones especiales: —";
                dgvDetallePedido.DataSource = null;
                lblDetTotal.Text = "Total: ₡0.00";
                ActualizarBotonesEstado(null);
                return;
            }

            var destino = ObtenerDestinoCorto(ped);
            var huesped = ObtenerNombreHuesped(ped);
            var reservaCodigo = _reservasPorId.TryGetValue(ped.ReservacionId, out var res) ? res.Codigo : $"#{ped.ReservacionId}";

            int prepEstimada = (ped.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>())
                .Select(d => _platillos.FirstOrDefault(pl => pl.Id == d.PlatilloId)?.TiempoPreparacionMinutos ?? 15)
                .DefaultIfEmpty(15)
                .Max();

            lblDetCodigo.Text = $"{ped.CodigoPedido}  ·  {ped.EstadoPedido}";
            lblDetDestino.Text = $"{ped.ModalidadPedido} ({destino})  ·  {huesped}\nComensales: {ped.CantidadComensales}  ·  Reservación: {reservaCodigo}";
            lblDetTiempos.Text = $"Pedido: {ped.FechaPedido:dd/MM HH:mm}  |  Hora deseada: {ped.FechaHoraDeseada:dd/MM HH:mm}\nPrep. estimada: ~{prepEstimada} min  |  Cargado al folio: {(ped.CargadoAfolio ? "Sí" : "No")}";

            if (!string.IsNullOrWhiteSpace(ped.InstruccionesEspeciales))
            {
                lblDetInstrucciones.BackColor = Color.FromArgb(254, 249, 195);
                lblDetInstrucciones.ForeColor = Color.FromArgb(133, 77, 14);
                lblDetInstrucciones.Text = $"⚠ INSTRUCCIONES: {ped.InstruccionesEspeciales}";
            }
            else
            {
                lblDetInstrucciones.BackColor = Color.FromArgb(248, 250, 252);
                lblDetInstrucciones.ForeColor = Color.FromArgb(100, 116, 139);
                lblDetInstrucciones.Text = "Sin instrucciones generales del huésped.";
            }

            dgvDetallePedido.DataSource = (ped.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>()).Select(d =>
            {
                var pl = _platillos.FirstOrDefault(x => x.Id == d.PlatilloId);
                return new
                {
                    Cant = $"x{d.Cantidad}",
                    Platillo = pl?.Nombre ?? $"Platillo #{d.PlatilloId}",
                    Notas = string.IsNullOrWhiteSpace(d.ComentariosPlatillo) ? "—" : d.ComentariosPlatillo,
                    Prep = pl != null ? $"{pl.TiempoPreparacionMinutos}m" : "-",
                    Subtotal = d.Subtotal.ToString("C2")
                };
            }).ToList();

            lblDetTotal.Text = ped.RecargoRoomService > 0
                ? $"Subtotal: {ped.Subtotal:C2}  |  Room Service: {ped.RecargoRoomService:C2}  |  TOTAL: {ped.Total:C2}"
                : $"TOTAL DEL PEDIDO: {ped.Total:C2}";

            ActualizarBotonesEstado(ped.EstadoPedido);
        }

        // Habilita únicamente las transiciones de estado válidas según el flujo de cocina
        private void ActualizarBotonesEstado(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                btnEnCocina.Enabled = false;
                btnEnCamino.Enabled = false;
                btnEntregado.Enabled = false;
                btnCancelar.Enabled = false;
                return;
            }

            bool esRecibido = estado.Equals("Recibido", StringComparison.OrdinalIgnoreCase) || estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase);
            bool esEnCocina = estado.Equals("En Cocina", StringComparison.OrdinalIgnoreCase);
            bool esEnCamino = estado.Equals("En Camino", StringComparison.OrdinalIgnoreCase);

            btnEnCocina.Enabled = esRecibido;
            btnEnCamino.Enabled = esEnCocina;
            btnEntregado.Enabled = esEnCocina || esEnCamino;
            btnCancelar.Enabled = esRecibido;
        }

        private void SeleccionarPlatillo(ETPlatillo p)
        {
            _platilloId = p.Id;
            _platilloSeleccionado = p;
            cboCategoria.SelectedValue = p.CategoriaId;
            txtNombre.Text = p.Nombre;
            txtDescripcion.Text = p.Descripcion ?? string.Empty;
            numPrecio.Value = Math.Clamp(p.Precio, 1, 10000000);
            numTiempo.Value = Math.Clamp(p.TiempoPreparacionMinutos, 1, 240);
            chkDisponible.Checked = p.Disponible;
            chkActivo.Checked = p.Activo;
        }

        private void LimpiarPlatillo()
        {
            _platilloId = 0;
            _platilloSeleccionado = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = 15;
            numTiempo.Value = 20;
            chkDisponible.Checked = true;
            chkActivo.Checked = true;
        }

        // Valida y guarda un platillo en el menú (restringido al rol Administrador)
        private async Task GuardarPlatilloAsync(bool esNuevo)
        {
            if (_ocupado || _sesion.EsCocina) return;
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || cboCategoria.SelectedValue is not int categoriaId || categoriaId <= 0)
            {
                MessageBox.Show("Indica nombre y categoría válida del platillo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _platilloId <= 0)
            {
                MessageBox.Show("Selecciona un platillo de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETPlatillo
            {
                Id = esNuevo ? 0 : _platilloId,
                CategoriaId = categoriaId,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                Precio = numPrecio.Value,
                TiempoPreparacionMinutos = (int)numTiempo.Value,
                Disponible = chkDisponible.Checked,
                ImagenUrl = esNuevo ? null : _platilloSeleccionado?.ImagenUrl,
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Guardando platillo..." : "Actualizando platillo...");
                var resp = esNuevo ? await _restCtrl.InsertarPlatilloAsync(dto) : await _restCtrl.ModificarPlatilloAsync(dto);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarPlatillo();
                await CargarTodoAsync(silencioso: false, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar el platillo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Impide eliminar platillos referenciados en pedidos existentes para conservar integridad histórica
        private async Task EliminarPlatilloAsync()
        {
            if (_ocupado || _sesion.EsCocina) return;
            if (_platilloId <= 0)
            {
                MessageBox.Show("Selecciona un platillo de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool usadoEnPedidos = _pedidos.Any(p => (p.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>()).Any(d => d.PlatilloId == _platilloId));
            if (usadoEnPedidos)
            {
                MessageBox.Show("No se puede eliminar este platillo porque ya forma parte de pedidos registrados. Puedes desactivarlo o marcarlo como no disponible.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Eliminar este platillo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando platillo...");
                var resp = await _restCtrl.EliminarPlatilloAsync(_platilloId);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarPlatillo();
                await CargarTodoAsync(silencioso: false, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar el platillo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void SeleccionarCategoria(ETCategoriasPlatillo c)
        {
            _categoriaId = c.Id;
            txtCatNombre.Text = c.Nombre;
            txtCatDesc.Text = c.Descripcion ?? string.Empty;
            chkCatActivo.Checked = c.Activo;
        }

        private void LimpiarCategoria()
        {
            _categoriaId = 0;
            txtCatNombre.Clear();
            txtCatDesc.Clear();
            chkCatActivo.Checked = true;
        }

        private async Task GuardarCategoriaAsync(bool esNuevo)
        {
            if (_ocupado || _sesion.EsCocina) return;
            var nombre = txtCatNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Indica el nombre de la categoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _categoriaId <= 0)
            {
                MessageBox.Show("Selecciona una categoría de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_categorias.Any(c => (esNuevo || c.Id != _categoriaId) && string.Equals(c.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Ya existe una categoría llamada '{nombre}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETCategoriasPlatillo
            {
                Id = esNuevo ? 0 : _categoriaId,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(txtCatDesc.Text) ? null : txtCatDesc.Text.Trim(),
                Activo = chkCatActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Guardando categoría..." : "Actualizando categoría...");
                var resp = esNuevo ? await _restCtrl.InsertarCategoriaAsync(dto) : await _restCtrl.ModificarCategoriaAsync(dto);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarCategoria();
                await CargarTodoAsync(silencioso: false, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar la categoría: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EliminarCategoriaAsync()
        {
            if (_ocupado || _sesion.EsCocina) return;
            if (_categoriaId <= 0)
            {
                MessageBox.Show("Selecciona una categoría de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidadPlatillos = _platillos.Count(p => p.CategoriaId == _categoriaId);
            if (cantidadPlatillos > 0)
            {
                MessageBox.Show($"No se puede eliminar esta categoría porque tiene {cantidadPlatillos} platillo(s) asociado(s). Puedes desactivarla desmarcando 'Activa'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Eliminar esta categoría de platillos?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando categoría...");
                var resp = await _restCtrl.EliminarCategoriaAsync(_categoriaId);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarCategoria();
                await CargarTodoAsync(silencioso: false, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar la categoría: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Avanza o cancela el estado de la comanda seleccionada y refresca la cola de cocina
        private async Task CambiarEstadoSeleccionadoAsync(string nuevoEstado)
        {
            if (_ocupado) return;
            if (dgvPedidos.CurrentRow == null || dgvPedidos.CurrentRow.Index < 0 || dgvPedidos.CurrentRow.Index >= _pedidosFiltrados.Count)
            {
                MessageBox.Show("Selecciona un pedido de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ped = _pedidosFiltrados[dgvPedidos.CurrentRow.Index];
            if (nuevoEstado == "Cancelado" &&
                MessageBox.Show($"¿Cancelar el pedido {ped.CodigoPedido}?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                MostrarCarga($"Actualizando comanda a '{nuevoEstado}'...");
                var resp = await _restCtrl.CambiarEstadoPedidoAsync(ped.Id, nuevoEstado);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await CargarTodoAsync(silencioso: false, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al actualizar estado del pedido: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
