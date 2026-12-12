using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmTipoHabitacion : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private List<ETTiposHabitacion> _tipos = new();
        private int _idSeleccionado;

        public FrmTipoHabitacion(HabitacionControlador habCtrl)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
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

        private async void FrmTipoHabitacion_Load(object? sender, EventArgs e) => await CargarAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarAsync();
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarAsync(true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarAsync(false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => Limpiar();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarAsync();

        private void dgvTipos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _tipos.Count)
                Seleccionar(_tipos[e.RowIndex]);
        }

        private async Task CargarAsync()
        {
            try
            {
                MostrarCarga("Cargando tipos de habitación...");
                var resp = await _habCtrl.ListarTiposAsync();
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _tipos = resp.Data?.ToList() ?? new();
                dgvTipos.DataSource = _tipos.Select(t => new
                {
                    t.Id,
                    t.Nombre,
                    Adultos = t.CapacidadAdultos,
                    Ninos = t.CapacidadNinos,
                    TarifaBase = t.PrecioBasePorNoche.ToString("C2"),
                    PersonaExtra = t.RecargoPersonaExtra.ToString("C2"),
                    t.Activo
                }).ToList();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void Seleccionar(ETTiposHabitacion t)
        {
            _idSeleccionado = t.Id;
            txtNombre.Text = t.Nombre;
            txtDescripcion.Text = t.Descripcion ?? string.Empty;
            numAdultos.Value = Math.Clamp(t.CapacidadAdultos, 1, 10);
            numNinos.Value = Math.Clamp(t.CapacidadNinos, 0, 10);
            numPrecio.Value = Math.Clamp(t.PrecioBasePorNoche, 1, 10000000);
            numRecargo.Value = Math.Clamp(t.RecargoPersonaExtra, 0, 10000000);
            chkActivo.Checked = t.Activo;
        }

        private void Limpiar()
        {
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            numAdultos.Value = 2;
            numNinos.Value = 1;
            numPrecio.Value = 100;
            numRecargo.Value = 25;
            chkActivo.Checked = true;
        }

        private async Task GuardarAsync(bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingresa el nombre del tipo de habitación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETTiposHabitacion
            {
                Id = esNuevo ? 0 : _idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                CapacidadAdultos = (int)numAdultos.Value,
                CapacidadNinos = (int)numNinos.Value,
                PrecioBasePorNoche = numPrecio.Value,
                RecargoPersonaExtra = numRecargo.Value,
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Guardando tipo de habitación..." : "Actualizando tipo...");
                var resp = esNuevo ? await _habCtrl.InsertarTipoAsync(dto) : await _habCtrl.ModificarTipoAsync(dto);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Limpiar();
                await CargarAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EliminarAsync()
        {
            if (_idSeleccionado <= 0) return;
            if (MessageBox.Show("¿Eliminar este tipo de habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando tipo de habitación...");
                var resp = await _habCtrl.EliminarTipoAsync(_idSeleccionado);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Limpiar();
                await CargarAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
