using System.Collections.Concurrent; 
using System.Windows.Forms.DataVisualization.Charting; 

namespace GraficasCSV
{
    public partial class Form1 : Form
    {
        // Constantes para configuración general
        private const int LIMITE_ELEMENTOS_GRAFICA = 50; 
        private const int ANCHO_COLUMNA_ESTANDAR = 120; 
        private const int BLOQUE_ACTUALIZACION = 5000; 
        private const int DURACION_MINIMA_PROGRESO = 800; 

        // Lista donde se guardan los registros del CSV
        private readonly List<string[]> _listaRegistros = new();

        // Arreglo que almacena los títulos de las columnas
        private string[] _titulosColumnas = Array.Empty<string>();

        // Guarda el índice de la columna seleccionada
        private int _columnaSeleccionada = -1;

        public Form1()
        {
            InitializeComponent(); 
            InicializarTabla();     
        }

        #region CONFIGURACIÓN INICIAL

        private void InicializarTabla()
        {
            // Activa el modo virtual para mejor rendimiento con muchos datos
            dgvDatos.VirtualMode = true;

            // Evento que se ejecuta cuando el DataGridView necesita un valor
            dgvDatos.CellValueNeeded += dgvDatos_CellValueNeeded;

            // Evento cuando cambia la selección
            dgvDatos.SelectionChanged += dgvDatos_SelectionChanged;

            // Configuración básica visual
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        #endregion

        #region EVENTOS DGV

        // Se ejecuta cuando el DataGridView necesita mostrar un dato
        private void dgvDatos_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (IndiceValido(e.RowIndex, e.ColumnIndex))
                e.Value = _listaRegistros[e.RowIndex][e.ColumnIndex];
        }

        // Verifica que los índices estén dentro del rango válido
        private bool IndiceValido(int fila, int columna)
        {
            return fila >= 0 &&
                   fila < _listaRegistros.Count &&
                   columna >= 0 &&
                   columna < _titulosColumnas.Length;
        }

