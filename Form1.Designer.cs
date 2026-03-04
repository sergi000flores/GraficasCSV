namespace GraficasCSV
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            btnLoadFile = new Button();
            btnGraficaPastel = new Button();
            btnGraficaBarras = new Button();
            btnGraficaLineas = new Button();
            dgvDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.FromArgb(0, 122, 204);
            btnLoadFile.FlatAppearance.BorderSize = 0;
            btnLoadFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 255);
            btnLoadFile.FlatStyle = FlatStyle.Flat;
            btnLoadFile.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoadFile.ForeColor = Color.White;
            btnLoadFile.Location = new Point(20, 26);
            btnLoadFile.Margin = new Padding(2, 2, 2, 2);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(95, 43);
            btnLoadFile.TabIndex = 0;
            btnLoadFile.Text = "Load File";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGraficaPastel
            // 
            btnGraficaPastel.BackColor = SystemColors.ActiveCaption;
            btnGraficaPastel.FlatStyle = FlatStyle.Flat;
            btnGraficaPastel.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaPastel.ForeColor = Color.White;
            btnGraficaPastel.Location = new Point(128, 26);
            btnGraficaPastel.Margin = new Padding(2, 2, 2, 2);
            btnGraficaPastel.Name = "btnGraficaPastel";
            btnGraficaPastel.Size = new Size(122, 43);
            btnGraficaPastel.TabIndex = 1;
            btnGraficaPastel.Text = "Grafica de pastel";
            btnGraficaPastel.UseVisualStyleBackColor = false;
            btnGraficaPastel.Click += btnGraficaPastel_Click;
            // 
            // btnGraficaBarras
            // 
            btnGraficaBarras.BackColor = Color.CadetBlue;
            btnGraficaBarras.FlatStyle = FlatStyle.Flat;
            btnGraficaBarras.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaBarras.ForeColor = Color.White;
            btnGraficaBarras.Location = new Point(263, 26);
            btnGraficaBarras.Margin = new Padding(2, 2, 2, 2);
            btnGraficaBarras.Name = "btnGraficaBarras";
            btnGraficaBarras.Size = new Size(128, 43);
            btnGraficaBarras.TabIndex = 2;
            btnGraficaBarras.Text = "Grafica de Barras";
            btnGraficaBarras.UseVisualStyleBackColor = false;
            btnGraficaBarras.Click += btnGraficaBarras_Click;
            // 
            // btnGraficaLineas
            // 
            btnGraficaLineas.BackColor = Color.RoyalBlue;
            btnGraficaLineas.FlatStyle = FlatStyle.Flat;
            btnGraficaLineas.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaLineas.ForeColor = Color.White;
            btnGraficaLineas.Location = new Point(408, 26);
            btnGraficaLineas.Margin = new Padding(2, 2, 2, 2);
            btnGraficaLineas.Name = "btnGraficaLineas";
            btnGraficaLineas.Size = new Size(136, 43);
            btnGraficaLineas.TabIndex = 3;
            btnGraficaLineas.Text = "Grafica de Lineas";
            btnGraficaLineas.UseVisualStyleBackColor = false;
            btnGraficaLineas.Click += btnGraficaLineas_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.LightBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.EnableHeadersVisualStyles = false;
            dgvDatos.GridColor = Color.LightGray;
            dgvDatos.Location = new Point(8, 76);
            dgvDatos.Margin = new Padding(2, 2, 2, 2);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(757, 265);
            dgvDatos.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(792, 348);
            Controls.Add(dgvDatos);
            Controls.Add(btnGraficaLineas);
            Controls.Add(btnGraficaBarras);
            Controls.Add(btnGraficaPastel);
            Controls.Add(btnLoadFile);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoadFile;
        private Button btnGraficaPastel;
        private Button btnGraficaBarras;
        private Button btnGraficaLineas;
        private DataGridView dgvDatos;
    }
}
