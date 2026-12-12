using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace Hotel.Interfaz.Componentes
{
    /// <summary>
    /// Genera archivos nativos de Microsoft Excel (.xlsx / OpenXML) con formato corporativo
    /// sin dependencias externas ni paquetes NuGet adicionales.
    /// </summary>
    public static class ExportadorExcel
    {
        private enum TipoCelda
        {
            Texto,
            TextoCentrado,
            Entero,
            Moneda
        }

        private static readonly Dictionary<string, string> EtiquetasBonitas = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Codigo"] = "Código",
            ["IngresoEstimado"] = "Ingreso Estimado",
            ["MetodoPago"] = "Método de Pago",
            ["PlatilloId"] = "ID Platillo",
            ["UnidadesSolicitadas"] = "Unidades Solicitadas",
            ["MontoGenerado"] = "Monto Generado",
            ["TotalReservaciones"] = "Reservaciones",
            ["TotalNoches"] = "Noches"
        };

        public static void ExportarXlsx(
            string rutaArchivo,
            string titulo,
            string subtitulo,
            string nombreHoja,
            DataGridView dgv,
            IEnumerable<string>? columnasSumables = null,
            IEnumerable<string>? columnasCentradas = null)
        {
            var columnas = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            if (columnas.Count == 0)
                throw new InvalidOperationException("No hay columnas visibles para exportar.");

            var filas = dgv.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();

            var setSumables = new HashSet<string>(columnasSumables ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            var setCentradas = new HashSet<string>(columnasCentradas ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            int numCols = columnas.Count;
            int numFilas = filas.Count;

            var headers = columnas.Select(c =>
                EtiquetasBonitas.TryGetValue(c.HeaderText, out var bonito) ? bonito : c.HeaderText).ToList();

            // Extraer y tipar cada celda para conservar números/colones reales en Excel
            var valores = new object?[numFilas, numCols];
            var tipos = new TipoCelda[numFilas, numCols];
            var anchos = new double[numCols];

            for (int c = 0; c < numCols; c++)
                anchos[c] = Math.Max(12, headers[c].Length + 4);

            var sumaPorCol = new decimal[numCols];
            var colTieneMoneda = new bool[numCols];
            var colTieneEntero = new bool[numCols];

            for (int r = 0; r < numFilas; r++)
            {
                var row = filas[r];
                for (int c = 0; c < numCols; c++)
                {
                    var col = columnas[c];
                    var raw = row.Cells[col.Index].Value;
                    string texto = raw?.ToString()?.Trim() ?? string.Empty;
                    string claveCol = col.Name;
                    string claveHeader = col.HeaderText;

                    if (IntentarParsearMoneda(raw, texto, out decimal monto))
                    {
                        valores[r, c] = monto;
                        tipos[r, c] = TipoCelda.Moneda;
                        colTieneMoneda[c] = true;
                        if (setSumables.Contains(claveCol) || setSumables.Contains(claveHeader))
                            sumaPorCol[c] += monto;

                        anchos[c] = Math.Max(anchos[c], monto.ToString("C2").Length + 4);
                    }
                    else if (IntentarParsearEntero(raw, texto, out long entero))
                    {
                        valores[r, c] = entero;
                        tipos[r, c] = (setCentradas.Contains(claveCol) || setCentradas.Contains(claveHeader))
                            ? TipoCelda.TextoCentrado
                            : TipoCelda.Entero;

                        if (tipos[r, c] == TipoCelda.Entero)
                            colTieneEntero[c] = true;

                        if (setSumables.Contains(claveCol) || setSumables.Contains(claveHeader))
                            sumaPorCol[c] += entero;

                        anchos[c] = Math.Max(anchos[c], texto.Length + 4);
                    }
                    else
                    {
                        valores[r, c] = texto;
                        tipos[r, c] = (setCentradas.Contains(claveCol) || setCentradas.Contains(claveHeader))
                            ? TipoCelda.TextoCentrado
                            : TipoCelda.Texto;

                        anchos[c] = Math.Max(anchos[c], Math.Min(48, texto.Length + 4));
                    }
                }
            }

            // Verificar si hay alguna columna que requiera fila de totales
            var esColSumable = new bool[numCols];
            bool mostrarFilaTotales = false;
            for (int c = 0; c < numCols; c++)
            {
                if ((setSumables.Contains(columnas[c].Name) || setSumables.Contains(columnas[c].HeaderText)) &&
                    (colTieneMoneda[c] || colTieneEntero[c]))
                {
                    esColSumable[c] = true;
                    mostrarFilaTotales = true;
                    string txtTotal = colTieneMoneda[c]
                        ? sumaPorCol[c].ToString("C2")
                        : sumaPorCol[c].ToString("N0");
                    anchos[c] = Math.Max(anchos[c], txtTotal.Length + 5);
                }
            }

            string hojaSegura = LimpiarNombreHoja(nombreHoja);
            string sheetXml = ConstruirWorksheetXml(
                titulo, subtitulo, headers, valores, tipos, anchos,
                esColSumable, colTieneMoneda, sumaPorCol, mostrarFilaTotales);

            var utf8SinBom = new UTF8Encoding(false);
            using var fs = new FileStream(rutaArchivo, FileMode.Create, FileAccess.Write, FileShare.None);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: false);

            EscribirEntrada(zip, "[Content_Types].xml", ConstruirContentTypesXml(), utf8SinBom);
            EscribirEntrada(zip, "_rels/.rels", ConstruirRootRelsXml(), utf8SinBom);
            EscribirEntrada(zip, "xl/workbook.xml", ConstruirWorkbookXml(hojaSegura), utf8SinBom);
            EscribirEntrada(zip, "xl/_rels/workbook.xml.rels", ConstruirWorkbookRelsXml(), utf8SinBom);
            EscribirEntrada(zip, "xl/styles.xml", ConstruirStylesXml(), utf8SinBom);
            EscribirEntrada(zip, "xl/worksheets/sheet1.xml", sheetXml, utf8SinBom);
        }

        public static void ExportarCsvCompatible(string rutaArchivo, DataGridView dgv)
        {
            var columnas = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            string sep = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            if (string.IsNullOrEmpty(sep)) sep = ";";

            var sb = new StringBuilder();
            var headers = columnas.Select(c =>
            {
                var h = EtiquetasBonitas.TryGetValue(c.HeaderText, out var bonito) ? bonito : c.HeaderText;
                return $"\"{h.Replace("\"", "\"\"")}\"";
            });
            sb.AppendLine(string.Join(sep, headers));

            foreach (DataGridViewRow row in dgv.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow))
            {
                var vals = columnas.Select(c =>
                {
                    var v = row.Cells[c.Index].Value?.ToString() ?? string.Empty;
                    return $"\"{v.Replace("\"", "\"\"")}\"";
                });
                sb.AppendLine(string.Join(sep, vals));
            }

            // UTF-8 con BOM para que Excel reconozca acentos y el símbolo ₡ automáticamente
            File.WriteAllText(rutaArchivo, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static bool IntentarParsearMoneda(object? raw, string texto, out decimal monto)
        {
            if (raw is decimal d)
            {
                monto = d;
                return true;
            }
            if (string.IsNullOrWhiteSpace(texto))
            {
                monto = 0m;
                return false;
            }
            if (!texto.Contains('₡') && !texto.Contains('$'))
            {
                monto = 0m;
                return false;
            }

            if (decimal.TryParse(texto, NumberStyles.Currency, CultureInfo.CurrentCulture, out monto))
                return true;

            var limpio = texto.Replace("₡", string.Empty).Replace("$", string.Empty).Replace("\u00A0", string.Empty).Trim();
            if (decimal.TryParse(limpio, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.CurrentCulture, out monto))
                return true;

            return decimal.TryParse(limpio, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out monto);
        }

        private static bool IntentarParsearEntero(object? raw, string texto, out long valor)
        {
            if (raw is int i) { valor = i; return true; }
            if (raw is long l) { valor = l; return true; }
            if (raw is short s) { valor = s; return true; }

            if (string.IsNullOrWhiteSpace(texto) || texto.StartsWith("0") && texto.Length > 1)
            {
                valor = 0;
                return false;
            }

            return long.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out valor);
        }

        private static string LimpiarNombreHoja(string nombre)
        {
            var chars = (nombre ?? "Reporte")
                .Where(ch => ch is not ('\\' or '/' or '?' or '*' or '[' or ']' or ':'))
                .ToArray();
            var limpio = new string(chars).Trim();
            if (string.IsNullOrWhiteSpace(limpio)) limpio = "Reporte";
            return limpio.Length > 31 ? limpio[..31] : limpio;
        }

        private static string LetraColumna(int indiceCero)
        {
            var sb = new StringBuilder();
            int n = indiceCero + 1;
            while (n > 0)
            {
                int mod = (n - 1) % 26;
                sb.Insert(0, (char)('A' + mod));
                n = (n - 1) / 26;
            }
            return sb.ToString();
        }

        private static string EscaparXml(string? texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;
            var sb = new StringBuilder(texto.Length);
            foreach (char ch in texto)
            {
                // Omitir caracteres de control inválidos en XML 1.0
                if (ch < 0x20 && ch != '\t' && ch != '\n' && ch != '\r') continue;
                switch (ch)
                {
                    case '&': sb.Append("&amp;"); break;
                    case '<': sb.Append("&lt;"); break;
                    case '>': sb.Append("&gt;"); break;
                    case '"': sb.Append("&quot;"); break;
                    case '\'': sb.Append("&apos;"); break;
                    default: sb.Append(ch); break;
                }
            }
            return sb.ToString();
        }

        private static void EscribirEntrada(ZipArchive zip, string rutaInterna, string contenido, Encoding encoding)
        {
            var entry = zip.CreateEntry(rutaInterna, CompressionLevel.Optimal);
            using var stream = entry.Open();
            using var writer = new StreamWriter(stream, encoding);
            writer.Write(contenido);
        }

        private static string ConstruirWorksheetXml(
            string titulo,
            string subtitulo,
            List<string> headers,
            object?[,] valores,
            TipoCelda[,] tipos,
            double[] anchos,
            bool[] esColSumable,
            bool[] colTieneMoneda,
            decimal[] sumaPorCol,
            bool mostrarFilaTotales)
        {
            int numCols = headers.Count;
            int numFilas = valores.GetLength(0);
            string ultCol = LetraColumna(numCols - 1);
            int primeraFilaDatos = 5;
            int ultimaFilaDatos = primeraFilaDatos + numFilas - 1;

            var sb = new StringBuilder(8192);
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");

            // Ajuste automático a 1 página de ancho al imprimir
            sb.Append("<sheetPr><pageSetUpPr fitToPage=\"1\"/></sheetPr>");

            // Inmovilizar filas 1..4 (título + subtítulo + encabezados)
            sb.Append("<sheetViews><sheetView tabSelected=\"1\" workbookViewId=\"0\">");
            sb.Append("<pane ySplit=\"4\" topLeftCell=\"A5\" activePane=\"bottomLeft\" state=\"frozen\"/>");
            sb.Append("</sheetView></sheetViews>");

            sb.Append("<sheetFormatPr defaultRowHeight=\"20\"/>");

            // Anchos calculados por columna
            sb.Append("<cols>");
            for (int c = 0; c < numCols; c++)
            {
                string w = Math.Clamp(anchos[c], 11, 52).ToString("0.00", CultureInfo.InvariantCulture);
                sb.Append($"<col min=\"{c + 1}\" max=\"{c + 1}\" width=\"{w}\" customWidth=\"1\"/>");
            }
            sb.Append("</cols>");

            sb.Append("<sheetData>");

            // Fila 1: Banner de título
            sb.Append("<row r=\"1\" ht=\"30\" customHeight=\"1\">");
            for (int c = 0; c < numCols; c++)
            {
                string refCelda = $"{LetraColumna(c)}1";
                if (c == 0)
                    sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"1\"><is><t>{EscaparXml(titulo)}</t></is></c>");
                else
                    sb.Append($"<c r=\"{refCelda}\" s=\"1\"/>");
            }
            sb.Append("</row>");

            // Fila 2: Subtítulo con fecha de generación y filtros aplicados
            sb.Append("<row r=\"2\" ht=\"21\" customHeight=\"1\">");
            for (int c = 0; c < numCols; c++)
            {
                string refCelda = $"{LetraColumna(c)}2";
                if (c == 0)
                    sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"2\"><is><t>{EscaparXml(subtitulo)}</t></is></c>");
                else
                    sb.Append($"<c r=\"{refCelda}\" s=\"2\"/>");
            }
            sb.Append("</row>");

            // Fila 3: Separador visual
            sb.Append("<row r=\"3\" ht=\"8\" customHeight=\"1\"/>");

            // Fila 4: Encabezados de tabla
            sb.Append("<row r=\"4\" ht=\"25\" customHeight=\"1\">");
            for (int c = 0; c < numCols; c++)
            {
                string refCelda = $"{LetraColumna(c)}4";
                sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"3\"><is><t>{EscaparXml(headers[c])}</t></is></c>");
            }
            sb.Append("</row>");

            // Filas de datos (con estilo cebra alternado)
            for (int r = 0; r < numFilas; r++)
            {
                int filaExcel = primeraFilaDatos + r;
                bool esImpar = (r % 2) == 1;
                sb.Append($"<row r=\"{filaExcel}\" ht=\"20\" customHeight=\"1\">");

                for (int c = 0; c < numCols; c++)
                {
                    string refCelda = $"{LetraColumna(c)}{filaExcel}";
                    var val = valores[r, c];
                    switch (tipos[r, c])
                    {
                        case TipoCelda.Moneda:
                        {
                            int s = esImpar ? 9 : 8;
                            string num = Convert.ToDecimal(val, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                            sb.Append($"<c r=\"{refCelda}\" s=\"{s}\"><v>{num}</v></c>");
                            break;
                        }
                        case TipoCelda.Entero:
                        {
                            int s = esImpar ? 7 : 6;
                            string num = Convert.ToInt64(val, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                            sb.Append($"<c r=\"{refCelda}\" s=\"{s}\"><v>{num}</v></c>");
                            break;
                        }
                        case TipoCelda.TextoCentrado:
                        {
                            int s = esImpar ? 14 : 13;
                            string txt = val?.ToString() ?? string.Empty;
                            sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"{s}\"><is><t>{EscaparXml(txt)}</t></is></c>");
                            break;
                        }
                        default:
                        {
                            int s = esImpar ? 5 : 4;
                            string txt = val?.ToString() ?? string.Empty;
                            sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"{s}\"><is><t>{EscaparXml(txt)}</t></is></c>");
                            break;
                        }
                    }
                }

                sb.Append("</row>");
            }

            // Fila de Totales con fórmulas reales =SUM(...)
            if (mostrarFilaTotales && numFilas > 0)
            {
                int filaTotal = ultimaFilaDatos + 1;
                sb.Append($"<row r=\"{filaTotal}\" ht=\"24\" customHeight=\"1\">");
                for (int c = 0; c < numCols; c++)
                {
                    string letra = LetraColumna(c);
                    string refCelda = $"{letra}{filaTotal}";
                    if (esColSumable[c])
                    {
                        int s = colTieneMoneda[c] ? 12 : 11;
                        string cache = sumaPorCol[c].ToString(CultureInfo.InvariantCulture);
                        sb.Append($"<c r=\"{refCelda}\" s=\"{s}\"><f>SUM({letra}{primeraFilaDatos}:{letra}{ultimaFilaDatos})</f><v>{cache}</v></c>");
                    }
                    else if (c == 0)
                    {
                        sb.Append($"<c r=\"{refCelda}\" t=\"inlineStr\" s=\"10\"><is><t>TOTALES</t></is></c>");
                    }
                    else
                    {
                        sb.Append($"<c r=\"{refCelda}\" s=\"10\"/>");
                    }
                }
                sb.Append("</row>");
            }

            sb.Append("</sheetData>");

            // AutoFiltro sobre la tabla de datos (excluyendo la fila de totales)
            if (numFilas > 0)
                sb.Append($"<autoFilter ref=\"A4:{ultCol}{ultimaFilaDatos}\"/>");

            // Celdas combinadas para título y subtítulo
            if (numCols > 1)
            {
                sb.Append("<mergeCells count=\"2\">");
                sb.Append($"<mergeCell ref=\"A1:{ultCol}1\"/>");
                sb.Append($"<mergeCell ref=\"A2:{ultCol}2\"/>");
                sb.Append("</mergeCells>");
            }

            sb.Append("<pageMargins left=\"0.4\" right=\"0.4\" top=\"0.5\" bottom=\"0.5\" header=\"0.3\" footer=\"0.3\"/>");
            sb.Append("<pageSetup orientation=\"landscape\" fitToWidth=\"1\" fitToHeight=\"0\"/>");
            sb.Append("</worksheet>");
            return sb.ToString();
        }

        private static string ConstruirContentTypesXml() =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
            "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
            "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
            "</Types>";

        private static string ConstruirRootRelsXml() =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
            "</Relationships>";

        private static string ConstruirWorkbookXml(string nombreHoja) =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
            $"<sheets><sheet name=\"{EscaparXml(nombreHoja)}\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
            "</workbook>";

        private static string ConstruirWorkbookRelsXml() =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
            "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
            "</Relationships>";

        private static string ConstruirStylesXml() =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            // Formatos numéricos personalizados: 164 = Colones CR, 165 = Enteros
            "<numFmts count=\"2\">" +
            "<numFmt numFmtId=\"164\" formatCode=\"&quot;₡&quot;#,##0.00\"/>" +
            "<numFmt numFmtId=\"165\" formatCode=\"#,##0\"/>" +
            "</numFmts>" +
            // Fuentes (0=Normal, 1=Título, 2=Subtítulo, 3=Encabezado, 4=Totales)
            "<fonts count=\"5\">" +
            "<font><sz val=\"10\"/><color rgb=\"FF0F172A\"/><name val=\"Segoe UI\"/></font>" +
            "<font><b/><sz val=\"14\"/><color rgb=\"FFFFFFFF\"/><name val=\"Segoe UI\"/></font>" +
            "<font><i/><sz val=\"9.5\"/><color rgb=\"FF334155\"/><name val=\"Segoe UI\"/></font>" +
            "<font><b/><sz val=\"10\"/><color rgb=\"FFFFFFFF\"/><name val=\"Segoe UI\"/></font>" +
            "<font><b/><sz val=\"10\"/><color rgb=\"FF0F172A\"/><name val=\"Segoe UI\"/></font>" +
            "</fonts>" +
            // Rellenos (0 y 1 reservados por OpenXML; 2..7 paleta Hotel Suite)
            "<fills count=\"8\">" +
            "<fill><patternFill patternType=\"none\"/></fill>" +
            "<fill><patternFill patternType=\"gray125\"/></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF0F172A\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFEFF6FF\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1E40AF\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFFFFFFF\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFF8FAFC\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFE2E8F0\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
            "</fills>" +
            // Bordes (0=ninguno, 1=encabezado, 2=celdas datos, 3=fila totales)
            "<borders count=\"4\">" +
            "<border><left/><right/><top/><bottom/><diagonal/></border>" +
            "<border><left style=\"thin\"><color rgb=\"FF1E3A8A\"/></left><right style=\"thin\"><color rgb=\"FF1E3A8A\"/></right><top style=\"thin\"><color rgb=\"FF1E3A8A\"/></top><bottom style=\"medium\"><color rgb=\"FF0F172A\"/></bottom><diagonal/></border>" +
            "<border><left style=\"thin\"><color rgb=\"FFE2E8F0\"/></left><right style=\"thin\"><color rgb=\"FFE2E8F0\"/></right><top style=\"thin\"><color rgb=\"FFE2E8F0\"/></top><bottom style=\"thin\"><color rgb=\"FFE2E8F0\"/></bottom><diagonal/></border>" +
            "<border><left style=\"thin\"><color rgb=\"FFCBD5E1\"/></left><right style=\"thin\"><color rgb=\"FFCBD5E1\"/></right><top style=\"medium\"><color rgb=\"FF1E40AF\"/></top><bottom style=\"double\"><color rgb=\"FF1E40AF\"/></bottom><diagonal/></border>" +
            "</borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
            // Estilos de celda (0..14)
            "<cellXfs count=\"15\">" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            // 1: Banner título
            "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\" indent=\"1\"/></xf>" +
            // 2: Banner subtítulo
            "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"3\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\" indent=\"1\"/></xf>" +
            // 3: Encabezado de tabla
            "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
            // 4-5: Texto izquierda (par / impar)
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"5\" borderId=\"2\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"6\" borderId=\"2\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\"/></xf>" +
            // 6-7: Entero derecha (par / impar)
            "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"5\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"6\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            // 8-9: Moneda Colones derecha (par / impar)
            "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"5\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"6\" borderId=\"2\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            // 10-12: Fila de Totales (etiqueta / entero / moneda)
            "<xf numFmtId=\"0\" fontId=\"4\" fillId=\"7\" borderId=\"3\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"165\" fontId=\"4\" fillId=\"7\" borderId=\"3\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"164\" fontId=\"4\" fillId=\"7\" borderId=\"3\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\" vertical=\"center\"/></xf>" +
            // 13-14: Texto centrado (par / impar)
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"5\" borderId=\"2\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\"/></xf>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"6\" borderId=\"2\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\"/></xf>" +
            "</cellXfs>" +
            "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
            "</styleSheet>";
    }
}
