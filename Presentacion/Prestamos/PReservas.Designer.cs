namespace Presentacion.Prestamos
{
    partial class PReservas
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnAnularReserva = new System.Windows.Forms.Button();
            this.gbNuevaReserva = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnGenerarReserva = new System.Windows.Forms.Button();
            this.btnBuscarLibro = new System.Windows.Forms.Button();
            this.btnBuscarLector = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLibro = new System.Windows.Forms.TextBox();
            this.txtLector = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIdLector = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            this.panel3.SuspendLayout();
            this.gbNuevaReserva.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1181, 50);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Gestión de Reservas";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.gbNuevaReserva);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 50);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(10);
            this.panel2.Size = new System.Drawing.Size(1181, 770);
            this.panel2.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvReservas);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(10, 226);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.groupBox1.Size = new System.Drawing.Size(1161, 534);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Reservas Pendientes";
            // 
            // dgvReservas
            // 
            this.dgvReservas.AllowUserToAddRows = false;
            this.dgvReservas.AllowUserToDeleteRows = false;
            this.dgvReservas.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReservas.Location = new System.Drawing.Point(10, 34);
            this.dgvReservas.MultiSelect = false;
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.RowTemplate.Height = 35;
            this.dgvReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservas.Size = new System.Drawing.Size(1141, 440);
            this.dgvReservas.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnAnularReserva);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(10, 474);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1141, 50);
            this.panel3.TabIndex = 0;
            // 
            // btnAnularReserva
            // 
            this.btnAnularReserva.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAnularReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(161)))), ((int)(((byte)(161)))));
            this.btnAnularReserva.Location = new System.Drawing.Point(874, 4);
            this.btnAnularReserva.Name = "btnAnularReserva";
            this.btnAnularReserva.Size = new System.Drawing.Size(264, 38);
            this.btnAnularReserva.TabIndex = 9;
            this.btnAnularReserva.Text = "Anular Reserva Seleccionada";
            this.btnAnularReserva.UseVisualStyleBackColor = false;
            this.btnAnularReserva.Click += new System.EventHandler(this.btnAnularReserva_Click);
            // 
            // gbNuevaReserva
            // 
            this.gbNuevaReserva.Controls.Add(this.button1);
            this.gbNuevaReserva.Controls.Add(this.btnGenerarReserva);
            this.gbNuevaReserva.Controls.Add(this.btnBuscarLibro);
            this.gbNuevaReserva.Controls.Add(this.btnBuscarLector);
            this.gbNuevaReserva.Controls.Add(this.label3);
            this.gbNuevaReserva.Controls.Add(this.txtLibro);
            this.gbNuevaReserva.Controls.Add(this.txtLector);
            this.gbNuevaReserva.Controls.Add(this.label2);
            this.gbNuevaReserva.Controls.Add(this.txtIdLector);
            this.gbNuevaReserva.Controls.Add(this.textBox1);
            this.gbNuevaReserva.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbNuevaReserva.Location = new System.Drawing.Point(10, 10);
            this.gbNuevaReserva.Name = "gbNuevaReserva";
            this.gbNuevaReserva.Size = new System.Drawing.Size(1161, 216);
            this.gbNuevaReserva.TabIndex = 0;
            this.gbNuevaReserva.TabStop = false;
            this.gbNuevaReserva.Text = "Nueva Reserva";
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.button1.BackColor = System.Drawing.Color.RosyBrown;
            this.button1.Location = new System.Drawing.Point(1057, 162);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 48);
            this.button1.TabIndex = 9;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGenerarReserva
            // 
            this.btnGenerarReserva.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnGenerarReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(184)))), ((int)(((byte)(122)))));
            this.btnGenerarReserva.Location = new System.Drawing.Point(864, 162);
            this.btnGenerarReserva.Name = "btnGenerarReserva";
            this.btnGenerarReserva.Size = new System.Drawing.Size(187, 48);
            this.btnGenerarReserva.TabIndex = 6;
            this.btnGenerarReserva.Text = "Generar Reserva";
            this.btnGenerarReserva.UseVisualStyleBackColor = false;
            this.btnGenerarReserva.Click += new System.EventHandler(this.btnGenerarReserva_Click);
            // 
            // btnBuscarLibro
            // 
            this.btnBuscarLibro.Location = new System.Drawing.Point(671, 104);
            this.btnBuscarLibro.Name = "btnBuscarLibro";
            this.btnBuscarLibro.Size = new System.Drawing.Size(84, 26);
            this.btnBuscarLibro.TabIndex = 5;
            this.btnBuscarLibro.Text = "Buscar...";
            this.btnBuscarLibro.UseVisualStyleBackColor = true;
            this.btnBuscarLibro.Click += new System.EventHandler(this.btnBuscarLibro_Click);
            // 
            // btnBuscarLector
            // 
            this.btnBuscarLector.Location = new System.Drawing.Point(671, 41);
            this.btnBuscarLector.Name = "btnBuscarLector";
            this.btnBuscarLector.Size = new System.Drawing.Size(84, 26);
            this.btnBuscarLector.TabIndex = 4;
            this.btnBuscarLector.Text = "Buscar...";
            this.btnBuscarLector.UseVisualStyleBackColor = true;
            this.btnBuscarLector.Click += new System.EventHandler(this.btnBuscarLector_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Libro:";
            // 
            // txtLibro
            // 
            this.txtLibro.Location = new System.Drawing.Point(128, 104);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.ReadOnly = true;
            this.txtLibro.Size = new System.Drawing.Size(518, 26);
            this.txtLibro.TabIndex = 2;
            // 
            // txtLector
            // 
            this.txtLector.Location = new System.Drawing.Point(129, 41);
            this.txtLector.Name = "txtLector";
            this.txtLector.ReadOnly = true;
            this.txtLector.Size = new System.Drawing.Size(517, 26);
            this.txtLector.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Lector:";
            // 
            // txtIdLector
            // 
            this.txtIdLector.Enabled = false;
            this.txtIdLector.Location = new System.Drawing.Point(129, 41);
            this.txtIdLector.Name = "txtIdLector";
            this.txtIdLector.Size = new System.Drawing.Size(100, 26);
            this.txtIdLector.TabIndex = 7;
            this.txtIdLector.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(129, 104);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 26);
            this.textBox1.TabIndex = 8;
            this.textBox1.Visible = false;
            // 
            // PReservas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1181, 820);
            this.ControlBox = false;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PReservas";
            this.Text = "PReservas";
            this.Load += new System.EventHandler(this.PReservas_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            this.panel3.ResumeLayout(false);
            this.gbNuevaReserva.ResumeLayout(false);
            this.gbNuevaReserva.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox gbNuevaReserva;
        private System.Windows.Forms.Button btnBuscarLector;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.TextBox txtLector;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGenerarReserva;
        private System.Windows.Forms.Button btnBuscarLibro;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtIdLector;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dgvReservas;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnAnularReserva;
        private System.Windows.Forms.Button button1;
    }
}