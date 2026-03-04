using System; 
using System.Collections.Generic; 
using System.Drawing; 
using System.Linq; 
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; 

namespace GraficasCSV
{
    public partial class FormGrafica : Form
    {
        #region CAMPOS

        // Diccionario que contiene los valores y sus frecuencias
        private readonly Dictionary<string, int> _datosFrecuencia;

        // Tipo de gráfica (Pastel, Barras, Línea)
        private readonly SeriesChartType _tipoGrafica;

        // Título principal de la gráfica
        private readonly string _titulo;

        // Nombre de la columna seleccionada
        private readonly string _nombreColumna;

        // Total de registros del archivo
        private readonly int _totalRegistros;

        // Control Chart donde se dibuja la gráfica
        private Chart chartGrafica;

        // Constantes de configuración visual
        private const int LIMITE_ETIQUETA = 15; 
        private const int TAMANO_MARCADOR = 9; 
        private const int GROSOR_LINEA = 3; 

        #endregion

        #region CONSTRUCTOR

        public FormGrafica(
            Dictionary<string, int> datosFrecuencia,
            SeriesChartType tipoGrafica,
            string titulo,
            string nombreColumna,
            int totalRegistros)
        {
            // Validaciones para evitar valores nulos
            _datosFrecuencia = datosFrecuencia ?? throw new ArgumentNullException(nameof(datosFrecuencia));
            _tipoGrafica = tipoGrafica;
            _titulo = titulo ?? throw new ArgumentNullException(nameof(titulo));
            _nombreColumna = nombreColumna ?? throw new ArgumentNullException(nameof(nombreColumna));
            _totalRegistros = totalRegistros;

            // Configuración inicial
            InicializarFormulario();
            CrearChart();
            ConfigurarGrafica();
        }

        #endregion

        #region CONFIGURACION FORM

