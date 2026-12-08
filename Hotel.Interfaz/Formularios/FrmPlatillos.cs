using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmPlatillos : Form
    {
        private readonly RestauranteControlador _restCtrl;
        private List<ETCategoriasPlatillo> _categorias = new();
        private List<ETPlatillo> _platillos = new();
        private List<ETPedidosRestaurante> _pedidos = new();
        private int _platilloId;

        public FrmPlatillos(RestauranteControlador restCtrl)
        {
            InitializeComponent();
            _restCtrl = restCtrl;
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

        private async void FrmPlatillos_Load(object? sender, EventArgs e) => await CargarTodoAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarTodoAsync();
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarPlatilloAsync(true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarPlatilloAsync(false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => LimpiarPlatillo();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarPlatilloAsync();
        private async void btnEnCocina_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("En Cocina");
        private async void btnEnCamino_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("En Camino");
        private async void btnEntregado_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("Entregado");
        private async void btnCancelar_Click(object? sender, EventArgs e) => await CambiarEstadoSeleccionadoAsync("Cancelado");

        private void dgvPlatillos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _platillos.Count)
                SeleccionarPlatillo(_platillos[e.RowIndex]);
        }

        private async Task CargarTodoAsync()
        {
            try
            {
                MostrarCarga("Cargando menú y comandas...");
                var tCat = _restCtrl.ListarCategoriasAsync();
                var tPla = _restCtrl.ListarPlatillosAsync();
                var tPed = _restCtrl.ListarPedidosAsync();
                await Task.WhenAll(tCat, tPla, tPed);

                _categorias = tCat.Result.Data?.ToList() ?? new();
                _platillos = tPla.Result.Data?.ToList() ?? new();
                _pedidos = tPed.Result.Data?.OrderByDescending(p => p.FechaPedido).ToList() ?? new();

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

                dgvPedidos.DataSource = _pedidos.Select(p => new
                {
                    p.Id,
                    p.CodigoPedido,
                    p.ReservacionId,
                    Fecha = p.FechaPedido.ToString("dd/MM HH:mm"),
                    p.ModalidadPedido,
                    p.EstadoPedido,
                    Total = p.Total.ToString("C2"),
                    Folio = p.CargadoAfolio ? "Sí" : "No"
                }).ToList();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void SeleccionarPlatillo(ETPlatillo p)
        {
            _platilloId = p.Id;
            cboCategoria.SelectedValue = p.CategoriaId;
            txtNombre.Text = p.Nombre;
            txtDescripcion.Text = p.Descripcion ?? string.Empty;
            numPrecio.Value = Math.Clamp(p.Precio, 1, 50000);
            numTiempo.Value = Math.Clamp(p.TiempoPreparacionMinutos, 1, 240);
            chkDisponible.Checked = p.Disponible;
            chkActivo.Checked = p.Activo;
        }

        private void LimpiarPlatillo()
        {
            _platilloId = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = 15;
            numTiempo.Value = 20;
            chkDisponible.Checked = true;
            chkActivo.Checked = true;
        }

        private async Task GuardarPlatilloAsync(bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Indica nombre y categoría del platillo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _platilloId <= 0) return;

            var dto = new ETPlatillo
            {
                Id = esNuevo ? 0 : _platilloId,
                CategoriaId = (int)cboCategoria.SelectedValue,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = numPrecio.Value,
                TiempoPreparacionMinutos = (int)numTiempo.Value,
                Disponible = chkDisponible.Checked,
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Guardando platillo..." : "Actualizando platillo...");
                var resp = esNuevo ? await _restCtrl.InsertarPlatilloAsync(dto) : await _restCtrl.ModificarPlatilloAsync(dto);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarPlatillo();
                await CargarTodoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EliminarPlatilloAsync()
        {
            if (_platilloId <= 0) return;
            if (MessageBox.Show("¿Eliminar este platillo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando platillo...");
                var resp = await _restCtrl.EliminarPlatilloAsync(_platilloId);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                LimpiarPlatillo();
                await CargarTodoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CambiarEstadoSeleccionadoAsync(string nuevoEstado)
        {
            if (dgvPedidos.CurrentRow == null || dgvPedidos.CurrentRow.Index >= _pedidos.Count)
            {
                MessageBox.Show("Selecciona un pedido de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ped = _pedidos[dgvPedidos.CurrentRow.Index];
            try
            {
                MostrarCarga($"Actualizando comanda a '{nuevoEstado}'...");
                var resp = await _restCtrl.CambiarEstadoPedidoAsync(ped.Id, nuevoEstado);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await CargarTodoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
