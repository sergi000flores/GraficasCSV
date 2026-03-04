using System; 
using System.Windows.Forms; 

namespace GraficasCSV
{
    public partial class FormProgreso : Form
    {
        // Constructor del formulario
        public FormProgreso()
        {
            InitializeComponent(); 

            // Configuración inicial de la barra de progreso
            barraProgreso.Minimum = 0;      
            barraProgreso.Maximum = 100; 
            barraProgreso.Value = 0;       
            barraProgreso.Style = ProgressBarStyle.Continuous; 

            // Agrega un espacio interno alrededor del formulario
            this.Padding = new Padding(20);
        }

        // Método público para actualizar la barra y los textos
        public void ActualizarProgreso(int porcentaje, string mensaje)
        {
            // Si el método es llamado desde otro hilo (por ejemplo async o Task),
            // se necesita usar Invoke para evitar errores de acceso a controles.
            if (InvokeRequired)
            {
                Invoke(new Action<int, string>(ActualizarProgreso), porcentaje, mensaje);
                return;
            }

            // Validación para que el porcentaje nunca sea menor a 0
            if (porcentaje < 0) porcentaje = 0;

            // Validación para que nunca sea mayor a 100
            if (porcentaje > 100) porcentaje = 100;

            // Actualiza el valor visual de la barra
            barraProgreso.Value = porcentaje;

            // Muestra el mensaje descriptivo
            lblMensaje.Text = mensaje;

            // Muestra el porcentaje numérico 
            lblPorcentaje.Text = porcentaje + " %";
        }
    }
}