        // Configura propiedades básicas del formulario
        private void InicializarFormulario()
        {
            this.Text = _titulo; // Título de la ventana
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        #endregion

        #region CREAR CHART

        // Crea el control Chart y lo agrega al formulario
        private void CrearChart()
        {
            chartGrafica = new Chart();
            chartGrafica.Dock = DockStyle.Fill; // Ocupa todo el formulario
            chartGrafica.BackColor = Color.White;

            this.Controls.Add(chartGrafica);
        }

        #endregion

        #region CONFIGURACION GRAFICA

        // Configuración general de la gráfica
        private void ConfigurarGrafica()
        {
            chartGrafica.Series.Clear();
            chartGrafica.ChartAreas.Clear();
            chartGrafica.Titles.Clear();
            chartGrafica.Legends.Clear();

            chartGrafica.Palette = ChartColorPalette.BrightPastel;

            ConfigurarTitulo();
            CrearAreaGrafica();
            CrearSerie();
            ConfigurarLeyenda();
        }

        // Configura título principal y subtítulo
        private void ConfigurarTitulo()
        {
            Title tituloPrincipal = new Title(_titulo)
            {
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };

            chartGrafica.Titles.Add(tituloPrincipal);

            Title subtitulo = new Title(
                $"Columna: {_nombreColumna} | Total registros: {_totalRegistros:N0}")
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            chartGrafica.Titles.Add(subtitulo);
        }

        // Crea el área donde se dibuja la gráfica
        private void CrearAreaGrafica()
        {
            ChartArea area = new ChartArea("AreaPrincipal");
            area.BackColor = Color.White;

            // Habilita scroll horizontal
            area.AxisX.ScrollBar.Enabled = true;
            area.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll;
            area.AxisX.ScaleView.Zoomable = true;
            area.CursorX.IsUserEnabled = true;
            area.CursorX.IsUserSelectionEnabled = true;

            chartGrafica.ChartAreas.Add(area);
        }

        #endregion

        #region CREAR SERIE

        // Crea la serie de datos según el tipo de gráfica
        private void CrearSerie()
        {
            Series serie = new Series("Frecuencia")
            {
                ChartType = _tipoGrafica,
                IsValueShownAsLabel = false
            };

            var datosOrdenados = _datosFrecuencia
                .OrderByDescending(x => x.Value)
                .ToList();

            switch (_tipoGrafica)
            {
                case SeriesChartType.Pie:
                    ConfigurarPastel(serie, datosOrdenados);
                    break;

                case SeriesChartType.Column:
                    ConfigurarBarras(serie, datosOrdenados);
                    break;

                case SeriesChartType.Line:
                    ConfigurarLineas(serie, datosOrdenados);
                    break;
            }

            chartGrafica.Series.Add(serie);
        }

        #endregion

        #region PASTEL

        // Configura gráfica tipo pastel
        private void ConfigurarPastel(Series serie, List<KeyValuePair<string, int>> datos)
        {
            int total = datos.Sum(x => x.Value);

            foreach (var item in datos)
            {
                double porcentaje = (item.Value * 100.0) / total;

                DataPoint punto = new DataPoint
                {
                    YValues = new double[] { item.Value },
                    LegendText = $"{item.Key} ({item.Value:N0})",
                    ToolTip = $"{item.Key}\nFrecuencia: {item.Value:N0}\nPorcentaje: {porcentaje:F2}%"
                };

                serie.Points.Add(punto);
            }

            serie["PieLabelStyle"] = "Disabled";
        }

        #endregion

        #region BARRAS

        // Configura gráfica de barras
        private void ConfigurarBarras(Series serie, List<KeyValuePair<string, int>> datos)
        {
            serie["PointWidth"] = "0.6";

            int indice = 0;

            foreach (var item in datos)
            {
                DataPoint punto = new DataPoint
                {
                    XValue = indice,
                    YValues = new double[] { item.Value },
                    AxisLabel = AjustarTexto(item.Key),
                    ToolTip = $"{item.Key}\nFrecuencia: {item.Value:N0}"
                };

                serie.Points.Add(punto);
                indice++;
            }

            ConfigurarEjes(datos.Count);
        }

        #endregion

        #region LINEAS

        // Configura gráfica de líneas
        private void ConfigurarLineas(Series serie, List<KeyValuePair<string, int>> datos)
        {
            serie.MarkerStyle = MarkerStyle.Circle;
            serie.MarkerSize = TAMANO_MARCADOR;
            serie.BorderWidth = GROSOR_LINEA;

            int indice = 0;

            foreach (var item in datos)
            {
                DataPoint punto = new DataPoint
                {
                    XValue = indice,
                    YValues = new double[] { item.Value },
                    AxisLabel = AjustarTexto(item.Key),
                    ToolTip = $"{item.Key}\nFrecuencia: {item.Value:N0}"
                };

                serie.Points.Add(punto);
                indice++;
            }

            ConfigurarEjes(datos.Count);
        }

        #endregion

        #region EJES

        // Configuración de ejes X y Y
        private void ConfigurarEjes(int totalCategorias)
        {
            ChartArea area = chartGrafica.ChartAreas[0];

            area.AxisX.Title = _nombreColumna;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisX.ScaleView.Size = 10; // Muestra 10 categorías visibles

            area.AxisY.Title = "Frecuencia";
            area.AxisY.LabelStyle.Format = "N0";
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
        }

        #endregion

        #region LEYENDA

        // Configura la leyenda
        private void ConfigurarLeyenda()
        {
            Legend leyenda = new Legend
            {
                Docking = Docking.Right,
                Font = new Font("Segoe UI", 8)
            };

            chartGrafica.Legends.Add(leyenda);
        }

        #endregion

        #region UTILIDAD

        // Acorta texto largo para que no se vea amontonado
        private string AjustarTexto(string texto)
        {
            if (texto.Length > LIMITE_ETIQUETA)
                return texto.Substring(0, 12) + "...";

            return texto;
        }

        #endregion
    }
}