        // Cuando el usuario selecciona una celda
        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentCell != null)
            {
                _columnaSeleccionada = dgvDatos.CurrentCell.ColumnIndex;
                ResaltarColumnaSeleccionada(); // Cambia el color de la columna activa
            }
        }

        #endregion

        #region ESTILO COLUMNA ACTIVA

        // Cambia el color de la columna seleccionada
        private void ResaltarColumnaSeleccionada()
        {
            // Primero limpia el estilo de todas las columnas
            foreach (DataGridViewColumn columna in dgvDatos.Columns)
            {
                columna.DefaultCellStyle.BackColor = Color.White;
                columna.HeaderCell.Style.BackColor = Color.FromArgb(240, 240, 240);
                columna.HeaderCell.Style.ForeColor = Color.Black;
            }

            // Aplica estilo especial a la columna seleccionada
            if (_columnaSeleccionada >= 0 && _columnaSeleccionada < dgvDatos.Columns.Count)
            {
                var col = dgvDatos.Columns[_columnaSeleccionada];
                col.DefaultCellStyle.BackColor = Color.FromArgb(230, 244, 255);
                col.HeaderCell.Style.BackColor = Color.FromArgb(0, 122, 204);
                col.HeaderCell.Style.ForeColor = Color.White;
            }
        }

        #endregion

        #region CARGA DE ARCHIVO

        // Evento del botón para cargar archivo
        private async void btnLoadFile_Click(object sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog dialogo = new OpenFileDialog
                {
                    Filter = "Archivos CSV (*.csv)|*.csv",
                    Title = "Seleccionar archivo CSV"
                };

                if (dialogo.ShowDialog() == DialogResult.OK)
                    await ProcesarArchivoAsync(dialogo.FileName);
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar archivo", ex);
            }
        }

        // Método principal que procesa el archivo
        private async Task ProcesarArchivoAsync(string ruta)
        {
            using FormProgreso progreso = new FormProgreso();
            progreso.Show();

            var tiempoInicio = DateTime.Now;

            await LeerArchivoConProgresoOptimizado(ruta, progreso);

            // Garantiza que la barra no desaparezca demasiado rápido
            var duracion = DateTime.Now - tiempoInicio;
            if (duracion.TotalMilliseconds < DURACION_MINIMA_PROGRESO)
            {
                await Task.Delay(DURACION_MINIMA_PROGRESO - (int)duracion.TotalMilliseconds);
            }

            progreso.Close();
            ConfigurarTablaVisual();
            MostrarResumenCarga();
        }

        // Lee el archivo CSV línea por línea
        private async Task LeerArchivoConProgresoOptimizado(string ruta, FormProgreso progreso)
        {
            LimpiarDatos(); // Limpia datos anteriores

            FileInfo info = new FileInfo(ruta);
            long totalBytes = info.Length;

            using FileStream fs = new FileStream(
                ruta,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                1024 * 1024,
                true);

            using StreamReader reader = new StreamReader(fs);

            string? linea;
            int contador = 0;

            // Lee la primera línea (encabezados)
            linea = await reader.ReadLineAsync();
            if (linea != null)
                _titulosColumnas = linea.Split(',');

            // Lee el resto del archivo
            while ((linea = await reader.ReadLineAsync()) != null)
            {
                _listaRegistros.Add(linea.Split(','));
                contador++;

                // Actualiza progreso cada cierto número de registros
                if (contador % BLOQUE_ACTUALIZACION == 0)
                {
                    long bytesLeidos = fs.Position;
                    int porcentaje = (int)((bytesLeidos * 100) / totalBytes);

                    progreso.ActualizarProgreso(
                        porcentaje,
                        $"Registros cargados: {contador:N0}"
                    );
                }
            }

            progreso.ActualizarProgreso(100, "Carga finalizada");
        }

        // Limpia datos anteriores
        private void LimpiarDatos()
        {
            _listaRegistros.Clear();
            dgvDatos.Columns.Clear();
        }

        // Configura columnas visualmente
        private void ConfigurarTablaVisual()
        {
            foreach (string titulo in _titulosColumnas)
            {
                int indice = dgvDatos.Columns.Add(titulo, titulo);
                dgvDatos.Columns[indice].Width = ANCHO_COLUMNA_ESTANDAR;
            }

            dgvDatos.RowCount = _listaRegistros.Count;
        }

        // Muestra mensaje resumen
        private void MostrarResumenCarga()
        {
            MessageBox.Show(
                $"Archivo cargado correctamente.\n\nRegistros: {_listaRegistros.Count:N0}\nColumnas: {_titulosColumnas.Length}",
                "Carga Exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        #region GENERACIÓN DE GRÁFICAS

        // Botón gráfica pastel
        private async void btnGraficaPastel_Click(object sender, EventArgs e)
        {
            await MostrarGraficaAsync(SeriesChartType.Pie, "Gráfica de Pastel");
        }

        // Botón gráfica barras
        private async void btnGraficaBarras_Click(object sender, EventArgs e)
        {
            await MostrarGraficaAsync(SeriesChartType.Column, "Gráfica de Barras");
        }

        // Botón gráfica líneas
        private async void btnGraficaLineas_Click(object sender, EventArgs e)
        {
            await MostrarGraficaAsync(SeriesChartType.Line, "Gráfica de Líneas");
        }

        // Método general para crear gráficas
        private async Task MostrarGraficaAsync(SeriesChartType tipo, string titulo)
        {
            if (!ValidarSeleccion())
                return;

            string nombreColumna = _titulosColumnas[_columnaSeleccionada];

            var frecuencias = await CalcularFrecuenciasAsync();

            if (frecuencias.Count == 0)
            {
                MessageBox.Show("No hay datos válidos.");
                return;
            }

            var top50 = frecuencias
                .OrderByDescending(x => x.Value)
                .Take(LIMITE_ELEMENTOS_GRAFICA)
                .ToDictionary(x => x.Key, x => x.Value);

            FormGrafica grafica = new FormGrafica(
                top50,
                tipo,
                $"{titulo} - {nombreColumna}",
                nombreColumna,
                _listaRegistros.Count);

            grafica.ShowDialog();
        }

        // Valida que haya datos y columna seleccionada
        private bool ValidarSeleccion()
        {
            if (_listaRegistros.Count == 0)
            {
                MessageBox.Show("No hay datos cargados.");
                return false;
            }

            if (_columnaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione una columna.");
                return false;
            }

            return true;
        }

        // Calcula cuántas veces se repite cada valor
        private async Task<Dictionary<string, int>> CalcularFrecuenciasAsync()
        {
            return await Task.Run(() =>
            {
                ConcurrentDictionary<string, int> diccionario = new();

                Parallel.ForEach(_listaRegistros, fila =>
                {
                    if (_columnaSeleccionada < fila.Length)
                    {
                        string valor = fila[_columnaSeleccionada]?.Trim();

                        if (!string.IsNullOrWhiteSpace(valor))
                            diccionario.AddOrUpdate(valor, 1, (k, v) => v + 1);
                    }
                });

                return diccionario.ToDictionary(x => x.Key, x => x.Value);
            });
        }

        #endregion

        #region ERRORES

        // Muestra mensaje de error
        private void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(
                $"{mensaje}\n\n{ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        #endregion
    }
}