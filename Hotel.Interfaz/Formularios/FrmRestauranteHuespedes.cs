using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Menú gastronómico para huéspedes con carrito de pedidos (Salón o Room Service) y seguimiento en tiempo real.
    /// Utilizada por el rol Cliente (Huésped).
    /// </summary>
    public partial class FrmRestauranteHuespedes : Form
    {
        private sealed class ItemCarrito
        {
            public ETPlatillo Platillo { get; init; } = null!;
            public int Cantidad { get; set; }
            public string Nota { get; set; } = string.Empty;
        }

        private readonly RestauranteControlador _restCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly HabitacionControlador _habCtrl;
        private readonly SesionActual _sesion;

        private List<ETCategoriasPlatillo> _categorias = new();
        private List<ETPlatillo> _todosPlatillos = new();
        private List<ETPlatillo> _platillosDisponibles = new();
        private List<ETReservacione> _misReservas = new();
        private Dictionary<int, ETReservacione> _misTodasReservasPorId = new();
        private List<ETPedidosRestaurante> _misPedidos = new();
        private Dictionary<int, ETHabitacione> _habitacionesPorId = new();
        private readonly List<ItemCarrito> _carrito = new();

        private int _pedidoSeleccionadoId;
        private bool _cargandoPedidos;
        private bool _ocupado;

        public FrmRestauranteHuespedes(
            RestauranteControlador restCtrl,
            ReservacionControlador resCtrl,
            HabitacionControlador habCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _restCtrl = restCtrl;
            _resCtrl = resCtrl;
            _habCtrl = habCtrl;
            _sesion = sesion;

            dtpHoraDeseada.Value = DateTime.Now.AddMinutes(30);
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnEnviarPedido.Enabled = false;
            btnCancelarMiPedido.Enabled = false;
            btnRefrescar.Enabled = false;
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
            btnEnviarPedido.Enabled = true;
            btnRefrescar.Enabled = true;
            if (dgvMisPedidos.CurrentRow != null && dgvMisPedidos.CurrentRow.Index >= 0 && dgvMisPedidos.CurrentRow.Index < _misPedidos.Count)
                MostrarSeguimiento(_misPedidos[dgvMisPedidos.CurrentRow.Index], _misTodasReservasPorId);
            Cursor = Cursors.Default;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrMisPedidos.Stop();
            base.OnFormClosing(e);
        }

        private async void FrmRestauranteHuespedes_Load(object? sender, EventArgs e)
        {
            await CargarMenuAsync();
            if (!IsDisposed)
                tmrMisPedidos.Enabled = chkAutoRefrescoCliente.Checked;
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarMenuAsync();
        private void cboCategoria_SelectedIndexChanged(object? sender, EventArgs e) => RenderizarMenu();
        private void cboReservacion_SelectedIndexChanged(object? sender, EventArgs e) => ActualizarTextoRoomService();

        private void chkRoomService_CheckedChanged(object? sender, EventArgs e)
        {
            numMesa.Enabled = !chkRoomService.Checked;
            lblMesa.Enabled = !chkRoomService.Checked;
            ActualizarCarritoUI();
        }

        private void btnVaciar_Click(object? sender, EventArgs e) { _carrito.Clear(); ActualizarCarritoUI(); }
        private async void btnEnviarPedido_Click(object? sender, EventArgs e) => await EnviarPedidoAsync();
        private async void btnRefrescarPedidos_Click(object? sender, EventArgs e) => await CargarMisPedidosAsync(silencioso: false);
        private async void btnCancelarMiPedido_Click(object? sender, EventArgs e) => await CancelarMiPedidoAsync();

        private void chkAutoRefrescoCliente_CheckedChanged(object? sender, EventArgs e)
        {
            tmrMisPedidos.Enabled = chkAutoRefrescoCliente.Checked;
        }

        private async void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (IsDisposed) return;
            if (tabControl.SelectedTab == tabMisPedidos)
                await CargarMisPedidosAsync(silencioso: true);
        }

        private async void tmrMisPedidos_Tick(object? sender, EventArgs e)
        {
            if (IsDisposed || _ocupado || _cargandoPedidos || !Visible || tabControl.SelectedTab != tabMisPedidos) return;
            await CargarMisPedidosAsync(silencioso: true);
        }

        /// <summary>
        /// Carga platillos disponibles, reservaciones habilitadas para pedir y el historial de pedidos del huésped.
        /// </summary>
        private async Task CargarMenuAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando menú gastronómico...");
                var tCat = _restCtrl.ListarCategoriasAsync();
                var tPla = _restCtrl.ListarPlatillosAsync();
                var tRes = _resCtrl.ListarAsync();
                var tHab = _habCtrl.ListarAsync();
                var tPed = _restCtrl.ListarPedidosAsync();
                await Task.WhenAll(tCat, tPla, tRes, tHab, tPed);
                if (IsDisposed) return;

                if (!tPla.Result.Success || !tRes.Result.Success)
                {
                    var err = !tPla.Result.Success ? tPla.Result.Error : tRes.Result.Error;
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudo cargar completamente el menú y tus reservaciones." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _categorias = tCat.Result.Data?.Where(c => c.Activo).ToList() ?? new();
                _todosPlatillos = tPla.Result.Data?.ToList() ?? new();
                _platillosDisponibles = _todosPlatillos.Where(p => p.Activo && p.Disponible).ToList();
                _habitacionesPorId = (tHab.Result.Data ?? Enumerable.Empty<ETHabitacione>()).ToDictionary(h => h.Id);

                var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                var todasRes = tRes.Result.Data?.ToList() ?? new();
                List<ETReservacione> misTodasRes;
                if (_sesion.PuedeGestionarTodasReservaciones)
                    misTodasRes = todasRes;
                else if (cliId > 0)
                    misTodasRes = todasRes.Where(r => r.ClienteId == cliId).ToList();
                else
                    misTodasRes = new List<ETReservacione>();

                // Solo reservaciones confirmadas o en curso admiten pedidos (evita errores de cargo al folio en Pendiente Pago)
                _misReservas = misTodasRes
                    .Where(r =>
                        string.Equals(r.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(r.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(r.Estado, "En Curso", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => r.FechaRegistro)
                    .ToList();

                var cats = new List<ETCategoriasPlatillo> { new() { Id = 0, Nombre = "Todas las categorías" } };
                cats.AddRange(_categorias);
                cboCategoria.DataSource = cats;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "Id";

                cboReservacion.DataSource = _misReservas.Select(r => new
                {
                    r.Id,
                    Texto = $"{r.Codigo} · {ObtenerHabitacionTexto(r.HabitacionId)} ({r.Estado})"
                }).ToList();
                cboReservacion.DisplayMember = "Texto";
                cboReservacion.ValueMember = "Id";

                ActualizarTextoRoomService();
                RenderizarMenu();
                ActualizarCarritoUI();
                PoblarMisPedidos(tPed.Result.Data ?? Enumerable.Empty<ETPedidosRestaurante>(), misTodasRes);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar el restaurante: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarMisPedidosAsync(bool silencioso, bool forzar = false)
        {
            if (_cargandoPedidos && !forzar) return;
            _cargandoPedidos = true;
            try
            {
                if (!silencioso) MostrarCarga("Actualizando estado de tus pedidos...");
                var tRes = _resCtrl.ListarAsync();
                var tPed = _restCtrl.ListarPedidosAsync();
                await Task.WhenAll(tRes, tPed);
                if (IsDisposed) return;

                var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                var todasRes = tRes.Result.Data?.ToList() ?? new();
                List<ETReservacione> misTodasRes;
                if (_sesion.PuedeGestionarTodasReservaciones)
                    misTodasRes = todasRes;
                else if (cliId > 0)
                    misTodasRes = todasRes.Where(r => r.ClienteId == cliId).ToList();
                else
                    misTodasRes = new List<ETReservacione>();

                if (tPed.Result.Success && tPed.Result.Data != null)
                    PoblarMisPedidos(tPed.Result.Data, misTodasRes);
                else if (!silencioso)
                    MessageBox.Show(string.IsNullOrWhiteSpace(tPed.Result.Error) ? "No se pudieron actualizar tus pedidos." : tPed.Result.Error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                if (!silencioso && !IsDisposed)
                    MessageBox.Show($"Error al consultar pedidos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cargandoPedidos = false;
                if (!silencioso) OcultarCarga();
            }
        }

        private void PoblarMisPedidos(IEnumerable<ETPedidosRestaurante> todosPedidos, List<ETReservacione> misTodasRes)
        {
            var idsRes = misTodasRes.Select(r => r.Id).ToHashSet();
            _misTodasReservasPorId = misTodasRes.ToDictionary(r => r.Id);
            var resPorId = _misTodasReservasPorId;

            _misPedidos = todosPedidos
                .Where(p => idsRes.Count == 0 ? _sesion.PuedeGestionarTodasReservaciones : idsRes.Contains(p.ReservacionId))
                .OrderByDescending(p => p.FechaPedido)
                .ToList();

            var prevId = _pedidoSeleccionadoId;
            dgvMisPedidos.SelectionChanged -= dgvMisPedidos_SelectionChanged;
            dgvMisPedidos.DataSource = _misPedidos.Select(p =>
            {
                string destino = p.EsRoomService
                    ? (resPorId.TryGetValue(p.ReservacionId, out var r) ? ObtenerHabitacionTexto(r.HabitacionId) : "Habitación")
                    : (p.NumeroMesa.HasValue && p.NumeroMesa.Value > 0 ? $"Mesa #{p.NumeroMesa.Value}" : "Salón");

                return new
                {
                    Codigo = p.CodigoPedido,
                    Fecha = p.FechaPedido.ToString("dd/MM HH:mm"),
                    Destino = destino,
                    HoraDeseada = p.FechaHoraDeseada.ToString("HH:mm"),
                    Estado = p.EstadoPedido,
                    Total = p.Total.ToString("C2")
                };
            }).ToList();

            int idx = _misPedidos.FindIndex(p => p.Id == prevId);
            if (idx < 0 && _misPedidos.Count > 0) idx = 0;

            if (idx >= 0 && idx < dgvMisPedidos.Rows.Count)
            {
                dgvMisPedidos.ClearSelection();
                dgvMisPedidos.Rows[idx].Selected = true;
                dgvMisPedidos.CurrentCell = dgvMisPedidos.Rows[idx].Cells[0];
                _pedidoSeleccionadoId = _misPedidos[idx].Id;
                MostrarSeguimiento(_misPedidos[idx], resPorId);
            }
            else
            {
                MostrarSeguimiento(null, resPorId);
            }

            dgvMisPedidos.SelectionChanged += dgvMisPedidos_SelectionChanged;
            lblActCliente.Text = $"Actualizado: {DateTime.Now:HH:mm:ss}";
        }

        private string ObtenerHabitacionTexto(int habitacionId)
        {
            return _habitacionesPorId.TryGetValue(habitacionId, out var hab)
                ? $"Hab. #{hab.Numero}"
                : $"Hab. #{habitacionId}";
        }

        private void ActualizarTextoRoomService()
        {
            if (cboReservacion.SelectedValue is int resId)
            {
                var res = _misReservas.FirstOrDefault(r => r.Id == resId);
                if (res != null)
                {
                    chkRoomService.Text = $"Room Service ({ObtenerHabitacionTexto(res.HabitacionId)}, +₡2,500)";
                    return;
                }
            }
            chkRoomService.Text = "Room Service (enviar a habitación, +₡2,500)";
        }

        // Renderiza las tarjetas del menú filtradas por categoría con acción directa para añadir al carrito
        private void RenderizarMenu()
        {
            flowMenu.SuspendLayout();
            foreach (Control old in flowMenu.Controls) old.Dispose();
            flowMenu.Controls.Clear();

            int catId = cboCategoria.SelectedValue is int id ? id : 0;
            var lista = catId == 0
                ? _platillosDisponibles
                : _platillosDisponibles.Where(p => p.CategoriaId == catId).ToList();

            foreach (var p in lista)
            {
                var catNombre = _categorias.FirstOrDefault(c => c.Id == p.CategoriaId)?.Nombre ?? "Menú";

                var card = new Panel
                {
                    Size = new Size(218, 156),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(6)
                };

                var lblCatC = new Label
                {
                    Text = catNombre.ToUpperInvariant(),
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.Primario,
                    Location = new Point(10, 8),
                    AutoSize = true
                };
                var lblPrep = new Label
                {
                    Text = $"⏱ {p.TiempoPreparacionMinutos} min",
                    Font = new Font("Segoe UI", 7.5F),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(142, 8),
                    Size = new Size(66, 16),
                    TextAlign = ContentAlignment.TopRight
                };
                var lblNom = new Label
                {
                    Text = p.Nombre,
                    Font = TemaMinimalista.FuenteNegrita,
                    ForeColor = TemaMinimalista.TextoPrincipal,
                    Location = new Point(10, 28),
                    Size = new Size(196, 22)
                };
                var lblDesc = new Label
                {
                    Text = string.IsNullOrWhiteSpace(p.Descripcion) ? "Preparado al momento." : p.Descripcion,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = TemaMinimalista.TextoSecundario,
                    Location = new Point(10, 52),
                    Size = new Size(196, 52)
                };
                var lblPrecio = new Label
                {
                    Text = p.Precio.ToString("C2"),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.Exito,
                    Location = new Point(10, 114),
                    AutoSize = true
                };
                var btnAgregar = new Button
                {
                    Text = "+ Agregar",
                    Size = new Size(92, 30),
                    Location = new Point(114, 110),
                    BackColor = TemaMinimalista.Primario,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };
                btnAgregar.FlatAppearance.BorderSize = 0;
                btnAgregar.Click += (_, _) => AgregarAlCarrito(p);

                card.Controls.AddRange(new Control[] { lblCatC, lblPrep, lblNom, lblDesc, lblPrecio, btnAgregar });
                flowMenu.Controls.Add(card);
            }

            flowMenu.ResumeLayout();
        }

        private void AgregarAlCarrito(ETPlatillo platillo)
        {
            var item = _carrito.FirstOrDefault(x => x.Platillo.Id == platillo.Id);
            if (item != null)
                item.Cantidad++;
            else
                _carrito.Add(new ItemCarrito { Platillo = platillo, Cantidad = 1 });

            ActualizarCarritoUI();
        }

        private int ObtenerIndiceCarritoSeleccionado()
        {
            if (dgvCarrito.CurrentRow == null) return -1;
            int idx = dgvCarrito.CurrentRow.Index;
            return idx >= 0 && idx < _carrito.Count ? idx : -1;
        }

        private void btnMas_Click(object? sender, EventArgs e)
        {
            int idx = ObtenerIndiceCarritoSeleccionado();
            if (idx < 0) return;
            _carrito[idx].Cantidad++;
            ActualizarCarritoUI(idx);
        }

        private void btnMenos_Click(object? sender, EventArgs e)
        {
            int idx = ObtenerIndiceCarritoSeleccionado();
            if (idx < 0) return;
            if (_carrito[idx].Cantidad > 1)
                _carrito[idx].Cantidad--;
            else
                _carrito.RemoveAt(idx);
            ActualizarCarritoUI(Math.Min(idx, _carrito.Count - 1));
        }

        private void btnQuitar_Click(object? sender, EventArgs e)
        {
            int idx = ObtenerIndiceCarritoSeleccionado();
            if (idx < 0) return;
            _carrito.RemoveAt(idx);
            ActualizarCarritoUI(Math.Min(idx, _carrito.Count - 1));
        }

        private void btnNotaPlatillo_Click(object? sender, EventArgs e)
        {
            int idx = ObtenerIndiceCarritoSeleccionado();
            if (idx < 0)
            {
                MessageBox.Show("Selecciona un platillo del carrito para agregarle una nota.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = _carrito[idx];
            var nota = PedirNotaPlatillo(item.Platillo.Nombre, item.Nota);
            if (nota != null)
            {
                item.Nota = nota.Trim();
                ActualizarCarritoUI(idx);
            }
        }

        private string? PedirNotaPlatillo(string nombrePlatillo, string notaActual)
        {
            using var dlg = new Form
            {
                Text = "Nota para cocina",
                Size = new Size(410, 195),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lbl = new Label
            {
                Text = $"Especificación para '{nombrePlatillo}' (ej. término medio, sin cebolla):",
                Location = new Point(16, 14),
                Size = new Size(364, 34),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            var txt = new TextBox
            {
                Text = notaActual,
                Location = new Point(16, 54),
                Size = new Size(364, 24),
                MaxLength = 200,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F)
            };
            var btnOk = new Button
            {
                Text = "Guardar Nota",
                DialogResult = DialogResult.OK,
                Location = new Point(256, 102),
                Size = new Size(124, 34),
                BackColor = TemaMinimalista.Primario,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCan = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Location = new Point(150, 102),
                Size = new Size(96, 34),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCan.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            dlg.Controls.AddRange(new Control[] { lbl, txt, btnCan, btnOk });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCan;

            return dlg.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
        }

        // Actualiza la tabla del carrito, tiempo máximo estimado de preparación y total con recargo de Room Service
        private void ActualizarCarritoUI(int seleccionarIndice = -1)
        {
            dgvCarrito.DataSource = _carrito.Select(x => new
            {
                Platillo = x.Platillo.Nombre,
                Cant = x.Cantidad,
                Nota = string.IsNullOrWhiteSpace(x.Nota) ? "—" : x.Nota,
                Subtotal = (x.Cantidad * x.Platillo.Precio).ToString("C2")
            }).ToList();

            if (seleccionarIndice >= 0 && seleccionarIndice < dgvCarrito.Rows.Count)
            {
                dgvCarrito.ClearSelection();
                dgvCarrito.Rows[seleccionarIndice].Selected = true;
                dgvCarrito.CurrentCell = dgvCarrito.Rows[seleccionarIndice].Cells[0];
            }

            if (_carrito.Count > 0)
            {
                int maxPrep = _carrito.Max(x => x.Platillo.TiempoPreparacionMinutos);
                lblTiempoEst.Text = $"Preparación estimada: ~{maxPrep} minutos";
            }
            else
            {
                lblTiempoEst.Text = "Preparación estimada: —";
            }

            var sub = _carrito.Sum(x => x.Cantidad * x.Platillo.Precio);
            var recargo = (chkRoomService.Checked && _carrito.Count > 0) ? 2500.00m : 0m;
            lblTotalCarrito.Text = recargo > 0
                ? $"Total: {(sub + recargo):C2} (+₡2,500 Room Service)"
                : $"Total: {sub:C2}";
        }

        /// <summary>
        /// Valida carrito, reservación activa y hora deseada, registra el pedido hacia cocina y abre el seguimiento.
        /// </summary>
        private async Task EnviarPedidoAsync()
        {
            if (_ocupado) return;
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agrega al menos un platillo a tu pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboReservacion.SelectedValue is not int resId || resId <= 0)
            {
                MessageBox.Show("Necesitas una reservación Confirmada o En Curso para realizar un pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hora = dtpHoraDeseada.Value.TimeOfDay;
            var fechaHoraDeseada = DateTime.Today.Add(hora);
            if (fechaHoraDeseada < DateTime.Now)
            {
                var rHora = MessageBox.Show(
                    $"La hora indicada ({fechaHoraDeseada:HH:mm}) ya pasó para el día de hoy.\n\n¿Deseas programarlo para mañana a las {fechaHoraDeseada:HH:mm}? (Selecciona 'No' para ajustar la hora).",
                    "Hora deseada",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (rHora != DialogResult.Yes) return;
                fechaHoraDeseada = fechaHoraDeseada.AddDays(1);
            }

            var subtotal = _carrito.Sum(x => x.Cantidad * x.Platillo.Precio);
            var recargo = chkRoomService.Checked ? 2500.00m : 0m;
            decimal totalPedido = subtotal + recargo;
            int maxPrep = _carrito.Max(x => x.Platillo.TiempoPreparacionMinutos);

            string modalidadResumen = chkRoomService.Checked
                ? $"Room Service (se cargará al folio de tu reservación)"
                : $"Salón — Mesa #{(int)numMesa.Value}";

            if (MessageBox.Show(
                $"¿Confirmar envío del pedido?\n\nModalidad: {modalidadResumen}\nHora deseada: {fechaHoraDeseada:dd/MM HH:mm}\nTotal: {totalPedido:C2}",
                "Confirmar Pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var pedido = new ETPedidosRestaurante
            {
                ReservacionId = resId,
                UsuarioSolicitanteId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                FechaHoraDeseada = fechaHoraDeseada,
                ModalidadPedido = chkRoomService.Checked ? "Room Service" : "Salón",
                EsRoomService = chkRoomService.Checked,
                NumeroMesa = chkRoomService.Checked ? null : (int)numMesa.Value,
                CargadoAfolio = chkRoomService.Checked,
                CantidadComensales = (int)numComensales.Value,
                InstruccionesEspeciales = txtInstrucciones.Text.Trim(),
                Subtotal = subtotal,
                RecargoRoomService = recargo,
                Total = totalPedido,
                EstadoPedido = "Recibido",
                DetallePedidos = _carrito.Select(x => new ETDetallePedido
                {
                    PlatilloId = x.Platillo.Id,
                    Cantidad = x.Cantidad,
                    PrecioUnitario = x.Platillo.Precio,
                    Subtotal = x.Cantidad * x.Platillo.Precio,
                    ComentariosPlatillo = string.IsNullOrWhiteSpace(x.Nota) ? null : x.Nota
                }).ToList()
            };

            try
            {
                MostrarCarga("Enviando pedido a cocina...");
                var resp = await _restCtrl.CrearPedidoAsync(pedido);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo procesar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _pedidoSeleccionadoId = resp.Data?.Id ?? 0;
                MessageBox.Show(
                    $"¡Pedido {resp.Data?.CodigoPedido} enviado a cocina!\n" +
                    $"Total: {resp.Data?.Total:C2}\n" +
                    $"Preparación estimada: ~{maxPrep} minutos.\n\n" +
                    "Puedes seguir el progreso en tiempo real en 'Mis Pedidos'.",
                    "Pedido Confirmado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _carrito.Clear();
                txtInstrucciones.Clear();
                numComensales.Value = 1;
                dtpHoraDeseada.Value = DateTime.Now.AddMinutes(30);
                ActualizarCarritoUI();

                await CargarMisPedidosAsync(silencioso: true, forzar: true);
                if (!IsDisposed) tabControl.SelectedTab = tabMisPedidos;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al enviar el pedido: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void dgvMisPedidos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMisPedidos.CurrentRow == null || dgvMisPedidos.CurrentRow.Index < 0 || dgvMisPedidos.CurrentRow.Index >= _misPedidos.Count)
            {
                MostrarSeguimiento(null, new Dictionary<int, ETReservacione>());
                return;
            }

            var ped = _misPedidos[dgvMisPedidos.CurrentRow.Index];
            _pedidoSeleccionadoId = ped.Id;
            MostrarSeguimiento(ped, _misTodasReservasPorId);
        }

        private void dgvMisPedidos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _misPedidos.Count) return;

            var estado = _misPedidos[e.RowIndex].EstadoPedido ?? string.Empty;
            var fila = dgvMisPedidos.Rows[e.RowIndex];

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

        // Muestra el detalle, barra de progreso y opción de cancelación (solo mientras el pedido está Recibido/Pendiente)
        private void MostrarSeguimiento(ETPedidosRestaurante? ped, Dictionary<int, ETReservacione> resPorId)
        {
            if (ped == null)
            {
                lblSegCodigo.Text = "Seguimiento del Pedido";
                lblSegInfo.Text = "Aún no tienes pedidos seleccionados.";
                lblSegInstrucciones.Text = "Instrucciones: —";
                dgvDetalleMiPedido.DataSource = null;
                lblSegTotal.Text = "Total: ₡0.00";
                btnCancelarMiPedido.Enabled = false;
                ActualizarBarraProgreso(null);
                return;
            }

            string destino = ped.EsRoomService
                ? (resPorId.TryGetValue(ped.ReservacionId, out var r) ? $"Room Service ({ObtenerHabitacionTexto(r.HabitacionId)})" : "Room Service")
                : (ped.NumeroMesa.HasValue && ped.NumeroMesa.Value > 0 ? $"Salón — Mesa #{ped.NumeroMesa.Value}" : "Salón");

            lblSegCodigo.Text = $"{ped.CodigoPedido}  ·  {ped.EstadoPedido}";
            lblSegInfo.Text =
                $"Destino: {destino}  ·  Comensales: {ped.CantidadComensales}\n" +
                $"Pedido: {ped.FechaPedido:dd/MM HH:mm}  ·  Hora deseada: {ped.FechaHoraDeseada:HH:mm}\n" +
                $"Cargado al folio: {(ped.CargadoAfolio ? "Sí" : "No")}";

            lblSegInstrucciones.Text = string.IsNullOrWhiteSpace(ped.InstruccionesEspeciales)
                ? "Instrucciones generales: Ninguna"
                : $"Instrucciones generales: {ped.InstruccionesEspeciales}";

            dgvDetalleMiPedido.DataSource = (ped.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>()).Select(d =>
            {
                var pl = _todosPlatillos.FirstOrDefault(x => x.Id == d.PlatilloId);
                return new
                {
                    Cant = $"x{d.Cantidad}",
                    Platillo = pl?.Nombre ?? $"Platillo #{d.PlatilloId}",
                    Notas = string.IsNullOrWhiteSpace(d.ComentariosPlatillo) ? "—" : d.ComentariosPlatillo,
                    Subtotal = d.Subtotal.ToString("C2")
                };
            }).ToList();

            lblSegTotal.Text = ped.RecargoRoomService > 0
                ? $"Subtotal: {ped.Subtotal:C2}  |  Room Service: {ped.RecargoRoomService:C2}  |  TOTAL: {ped.Total:C2}"
                : $"TOTAL: {ped.Total:C2}";

            bool puedeCancelar = string.Equals(ped.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase)
                || string.Equals(ped.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase);
            btnCancelarMiPedido.Enabled = puedeCancelar;

            ActualizarBarraProgreso(ped.EstadoPedido);
        }

        private void ActualizarBarraProgreso(string? estado)
        {
            var pasos = new[] { lblPaso1, lblPaso2, lblPaso3, lblPaso4 };
            foreach (var p in pasos)
            {
                p.BackColor = Color.FromArgb(241, 245, 249);
                p.ForeColor = Color.FromArgb(148, 163, 184);
            }

            if (string.IsNullOrWhiteSpace(estado)) return;

            if (estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase))
            {
                lblPaso1.BackColor = Color.FromArgb(254, 226, 226);
                lblPaso1.ForeColor = Color.FromArgb(185, 28, 28);
                return;
            }

            int nivel = estado.ToLowerInvariant() switch
            {
                "recibido" or "pendiente" => 1,
                "en cocina" => 2,
                "en camino" => 3,
                "entregado" => 4,
                _ => 0
            };

            for (int i = 0; i < nivel; i++)
            {
                bool esActual = i == nivel - 1;
                pasos[i].BackColor = esActual
                    ? (nivel == 4 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(37, 99, 235))
                    : Color.FromArgb(219, 234, 254);
                pasos[i].ForeColor = esActual
                    ? Color.White
                    : Color.FromArgb(30, 64, 175);
            }
        }

        // Solicita la cancelación del pedido seleccionado antes de que entre en preparación en cocina
        private async Task CancelarMiPedidoAsync()
        {
            if (_ocupado) return;
            if (dgvMisPedidos.CurrentRow == null || dgvMisPedidos.CurrentRow.Index < 0 || dgvMisPedidos.CurrentRow.Index >= _misPedidos.Count) return;

            var ped = _misPedidos[dgvMisPedidos.CurrentRow.Index];
            if (MessageBox.Show($"¿Cancelar tu pedido {ped.CodigoPedido}?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                MostrarCarga("Cancelando pedido...");
                var resp = await _restCtrl.CambiarEstadoPedidoAsync(ped.Id, "Cancelado");
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo cancelar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await CargarMisPedidosAsync(silencioso: true, forzar: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cancelar pedido: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
