namespace GraficasCSV
{
    partial class FormProgreso
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMensaje = new Label();
            barraProgreso = new ProgressBar();
            lblPorcentaje = new Label();
            SuspendLayout();
            // 
            // lblMensaje
            // 
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.Dock = DockStyle.Top;
            lblMensaje.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = Color.Black;
            lblMensaje.Location = new Point(0, 0);
            lblMensaje.Margin = new Padding(2, 0, 2, 0);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(461, 41);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "Cargando..";
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // barraProgreso
            // 
            barraProgreso.Dock = DockStyle.Bottom;
            barraProgreso.ForeColor = Color.FromArgb(0, 122, 204);
            barraProgreso.Location = new Point(0, 104);
            barraProgreso.Margin = new Padding(2, 2, 2, 2);
            barraProgreso.Name = "barraProgreso";
            barraProgreso.Size = new Size(461, 20);
            barraProgreso.Style = ProgressBarStyle.Continuous;
            barraProgreso.TabIndex = 1;
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPorcentaje.ForeColor = Color.Black;
            lblPorcentaje.Location = new Point(151, 70);
            lblPorcentaje.Margin = new Padding(2, 0, 2, 0);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(145, 25);
            lblPorcentaje.TabIndex = 2;
            lblPorcentaje.Text = "Porcentaje";
            lblPorcentaje.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormProgreso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 124);
            ControlBox = false;
            Controls.Add(lblPorcentaje);
            Controls.Add(barraProgreso);
            Controls.Add(lblMensaje);
            DoubleBuffered = true;
            ForeColor = Color.FromArgb(30, 30, 30);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProgreso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormProgreso";
            TopMost = true;
            ResumeLayout(false);
        }

        #endregion

        private Label lblMensaje;
        private ProgressBar barraProgreso;
        private Label lblPorcentaje;
    }
}