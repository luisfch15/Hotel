using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Catálogo para administrar tipos de habitación, capacidades, tarifas base por noche y recargos.
    /// Utilizado exclusivamente por el rol Administrador.
    /// </summary>
    public partial class FrmTipoHabitacion : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private List<ETTiposHabitacion> _tipos = new();
        private int _idSeleccionado;
        private bool _ocupado;

        public FrmTipoHabitacion(HabitacionControlador habCtrl)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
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
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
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

        // Consulta el catálogo de tipos de habitación y lo enlaza a la tabla
        private async Task CargarAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando tipos de habitación...");
                var resp = await _habCtrl.ListarTiposAsync();
                if (IsDisposed) return;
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
                    Niños = t.CapacidadNinos,
                    TarifaBase = t.PrecioBasePorNoche.ToString("C2"),
                    PersonaExtra = t.RecargoPersonaExtra.ToString("C2"),
                    t.Activo
                }).ToList();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar tipos de habitación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        /// <summary>
        /// Valida nombre único y tarifas para insertar o actualizar un tipo de habitación.
        /// </summary>
        private async Task GuardarAsync(bool esNuevo)
        {
            if (_ocupado) return;
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresa el nombre del tipo de habitación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int actualId = esNuevo ? 0 : _idSeleccionado;
            if (_tipos.Any(t => t.Id != actualId && string.Equals(t.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Ya existe un tipo de habitación llamado '{nombre}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETTiposHabitacion
            {
                Id = actualId,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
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
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación / Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(esNuevo ? "Tipo de habitación registrado." : "Tipo de habitación actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar tipo de habitación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Solicita confirmación y elimina el tipo de habitación seleccionado
        private async Task EliminarAsync()
        {
            if (_ocupado) return;
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un tipo de habitación de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar este tipo de habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando tipo de habitación...");
                var resp = await _habCtrl.EliminarTipoAsync(_idSeleccionado);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Tipo de habitación eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar tipo de habitación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
