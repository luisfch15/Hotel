using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hotel.Interfaz.Componentes
{
    /// <summary>
    /// Pantalla de carga minimalista reutilizable para cada apartado.
    /// Muestra un spinner animado personalizado + mensaje contextual sin congelar el hilo UI.
    /// </summary>
    public class LoadingOverlay : Panel
    {
        private readonly Panel _card;
        private readonly PictureBox _spinner;
        private readonly Label _lblTitulo;
        private readonly Label _lblDetalle;
        private readonly System.Windows.Forms.Timer _timer;
        private int _angulo;

        public LoadingOverlay()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(245, 248, 250, 252);
            Visible = false;
            DoubleBuffered = true;

            _card = new Panel
            {
                Size = new Size(320, 148),
                BackColor = Color.White
            };
            _card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(TemaMinimalista.BordeSuave, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, _card.Width - 1, _card.Height - 1);
            };

            _spinner = new PictureBox
            {
                Size = new Size(44, 44),
                Location = new Point((_card.Width - 44) / 2, 20),
                BackColor = Color.Transparent
            };
            _spinner.Paint += Spinner_Paint;

            _lblTitulo = new Label
            {
                Text = "Cargando información...",
                Font = TemaMinimalista.FuenteSubtitulo,
                ForeColor = TemaMinimalista.TextoPrincipal,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(_card.Width - 24, 24),
                Location = new Point(12, 74)
            };

            _lblDetalle = new Label
            {
                Text = "Conectando con el servidor de Hotel.API",
                Font = TemaMinimalista.FuentePequena,
                ForeColor = TemaMinimalista.TextoSecundario,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(_card.Width - 24, 22),
                Location = new Point(12, 102)
            };

            _card.Controls.Add(_spinner);
            _card.Controls.Add(_lblTitulo);
            _card.Controls.Add(_lblDetalle);
            Controls.Add(_card);

            _timer = new System.Windows.Forms.Timer { Interval = 28 };
            _timer.Tick += (s, e) =>
            {
                _angulo = (_angulo + 12) % 360;
                _spinner.Invalidate();
            };

            Resize += (s, e) => CentrarTarjeta();
        }

        private void CentrarTarjeta()
        {
            _card.Location = new Point(
                Math.Max(0, (Width - _card.Width) / 2),
                Math.Max(0, (Height - _card.Height) / 2));
        }

        private void Spinner_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(5, 5, _spinner.Width - 10, _spinner.Height - 10);

            using var penFondo = new Pen(TemaMinimalista.BordeSuave, 4f);
            e.Graphics.DrawEllipse(penFondo, rect);

            using var penArco = new Pen(TemaMinimalista.Primario, 4f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            e.Graphics.DrawArc(penArco, rect, _angulo, 110);
        }

        public void Mostrar(string titulo = "Cargando...", string detalle = "Consultando la API del hotel")
        {
            _lblTitulo.Text = titulo;
            _lblDetalle.Text = detalle;
            CentrarTarjeta();
            Visible = true;
            BringToFront();
            _timer.Start();
            if (Parent != null) Parent.Cursor = Cursors.WaitCursor;
            Application.DoEvents();
        }

        public void Ocultar()
        {
            _timer.Stop();
            Visible = false;
            if (Parent != null) Parent.Cursor = Cursors.Default;
        }

        public async Task EjecutarAsync(string titulo, Func<Task> accion, string detalle = "Por favor espera un momento...")
        {
            try
            {
                Mostrar(titulo, detalle);
                await accion();
            }
            finally
            {
                Ocultar();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
