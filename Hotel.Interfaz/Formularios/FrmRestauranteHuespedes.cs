using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmRestauranteHuespedes : Form
    {
        private readonly RestauranteControlador _restCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly SesionActual _sesion;

        private List<ETCategoriasPlatillo> _categorias = new();
        private List<ETPlatillo> _platillos = new();
        private List<ETReservacione> _misReservas = new();
        private readonly List<(ETPlatillo Platillo, int Cantidad)> _carrito = new();

        public FrmRestauranteHuespedes(
            RestauranteControlador restCtrl,
            ReservacionControlador resCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _restCtrl = restCtrl;
            _resCtrl = resCtrl;
            _sesion = sesion;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            pnlLoading.Visible = false;
            Cursor = Cursors.Default;
        }

        private async void FrmRestauranteHuespedes_Load(object? sender, EventArgs e) => await CargarMenuAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarMenuAsync();
        private void cboCategoria_SelectedIndexChanged(object? sender, EventArgs e) => RenderizarMenu();
        private void chkRoomService_CheckedChanged(object? sender, EventArgs e) => ActualizarCarritoUI();
        private void btnVaciar_Click(object? sender, EventArgs e) { _carrito.Clear(); ActualizarCarritoUI(); }
        private async void btnEnviarPedido_Click(object? sender, EventArgs e) => await EnviarPedidoAsync();

        private async Task CargarMenuAsync()
        {
            try
            {
                MostrarCarga("Cargando menú gastronómico...");
                var tCat = _restCtrl.ListarCategoriasAsync();
                var tPla = _restCtrl.ListarPlatillosAsync();
                var tRes = _resCtrl.ListarAsync();
                await Task.WhenAll(tCat, tPla, tRes);

                _categorias = tCat.Result.Data?.Where(c => c.Activo).ToList() ?? new();
                _platillos = tPla.Result.Data?.Where(p => p.Activo && p.Disponible).ToList() ?? new();

                var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                var todas = tRes.Result.Data?.Where(r => r.Estado != "Cancelada" && r.Estado != "Completada").ToList() ?? new();
                _misReservas = (!_sesion.EsAdministrador && cliId > 0)
                    ? todas.Where(r => r.ClienteId == cliId).ToList()
                    : todas;

                var cats = new List<ETCategoriasPlatillo> { new() { Id = 0, Nombre = "Todas las categorías" } };
                cats.AddRange(_categorias);
                cboCategoria.DataSource = cats;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "Id";

                cboReservacion.DataSource = _misReservas.Select(r => new
                {
                    r.Id,
                    Texto = $"{r.Codigo} ({r.Estado})"
                }).ToList();
                cboReservacion.DisplayMember = "Texto";
                cboReservacion.ValueMember = "Id";

                RenderizarMenu();
                ActualizarCarritoUI();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void RenderizarMenu()
        {
            flowMenu.SuspendLayout();
            flowMenu.Controls.Clear();

            int catId = cboCategoria.SelectedValue is int id ? id : 0;
            var lista = catId == 0 ? _platillos : _platillos.Where(p => p.CategoriaId == catId).ToList();

            foreach (var p in lista)
            {
                var catNombre = _categorias.FirstOrDefault(c => c.Id == p.CategoriaId)?.Nombre ?? "Menú";

                var card = new Panel
                {
                    Size = new Size(210, 148),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(6)
                };

                var lblCatC = new Label { Text = catNombre.ToUpperInvariant(), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = TemaMinimalista.Primario, Location = new Point(10, 8), AutoSize = true };
                var lblNom = new Label { Text = p.Nombre, Font = TemaMinimalista.FuenteNegrita, Location = new Point(10, 26), Size = new Size(188, 22) };
                var lblDesc = new Label { Text = p.Descripcion ?? "Preparado al momento", Font = TemaMinimalista.FuentePequena, ForeColor = TemaMinimalista.TextoSecundario, Location = new Point(10, 48), Size = new Size(188, 36) };
                var lblPrecio = new Label { Text = $"{p.Precio:C2} · {p.TiempoPreparacionMinutos} min", Font = TemaMinimalista.FuenteNegrita, ForeColor = TemaMinimalista.Exito, Location = new Point(10, 88), AutoSize = true };

                var btnAgregar = TemaMinimalista.CrearBotonPrimario("+ Agregar", 188, 30);
                btnAgregar.Location = new Point(10, 110);
                btnAgregar.Click += (s, e) => AgregarAlCarrito(p);

                card.Controls.AddRange(new Control[] { lblCatC, lblNom, lblDesc, lblPrecio, btnAgregar });
                flowMenu.Controls.Add(card);
            }

            flowMenu.ResumeLayout();
        }

        private void AgregarAlCarrito(ETPlatillo platillo)
        {
            var idx = _carrito.FindIndex(x => x.Platillo.Id == platillo.Id);
            if (idx >= 0)
                _carrito[idx] = (_carrito[idx].Platillo, _carrito[idx].Cantidad + 1);
            else
                _carrito.Add((platillo, 1));

            ActualizarCarritoUI();
        }

        private void ActualizarCarritoUI()
        {
            dgvCarrito.DataSource = _carrito.Select(x => new
            {
                Platillo = x.Platillo.Nombre,
                Cant = x.Cantidad,
                Precio = x.Platillo.Precio.ToString("C2"),
                Subtotal = (x.Cantidad * x.Platillo.Precio).ToString("C2")
            }).ToList();

            var sub = _carrito.Sum(x => x.Cantidad * x.Platillo.Precio);
            var recargo = (chkRoomService.Checked && _carrito.Count > 0) ? 5.00m : 0m;
            lblTotalCarrito.Text = recargo > 0
                ? $"Total: {(sub + recargo):C2} (+$5 Room Service)"
                : $"Total: {sub:C2}";
        }

        private async Task EnviarPedidoAsync()
        {
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agrega al menos un platillo a tu pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboReservacion.SelectedValue is not int resId || resId <= 0)
            {
                MessageBox.Show("Necesitas una reservación activa para realizar un pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var subtotal = _carrito.Sum(x => x.Cantidad * x.Platillo.Precio);
            var recargo = chkRoomService.Checked ? 5.00m : 0m;

            var pedido = new ETPedidosRestaurante
            {
                ReservacionId = resId,
                UsuarioSolicitanteId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                ModalidadPedido = chkRoomService.Checked ? "Room Service" : "Salón",
                EsRoomService = chkRoomService.Checked,
                CargadoAfolio = chkRoomService.Checked,
                CantidadComensales = 1,
                InstruccionesEspeciales = txtInstrucciones.Text.Trim(),
                Subtotal = subtotal,
                RecargoRoomService = recargo,
                Total = subtotal + recargo,
                EstadoPedido = "Recibido",
                DetallePedidos = _carrito.Select(x => new ETDetallePedido
                {
                    PlatilloId = x.Platillo.Id,
                    Cantidad = x.Cantidad,
                    PrecioUnitario = x.Platillo.Precio,
                    Subtotal = x.Cantidad * x.Platillo.Precio
                }).ToList()
            };

            try
            {
                MostrarCarga("Enviando pedido a cocina...");
                var resp = await _restCtrl.CrearPedidoAsync(pedido);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo procesar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"¡Pedido {resp.Data?.CodigoPedido} enviado a cocina!\nTotal: {resp.Data?.Total:C2}", "Pedido Confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _carrito.Clear();
                txtInstrucciones.Clear();
                ActualizarCarritoUI();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
