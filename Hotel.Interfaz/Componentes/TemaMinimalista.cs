using System.Drawing;
using System.Windows.Forms;

namespace Hotel.Interfaz.Componentes
{
    /// <summary>
    /// Paleta de colores, fuentes y utilidades visuales compartidas para mantener una línea estética uniforme en WinForms.
    /// </summary>
    public static class TemaMinimalista
    {
        // Paleta minimalista sobria
        public static readonly Color FondoApp = Color.FromArgb(248, 250, 252);         // #F8FAFC
        public static readonly Color FondoTarjeta = Color.White;                        // #FFFFFF
        public static readonly Color FondoSidebar = Color.FromArgb(15, 23, 42);         // #0F172A
        public static readonly Color FondoSidebarHover = Color.FromArgb(30, 41, 59);    // #1E293B
        public static readonly Color FondoSidebarActivo = Color.FromArgb(37, 99, 235);  // #2563EB

        public static readonly Color Primario = Color.FromArgb(37, 99, 235);            // #2563EB
        public static readonly Color PrimarioHover = Color.FromArgb(29, 78, 216);       // #1D4ED8
        public static readonly Color Exito = Color.FromArgb(22, 163, 74);               // #16A34A
        public static readonly Color Advertencia = Color.FromArgb(217, 119, 6);         // #D97706
        public static readonly Color Peligro = Color.FromArgb(220, 38, 38);             // #DC2626
        public static readonly Color Info = Color.FromArgb(2, 132, 199);                // #0284C7
        public static readonly Color Neutro = Color.FromArgb(100, 116, 139);            // #64748B

        public static readonly Color TextoPrincipal = Color.FromArgb(15, 23, 42);       // #0F172A
        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139);   // #64748B
        public static readonly Color BordeSuave = Color.FromArgb(226, 232, 240);        // #E2E8F0
        public static readonly Color FilaAlterna = Color.FromArgb(248, 250, 252);       // #F8FAFC

        // Tipografía consistente
        public static readonly Font FuenteTitulo = new("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FuenteSubtitulo = new("Segoe UI Semibold", 11F, FontStyle.Regular);
        public static readonly Font FuenteNormal = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FuenteNegrita = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FuentePequena = new("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font FuenteKPI = new("Segoe UI", 22F, FontStyle.Bold);

        public static void AplicarFormularioBase(Form form)
        {
            form.BackColor = FondoApp;
            form.ForeColor = TextoPrincipal;
            form.Font = FuenteNormal;
            form.AutoScaleMode = AutoScaleMode.Font;
        }

        public static Button CrearBotonPrimario(string texto, int ancho = 140, int alto = 36)
        {
            var btn = new Button
            {
                Text = texto,
                Width = ancho,
                Height = alto,
                FlatStyle = FlatStyle.Flat,
                BackColor = Primario,
                ForeColor = Color.White,
                Font = FuenteNegrita,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimarioHover;
            return btn;
        }

        public static Button CrearBotonSecundario(string texto, int ancho = 130, int alto = 36)
        {
            var btn = new Button
            {
                Text = texto,
                Width = ancho,
                Height = alto,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = TextoPrincipal,
                Font = FuenteNormal,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BordeSuave;
            btn.FlatAppearance.MouseOverBackColor = FondoApp;
            return btn;
        }

        public static Button CrearBotonColor(string texto, Color color, int ancho = 130, int alto = 36)
        {
            var btn = new Button
            {
                Text = texto,
                Width = ancho,
                Height = alto,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = FuenteNegrita,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Panel CrearTarjeta(Padding? padding = null)
        {
            var pnl = new Panel
            {
                BackColor = FondoTarjeta,
                Padding = padding ?? new Padding(16)
            };
            pnl.Paint += (s, e) =>
            {
                using var pen = new Pen(BordeSuave, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            };
            return pnl;
        }

        public static DataGridView CrearTablaMinimalista()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = FondoTarjeta,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = BordeSuave,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = FondoApp;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoSecundario;
            dgv.ColumnHeadersDefaultCellStyle.Font = FuenteNegrita;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 10, 8, 10);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.DefaultCellStyle.Font = FuenteNormal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextoPrincipal;
            dgv.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            dgv.RowTemplate.Height = 36;

            return dgv;
        }

        public static Color ColorEstadoHabitacion(string? estado)
        {
            return (estado ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "disponible" => Exito,
                "ocupada" => Peligro,
                "en limpieza" or "limpieza" => Advertencia,
                "reservada" => Primario,
                "en mantenimiento" or "mantenimiento" or "bloqueada" or "fuera de servicio" => Neutro,
                _ => Info
            };
        }

        public static Panel CrearTarjetaKPI(string titulo, out Label lblValor, string subtitulo, Color acento)
        {
            var card = CrearTarjeta(new Padding(16));
            card.Height = 112;

            var barra = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = acento
            };

            var lblTit = new Label
            {
                Text = titulo.ToUpperInvariant(),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = TextoSecundario,
                AutoSize = true,
                Location = new Point(18, 14)
            };

            lblValor = new Label
            {
                Text = "—",
                Font = FuenteKPI,
                ForeColor = TextoPrincipal,
                AutoSize = true,
                Location = new Point(16, 36)
            };

            var lblSub = new Label
            {
                Text = subtitulo,
                Font = FuentePequena,
                ForeColor = TextoSecundario,
                AutoSize = true,
                Location = new Point(18, 82)
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(lblValor);
            card.Controls.Add(lblTit);
            card.Controls.Add(barra);
            return card;
        }
    }
}
